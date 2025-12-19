using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ClosedXML.Excel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExcelToJsonConverter.Utilities
{
    public class DataTransform
    {
        internal class ColumnInfo
        {
            public string Name = string.Empty;
            public HashSet<JTokenType> TokenTypeSets = new HashSet<JTokenType>();
            public JTokenType Type;
        }

        private static List<ColumnInfo> GetColumeInfosFromExcel(IXLWorksheet workSheet)
        {
            var colInfos = new List<ColumnInfo>();
            for (int i = 0; i < 1024; i++)
            {
                var cell = workSheet.Cell(2, i + 1);
                var v = cell.IsEmpty() ? null : cell.GetValue<string>();
                if (string.IsNullOrEmpty(v))
                    break;

                var vIdx = v.IndexOf(':');
                if (vIdx != -1)
                {
                    var type = JTokenType.None;
                    Enum.TryParse<JTokenType>(v.Substring(vIdx + 1).Trim(), true, out type);

                    colInfos.Add(new ColumnInfo
                    {
                        Name = v.Substring(0, vIdx).Trim(),
                        Type = type
                    });
                }
                else
                {
                    colInfos.Add(new ColumnInfo
                    {
                        Name = v,
                        Type = JTokenType.None
                    });
                }
            }

            return colInfos;
        }

        private static string GetStringFromArray(JArray array)
        {
            if (array.Count == 0)
                return "";

            bool isOneLine =
                array.Children()
                    .All(t => t.Type == JTokenType.Integer ||
                              t.Type == JTokenType.Float ||
                              t.Type == JTokenType.Boolean);
            if (isOneLine)
            {
                return string.Join(", ",
                    array.Children().Select(c => c.ToString(Formatting.None)).ToArray());
            }
            else
            {
                return string.Join("\n",
                    array.Children().Select(c => c.ToString(Formatting.None)).ToArray());
            }
        }

        private static JArray GetArrayFromString(string str)
        {
            return (JArray)JToken.Parse("[" + str.Replace("\n", ",") + "]");
        }

        public static string Export(IXLWorksheet activeWorksheet)
        {
            var colInfos = GetColumeInfosFromExcel(activeWorksheet);

            // get data from excel table

            var dataList = new List<Tuple<long, JObject>>();
            for (int i = 0; i < 65536; i++)
            {
                var data = new JObject();
                var dataKey = (long)i;
                var isEmptyRow = true;
                for (int j = 0; j < colInfos.Count; j++)
                {
                    var row = i + 3;
                    var cell = activeWorksheet.Cell(row, j + 1);
                    var v = cell.IsEmpty() ? null : cell.GetValue<string>();
                    if (string.IsNullOrEmpty(v) == false)
                    {
                        isEmptyRow = false;

                        JToken token;
                        switch (colInfos[j].Type)
                        {
                            case JTokenType.Integer:
                                long ival;
                                if (long.TryParse(v, out ival))
                                    token = new JValue(ival);
                                else
                                    throw new Exception(string.Format("[{0} {1}] Integer? {2}", row, j + 1, v));
                                if (j == 0)
                                    dataKey = ival;
                                break;

                            case JTokenType.Float:
                                double fval;
                                if (double.TryParse(v, out fval))
                                    token = new JValue(fval);
                                else
                                    throw new Exception(string.Format("[{0} {1}] Float? {2}", row, j + 1, v));
                                break;

                            case JTokenType.String:
                                token = new JValue(v);
                                break;

                            case JTokenType.Boolean:
                                if (string.Compare(v, "true", StringComparison.InvariantCultureIgnoreCase) == 0)
                                    token = new JValue(true);
                                else if (string.Compare(v, "false", StringComparison.InvariantCultureIgnoreCase) == 0)
                                    token = new JValue(false);
                                else
                                    throw new Exception(string.Format("[{0} {1}] Boolean? {2}", row, j + 1, v));
                                break;

                            case JTokenType.Array:
                                try
                                {
                                    token = GetArrayFromString(v);
                                }
                                catch (Exception e)
                                {
                                    throw new Exception(string.Format("[{0} {1}] Json? {2}\n{3}", row, j + 1, v, e));
                                }

                                break;

                            default:
                                try
                                {
                                    token = JToken.Parse(v);
                                }
                                catch (Exception e)
                                {
                                    throw new Exception(string.Format("[{0} {1}] Json? {2}\n{3}", row, j + 1, v, e));
                                }

                                break;
                        }

                        data[colInfos[j].Name] = token;
                    }
                }

                if (isEmptyRow)
                    break;

                dataList.Add(Tuple.Create(dataKey, data));
            }

            // sort data by key

            var datas = new JArray();
            foreach (var entity in dataList.OrderBy(row => row.Item1))
                datas.Add(entity.Item2);

            // save to json

            var json = JsonConvert.SerializeObject(
                datas,
                Formatting.Indented,
                new JsonSerializerSettings
                {
                    DefaultValueHandling = DefaultValueHandling.Ignore
                });

            return json;
        }
    }
}
