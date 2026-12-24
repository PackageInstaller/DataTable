namespace cfg.CommonCondition
{
	[Serializable]
	[Name("", 0)]
	public sealed class CConditionDescByType : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("ConditionType")]
		[LubanName("ConditionType")]
		private string __ConditionType;

		[fsSerializeAs("DescTemplate")]
		[LubanName("DescTemplate")]
		private string __DescTemplate;

		[fsSerializeAs("Comment")]
		[LubanName("Comment")]
		private string __Comment;

		public const int __ID__ = -1558312904;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public string ConditionType
		{
			get
			{
				return __ConditionType;
			}
			set
			{
				__ConditionType = value;
			}
		}

		public string DescTemplate
		{
			get
			{
				return __DescTemplate;
			}
			set
			{
				__DescTemplate = value;
			}
		}

		public string Comment
		{
			get
			{
				return __Comment;
			}
			set
			{
				__Comment = value;
			}
		}

		public CConditionDescByType(ByteBuf _buf)
		{
			((CConditionDescByType)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CConditionDescByType)(this)).ConditionType = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionDescByType)(this)).DescTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionDescByType)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CConditionDescByType)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CConditionDescByType)(this)).ConditionType = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionDescByType)(this)).DescTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CConditionDescByType)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CConditionDescByType DeserializeCConditionDescByType(ByteBuf _buf)
		{
			return new CConditionDescByType(_buf);
		}

		public override int GetTypeId()
		{
			return -1558312904;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((CConditionDescByType)(this)).Id.ToString();
			array[2] = ",ConditionType:";
			array[3] = ((CConditionDescByType)(this)).ConditionType;
			array[4] = ",DescTemplate:";
			array[5] = ((CConditionDescByType)(this)).DescTemplate;
			array[6] = ",Comment:";
			array[7] = ((CConditionDescByType)(this)).Comment;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CConditionDescByType)(this)).DescTemplate.ToString();
		}
	}
}
