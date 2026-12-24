namespace cfg.story
{
	[Serializable]
	[Name("队伍状态判断", 0)]
	public sealed class CDialogueChoiceConditionStatus : CDialogueChoiceCondition
	{
		[fsSerializeAs("CharacterPos")]
		[LubanName("CharacterPos")]
		private int __CharacterPos;

		[fsSerializeAs("CharacterId")]
		[LubanName("CharacterId")]
		private int __CharacterId;

		[fsSerializeAs("StatuId")]
		[LubanName("StatuId")]
		private int __StatuId;

		public const int __ID__ = -611387222;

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

		public int StatuId
		{
			get
			{
				return __StatuId;
			}
			set
			{
				__StatuId = value;
			}
		}

		public CDialogueChoiceConditionStatus(ByteBuf _buf)
			: base(_buf)
		{
			((CDialogueChoiceConditionStatus)(this)).CharacterPos = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionStatus)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionStatus)(this)).StatuId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CDialogueChoiceConditionStatus)(this)).CharacterPos = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionStatus)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CDialogueChoiceConditionStatus)(this)).StatuId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CDialogueChoiceConditionStatus DeserializeCDialogueChoiceConditionStatus(ByteBuf _buf)
		{
			return new CDialogueChoiceConditionStatus(_buf);
		}

		public override int GetTypeId()
		{
			return -611387222;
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
			string[] array = new string[11];
			array[0] = "{ ChoiceChonditionTips:";
			array[1] = ((CDialogueChoiceCondition)(this)).ChoiceChonditionTips.ToString();
			array[2] = ",ChoiceShow:";
			array[3] = ((CDialogueChoiceCondition)(this)).ChoiceShow.ToString();
			array[4] = ",CharacterPos:";
			array[5] = ((CDialogueChoiceConditionStatus)(this)).CharacterPos.ToString();
			array[6] = ",CharacterId:";
			array[7] = ((CDialogueChoiceConditionStatus)(this)).CharacterId.ToString();
			array[8] = ",StatuId:";
			array[9] = ((CDialogueChoiceConditionStatus)(this)).StatuId.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
