namespace cfg.story
{
	[Serializable]
	[Name("黑板值判断", 0)]
	public sealed class CDialogueChoiceConditionGlobal : CDialogueChoiceCondition
	{
		[fsSerializeAs("BlackBroadVar")]
		[LubanName("BlackBroadVar")]
		private string __BlackBroadVar;

		[fsSerializeAs("BlackBroadValue")]
		[LubanName("BlackBroadValue")]
		private int __BlackBroadValue;

		public const int __ID__ = -961926053;

		public string BlackBroadVar
		{
			get
			{
				return __BlackBroadVar;
			}
			set
			{
				__BlackBroadVar = value;
			}
		}

		public int BlackBroadValue
		{
			get
			{
				return __BlackBroadValue;
			}
			set
			{
				__BlackBroadValue = value;
			}
		}

		public CDialogueChoiceConditionGlobal(ByteBuf _buf)
			: base(_buf)
		{
			((CDialogueChoiceConditionGlobal)(this)).BlackBroadVar = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoiceConditionGlobal)(this)).BlackBroadValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CDialogueChoiceConditionGlobal)(this)).BlackBroadVar = (string)(((ByteBuf)(_buf)).ReadString());
			((CDialogueChoiceConditionGlobal)(this)).BlackBroadValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CDialogueChoiceConditionGlobal DeserializeCDialogueChoiceConditionGlobal(ByteBuf _buf)
		{
			return new CDialogueChoiceConditionGlobal(_buf);
		}

		public override int GetTypeId()
		{
			return -961926053;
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CDialogueChoiceCondition)(this)).ChoiceChonditionTips.ToString();
			array[2] = ",ChoiceShow:";
			array[3] = ((CDialogueChoiceCondition)(this)).ChoiceShow.ToString();
			array[4] = ",BlackBroadVar:";
			array[5] = ((CDialogueChoiceConditionGlobal)(this)).BlackBroadVar;
			array[6] = ",BlackBroadValue:";
			array[7] = ((CDialogueChoiceConditionGlobal)(this)).BlackBroadValue.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
