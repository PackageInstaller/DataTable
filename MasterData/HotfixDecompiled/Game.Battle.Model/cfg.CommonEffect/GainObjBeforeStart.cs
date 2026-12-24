namespace cfg.CommonEffect
{
	[Serializable]
	[Name("给道具", 0)]
	public sealed class GainObjBeforeStart : CultivationEffectBase
	{
		[fsSerializeAs("ObjID")]
		[LubanName("ObjID")]
		private int __ObjID;

		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		public const int __ID__ = -2026962979;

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

		public int Count
		{
			get
			{
				return __Count;
			}
			set
			{
				__Count = value;
			}
		}

		public GainObjBeforeStart(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.GainObjBeforeStart)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainObjBeforeStart)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.GainObjBeforeStart)(this)).ObjID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.GainObjBeforeStart)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GainObjBeforeStart DeserializeGainObjBeforeStart(ByteBuf _buf)
		{
			return new GainObjBeforeStart(_buf);
		}

		public override int GetTypeId()
		{
			return -2026962979;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.GainObjBeforeStart)(this)).ObjID_Ref = (cfg.item.CItemConf)(((cfg.item.TbItemConf)(_tables["item.TbItemConf"] as cfg.item.TbItemConf)).GetOrDefault((((cfg.CommonEffect.GainObjBeforeStart)(this)).ObjID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ObjID:";
			array[1] = ((cfg.CommonEffect.GainObjBeforeStart)(this)).ObjID.ToString();
			array[2] = ",Count:";
			array[3] = ((cfg.CommonEffect.GainObjBeforeStart)(this)).Count.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
