namespace cfg.LogicCondition
{
	[Serializable]
	[Name("剧本难度", 0)]
	public sealed class ConditionCultivateDifficulty : ConditionBase
	{
		[fsSerializeAs("MinDifficulty")]
		[LubanName("MinDifficulty")]
		private int __MinDifficulty;

		[fsSerializeAs("MaxDifficulty")]
		[LubanName("MaxDifficulty")]
		private int __MaxDifficulty;

		public const int __ID__ = -82219268;

		public int MinDifficulty
		{
			get
			{
				return __MinDifficulty;
			}
			set
			{
				__MinDifficulty = value;
			}
		}

		public int MaxDifficulty
		{
			get
			{
				return __MaxDifficulty;
			}
			set
			{
				__MaxDifficulty = value;
			}
		}

		public ConditionCultivateDifficulty(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCultivateDifficulty)(this)).MinDifficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCultivateDifficulty)(this)).MaxDifficulty = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCultivateDifficulty)(this)).MinDifficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCultivateDifficulty)(this)).MaxDifficulty = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCultivateDifficulty DeserializeConditionCultivateDifficulty(ByteBuf _buf)
		{
			return new ConditionCultivateDifficulty(_buf);
		}

		public override int GetTypeId()
		{
			return -82219268;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ MinDifficulty:";
			array[1] = ((cfg.LogicCondition.ConditionCultivateDifficulty)(this)).MinDifficulty.ToString();
			array[2] = ",MaxDifficulty:";
			array[3] = ((cfg.LogicCondition.ConditionCultivateDifficulty)(this)).MaxDifficulty.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
