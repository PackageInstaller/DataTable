namespace cfg.BuffUIView
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBuffUIView : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EBuffUIViewType __Type;

		[fsSerializeAs("AnimationName")]
		[LubanName("AnimationName")]
		private string __AnimationName;

		public const int __ID__ = -1280184147;

		public EBuffUIViewType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public string AnimationName
		{
			get
			{
				return __AnimationName;
			}
			set
			{
				__AnimationName = value;
			}
		}

		public CBuffUIView(ByteBuf _buf)
		{
			((CBuffUIView)(this)).Type = (EBuffUIViewType)(((ByteBuf)(_buf)).ReadInt());
			((CBuffUIView)(this)).AnimationName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBuffUIView)(this)).Type = (EBuffUIViewType)(((ByteBuf)(_buf)).ReadInt());
			((CBuffUIView)(this)).AnimationName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CBuffUIView DeserializeCBuffUIView(ByteBuf _buf)
		{
			return new CBuffUIView(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-681350410), (-598833737));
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
			array[0] = "{ Type:";
			array[1] = ((CBuffUIView)(this)).Type.ToString();
			array[2] = ",AnimationName:";
			array[3] = ((CBuffUIView)(this)).AnimationName;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CBuffUIView)(this)).AnimationName.ToString();
		}
	}
}
