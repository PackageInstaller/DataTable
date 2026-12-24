namespace cfg.CommonEffect
{
	[Serializable]
	[Name("美德", 0)]
	public sealed class PleasantVirtueModification : CultivationEffectBase
	{
		[fsSerializeAs("VirtueStoryID")]
		[LubanName("VirtueStoryID")]
		private int __VirtueStoryID;

		[fsSerializeAs("ThanksStoryID")]
		[LubanName("ThanksStoryID")]
		private int __ThanksStoryID;

		[fsSerializeAs("ReducePressureValue")]
		[LubanName("ReducePressureValue")]
		private int __ReducePressureValue;

		[fsSerializeAs("VirtueStateStatusID")]
		[LubanName("VirtueStateStatusID")]
		private int __VirtueStateStatusID;

		[fsSerializeAs("OverPressureStatusID")]
		[LubanName("OverPressureStatusID")]
		private int __OverPressureStatusID;

		public const int __ID__ = 1338079;

		public int VirtueStoryID
		{
			get
			{
				return __VirtueStoryID;
			}
			set
			{
				__VirtueStoryID = value;
			}
		}

		public cfg.story.CTbStoryLogic VirtueStoryID_Ref { get; private set; }

		public int ThanksStoryID
		{
			get
			{
				return __ThanksStoryID;
			}
			set
			{
				__ThanksStoryID = value;
			}
		}

		public cfg.story.CTbStoryLogic ThanksStoryID_Ref { get; private set; }

		public int ReducePressureValue
		{
			get
			{
				return __ReducePressureValue;
			}
			set
			{
				__ReducePressureValue = value;
			}
		}

		public int VirtueStateStatusID
		{
			get
			{
				return __VirtueStateStatusID;
			}
			set
			{
				__VirtueStateStatusID = value;
			}
		}

		public cfg.Cultivation.CCultivationStatus VirtueStateStatusID_Ref { get; private set; }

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

		public cfg.Cultivation.CCultivationStatus OverPressureStatusID_Ref { get; private set; }

		public PleasantVirtueModification(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).ThanksStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).ReducePressureValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStateStatusID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).OverPressureStatusID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).ThanksStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).ReducePressureValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStateStatusID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.PleasantVirtueModification)(this)).OverPressureStatusID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PleasantVirtueModification DeserializePleasantVirtueModification(ByteBuf _buf)
		{
			return new PleasantVirtueModification(_buf);
		}

		public override int GetTypeId()
		{
			return 1338079;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStoryID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStoryID)));
			((cfg.CommonEffect.PleasantVirtueModification)(this)).ThanksStoryID_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.PleasantVirtueModification)(this)).ThanksStoryID)));
			((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStateStatusID_Ref = (cfg.Cultivation.CCultivationStatus)(((cfg.Cultivation.TbCultivationStatus)(_tables["Cultivation.TbCultivationStatus"] as cfg.Cultivation.TbCultivationStatus)).GetOrDefault((((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStateStatusID)));
			((cfg.CommonEffect.PleasantVirtueModification)(this)).OverPressureStatusID_Ref = (cfg.Cultivation.CCultivationStatus)(((cfg.Cultivation.TbCultivationStatus)(_tables["Cultivation.TbCultivationStatus"] as cfg.Cultivation.TbCultivationStatus)).GetOrDefault((((cfg.CommonEffect.PleasantVirtueModification)(this)).OverPressureStatusID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ VirtueStoryID:";
			array[1] = ((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStoryID.ToString();
			array[2] = ",ThanksStoryID:";
			array[3] = ((cfg.CommonEffect.PleasantVirtueModification)(this)).ThanksStoryID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ReducePressureValue:";
			array[5] = ((cfg.CommonEffect.PleasantVirtueModification)(this)).ReducePressureValue.ToString();
			array[6] = ",VirtueStateStatusID:";
			array[7] = ((cfg.CommonEffect.PleasantVirtueModification)(this)).VirtueStateStatusID.ToString();
			array[8] = ",OverPressureStatusID:";
			array[9] = ((cfg.CommonEffect.PleasantVirtueModification)(this)).OverPressureStatusID.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
