namespace cfg.story
{
	[Serializable]
	[Name("指定角色好感度判断", 0)]
	public sealed class CDialogueChoiceConditionRelationChar : CDialogueChoiceCondition
	{
		[fsSerializeAs("CharacterId1")]
		[LubanName("CharacterId1")]
		private int __CharacterId1;

		[fsSerializeAs("CharacterId2")]
		[LubanName("CharacterId2")]
		private int __CharacterId2;

		[fsSerializeAs("Symbol")]
		[LubanName("Symbol")]
		private string __Symbol;

		[fsSerializeAs("TargetNum")]
		[LubanName("TargetNum")]
		private int __TargetNum;

		public const int __ID__ = -1425251798;

		public int CharacterId1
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

		public int CharacterId2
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

		public string Symbol
		{
			get
			{
				return __Symbol;
			}
			set
			{
				__Symbol = value;
			}
		}

		public int TargetNum
		{
			get
			{
				return __TargetNum;
			}
			set
			{
				__TargetNum = value;
			}
		}

		public CDialogueChoiceConditionRelationChar(ByteBuf _buf)
			: base(_buf)
		{
			((CDialogueChoiceConditionRelationChar)(this)).CharacterId1 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationChar)(this)).CharacterId2 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationChar)(this)).Symbol = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoiceConditionRelationChar)(this)).TargetNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CDialogueChoiceConditionRelationChar)(this)).CharacterId1 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationChar)(this)).CharacterId2 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationChar)(this)).Symbol = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoiceConditionRelationChar)(this)).TargetNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CDialogueChoiceConditionRelationChar DeserializeCDialogueChoiceConditionRelationChar(ByteBuf _buf)
		{
			return new CDialogueChoiceConditionRelationChar(_buf);
		}

		public override int GetTypeId()
		{
			return -1425251798;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((CDialogueChoiceCondition)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((CDialogueChoiceCondition)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ChoiceChonditionTips:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CDialogueChoiceCondition)(this)).ChoiceChonditionTips.ToString();
			array[2] = ",ChoiceShow:";
			array[3] = ((CDialogueChoiceCondition)(this)).ChoiceShow.ToString();
			array[4] = ",CharacterId1:";
			array[5] = ((CDialogueChoiceConditionRelationChar)(this)).CharacterId1.ToString();
			array[6] = ",CharacterId2:";
			array[7] = ((CDialogueChoiceConditionRelationChar)(this)).CharacterId2.ToString();
			array[8] = ",Symbol:";
			array[9] = ((CDialogueChoiceConditionRelationChar)(this)).Symbol;
			array[10] = ",TargetNum:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CDialogueChoiceConditionRelationChar)(this)).TargetNum.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
