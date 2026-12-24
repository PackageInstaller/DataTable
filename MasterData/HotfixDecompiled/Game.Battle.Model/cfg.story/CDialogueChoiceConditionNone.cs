namespace cfg.story
{
	[Serializable]
	[Name("无", 0)]
	public sealed class CDialogueChoiceConditionNone : CDialogueChoiceCondition
	{
		public const int __ID__ = -99113488;

		public CDialogueChoiceConditionNone(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CDialogueChoiceConditionNone DeserializeCDialogueChoiceConditionNone(ByteBuf _buf)
		{
			return new CDialogueChoiceConditionNone(_buf);
		}

		public override int GetTypeId()
		{
			return -99113488;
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
			string[] array = new string[5];
			array[0] = "{ ChoiceChonditionTips:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CDialogueChoiceCondition)(this)).ChoiceChonditionTips.ToString();
			array[2] = ",ChoiceShow:";
			array[3] = ((CDialogueChoiceCondition)(this)).ChoiceShow.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
