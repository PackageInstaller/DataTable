namespace cfg.CommonEffect
{
	[Serializable]
	[Name("给芯盒", 0)]
	public sealed class GainCellBoxBeforeStart : CultivationEffectBase
	{
		[fsSerializeAs("ObjID")]
		[LubanName("ObjID")]
		private int __ObjID;

		public const int __ID__ = -757046261;

		public int ObjID
		{
			get
			{
				return __ObjID;
			}
			set
			{
				__ObjID = value;
			}
		}

		public cfg.Board.CBoard ObjID_Ref { get; private set; }

		public GainCellBoxBeforeStart(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.GainCellBoxBeforeStart)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.GainCellBoxBeforeStart)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GainCellBoxBeforeStart DeserializeGainCellBoxBeforeStart(ByteBuf _buf)
		{
			return new GainCellBoxBeforeStart(_buf);
		}

		public override int GetTypeId()
		{
			return -757046261;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.GainCellBoxBeforeStart)(this)).ObjID_Ref = (cfg.Board.CBoard)(((cfg.Board.TbBoard)(_tables["Board.TbBoard"] as cfg.Board.TbBoard)).GetOrDefault((((cfg.CommonEffect.GainCellBoxBeforeStart)(this)).ObjID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ ObjID:" + ((cfg.CommonEffect.GainCellBoxBeforeStart)(this)).ObjID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
