namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色安排行程", 0)]
	public sealed class CharacterArrange : CultivationStatusConditionBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		[fsSerializeAs("SelectOrCancel")]
		[LubanName("SelectOrCancel")]
		private int __SelectOrCancel;

		public const int __ID__ = 914288449;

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

		public int SelectOrCancel
		{
			get
			{
				return __SelectOrCancel;
			}
			set
			{
				__SelectOrCancel = value;
			}
		}

		public CharacterArrange(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CharacterArrange)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterArrange)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterArrange)(this)).SelectOrCancel = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CharacterArrange)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterArrange)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterArrange)(this)).SelectOrCancel = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterArrange DeserializeCharacterArrange(ByteBuf _buf)
		{
			return new CharacterArrange(_buf);
		}

		public override int GetTypeId()
		{
			return 914288449;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ScheduleType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.CharacterArrange)(this)).ScheduleType.ToString();
			array[2] = ",ScheduleSubType:";
			array[3] = ((cfg.CommonCondition.CharacterArrange)(this)).ScheduleSubType.ToString();
			array[4] = ",SelectOrCancel:";
			array[5] = ((cfg.CommonCondition.CharacterArrange)(this)).SelectOrCancel.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
