namespace cfg.tag
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTagConst : BeanBase
	{
		[fsSerializeAs("pct_tag_range")]
		[LubanName("pct_tag_range")]
		private IntMinMax __pct_tag_range;

		[fsSerializeAs("interest_tag_range")]
		[LubanName("interest_tag_range")]
		private IntMinMax __interest_tag_range;

		public const int __ID__ = 1838449656;

		public IntMinMax PctTagRange
		{
			get
			{
				return __pct_tag_range;
			}
			set
			{
				__pct_tag_range = value;
			}
		}

		public IntMinMax InterestTagRange
		{
			get
			{
				return __interest_tag_range;
			}
			set
			{
				__interest_tag_range = value;
			}
		}

		public CTagConst(ByteBuf _buf)
		{
			((CTagConst)(this)).PctTagRange = (IntMinMax)(IntMinMax.DeserializeIntMinMax((ByteBuf)(_buf)));
			((CTagConst)(this)).InterestTagRange = (IntMinMax)(IntMinMax.DeserializeIntMinMax((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CTagConst)(this)).PctTagRange = (IntMinMax)(IntMinMax.DeserializeIntMinMax((ByteBuf)(_buf)));
			((CTagConst)(this)).InterestTagRange = (IntMinMax)(IntMinMax.DeserializeIntMinMax((ByteBuf)(_buf)));
		}

		public static CTagConst DeserializeCTagConst(ByteBuf _buf)
		{
			return new CTagConst(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-126535045), (1964984701));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 2;
			IntMinMax intMinMax2 = default;
			IntMinMax intMinMax = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					IntMinMax intMinMax4 = ((CTagConst)(this)).PctTagRange;
					if (intMinMax4 == null)
					{
						intMinMax2 = intMinMax4;
						num = 3;
					}
					else
					{
						intMinMax2 = intMinMax4;
						num = 5;
					}
					break;
				}
				case 3:
					num = 0;
					break;
				case 1:
					return;
				case 0:
				{
					IntMinMax intMinMax3 = ((CTagConst)(this)).InterestTagRange;
					if (intMinMax3 == null)
					{
						intMinMax = intMinMax3;
						num = 1;
					}
					else
					{
						intMinMax = intMinMax3;
						num = 4;
					}
					break;
				}
				case 5:
					((IntMinMax)(intMinMax2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 3;
				case 4:
					((IntMinMax)(intMinMax)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 1;
			IntMinMax intMinMax3 = default;
			IntMinMax intMinMax = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 4;
					break;
				case 0:
					((IntMinMax)(intMinMax3)).TranslateText((Func<string, string, string>)(translator));
					goto case 3;
				case 5:
					return;
				default:
				{
					IntMinMax intMinMax4 = ((CTagConst)(this)).PctTagRange;
					if (intMinMax4 == null)
					{
						intMinMax3 = intMinMax4;
						num = 3;
					}
					else
					{
						intMinMax3 = intMinMax4;
						num = 0;
					}
					break;
				}
				case 4:
				{
					IntMinMax intMinMax2 = ((CTagConst)(this)).InterestTagRange;
					if (intMinMax2 == null)
					{
						intMinMax = intMinMax2;
						num = 5;
					}
					else
					{
						intMinMax = intMinMax2;
						num = 2;
					}
					break;
				}
				case 2:
					((IntMinMax)(intMinMax)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
			}
		}

		public override string ToString()
		{
			int num = 6;
			string[] array14 = default;
			string[] array13 = default;
			int num8 = default;
			object obj4 = default;
			IntMinMax intMinMax4 = default;
			int num6 = default;
			string[] array11 = default;
			string[] array9 = default;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			IntMinMax intMinMax = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				string[] array8;
				string[] array10;
				int num5;
				object obj3;
				switch (num)
				{
				case 4:
				{
					string[] array15 = array14;
					array13[num8] = (string)obj4;
					array15[2] = ",InterestTagRange:";
					int num9 = 3;
					IntMinMax intMinMax3 = ((CTagConst)(this)).InterestTagRange;
					if (intMinMax3 == null)
					{
						intMinMax4 = intMinMax3;
						num6 = num9;
						array11 = array15;
						array9 = array15;
						num = 1;
					}
					else
					{
						intMinMax4 = intMinMax3;
						num6 = num9;
						array11 = array15;
						array9 = array15;
						num = 0;
					}
					break;
				}
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00fa;
				case 0:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = intMinMax4.ToString();
					goto IL_0133;
				default:
				{
					string[] array12 = new string[5];
					array12[ExprUtility.Multiply((-1691519837), (0))] = "{ PctTagRange:";
					int num7 = 1;
					IntMinMax intMinMax2 = ((CTagConst)(this)).PctTagRange;
					if (intMinMax2 == null)
					{
						intMinMax = intMinMax2;
						num4 = num7;
						array7 = array12;
						array5 = array12;
						num = 2;
					}
					else
					{
						intMinMax = intMinMax2;
						num4 = num7;
						array7 = array12;
						array5 = array12;
						num = 3;
					}
					break;
				}
				case 1:
					array8 = array9;
					array10 = array11;
					num5 = num6;
					obj3 = null;
					goto IL_0133;
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = intMinMax.ToString();
					goto IL_00fa;
				case 5:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[4] = ",}";
						return string.Concat(array);
					}
					IL_00fa:
					obj4 = obj2;
					num8 = num3;
					array13 = array6;
					array14 = array4;
					num = 4;
					break;
					IL_0133:
					obj = obj3;
					num2 = num5;
					array3 = array10;
					array2 = array8;
					num = 5;
					break;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
