namespace cfg.skill
{
	[Serializable]
	public sealed class CDamageDefine : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("Style")]
		[LubanName("Style")]
		private int __Style;

		[fsSerializeAs("Character")]
		[LubanName("Character")]
		private int __Character;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("PPCost")]
		[LubanName("PPCost")]
		private FP __PPCost;

		[fsSerializeAs("Damage")]
		[LubanName("Damage")]
		private FP __Damage;

		[fsSerializeAs("ManaAdd")]
		[LubanName("ManaAdd")]
		private FP __ManaAdd;

		[fsSerializeAs("DmgCnt")]
		[LubanName("DmgCnt")]
		private int __DmgCnt;

		[fsSerializeAs("PerformType")]
		[LubanName("PerformType")]
		private cfg.Perform.EPerformType __PerformType;

		public const int __ID__ = -2119111408;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public int Style
		{
			get
			{
				return __Style;
			}
			set
			{
				__Style = value;
			}
		}

		public int Character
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

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public FP PPCost
		{
			get
			{
				return __PPCost;
			}
			set
			{
				__PPCost = value;
			}
		}

		public FP Damage
		{
			get
			{
				return __Damage;
			}
			set
			{
				__Damage = value;
			}
		}

		public FP ManaAdd
		{
			get
			{
				return __ManaAdd;
			}
			set
			{
				__ManaAdd = value;
			}
		}

		public int DmgCnt
		{
			get
			{
				return __DmgCnt;
			}
			set
			{
				__DmgCnt = value;
			}
		}

		public cfg.Perform.EPerformType PerformType
		{
			get
			{
				return __PerformType;
			}
			set
			{
				__PerformType = value;
			}
		}

		public CDamageDefine(ByteBuf _buf)
		{
			((cfg.skill.CDamageDefine)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).Style = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).Character = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.skill.CDamageDefine)(this)).PPCost = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.skill.CDamageDefine)(this)).Damage = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.skill.CDamageDefine)(this)).ManaAdd = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.skill.CDamageDefine)(this)).DmgCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).PerformType = (cfg.Perform.EPerformType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.skill.CDamageDefine)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).Style = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).Character = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.skill.CDamageDefine)(this)).PPCost = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.skill.CDamageDefine)(this)).Damage = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.skill.CDamageDefine)(this)).ManaAdd = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.skill.CDamageDefine)(this)).DmgCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.skill.CDamageDefine)(this)).PerformType = (cfg.Perform.EPerformType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CDamageDefine DeserializeCDamageDefine(ByteBuf _buf)
		{
			return new CDamageDefine(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((431174995), (-1744578493));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.skill.CDamageDefine)(this)).Id.ToString();
			array[2] = ",Style:";
			array[3] = ((cfg.skill.CDamageDefine)(this)).Style.ToString();
			array[4] = ",Character:";
			array[5] = ((cfg.skill.CDamageDefine)(this)).Character.ToString();
			array[6] = ",Name:";
			array[7] = ((cfg.skill.CDamageDefine)(this)).Name;
			array[8] = ",PPCost:";
			array[9] = ((cfg.skill.CDamageDefine)(this)).PPCost.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Damage:";
			array[11] = ((cfg.skill.CDamageDefine)(this)).Damage.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",ManaAdd:";
			array[13] = ((cfg.skill.CDamageDefine)(this)).ManaAdd.ToString();
			array[14] = ",DmgCnt:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.skill.CDamageDefine)(this)).DmgCnt.ToString();
			array[16] = ",PerformType:";
			array[17] = ((cfg.skill.CDamageDefine)(this)).PerformType.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.skill.CDamageDefine)(this)).Name.ToString();
		}
	}
}
