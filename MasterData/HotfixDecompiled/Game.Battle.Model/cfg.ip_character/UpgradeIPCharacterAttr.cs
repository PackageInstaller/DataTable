namespace cfg.ip_character
{
	[Serializable]
	public sealed class UpgradeIPCharacterAttr : BeanBase
	{
		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		[fsSerializeAs("BasicWillPower")]
		[LubanName("BasicWillPower")]
		private int __BasicWillPower;

		[fsSerializeAs("BasicLogic")]
		[LubanName("BasicLogic")]
		private int __BasicLogic;

		[fsSerializeAs("BasicPerception")]
		[LubanName("BasicPerception")]
		private int __BasicPerception;

		[fsSerializeAs("BasicSingLevel")]
		[LubanName("BasicSingLevel")]
		private int __BasicSingLevel;

		[fsSerializeAs("BasicDanceLevel")]
		[LubanName("BasicDanceLevel")]
		private int __BasicDanceLevel;

		[fsSerializeAs("BasicGameLevel")]
		[LubanName("BasicGameLevel")]
		private int __BasicGameLevel;

		[fsSerializeAs("BasicTalkLevel")]
		[LubanName("BasicTalkLevel")]
		private int __BasicTalkLevel;

		[fsSerializeAs("LeaderStatus")]
		[LubanName("LeaderStatus")]
		private int __LeaderStatus;

		[fsSerializeAs("InitStatus")]
		[LubanName("InitStatus")]
		private int __InitStatus;

		public const int __ID__ = 1342859732;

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

		public int BasicWillPower
		{
			get
			{
				return __BasicWillPower;
			}
			set
			{
				__BasicWillPower = value;
			}
		}

		public int BasicLogic
		{
			get
			{
				return __BasicLogic;
			}
			set
			{
				__BasicLogic = value;
			}
		}

		public int BasicPerception
		{
			get
			{
				return __BasicPerception;
			}
			set
			{
				__BasicPerception = value;
			}
		}

		public int BasicSingLevel
		{
			get
			{
				return __BasicSingLevel;
			}
			set
			{
				__BasicSingLevel = value;
			}
		}

		public int BasicDanceLevel
		{
			get
			{
				return __BasicDanceLevel;
			}
			set
			{
				__BasicDanceLevel = value;
			}
		}

		public int BasicGameLevel
		{
			get
			{
				return __BasicGameLevel;
			}
			set
			{
				__BasicGameLevel = value;
			}
		}

		public int BasicTalkLevel
		{
			get
			{
				return __BasicTalkLevel;
			}
			set
			{
				__BasicTalkLevel = value;
			}
		}

		public int LeaderStatus
		{
			get
			{
				return __LeaderStatus;
			}
			set
			{
				__LeaderStatus = value;
			}
		}

		public cfg.Cultivation.CCultivationStatus LeaderStatus_Ref { get; private set; }

		public int InitStatus
		{
			get
			{
				return __InitStatus;
			}
			set
			{
				__InitStatus = value;
			}
		}

		public cfg.Cultivation.CCultivationStatus InitStatus_Ref { get; private set; }

		public UpgradeIPCharacterAttr(ByteBuf _buf)
		{
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicWillPower = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicLogic = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicPerception = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicSingLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicDanceLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicGameLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicTalkLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).LeaderStatus = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).InitStatus = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicWillPower = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicLogic = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicPerception = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicSingLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicDanceLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicGameLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicTalkLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).LeaderStatus = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).InitStatus = (((ByteBuf)(_buf)).ReadInt());
		}

		public static UpgradeIPCharacterAttr DeserializeUpgradeIPCharacterAttr(ByteBuf _buf)
		{
			return new UpgradeIPCharacterAttr(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-756716617), (2099576349));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).LeaderStatus_Ref = (cfg.Cultivation.CCultivationStatus)(((cfg.Cultivation.TbCultivationStatus)(_tables["Cultivation.TbCultivationStatus"] as cfg.Cultivation.TbCultivationStatus)).GetOrDefault((((cfg.ip_character.UpgradeIPCharacterAttr)(this)).LeaderStatus)));
			((cfg.ip_character.UpgradeIPCharacterAttr)(this)).InitStatus_Ref = (cfg.Cultivation.CCultivationStatus)(((cfg.Cultivation.TbCultivationStatus)(_tables["Cultivation.TbCultivationStatus"] as cfg.Cultivation.TbCultivationStatus)).GetOrDefault((((cfg.ip_character.UpgradeIPCharacterAttr)(this)).InitStatus)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[21];
			array[0] = "{ Level:";
			array[1] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).Level.ToString();
			array[2] = ",BasicWillPower:";
			array[3] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicWillPower.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",BasicLogic:";
			array[5] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicLogic.ToString();
			array[6] = ",BasicPerception:";
			array[7] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicPerception.ToString();
			array[8] = ",BasicSingLevel:";
			array[9] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicSingLevel.ToString();
			array[10] = ",BasicDanceLevel:";
			array[11] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicDanceLevel.ToString();
			array[12] = ",BasicGameLevel:";
			array[13] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicGameLevel.ToString();
			array[14] = ",BasicTalkLevel:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).BasicTalkLevel.ToString();
			array[16] = ",LeaderStatus:";
			array[17] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).LeaderStatus.ToString();
			array[18] = ",InitStatus:";
			array[19] = ((cfg.ip_character.UpgradeIPCharacterAttr)(this)).InitStatus.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
