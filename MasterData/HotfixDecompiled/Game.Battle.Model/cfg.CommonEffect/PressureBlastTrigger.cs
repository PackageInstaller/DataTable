namespace cfg.CommonEffect
{
	[Serializable]
	[Name("和对面爆了", 0)]
	public sealed class PressureBlastTrigger : CultivationEffectBase
	{
		[fsSerializeAs("PressureLow")]
		[LubanName("PressureLow")]
		private int __PressureLow;

		[fsSerializeAs("PressureHigh")]
		[LubanName("PressureHigh")]
		private int __PressureHigh;

		[fsSerializeAs("LogicID")]
		[LubanName("LogicID")]
		private int __LogicID;

		[fsSerializeAs("OverPressureStatusID")]
		[LubanName("OverPressureStatusID")]
		private int __OverPressureStatusID;

		[fsSerializeAs("RemoveOverPressureLogicID")]
		[LubanName("RemoveOverPressureLogicID")]
		private int __RemoveOverPressureLogicID;

		public const int __ID__ = -997577001;

		public int PressureLow
		{
			get
			{
				return __PressureLow;
			}
			set
			{
				__PressureLow = value;
			}
		}

		public int PressureHigh
		{
			get
			{
				return __PressureHigh;
			}
			set
			{
				__PressureHigh = value;
			}
		}

		public int LogicID
		{
			get
			{
				return __LogicID;
			}
			set
			{
				__LogicID = value;
			}
		}

		public cfg.story.CTbStoryLogic LogicID_Ref { get; private set; }

		public int OverPressureStatusID
		{
			get
			{
				return __OverPressureStatusID;
			}
			set
			{
				__OverPressureStatusID = value;
			}
		}

		public int RemoveOverPressureLogicID
		{
			get
			{
				return __RemoveOverPressureLogicID;
			}
			set
			{
				__RemoveOverPressureLogicID = value;
			}
		}

		public PressureBlastTrigger(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.PressureBlastTrigger)(this)).PressureLow = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).PressureHigh = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).OverPressureStatusID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.PressureBlastTrigger)(this)).PressureLow = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).PressureHigh = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).OverPressureStatusID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PressureBlastTrigger DeserializePressureBlastTrigger(ByteBuf _buf)
		{
			return new PressureBlastTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return -484768592 ^ 0x27912A67;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.PressureBlastTrigger)(this)).LogicID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.PressureBlastTrigger)(this)).LogicID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ PressureLow:";
			array[1] = ((cfg.CommonEffect.PressureBlastTrigger)(this)).PressureLow.ToString();
			array[2] = ",PressureHigh:";
			array[3] = ((cfg.CommonEffect.PressureBlastTrigger)(this)).PressureHigh.ToString();
			array[4] = ",LogicID:";
			array[5] = ((cfg.CommonEffect.PressureBlastTrigger)(this)).LogicID.ToString();
			array[6] = ",OverPressureStatusID:";
			array[7] = ((cfg.CommonEffect.PressureBlastTrigger)(this)).OverPressureStatusID.ToString();
			array[8] = ",RemoveOverPressureLogicID:";
			array[9] = ((cfg.CommonEffect.PressureBlastTrigger)(this)).RemoveOverPressureLogicID.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
