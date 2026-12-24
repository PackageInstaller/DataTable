namespace cfg.Assist
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEffectDescByType : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("EffectType")]
		[LubanName("EffectType")]
		private string __EffectType;

		[fsSerializeAs("AssistEffectId")]
		[LubanName("AssistEffectId")]
		private int __AssistEffectId;

		[fsSerializeAs("DescTemplate")]
		[LubanName("DescTemplate")]
		private string __DescTemplate;

		[fsSerializeAs("DiffTemplate")]
		[LubanName("DiffTemplate")]
		private string __DiffTemplate;

		[fsSerializeAs("DiffFallback")]
		[LubanName("DiffFallback")]
		private string __DiffFallback;

		[fsSerializeAs("Comment")]
		[LubanName("Comment")]
		private string __Comment;

		public const int __ID__ = -1286350639;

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

		public string EffectType
		{
			get
			{
				return __EffectType;
			}
			set
			{
				__EffectType = value;
			}
		}

		public int AssistEffectId
		{
			get
			{
				return __AssistEffectId;
			}
			set
			{
				__AssistEffectId = value;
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

		public string DiffTemplate
		{
			get
			{
				return __DiffTemplate;
			}
			set
			{
				__DiffTemplate = value;
			}
		}

		public string DiffFallback
		{
			get
			{
				return __DiffFallback;
			}
			set
			{
				__DiffFallback = value;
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

		public CEffectDescByType(ByteBuf _buf)
		{
			((CEffectDescByType)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CEffectDescByType)(this)).EffectType = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
			((CEffectDescByType)(this)).DescTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).DiffTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).DiffFallback = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEffectDescByType)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CEffectDescByType)(this)).EffectType = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
			((CEffectDescByType)(this)).DescTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).DiffTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).DiffFallback = (string)(((ByteBuf)(_buf)).ReadString());
			((CEffectDescByType)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEffectDescByType DeserializeCEffectDescByType(ByteBuf _buf)
		{
			return new CEffectDescByType(_buf);
		}

		public override int GetTypeId()
		{
			return -1286350639;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CEffectDescByType)(this)).Id.ToString();
			array[2] = ",EffectType:";
			array[3] = ((CEffectDescByType)(this)).EffectType;
			array[4] = ",AssistEffectId:";
			array[5] = ((CEffectDescByType)(this)).AssistEffectId.ToString();
			array[6] = ",DescTemplate:";
			array[7] = ((CEffectDescByType)(this)).DescTemplate;
			array[8] = ",DiffTemplate:";
			array[9] = ((CEffectDescByType)(this)).DiffTemplate;
			array[ExprUtility.Add((-201418147), (201418157))] = ",DiffFallback:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CEffectDescByType)(this)).DiffFallback;
			array[12] = ",Comment:";
			array[13] = ((CEffectDescByType)(this)).Comment;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CEffectDescByType)(this)).DescTemplate.ToString();
		}
	}
}
