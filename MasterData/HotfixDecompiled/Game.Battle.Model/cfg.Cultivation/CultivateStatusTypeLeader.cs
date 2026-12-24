namespace cfg.Cultivation
{
	[Serializable]
	[Name("队长状态", 0)]
	public sealed class CultivateStatusTypeLeader : CultivateStatusTypeBase
	{
		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		public const int __ID__ = 323123872;

		public int Level
		{
			get
			{
				return __Level;
			}
			set
			{
				__Level = value;
			}
		}

		public CultivateStatusTypeLeader(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CultivateStatusTypeLeader DeserializeCultivateStatusTypeLeader(ByteBuf _buf)
		{
			return new CultivateStatusTypeLeader(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-918961853), (1469784288));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CultivateStatusTypeBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.CultivateStatusTypeBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Level:" + ((cfg.Cultivation.CultivateStatusTypeLeader)(this)).Level + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
