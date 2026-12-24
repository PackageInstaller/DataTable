namespace cfg.CommonCondition
{
	[Serializable]
	[Name("指定两角色同行且相互关系值达标", 0)]
	public sealed class RelationTogether : CultivationStatusConditionBase
	{
		[fsSerializeAs("CharacterId1")]
		[LubanName("CharacterId1")]
		private cfg.ip_character.IPCharacterEnum __CharacterId1;

		[fsSerializeAs("CharacterId2")]
		[LubanName("CharacterId2")]
		private cfg.ip_character.IPCharacterEnum __CharacterId2;

		[fsSerializeAs("RelationMin")]
		[LubanName("RelationMin")]
		private int __RelationMin;

		[fsSerializeAs("RelationMax")]
		[LubanName("RelationMax")]
		private int __RelationMax;

		[fsSerializeAs("ExclusiveMode")]
		[LubanName("ExclusiveMode")]
		private int __ExclusiveMode;

		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		public const int __ID__ = 5800788;

		public cfg.ip_character.IPCharacterEnum CharacterId1
		{
			get
			{
				return __CharacterId1;
			}
			set
			{
				__CharacterId1 = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum CharacterId2
		{
			get
			{
				return __CharacterId2;
			}
			set
			{
				__CharacterId2 = value;
			}
		}

		public int RelationMin
		{
			get
			{
				return __RelationMin;
			}
			set
			{
				__RelationMin = value;
			}
		}

		public int RelationMax
		{
			get
			{
				return __RelationMax;
			}
			set
			{
				__RelationMax = value;
			}
		}

		public int ExclusiveMode
		{
			get
			{
				return __ExclusiveMode;
			}
			set
			{
				__ExclusiveMode = value;
			}
		}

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

		public RelationTogether(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.RelationTogether)(this)).CharacterId1 = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).CharacterId2 = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).RelationMin = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).RelationMax = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).ExclusiveMode = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.RelationTogether)(this)).CharacterId1 = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).CharacterId2 = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).RelationMin = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).RelationMax = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).ExclusiveMode = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.RelationTogether)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static RelationTogether DeserializeRelationTogether(ByteBuf _buf)
		{
			return new RelationTogether(_buf);
		}

		public override int GetTypeId()
		{
			return 5800788;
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
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CharacterId1:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.RelationTogether)(this)).CharacterId1.ToString();
			array[2] = ",CharacterId2:";
			array[3] = ((cfg.CommonCondition.RelationTogether)(this)).CharacterId2.ToString();
			array[4] = ",RelationMin:";
			array[5] = ((cfg.CommonCondition.RelationTogether)(this)).RelationMin.ToString();
			array[6] = ",RelationMax:";
			array[7] = ((cfg.CommonCondition.RelationTogether)(this)).RelationMax.ToString();
			array[8] = ",ExclusiveMode:";
			array[9] = ((cfg.CommonCondition.RelationTogether)(this)).ExclusiveMode.ToString();
			array[10] = ",ScheduleType:";
			array[11] = ((cfg.CommonCondition.RelationTogether)(this)).ScheduleType.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
