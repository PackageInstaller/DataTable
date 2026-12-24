namespace cfg.LogicCondition
{
	[Serializable]
	[Name("副本剧本完成情况", 0)]
	public sealed class ConditionScriptResult : ConditionBase
	{
		[fsSerializeAs("ScriptId")]
		[LubanName("ScriptId")]
		private int __ScriptId;

		[fsSerializeAs("JudgeResultType")]
		[LubanName("JudgeResultType")]
		private int __JudgeResultType;

		[fsSerializeAs("ScriptEndType")]
		[LubanName("ScriptEndType")]
		private int __ScriptEndType;

		public const int __ID__ = -1862684238;

		public int ScriptId
		{
			get
			{
				return __ScriptId;
			}
			set
			{
				__ScriptId = value;
			}
		}

		public int JudgeResultType
		{
			get
			{
				return __JudgeResultType;
			}
			set
			{
				__JudgeResultType = value;
			}
		}

		public int ScriptEndType
		{
			get
			{
				return __ScriptEndType;
			}
			set
			{
				__ScriptEndType = value;
			}
		}

		public ConditionScriptResult(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionScriptResult)(this)).ScriptId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionScriptResult)(this)).JudgeResultType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionScriptResult)(this)).ScriptEndType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionScriptResult)(this)).ScriptId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionScriptResult)(this)).JudgeResultType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionScriptResult)(this)).ScriptEndType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionScriptResult DeserializeConditionScriptResult(ByteBuf _buf)
		{
			return new ConditionScriptResult(_buf);
		}

		public override int GetTypeId()
		{
			return -1862684238;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ScriptId:";
			array[1] = ((cfg.LogicCondition.ConditionScriptResult)(this)).ScriptId.ToString();
			array[2] = ",JudgeResultType:";
			array[3] = ((cfg.LogicCondition.ConditionScriptResult)(this)).JudgeResultType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ScriptEndType:";
			array[5] = ((cfg.LogicCondition.ConditionScriptResult)(this)).ScriptEndType.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
