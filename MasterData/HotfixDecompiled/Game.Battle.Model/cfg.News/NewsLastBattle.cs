namespace cfg.News
{
	[Serializable]
	[Name("上一场比赛", 0)]
	public sealed class NewsLastBattle : NewsConditionBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("result")]
		[LubanName("result")]
		private cfg.DungeonConf.EBattleResultType __result;

		public const int __ID__ = 1582957212;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public cfg.DungeonConf.EBattleResultType Result
		{
			get
			{
				return __result;
			}
			set
			{
				__result = value;
			}
		}

		public NewsLastBattle(ByteBuf _buf)
			: base(_buf)
		{
			((NewsLastBattle)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((NewsLastBattle)(this)).Result = (cfg.DungeonConf.EBattleResultType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((NewsLastBattle)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((NewsLastBattle)(this)).Result = (cfg.DungeonConf.EBattleResultType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static NewsLastBattle DeserializeNewsLastBattle(ByteBuf _buf)
		{
			return new NewsLastBattle(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1548308545), (-145120156));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((NewsConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((NewsConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((NewsLastBattle)(this)).Id.ToString();
			array[2] = ",Result:";
			array[3] = ((NewsLastBattle)(this)).Result.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
