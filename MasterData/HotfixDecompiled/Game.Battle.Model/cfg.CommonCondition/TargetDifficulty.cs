namespace cfg.CommonCondition
{
	[Serializable]
	[Name("限定难度", 0)]
	public sealed class TargetDifficulty : CultivationStatusConditionBase
	{
		[fsSerializeAs("DifficultyLevel")]
		[LubanName("DifficultyLevel")]
		private List<int> __DifficultyLevel;

		public const int __ID__ = -1206033622;

		public List<int> DifficultyLevel
		{
			get
			{
				return __DifficultyLevel;
			}
			set
			{
				__DifficultyLevel = value;
			}
		}

		public TargetDifficulty(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1662_default;
			__obf_state_1662_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetDifficulty)(this)).DifficultyLevel.Add(item);
					num2 += 1;
					goto IL_00a3;
				}
			__obf_state_1662_default:
				base..ctor(_buf);
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonCondition.TargetDifficulty)(this)).DifficultyLevel = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a3;
			__obf_state_1662_1:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1662_2;
				}
			IL_00a3:
				goto __obf_state_1662_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1663_default;
			__obf_state_1663_1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonCondition.TargetDifficulty)(this)).DifficultyLevel.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0091;
				}
			__obf_state_1663_default:
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonCondition.TargetDifficulty)(this)).DifficultyLevel = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_0091;
			__obf_state_1663_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1663_1;
				}
			IL_0091:
				goto __obf_state_1663_2;


		}

		public static TargetDifficulty DeserializeTargetDifficulty(ByteBuf _buf)
		{
			return new TargetDifficulty(_buf);
		}

		public override int GetTypeId()
		{
			return -1206033622;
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
			return "{ DifficultyLevel:" + StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonCondition.TargetDifficulty)(this)).DifficultyLevel)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
