namespace cfg.CommonCondition
{
	[Serializable]
	[Name("单人数值要求", 0)]
	public sealed class TeamNum : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("AttributeType")]
		[LubanName("AttributeType")]
		private int __AttributeType;

		[fsSerializeAs("AttributeValue")]
		[LubanName("AttributeValue")]
		private int __AttributeValue;

		[fsSerializeAs("TeamFinialNumbers")]
		[LubanName("TeamFinialNumbers")]
		private int __TeamFinialNumbers;

		public const int __ID__ = -597925077;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public cfg.Cultivation.CCultivationScript ScriptID_Ref { get; private set; }

		public int AttributeType
		{
			get
			{
				return __AttributeType;
			}
			set
			{
				__AttributeType = value;
			}
		}

		public int AttributeValue
		{
			get
			{
				return __AttributeValue;
			}
			set
			{
				__AttributeValue = value;
			}
		}

		public int TeamFinialNumbers
		{
			get
			{
				return __TeamFinialNumbers;
			}
			set
			{
				__TeamFinialNumbers = value;
			}
		}

		public TeamNum(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.TeamNum)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamNum)(this)).AttributeType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamNum)(this)).AttributeValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamNum)(this)).TeamFinialNumbers = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.TeamNum)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamNum)(this)).AttributeType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamNum)(this)).AttributeValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamNum)(this)).TeamFinialNumbers = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TeamNum DeserializeTeamNum(ByteBuf _buf)
		{
			return new TeamNum(_buf);
		}

		public override int GetTypeId()
		{
			return -597925077;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.TeamNum)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.TeamNum)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.TeamNum)(this)).ScriptID.ToString();
			array[2] = ",AttributeType:";
			array[3] = ((cfg.CommonCondition.TeamNum)(this)).AttributeType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",AttributeValue:";
			array[5] = ((cfg.CommonCondition.TeamNum)(this)).AttributeValue.ToString();
			array[6] = ",TeamFinialNumbers:";
			array[7] = ((cfg.CommonCondition.TeamNum)(this)).TeamFinialNumbers.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
