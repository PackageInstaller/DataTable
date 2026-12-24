namespace cfg.story
{
	[Serializable]
	public sealed class CBttleBubbleCondition : BeanBase
	{
		[fsSerializeAs("Condition")]
		[LubanName("Condition")]
		private cfg.bubbleDialogue.battleCondition __Condition;

		[fsSerializeAs("ConditionParam")]
		[LubanName("ConditionParam")]
		private string __ConditionParam;

		public const int __ID__ = -990932546;

		public cfg.bubbleDialogue.battleCondition Condition
		{
			get
			{
				return __Condition;
			}
			set
			{
				__Condition = value;
			}
		}

		public string ConditionParam
		{
			get
			{
				return __ConditionParam;
			}
			set
			{
				__ConditionParam = value;
			}
		}

		public CBttleBubbleCondition(ByteBuf _buf)
		{
			((CBttleBubbleCondition)(this)).Condition = (cfg.bubbleDialogue.battleCondition)(((ByteBuf)(_buf)).ReadInt());
			((CBttleBubbleCondition)(this)).ConditionParam = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBttleBubbleCondition)(this)).Condition = (cfg.bubbleDialogue.battleCondition)(((ByteBuf)(_buf)).ReadInt());
			((CBttleBubbleCondition)(this)).ConditionParam = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CBttleBubbleCondition DeserializeCBttleBubbleCondition(ByteBuf _buf)
		{
			return new CBttleBubbleCondition(_buf);
		}

		public override int GetTypeId()
		{
			return -990932546;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Condition:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CBttleBubbleCondition)(this)).Condition.ToString();
			array[2] = ",ConditionParam:";
			array[3] = ((CBttleBubbleCondition)(this)).ConditionParam;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
