namespace VGame.Model.Network
{
	public class ProtocalDebugUtility
	{
		private const string repeatHeadStr = "List";

		private const string tabStr = "    ";

		private static StringBuilder m_stringBuff = new StringBuilder();

		private static StringBuilder m_stringItemHeadBuff = new StringBuilder();

		public static string GetDumpString(object imsg, int loopCount = int.MaxValue)
		{
			m_stringBuff.Length = ExprUtility.Multiply((-1691519837), (0));
			Type type2 = imsg.GetType();
			ProtocalDebugUtility._DumpProto((imsg), (Type)(type2), (MemberInfo)(null), (StringBuilder)(null), (loopCount), (((byte)(1))) != 0);
			return m_stringBuff.ToString();
		}

		public static string DumpProtoString(object imsg, uint cmd, bool isSend)
		{
			switch (0)
			{
			default:
			{
				string text = Convert.ToString(cmd, 16);
				UnityEngine.Debug.Log((ZString.Concat((string)("[DumpProtoString]0x"), (string)(text))));
				m_stringBuff.Length = 0;
				Type type2 = imsg.GetType();
				try
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							return ZString.Concat((string)("1|0x"), (string)(text), (string)("|"), (string)(m_stringBuff.ToString()));
						case 1:
							return ZString.Concat((string)("0|0x"), (string)(text), (string)("|"), (string)(m_stringBuff.ToString()));
						}
						ProtocalDebugUtility._DumpProto((imsg), (Type)(type2), (MemberInfo)(null), (StringBuilder)(null), (ExprUtility.Multiply((1818923289), (1456587991))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						num = ((!isSend) ? 1 : 0);
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					default:
					{
						Exception ex2 = ex;
						return ZString.Concat((string)(m_stringBuff.ToString()), (string)("\n"), (string)(ex2.Message));
					}
					}
				}
			}
			}
		}

		public static void DumpProto(object imsg, uint cmd, bool isSend)
		{
			switch ((!isSend) ? 1 : 0)
			{
			default:
				UnityEngine.Debug.Log((ZString.Concat((DateTime.Now), (string)(": --- "), (string)("Network:NetLog send Package: "), (string)(ProtocalDebugUtility.DumpProtoString((imsg), (cmd), ((isSend ? ((byte)1) : ((byte)0))) != 0)))));
				break;
			case 1:
				UnityEngine.Debug.Log((ZString.Concat((DateTime.Now), (string)(": --- "), (string)("Network:NetLog Received Package: "), (string)(ProtocalDebugUtility.DumpProtoString((imsg), (cmd), ((isSend ? ((byte)1) : ((byte)0))) != 0)))));
				break;
			}
		}

