namespace cfg.story
{
	[Serializable]
	[Name("队伍站判断", 0)]
	public sealed class CDialogueChoiceConditionInTeam : CDialogueChoiceCondition
	{
		[fsSerializeAs("CharacterPos")]
		[LubanName("CharacterPos")]
		private int __CharacterPos;

		[fsSerializeAs("CharacterId")]
		[LubanName("CharacterId")]
		private int __CharacterId;

		public const int __ID__ = -903622182;

		public int CharacterPos
		{
			get
			{
				return __CharacterPos;
			}
			set
			{
				__CharacterPos = value;
			}
		}

		public int CharacterId
		{
			get
			{
				return __CharacterId;
			}
			set
			{
				__CharacterId = value;
			}
		}

		public CDialogueChoiceConditionInTeam(ByteBuf _buf)
			: base(_buf)
		{
			((CDialogueChoiceConditionInTeam)(this)).CharacterPos = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionInTeam)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CDialogueChoiceConditionInTeam)(this)).CharacterPos = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionInTeam)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CDialogueChoiceConditionInTeam DeserializeCDialogueChoiceConditionInTeam(ByteBuf _buf)
		{
			return new CDialogueChoiceConditionInTeam(_buf);
		}

		public override int GetTypeId()
		{
			return -903622182;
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
			string[] array = new string[9];
			array[0] = "{ ChoiceChonditionTips:";
			array[1] = ((CDialogueChoiceCondition)(this)).ChoiceChonditionTips.ToString();
			array[2] = ",ChoiceShow:";
			array[3] = ((CDialogueChoiceCondition)(this)).ChoiceShow.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",CharacterPos:";
			array[5] = ((CDialogueChoiceConditionInTeam)(this)).CharacterPos.ToString();
			array[6] = ",CharacterId:";
			array[7] = ((CDialogueChoiceConditionInTeam)(this)).CharacterId.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
