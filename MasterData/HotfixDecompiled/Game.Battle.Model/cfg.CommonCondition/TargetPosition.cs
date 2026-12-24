namespace cfg.CommonCondition
{
	[Serializable]
	[Name("限定下发位置", 0)]
	public sealed class TargetPosition : CultivationStatusConditionBase
	{
		[fsSerializeAs("PositionID")]
		[LubanName("PositionID")]
		private List<int> __PositionID;

		public const int __ID__ = -359263144;

		public List<int> PositionID
		{
			get
			{
				return __PositionID;
			}
			set
			{
				__PositionID = value;
			}
		}

		public TargetPosition(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1666_default;
			__obf_state_1666_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetPosition)(this)).PositionID.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0061;
				}
			__obf_state_1666_1:
				if (num3 < num2)
				{
					goto __obf_state_1666_2;
				}
				return;
			__obf_state_1666_default:
				{
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.TargetPosition)(this)).PositionID = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0061;
				}
			IL_0061:
				goto __obf_state_1666_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1667_default;
			__obf_state_1667_1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetPosition)(this)).PositionID.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0058;
				}
			__obf_state_1667_0:
				if (num3 < num2)
				{
					goto __obf_state_1667_1;
				}
				return;
			__obf_state_1667_default:
				{
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonCondition.TargetPosition)(this)).PositionID = (List<int>)(new List<int>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_1667_0;


		}

		public static TargetPosition DeserializeTargetPosition(ByteBuf _buf)
		{
			return new TargetPosition(_buf);
		}

		public override int GetTypeId()
		{
			return -359263144;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ PositionID:" + StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonCondition.TargetPosition)(this)).PositionID)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
