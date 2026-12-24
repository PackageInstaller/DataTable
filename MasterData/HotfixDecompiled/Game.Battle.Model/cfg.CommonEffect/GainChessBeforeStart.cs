namespace cfg.CommonEffect
{
	[Serializable]
	[Name("给心得卡", 0)]
	public sealed class GainChessBeforeStart : CultivationEffectBase
	{
		[fsSerializeAs("ObjID")]
		[LubanName("ObjID")]
		private int __ObjID;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		public const int __ID__ = -1757032972;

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

		public cfg.item.CItemConf ObjID_Ref { get; private set; }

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

		public GainChessBeforeStart(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.GainChessBeforeStart)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainChessBeforeStart)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.GainChessBeforeStart)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainChessBeforeStart)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GainChessBeforeStart DeserializeGainChessBeforeStart(ByteBuf _buf)
		{
			return new GainChessBeforeStart(_buf);
		}

		public override int GetTypeId()
		{
			return -1757032972;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.GainChessBeforeStart)(this)).ObjID_Ref = (cfg.item.CItemConf)(((cfg.item.TbItemConf)(_tables["item.TbItemConf"] as cfg.item.TbItemConf)).GetOrDefault((((cfg.CommonEffect.GainChessBeforeStart)(this)).ObjID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ObjID:";
			array[1] = ((cfg.CommonEffect.GainChessBeforeStart)(this)).ObjID.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.CommonEffect.GainChessBeforeStart)(this)).Level.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
