namespace cfg.story
{
	[Serializable]
	[Name("UI转场", 0)]
	public sealed class CStorySkipTransistionUI : CStorySkipTransistionBase
	{
		[fsSerializeAs("UIName")]
		[LubanName("UIName")]
		private string __UIName;

		[fsSerializeAs("AutoCloseTime")]
		[LubanName("AutoCloseTime")]
		private int __AutoCloseTime;

		[fsSerializeAs("Params")]
		[LubanName("Params")]
		private List<string> __Params;

		public const int __ID__ = -1138821264;

		public string UIName
		{
			get
			{
				return __UIName;
			}
			set
			{
				__UIName = value;
			}
		}

		public int AutoCloseTime
		{
			get
			{
				return __AutoCloseTime;
			}
			set
			{
				__AutoCloseTime = value;
			}
		}

		public List<string> Params
		{
			get
			{
				return __Params;
			}
			set
			{
				__Params = value;
			}
		}

		public CStorySkipTransistionUI(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1772_default;
			__obf_state_1772_1:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CStorySkipTransistionUI)(this)).Params.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00ca;
				}
			__obf_state_1772_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1772_1;
			__obf_state_1772_default:
				{
					base..ctor(_buf);
					((CStorySkipTransistionUI)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
					((CStorySkipTransistionUI)(this)).AutoCloseTime = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStorySkipTransistionUI)(this)).Params = (List<string>)(new List<string>(num2));
					num3 = 0;
					goto IL_00ca;
				}
			IL_00ca:
				goto __obf_state_1772_0;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CStorySkipTransistionUI)(this)).Params.Add(item);
					num2 += 1;
					break;
				}
				default:
					((CStorySkipTransistionUI)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
					((CStorySkipTransistionUI)(this)).AutoCloseTime = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStorySkipTransistionUI)(this)).Params = (List<string>)(new List<string>(num3));
					num2 = 0;
					break;
				case 2:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public static CStorySkipTransistionUI DeserializeCStorySkipTransistionUI(ByteBuf _buf)
		{
			return new CStorySkipTransistionUI(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((357605299), (-1496426563));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((CStorySkipTransistionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((CStorySkipTransistionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ UIName:";
			array[1] = ((CStorySkipTransistionUI)(this)).UIName;
			array[2] = ",AutoCloseTime:";
			array[3] = ((CStorySkipTransistionUI)(this)).AutoCloseTime.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Params:";
			array[5] = StringUtil.CollectionToString((IEnumerable<string>)(((CStorySkipTransistionUI)(this)).Params));
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((CStorySkipTransistionUI)(this)).UIName.ToString();
		}
	}
}