		private static void _DumpProto(object obj, Type type, MemberInfo menberInfo = null, StringBuilder headBuff = null, int loopCount = int.MaxValue, bool onlyField = true)
		{
			int num = 21;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			object obj6 = default;
			object obj8 = default;
			Type fieldType = default;
			FieldInfo fieldInfo = default;
			FieldInfo[] fields = default;
			int num4 = default;
			object value = default;
			object obj18 = default;
			object obj20 = default;
			object obj16 = default;
			object obj14 = default;
			Type type2 = default;
			int num5 = default;
			string text2 = default;
			int num2 = default;
			object obj10 = default;
			object obj11 = default;
			object obj12 = default;
			object obj22 = default;
			PropertyInfo[] properties = default;
			int num3 = default;
			PropertyInfo propertyInfo = default;
			object obj9 = default;
			int num7 = default;
			Type type3 = default;
			Type propertyType = default;
			int num6 = default;
			while (true)
			{
				object obj5;
				object obj7;
				string text;
				object obj13;
				object obj15;
				string text4;
				object obj21;
				string name2;
				switch (num)
				{
				case 20:
				{
					string value2 = ZString.Concat((string)(obj2), (string)(obj3), (string)(obj4), (string)("\n"));
					m_stringBuff.Append(value2);
					if (obj == null)
					{
						return;
					}
					num = 1;
					break;
				}
				case 0:
					obj5 = obj6;
					obj7 = obj8;
					text = ZString.Concat((string)(" : "), (string)(menberInfo.Name));
					goto IL_069f;
				case 16:
					if (fieldType == typeof(string))
					{
						goto IL_047d;
					}
					num = 18;
					break;
				case 17:
					fieldInfo = fields[num4];
					if (fieldInfo != null)
					{
						num = 22;
						break;
					}
					goto IL_0583;
				case 22:
					value = fieldInfo.GetValue(obj);
					num = ((value == null) ? 28 : 24);
					break;
				case 31:
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(headBuff.ToString());
					ProtocalDebugUtility._DumpProto((fieldInfo.GetValue(obj)), (Type)(fieldType), (MemberInfo)(fieldInfo), (StringBuilder)(stringBuilder), (loopCount), (((byte)(1))) != 0);
					goto IL_0583;
				}
				case 10:
				{
					object obj17 = obj18;
					object obj19 = obj20;
					if (obj != null)
					{
						obj16 = obj19;
						obj14 = obj17;
						num = 3;
					}
					else
					{
						obj16 = obj19;
						obj14 = obj17;
						num = 8;
					}
					break;
				}
				case 29:
				{
					type2 = fieldType.GetGenericArguments()[0];
					num5 = (int)fieldType.GetProperty("Count").GetValue(value, null);
					string value2 = ZString.Concat((string)(text2), (string)("List : "), (string)(fieldInfo.Name), (string)(" Len:"), (num5), (string)("\n"));
					m_stringBuff.Append(value2);
					num2 = 0;
					goto IL_03a8;
				}
				case 28:
				{
					string value2 = ZString.Concat((string)(text2), (string)(fieldInfo.Name), (string)(" : Null\n"));
					m_stringBuff.Append(value2);
					goto IL_0583;
				}
				case 27:
				{
					string value2 = ZString.Concat((string)(text2), (string)(fieldInfo.Name), (string)(" : "), (string)(Encoding.UTF8.GetString(value as byte[])), (string)("\n"));
					m_stringBuff.Append(value2);
					goto IL_0583;
				}
				case 3:
					obj13 = obj14;
					obj15 = obj16;
					text4 = "";
					goto IL_066d;
				case 1:
					headBuff.Append("    ");
					text2 = headBuff.ToString();
					num = ((!type.IsValueType) ? 13 : 7);
					break;
				default:
					if (loopCount < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 11;
					break;
				case 15:
				{
					string value2 = ZString.Concat((string)(obj10), (string)(obj11), (string)(obj12), (string)(" : "), (string)(obj.ToString()), (string)("\n"));
					m_stringBuff.Append(value2);
					return;
				}
				case 26:
				{
					text2 = headBuff.ToString();
					string value2 = "";
					string text5 = text2;
					if (!(null != menberInfo))
					{
						obj22 = text5;
						num = 19;
					}
					else
					{
						obj22 = text5;
						num = 23;
					}
					break;
				}
				case 9:
					num4 += 1;
					goto IL_02df;
				case 4:
					if (fieldType.IsGenericType)
					{
						num = 5;
						break;
					}
					goto IL_0257;
				case 11:
					loopCount = ExprUtility.Subtract((loopCount), (1));
					if (headBuff == null)
					{
						headBuff = new StringBuilder();
					}
					num = 26;
					break;
				case 25:
					obj5 = obj6;
					obj7 = obj8;
					text = "";
					goto IL_069f;
				case 5:
					if (fieldType.Name.IndexOf("List") == 0)
					{
						num = 29;
						break;
					}
					goto IL_0257;
				case 23:
					obj21 = obj22;
					name2 = menberInfo.Name;
					goto IL_063d;
				case 19:
					obj21 = obj22;
					name2 = type.Name;
					goto IL_063d;
				case 12:
					if (num4 < fields.Length)
					{
						num = 17;
						break;
					}
					if (!onlyField)
					{
						num = 32;
						break;
					}
					return;
				case 32:
					properties = type.GetProperties((BindingFlags)(20));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_09e3;
				case 6:
				{
					string value2 = ZString.Concat((string)(text2), (string)(fieldInfo.Name), (string)(" : "), (string)(value.ToString()), (string)("\n"));
					m_stringBuff.Append(value2);
					goto IL_0583;
				}
				case 13:
					fields = type.GetFields((BindingFlags)(20));
					num4 = 0;
					goto IL_02df;
				case 14:
					if (num2 < num5)
					{
						num = 30;
						break;
					}
					goto IL_0583;
				case 8:
					obj13 = obj14;
					obj15 = obj16;
					text4 = " : Null";
					goto IL_066d;
				case 7:
				{
					string text3 = text2;
					string name = type.Name;
					if (!(null != menberInfo))
					{
						obj8 = name;
						obj6 = text3;
						num = 25;
					}
					else
					{
						obj8 = name;
						obj6 = text3;
						num = 0;
					}
					break;
				}
				case 24:
					fieldType = fieldInfo.FieldType;
					if (!fieldType.IsValueType)
					{
						num = 16;
						break;
					}
					goto IL_047d;
				case 2:
					propertyInfo = properties[num3];
					if (propertyInfo != null)
					{
						obj9 = null;
						try
						{
							obj9 = 0 switch
							{
								_ => propertyInfo.GetValue(obj, null), 
							};
						}
						catch (Exception)
						{
							switch (0)
							{
							default:
								UnityEngine.Debug.Log((ZString.Concat((string)("[DumpProto] Get Value Error:"), (string)(propertyInfo.Name))));
								break;
							}
						}
						num = ((obj9 == null) ? 11 : 2);
						goto IL_0736;
					}
					goto IL_090f;
				case 18:
					num = ((!(value is byte[])) ? 4 : 27);
					break;
				case 30:
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(ZString.Concat((string)(headBuff.ToString()), (string)("    ")));
						ProtocalDebugUtility._DumpProto(((value as IList)[num2]), (Type)(type2), (MemberInfo)(null), (StringBuilder)(stringBuilder), (loopCount), (((byte)(1))) != 0);
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_03a8;
					}
					IL_069f:
					obj12 = text;
					obj11 = obj7;
					obj10 = obj5;
					num = 15;
					break;
					IL_0583:
					num = 9;
					break;
					IL_066d:
					obj4 = text4;
					obj3 = obj15;
					obj2 = obj13;
					num = 20;
					break;
					IL_09e3:
					num = 4;
					goto IL_0736;
					IL_0736:
					while (true)
					{
						string value2;
						StringBuilder stringBuilder2;
						switch (num)
						{
						case 5:
							goto end_IL_0736;
						case 6:
							goto IL_07ad;
						case 9:
							goto IL_07c8;
						case 8:
							goto IL_080e;
						case 0:
							goto IL_0866;
						case 10:
							stringBuilder2 = new StringBuilder();
							stringBuilder2.Append(ZString.Concat((string)(headBuff.ToString()), (string)("    ")));
							ProtocalDebugUtility._DumpProto(((obj9 as IList)[num7]), (Type)(type3), (MemberInfo)(null), (StringBuilder)(stringBuilder2), (loopCount), (((byte)(1))) != 0);
							num7 += 1;
							goto IL_091b;
						case 2:
							goto IL_08f8;
						case 4:
							goto IL_0927;
						case 3:
							goto IL_0936;
						case 1:
							type3 = propertyType.GetGenericArguments()[ExprUtility.Multiply((-1691519837), (0))];
							num6 = (int)propertyType.GetProperty("Count").GetValue(obj9, null);
							value2 = ZString.Concat((string)(text2), (string)("List : "), (string)(propertyType.Name), (string)(" Len:"), (num6), (string)("\n"));
							m_stringBuff.Append(value2);
							num7 = 0;
							goto IL_091b;
						case 7:
							goto IL_09ef;
							IL_091b:
							num = 3;
							continue;
						}
						value2 = ZString.Concat((string)(text2), (string)(propertyInfo.Name), (string)(" : Null\n"));
						m_stringBuff.Append(value2);
						goto IL_090f;
						IL_09ef:
						if (!(propertyType == typeof(string)))
						{
							num = 0;
							continue;
						}
						goto IL_088c;
						IL_07c8:
						value2 = ZString.Concat((string)(text2), (string)(propertyInfo.Name), (string)(" : "), (string)(obj9.ToString()), (string)("\n"));
						m_stringBuff.Append(value2);
						goto IL_090f;
						IL_0936:
						if (num7 >= num6)
						{
							goto IL_090f;
						}
						num = 10;
						continue;
						IL_07ad:
						if (propertyType.Name.IndexOf("List") == 0)
						{
							num = 1;
							continue;
						}
						goto IL_09d7;
						IL_08f8:
						propertyType = propertyInfo.PropertyType;
						if (!propertyType.IsValueType)
						{
							num = 7;
							continue;
						}
						goto IL_088c;
						IL_080e:
						stringBuilder2 = new StringBuilder();
						stringBuilder2.Append(headBuff.ToString());
						ProtocalDebugUtility._DumpProto((propertyInfo.GetValue(obj, null)), (Type)(propertyType), (MemberInfo)(propertyInfo), (StringBuilder)(stringBuilder2), (loopCount), (((byte)(1))) != 0);
						goto IL_090f;
						IL_088c:
						num = 9;
						continue;
						IL_0866:
						if (propertyType.IsGenericType)
						{
							num = 6;
							continue;
						}
						goto IL_09d7;
						IL_09d7:
						num = 8;
						continue;
						end_IL_0736:
						break;
					}
					num3 += 1;
					goto IL_09e3;
					IL_0927:
					if (num3 < properties.Length)
					{
						num = 2;
						break;
					}
					return;
					IL_090f:
					num = 5;
					goto IL_0736;
					IL_03a8:
					num = 14;
					break;
					IL_063d:
					obj20 = name2;
					obj18 = obj21;
					num = 10;
					break;
					IL_047d:
					num = 6;
					break;
					IL_0257:
					num = 31;
					break;
					IL_02df:
					num = 12;
					break;
				}
			}
		}
	}
}
