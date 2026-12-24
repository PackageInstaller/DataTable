namespace cfg.Cultivation
{
	[Serializable]
	[Name("商店解锁心得卡", 0)]
	public sealed class StoreNewCard : InquiryRewardBase
	{
		[fsSerializeAs("CardID")]
		[LubanName("CardID")]
		private List<int> __CardID;

		public const int __ID__ = 1112782767;

		public List<int> CardID
		{
			get
			{
				return __CardID;
			}
			set
			{
				__CardID = value;
			}
		}

		public StoreNewCard(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1849_default;
			__obf_state_1849_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.StoreNewCard)(this)).CardID.Add(item);
					num3 += 1;
					goto IL_001a;
				}
			__obf_state_1849_1:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1849_0;
			__obf_state_1849_default:
				{
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.StoreNewCard)(this)).CardID = (List<int>)(new List<int>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1849_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1850_default;
			__obf_state_1850_2:
				if (num2 < num3)
				{
					goto __obf_state_1850_0;
				}
				return;
			__obf_state_1850_default:
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Cultivation.StoreNewCard)(this)).CardID = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0022;
			__obf_state_1850_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.StoreNewCard)(this)).CardID.Add(item);
					num2 += 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1850_2;


		}

		public static StoreNewCard DeserializeStoreNewCard(ByteBuf _buf)
		{
			return new StoreNewCard(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-777907671), (599926295));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ CardID:" + StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.StoreNewCard)(this)).CardID)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
