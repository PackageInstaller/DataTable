namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationActionRule : BeanBase
	{
		[fsSerializeAs("RuleID")]
		[LubanName("RuleID")]
		private int __RuleID;

		[fsSerializeAs("StateID")]
		[LubanName("StateID")]
		private int __StateID;

		[fsSerializeAs("ActionPriority")]
		[LubanName("ActionPriority")]
		private int __ActionPriority;

		[fsSerializeAs("CamTemplateID")]
		[LubanName("CamTemplateID")]
		private int __CamTemplateID;

		[fsSerializeAs("Character")]
		[LubanName("Character")]
		private cfg.ip_character.IPCharacterEnum __Character;

		[fsSerializeAs("GroupP1")]
		[LubanName("GroupP1")]
		private int __GroupP1;

		[fsSerializeAs("GroupP2")]
		[LubanName("GroupP2")]
		private int __GroupP2;

		[fsSerializeAs("GroupP3")]
		[LubanName("GroupP3")]
		private int __GroupP3;

		[fsSerializeAs("GroupP4")]
		[LubanName("GroupP4")]
		private int __GroupP4;

		public const int __ID__ = 1539224189;

		public int RuleID
		{
			get
			{
				return __RuleID;
			}
			set
			{
				__RuleID = value;
			}
		}

		public int StateID
		{
			get
			{
				return __StateID;
			}
			set
			{
				__StateID = value;
			}
		}

		public int ActionPriority
		{
			get
			{
				return __ActionPriority;
			}
			set
			{
				__ActionPriority = value;
			}
		}

		public int CamTemplateID
		{
			get
			{
				return __CamTemplateID;
			}
			set
			{
				__CamTemplateID = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum Character
		{
			get
			{
				return __Character;
			}
			set
			{
				__Character = value;
			}
		}

		public int GroupP1
		{
			get
			{
				return __GroupP1;
			}
			set
			{
				__GroupP1 = value;
			}
		}

		public CCultivationActionGroup GroupP1_Ref { get; private set; }

		public int GroupP2
		{
			get
			{
				return __GroupP2;
			}
			set
			{
				__GroupP2 = value;
			}
		}

		public CCultivationActionGroup GroupP2_Ref { get; private set; }

		public int GroupP3
		{
			get
			{
				return __GroupP3;
			}
			set
			{
				__GroupP3 = value;
			}
		}

		public CCultivationActionGroup GroupP3_Ref { get; private set; }

		public int GroupP4
		{
			get
			{
				return __GroupP4;
			}
			set
			{
				__GroupP4 = value;
			}
		}

		public CCultivationActionGroup GroupP4_Ref { get; private set; }

		public CCultivationActionRule(ByteBuf _buf)
		{
			((CCultivationActionRule)(this)).RuleID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).StateID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).ActionPriority = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).CamTemplateID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).Character = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP1 = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP2 = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP3 = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP4 = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCultivationActionRule)(this)).RuleID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).StateID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).ActionPriority = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).CamTemplateID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).Character = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP1 = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP2 = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP3 = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationActionRule)(this)).GroupP4 = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationActionRule DeserializeCCultivationActionRule(ByteBuf _buf)
		{
			return new CCultivationActionRule(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((2060301350), (-521077161));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CCultivationActionRule)(this)).GroupP1_Ref = (CCultivationActionGroup)(((TbCultivationActionGroup)(_tables["Cultivation.TbCultivationActionGroup"] as TbCultivationActionGroup)).GetOrDefault((((CCultivationActionRule)(this)).GroupP1)));
			((CCultivationActionRule)(this)).GroupP2_Ref = (CCultivationActionGroup)(((TbCultivationActionGroup)(_tables["Cultivation.TbCultivationActionGroup"] as TbCultivationActionGroup)).GetOrDefault((((CCultivationActionRule)(this)).GroupP2)));
			((CCultivationActionRule)(this)).GroupP3_Ref = (CCultivationActionGroup)(((TbCultivationActionGroup)(_tables["Cultivation.TbCultivationActionGroup"] as TbCultivationActionGroup)).GetOrDefault((((CCultivationActionRule)(this)).GroupP3)));
			((CCultivationActionRule)(this)).GroupP4_Ref = (CCultivationActionGroup)(((TbCultivationActionGroup)(_tables["Cultivation.TbCultivationActionGroup"] as TbCultivationActionGroup)).GetOrDefault((((CCultivationActionRule)(this)).GroupP4)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ RuleID:";
			array[1] = ((CCultivationActionRule)(this)).RuleID.ToString();
			array[2] = ",StateID:";
			array[3] = ((CCultivationActionRule)(this)).StateID.ToString();
			array[4] = ",ActionPriority:";
			array[5] = ((CCultivationActionRule)(this)).ActionPriority.ToString();
			array[6] = ",CamTemplateID:";
			array[7] = ((CCultivationActionRule)(this)).CamTemplateID.ToString();
			array[8] = ",Character:";
			array[9] = ((CCultivationActionRule)(this)).Character.ToString();
			array[10] = ",GroupP1:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CCultivationActionRule)(this)).GroupP1.ToString();
			array[12] = ",GroupP2:";
			array[13] = ((CCultivationActionRule)(this)).GroupP2.ToString();
			array[14] = ",GroupP3:";
			array[0x7FE0CA88 ^ 2145438343] = ((CCultivationActionRule)(this)).GroupP3.ToString();
			array[16] = ",GroupP4:";
			array[17] = ((CCultivationActionRule)(this)).GroupP4.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
