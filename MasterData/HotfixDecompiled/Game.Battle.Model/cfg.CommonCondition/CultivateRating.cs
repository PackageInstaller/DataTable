namespace cfg.CommonCondition
{
	[Serializable]
	[Name("养成评分", 0)]
	public sealed class CultivateRating : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("ScoreValue")]
		[LubanName("ScoreValue")]
		private int __ScoreValue;

		public const int __ID__ = -233124918;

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

		public int ScoreValue
		{
			get
			{
				return __ScoreValue;
			}
			set
			{
				__ScoreValue = value;
			}
		}

		public CultivateRating(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CultivateRating)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CultivateRating)(this)).ScoreValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CultivateRating)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CultivateRating)(this)).ScoreValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CultivateRating DeserializeCultivateRating(ByteBuf _buf)
		{
			return new CultivateRating(_buf);
		}

		public override int GetTypeId()
		{
			return -233124918;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.CultivateRating)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.CultivateRating)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.CultivateRating)(this)).ScriptID.ToString();
			array[2] = ",ScoreValue:";
			array[3] = ((cfg.CommonCondition.CultivateRating)(this)).ScoreValue.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
