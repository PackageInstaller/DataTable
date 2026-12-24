namespace cfg.CommonEffect
{
	[Serializable]
	[Name("日程消耗压力修改", 0)]
	public sealed class ScheduleStressModification : CultivationEffectBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		public const int __ID__ = -406779335;

		public cfg.Cultivation.ECharacterScheduleType ScheduleType
		{
			get
			{
				return __ScheduleType;
			}
			set
			{
				__ScheduleType = value;
			}
		}

		public int ScheduleSubType
		{
			get
			{
				return __ScheduleSubType;
			}
			set
			{
				__ScheduleSubType = value;
			}
		}

		public ScheduleStressModification(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ScheduleStressModification)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ScheduleStressModification)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ScheduleStressModification)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ScheduleStressModification)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScheduleStressModification DeserializeScheduleStressModification(ByteBuf _buf)
		{
			return new ScheduleStressModification(_buf);
		}

		public override int GetTypeId()
		{
			return -406779335;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ScheduleType:";
			array[1] = ((cfg.CommonEffect.ScheduleStressModification)(this)).ScheduleType.ToString();
			array[2] = ",ScheduleSubType:";
			array[3] = ((cfg.CommonEffect.ScheduleStressModification)(this)).ScheduleSubType.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
