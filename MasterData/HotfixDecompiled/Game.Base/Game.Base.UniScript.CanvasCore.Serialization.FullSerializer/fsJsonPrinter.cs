namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public static class fsJsonPrinter
	{
		private static void InsertSpacing(TextWriter stream, int count)
		{
			int num2 = default;
						goto __obf_state_259_default;
			__obf_state_259_2:
				if (num2 < count)
				{
					goto __obf_state_259_0;
				}
				return;
			__obf_state_259_0:
				stream.Write("\t");
				num2 += 1;
				goto IL_002a;
			__obf_state_259_default:
				{
					num2 = 0;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_259_2;


		}

		private static string EscapeString(string str)
		{
			int num = 29;
			char c = default;
			int num5 = default;
			int num2 = default;
			StringBuilder stringBuilder = default;
			int num3 = default;
			bool flag = default;
			char c2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					c = str[num5];
					num2 = Convert.ToInt32(c);
					if (!fsGlobalConfig.LubanMode)
					{
						num = 2;
						break;
					}
					goto IL_00df;
				case 25:
					stringBuilder.Append("\\a");
					goto IL_0174;
				case 16:
					stringBuilder = new StringBuilder();
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0493;
				case 10:
					num3 += 1;
					goto IL_033b;
				case 4:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_019a;
				case 13:
					num = ((c != 34) ? 6 : 20);
					break;
				case 9:
					stringBuilder.Append("\\f");
					goto IL_0174;
				case 31:
					switch (c2 - 7)
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 5:
					case 6:
						goto IL_0370;
					}
					goto IL_016c;
				case 14:
					if (num2 > ExprUtility.Multiply((272333977), (-1625637673)))
					{
						goto IL_00a3;
					}
					goto IL_00df;
				case 26:
					if (c2 != 92)
					{
						goto IL_016c;
					}
					goto IL_0370;
				case 23:
					stringBuilder.Append("\\0");
					goto IL_0174;
				case 27:
					if (c2 != 34)
					{
						num = 26;
						break;
					}
					goto IL_0370;
				case 0:
					stringBuilder.Append("\\b");
					goto IL_0174;
				case 24:
					switch (c - 7)
					{
					case 6:
						num = 1;
						goto end_IL_0009;
					case 1:
						num = 0;
						goto end_IL_0009;
					case 5:
						num = 9;
						goto end_IL_0009;
					case 3:
						num = 5;
						goto end_IL_0009;
					case 0:
						num = 25;
						goto end_IL_0009;
					case 2:
						num = 7;
						goto end_IL_0009;
					}
					goto IL_00d3;
				case 1:
					stringBuilder.Append("\\r");
					goto IL_0174;
				case 22:
					num = ((num5 < str.Length) ? 19 : 30);
					break;
				case 18:
					if ((uint)c > (uint)13)
					{
						num = 13;
					}
					else
					{
						num = ((c != '\0') ? 24 : 23);
					}
					break;
				case 17:
					flag = (byte)(1) != 0;
					goto IL_016c;
				case 28:
					if (num3 < str.Length)
					{
						num = 8;
						break;
					}
					goto IL_019a;
				case 21:
					num5 += 1;
					goto IL_0493;
				case 11:
					stringBuilder.Append("\\\\");
					goto IL_0174;
				case 8:
					c2 = str[num3];
					num4 = Convert.ToInt32(c2);
					if (num4 >= 0)
					{
						num = 3;
						break;
					}
					goto IL_0154;
				case 12:
					stringBuilder.Append(c);
					goto IL_0174;
				case 3:
					if (num4 <= ExprUtility.Multiply((272333977), (-1625637673)))
					{
						num = 32;
						break;
					}
					goto IL_0154;
				case 20:
					stringBuilder.Append("\\\"");
					goto IL_0174;
				case 2:
					if (num2 >= 0)
					{
						num = 14;
						break;
					}
					goto IL_00a3;
				default:
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_033b;
				case 32:
					if ((uint)c2 > (uint)13)
					{
						num = 27;
						break;
					}
					if (c2 != '\0')
					{
						num = 31;
						break;
					}
					goto IL_0370;
				case 7:
					stringBuilder.Append("\\t");
					goto IL_0174;
				case 5:
					stringBuilder.Append("\\n");
					goto IL_0174;
				case 6:
					if (c != 92)
					{
						goto IL_00d3;
					}
					num = 11;
					break;
				case 15:
					stringBuilder.Append(ZString.Format((string)("\\u{0:x4} "), (num2)).Trim());
					goto IL_0174;
				case 30:
					{
						return stringBuilder.ToString();
					}
					IL_0370:
					num = 17;
					break;
					IL_0493:
					num = 22;
					break;
					IL_016c:
					if (!flag)
					{
						num = 10;
						break;
					}
					goto IL_019a;
					IL_0154:
					num = 4;
					break;
					IL_0174:
					num = 21;
					break;
					IL_00df:
					num = 18;
					break;
					IL_019a:
					if (flag)
					{
						num = 16;
						break;
					}
					return str;
					IL_033b:
					num = 28;
					break;
					IL_00d3:
					num = 12;
					break;
					IL_00a3:
					num = 15;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		private static void BuildCompressedString(fsData data, TextWriter stream)
		{
			int num = 0;
			KeyValuePair<string, fsData> current = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					stream.Write("true");
					return;
				case 7:
					stream.Write((char)34);
					stream.Write(fsJsonPrinter.EscapeString((string)(((fsData)(data)).AsString)));
					stream.Write((char)34);
					return;
				case 1:
					stream.Write(((fsData)(data)).AsInt64);
					return;
				case 3:
					stream.Write(fsJsonPrinter.ConvertDoubleToString((((fsData)(data)).AsDouble)));
					return;
				case 5:
					stream.Write("false");
					return;
				case 2:
					num = ((!((fsData)(data)).AsBool) ? 5 : 6);
					continue;
				case 4:
					stream.Write("null");
					return;
				default:
					switch (((fsData)(data)).Type)
					{
					default:
						return;
					case fsDataType.String:
						num = 7;
						continue;
					case fsDataType.Null:
						num = 4;
						continue;
					case fsDataType.Double:
						num = 3;
						continue;
					case fsDataType.Int64:
						num = 1;
						continue;
					case fsDataType.Boolean:
						num = 2;
						continue;
					case fsDataType.Object:
						num = 8;
						continue;
					case fsDataType.Array:
						break;
					}
					num = 1;
					break;
				case 8:
				{
					stream.Write((char)ExprUtility.Multiply((-1290144779), (160418991)));
					bool flag = (byte)(0) != 0;
					Dictionary<string, fsData>.Enumerator enumerator = ((fsData)(data)).AsDictionary.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0246:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									stream.Write((char)(44));
									goto IL_01e2;
								case 3:
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_01aa;
								default:
									{
										current = enumerator.Current;
										if (flag)
										{
											num = 0;
											continue;
										}
										goto IL_01e2;
									}
									IL_01e2:
									num = 3;
									continue;
								}
								flag = (byte)(1) != 0;
								stream.Write((char)34);
								stream.Write(current.Key);
								stream.Write((char)34);
								stream.Write(":");
								fsJsonPrinter.BuildCompressedString((fsData)(current.Value), (TextWriter)(stream));
								goto IL_0246;
								continue;
								end_IL_01aa:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 0;
					break;
				}
				}
				break;
			}
			switch (num)
			{
			default:
				stream.Write((char)(125));
				break;
			case 1:
			{
				stream.Write((char)ExprUtility.Multiply((1411663061), (-10385297)));
				bool flag2 = (byte)(0) != 0;
				List<fsData>.Enumerator enumerator2 = ((fsData)(data)).AsList.GetEnumerator();
				try
				{
					fsData fsData3 = default;
					while (true)
					{
						IL_0332:
						num = 3;
						while (true)
						{
							fsData fsData2;
							switch (num)
							{
							case 2:
								fsData2 = fsData3;
								stream.Write((char)(44));
								break;
							case 0:
								goto IL_0359;
							case 3:
								if (enumerator2.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0319;
							default:
								fsData2 = enumerator2.Current;
								if (flag2)
								{
									fsData3 = fsData2;
									num = 2;
									continue;
								}
								break;
							}
							fsData3 = fsData2;
							num = 0;
							continue;
							IL_0359:
							fsData fsData4 = fsData3;
							flag2 = (byte)(1) != 0;
							fsJsonPrinter.BuildCompressedString((fsData)(fsData4), (TextWriter)(stream));
							goto IL_0332;
							continue;
							end_IL_0319:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
					stream.Write((char)(93));
					break;
				}
				break;
			}
			}
		}

		private static void BuildPrettyString(fsData data, TextWriter stream, int depth)
		{
			int num = 3;
			KeyValuePair<string, fsData> current = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!((fsData)(data)).AsBool) ? 1 : 4);
					continue;
				case 2:
					stream.Write(((fsData)(data)).AsInt64);
					return;
				case 1:
					stream.Write("false");
					return;
				default:
					switch (((fsData)(data)).Type)
					{
					case fsDataType.Object:
						num = 5;
						continue;
					default:
						return;
					case fsDataType.Null:
						num = 8;
						continue;
					case fsDataType.Double:
						num = 6;
						continue;
					case fsDataType.Boolean:
						num = 7;
						continue;
					case fsDataType.String:
						num = 0;
						continue;
					case fsDataType.Int64:
						num = 2;
						continue;
					case fsDataType.Array:
						break;
					}
					num = 1;
					break;
				case 4:
					stream.Write("true");
					return;
				case 0:
					stream.Write((char)34);
					stream.Write(fsJsonPrinter.EscapeString((string)(((fsData)(data)).AsString)));
					stream.Write((char)34);
					return;
				case 8:
					stream.Write("null");
					return;
				case 6:
					stream.Write(fsJsonPrinter.ConvertDoubleToString((((fsData)(data)).AsDouble)));
					return;
				case 5:
				{
					stream.Write((char)ExprUtility.Multiply((-1290144779), (160418991)));
					stream.WriteLine();
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					Dictionary<string, fsData>.Enumerator enumerator = ((fsData)(data)).AsDictionary.GetEnumerator();
					try
					{
						while (true)
						{
							IL_030b:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 5:
									if (num2 != ((fsData)(data)).AsDictionary.Count)
									{
										stream.WriteLine();
									}
									break;
								case 1:
									stream.Write("\t//");
									stream.Write(current.Value.FieldName);
									goto IL_0215;
								case 4:
									if (!string.IsNullOrWhiteSpace(current.Value.FieldName) && !fsGlobalConfig.LubanMode)
									{
										num = 1;
										continue;
									}
									goto IL_0215;
								default:
									current = enumerator.Current;
									num2 += 1;
									fsJsonPrinter.InsertSpacing((TextWriter)(stream), (depth + (1)));
									stream.Write((char)34);
									stream.Write(current.Key);
									stream.Write((char)34);
									stream.Write(": ");
									fsJsonPrinter.BuildPrettyString((fsData)(current.Value), (TextWriter)(stream), (depth + (1)));
									if (num2 != ((fsData)(data)).AsDictionary.Count)
									{
										num = 2;
										continue;
									}
									goto IL_02ff;
								case 2:
									stream.Write((char)(44));
									goto IL_02ff;
								case 3:
									if (current.Value.FieldName != current.Key)
									{
										num = 4;
										continue;
									}
									goto IL_0215;
								case 0:
									{
										if (enumerator.MoveNext())
										{
											num = 6;
											continue;
										}
										goto end_IL_01ad;
									}
									IL_0215:
									num = 5;
									continue;
									IL_02ff:
									num = 3;
									continue;
								}
								goto IL_030b;
								continue;
								end_IL_01ad:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 2;
					break;
				}
				}
				break;
			}
			fsData fsData3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((fsData)(data)).AsList.Count == 0) ? 3 : 0);
					break;
				default:
					stream.WriteLine();
					fsJsonPrinter.InsertSpacing((TextWriter)(stream), (depth));
					stream.Write((char)(125));
					return;
				case 3:
					stream.Write("[]");
					return;
				case 0:
				{
					bool flag = (byte)(0) != 0;
					stream.Write((char)(91));
					stream.WriteLine();
					List<fsData>.Enumerator enumerator2 = ((fsData)(data)).AsList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_04ca:
							num = 1;
							while (true)
							{
								fsData fsData2;
								switch (num)
								{
								case 3:
									goto IL_0468;
								default:
									fsData2 = enumerator2.Current;
									if (flag)
									{
										fsData3 = fsData2;
										num = 0;
										continue;
									}
									break;
								case 0:
									fsData2 = fsData3;
									stream.Write((char)(44));
									stream.WriteLine();
									break;
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_044f;
								}
								fsData3 = fsData2;
								num = 3;
								continue;
								IL_0468:
								fsData fsData4 = fsData3;
								flag = (byte)(1) != 0;
								fsJsonPrinter.InsertSpacing((TextWriter)(stream), (ExprUtility.Add((depth), (1))));
								fsJsonPrinter.BuildPrettyString((fsData)(fsData4), (TextWriter)(stream), (ExprUtility.Add((depth), (1))));
								goto IL_04ca;
								continue;
								end_IL_044f:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					stream.WriteLine();
					fsJsonPrinter.InsertSpacing((TextWriter)(stream), (depth));
					stream.Write((char)(93));
					return;
				}
				}
			}
		}

		public static string ToJson(fsData data, bool pretty)
		{
			return ((!pretty) ? 0 : 1) switch
			{
				0 => fsJsonPrinter.CompressedJson((fsData)(data)), 
				_ => fsJsonPrinter.PrettyJson((fsData)(data)), 
			};
		}

		public static void PrettyJson(fsData data, TextWriter outputStream)
		{
			fsJsonPrinter.BuildPrettyString((fsData)(data), (TextWriter)(outputStream), (ExprUtility.Multiply((-1691519837), (0))));
		}

		public static string PrettyJson(fsData data)
		{
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder = new StringBuilder();
				using StringWriter stringWriter = new StringWriter(stringBuilder);
				switch (0)
				{
				default:
					fsJsonPrinter.BuildPrettyString((fsData)(data), (TextWriter)(stringWriter), (ExprUtility.Multiply((-1691519837), (0))));
					return stringBuilder.ToString();
				}
			}
			}
		}

		public static void CompressedJson(fsData data, StreamWriter outputStream)
		{
			fsJsonPrinter.BuildCompressedString((fsData)(data), (TextWriter)(outputStream));
		}

		public static string CompressedJson(fsData data)
		{
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder = new StringBuilder();
				using StringWriter stringWriter = new StringWriter(stringBuilder);
				switch (0)
				{
				default:
					fsJsonPrinter.BuildCompressedString((fsData)(data), (TextWriter)(stringWriter));
					return stringBuilder.ToString();
				}
			}
			}
		}

		private static string ConvertDoubleToString(double d)
		{
			int num = 4;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return d.ToString(CultureInfo.InvariantCulture);
				case 2:
					if (!text.Contains("E"))
					{
						num = 3;
						continue;
					}
					break;
				default:
					if (!double.IsInfinity(d))
					{
						num = 6;
						continue;
					}
					goto IL_002a;
				case 6:
					if (!double.IsNaN(d))
					{
						num = 5;
						continue;
					}
					goto IL_002a;
				case 5:
					text = d.ToString(CultureInfo.InvariantCulture);
					if (!text.Contains("."))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					text += ".0";
					break;
				case 1:
					{
						if (!text.Contains("e"))
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_002a:
					num = 0;
					continue;
				}
				break;
			}
			return text;
		}
	}
}
