namespace cfg.script
{
	[Serializable]
	[Name("", 0)]
	public sealed class CConditionConf : BeanBase
	{
		[fsSerializeAs("TaskName")]
		[LubanName("TaskName")]
		private string __TaskName;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("InvertDesc")]
		[LubanName("InvertDesc")]
		private string __InvertDesc;

		public const int __ID__ = -1236617505;

		public string TaskName
		{
			get
			{
				return __TaskName;
			}
			set
			{
				__TaskName = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public string InvertDesc
		{
			get
			{
				return __InvertDesc;
			}
			set
			{
				__InvertDesc = value;
			}
		}

		public CConditionConf(ByteBuf _buf)
		{
			((CConditionConf)(this)).TaskName = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionConf)(this)).InvertDesc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CConditionConf)(this)).TaskName = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionConf)(this)).InvertDesc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CConditionConf DeserializeCConditionConf(ByteBuf _buf)
		{
			return new CConditionConf(_buf);
		}

		public override int GetTypeId()
		{
			return -1236617505;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ TaskName:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CConditionConf)(this)).TaskName;
			array[2] = ",Desc:";
			array[3] = ((CConditionConf)(this)).Desc;
			array[4] = ",InvertDesc:";
			array[5] = ((CConditionConf)(this)).InvertDesc;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CConditionConf)(this)).TaskName.ToString();
		}
	}
}
