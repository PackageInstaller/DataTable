namespace cfg.CommonCondition
{
	[Serializable]
	[Name("队伍数值要求", 0)]
	public sealed class TeamScore : CultivationConditionBase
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

		public const int __ID__ = 923705591;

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

		public TeamScore(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.TeamScore)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamScore)(this)).AttributeType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamScore)(this)).AttributeValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.TeamScore)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamScore)(this)).AttributeType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeamScore)(this)).AttributeValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TeamScore DeserializeTeamScore(ByteBuf _buf)
		{
			return new TeamScore(_buf);
		}

		public override int GetTypeId()
		{
			return 923705591;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.TeamScore)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.TeamScore)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.TeamScore)(this)).ScriptID.ToString();
			array[2] = ",AttributeType:";
			array[3] = ((cfg.CommonCondition.TeamScore)(this)).AttributeType.ToString();
			array[4] = ",AttributeValue:";
			array[5] = ((cfg.CommonCondition.TeamScore)(this)).AttributeValue.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
