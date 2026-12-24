namespace cfg.story
{
	[Serializable]
	[Name("队伍内好感度判断", 0)]
	public sealed class CDialogueChoiceConditionRelationTeam : CDialogueChoiceCondition
	{
		[fsSerializeAs("CharacterPos1")]
		[LubanName("CharacterPos1")]
		private int __CharacterPos1;

		[fsSerializeAs("CharacterPos2")]
		[LubanName("CharacterPos2")]
		private int __CharacterPos2;

		[fsSerializeAs("Symbol")]
		[LubanName("Symbol")]
		private string __Symbol;

		[fsSerializeAs("TargetNum")]
		[LubanName("TargetNum")]
		private int __TargetNum;

		public const int __ID__ = -1424748239;

		public int CharacterPos1
		{
			get
			{
				return __CharacterPos1;
			}
			set
			{
				__CharacterPos1 = value;
			}
		}

		public int CharacterPos2
		{
			get
			{
				return __CharacterPos2;
			}
			set
			{
				__CharacterPos2 = value;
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

		public CDialogueChoiceConditionRelationTeam(ByteBuf _buf)
			: base(_buf)
		{
			((CDialogueChoiceConditionRelationTeam)(this)).CharacterPos1 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationTeam)(this)).CharacterPos2 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationTeam)(this)).Symbol = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoiceConditionRelationTeam)(this)).TargetNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CDialogueChoiceConditionRelationTeam)(this)).CharacterPos1 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationTeam)(this)).CharacterPos2 = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionRelationTeam)(this)).Symbol = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoiceConditionRelationTeam)(this)).TargetNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CDialogueChoiceConditionRelationTeam DeserializeCDialogueChoiceConditionRelationTeam(ByteBuf _buf)
		{
			return new CDialogueChoiceConditionRelationTeam(_buf);
		}

		public override int GetTypeId()
		{
			return -1424748239;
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
			array[0] = "{ ChoiceChonditionTips:";
			array[1] = ((CDialogueChoiceCondition)(this)).ChoiceChonditionTips.ToString();
			array[2] = ",ChoiceShow:";
			array[3] = ((CDialogueChoiceCondition)(this)).ChoiceShow.ToString();
			array[4] = ",CharacterPos1:";
			array[5] = ((CDialogueChoiceConditionRelationTeam)(this)).CharacterPos1.ToString();
			array[6] = ",CharacterPos2:";
			array[7] = ((CDialogueChoiceConditionRelationTeam)(this)).CharacterPos2.ToString();
			array[8] = ",Symbol:";
			array[9] = ((CDialogueChoiceConditionRelationTeam)(this)).Symbol;
			array[10] = ",TargetNum:";
			array[11] = ((CDialogueChoiceConditionRelationTeam)(this)).TargetNum.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
