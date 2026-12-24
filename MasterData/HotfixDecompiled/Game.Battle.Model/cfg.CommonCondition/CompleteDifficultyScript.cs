namespace cfg.CommonCondition
{
	[Serializable]
	[Name("通过指定难度的副本", 0)]
	public sealed class CompleteDifficultyScript : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		[fsSerializeAs("Difficulty")]
		[LubanName("Difficulty")]
		private int __Difficulty;

		public const int __ID__ = -763240259;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public cfg.Cultivation.CCultivationScript ScriptID_Ref { get; private set; }

		public int FinishNum
		{
			get
			{
				return __FinishNum;
			}
			set
			{
				__FinishNum = value;
			}
		}

		public int Difficulty
		{
			get
			{
				return __Difficulty;
			}
			set
			{
				__Difficulty = value;
			}
		}

		public CompleteDifficultyScript(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteDifficultyScript)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteDifficultyScript)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteDifficultyScript)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteDifficultyScript)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteDifficultyScript)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteDifficultyScript)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CompleteDifficultyScript DeserializeCompleteDifficultyScript(ByteBuf _buf)
		{
			return new CompleteDifficultyScript(_buf);
		}

		public override int GetTypeId()
		{
			return -763240259;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.CompleteDifficultyScript)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.CompleteDifficultyScript)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.CompleteDifficultyScript)(this)).ScriptID.ToString();
			array[2] = ",FinishNum:";
			array[3] = ((cfg.CommonCondition.CompleteDifficultyScript)(this)).FinishNum.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Difficulty:";
			array[5] = ((cfg.CommonCondition.CompleteDifficultyScript)(this)).Difficulty.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
