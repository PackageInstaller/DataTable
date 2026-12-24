namespace cfg.action
{
	[Serializable]
	public sealed class CChangeAtk : CChangeSkill, ICharacterExportData, IExcelExportData
	{
		[ExcelCellOrder(10)]
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.attackCombo.EChangeAtkType __Type;

		[ExcelCellOrder(11)]
		[HideInInspector]
		[fsSerializeAs("bNormal")]
		[LubanName("bNormal")]
		private bool __bNormal;

		public const int __ID__ = 1590595197;

		public TableBase Table => ((Tables)(CfgManager.tables)).TbChangeAtk;

		public int OwnerId => ((CChangeSkill)(this)).OwnerID;

		public string ExportDataName => "换人攻击";

		public string IndexString => "ownerID+id";

		public string IndexKey => ZString.Concat((((CChangeSkill)(this)).OwnerID), (string)("_"), (((CChangeSkill)(this)).Id));

		public string ExportFileName => ZString.Concat((string)("AI_"), (string)(((IExcelExportData)(this)).OwnerName));

		public cfg.attackCombo.EChangeAtkType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public bool BNormal
		{
			get
			{
				return __bNormal;
			}
			set
			{
				__bNormal = value;
			}
		}

		public CChangeAtk(ByteBuf _buf)
			: base(_buf)
		{
			((CChangeAtk)(this)).Type = (cfg.attackCombo.EChangeAtkType)(((ByteBuf)(_buf)).ReadInt());
			((CChangeAtk)(this)).BNormal = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CChangeAtk)(this)).Type = (cfg.attackCombo.EChangeAtkType)(((ByteBuf)(_buf)).ReadInt());
			((CChangeAtk)(this)).BNormal = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CChangeAtk DeserializeCChangeAtk(ByteBuf _buf)
		{
			return new CChangeAtk(_buf);
		}

		public override int GetTypeId()
		{
			return 1590595197;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((CChangeSkill)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((CChangeSkill)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((886044102), (886044123))];
			array[0] = "{ OwnerID:";
			array[1] = ((CChangeSkill)(this)).OwnerID.ToString();
			array[2] = ",Id:";
			array[3] = ((CChangeSkill)(this)).Id.ToString();
			array[4] = ",Desc:";
			array[5] = ((CChangeSkill)(this)).Desc;
			array[6] = ",ExitType:";
			array[7] = ((CChangeSkill)(this)).ExitType.ToString();
			array[8] = ",MemberIdx:";
			array[9] = ((CChangeSkill)(this)).MemberIdx.ToString();
			array[10] = ",AppearType:";
			array[11] = ((CChangeSkill)(this)).AppearType.ToString();
			array[12] = ",AppearRot:";
			array[13] = ((CChangeSkill)(this)).AppearRot.ToString();
			array[14] = ",AppearDis:";
			array[0x7FE0CA88 ^ 2145438343] = ((CChangeSkill)(this)).AppearDis.ToString();
			array[16] = ",BNewImmediately:";
			array[17] = ((CChangeSkill)(this)).BNewImmediately.ToString();
			array[18] = ",BOldAction:";
			array[19] = ((CChangeSkill)(this)).BOldAction.ToString();
			array[20] = ",CurCharacterTags:";
			array[ExprUtility.Add((-225272162), (225272183))] = StringUtil.CollectionToString((IEnumerable<cfg.character.ECharacterTag>)(((CChangeSkill)(this)).CurCharacterTags));
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",BRefCamera:";
			array[23] = ((CChangeSkill)(this)).BRefCamera.ToString();
			array[24] = ",Type:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((CChangeAtk)(this)).Type.ToString();
			array[26] = ",BNormal:";
			array[0x663CB294 ^ 1715253903] = ((CChangeAtk)(this)).BNormal.ToString();
			array[28] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((CChangeSkill)(this)).Desc.ToString();
		}
	}
}
