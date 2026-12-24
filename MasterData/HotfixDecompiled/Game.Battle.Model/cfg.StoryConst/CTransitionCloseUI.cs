namespace cfg.StoryConst
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTransitionCloseUI : BeanBase
	{
		[fsSerializeAs("UIName")]
		[LubanName("UIName")]
		private string __UIName;

		public const int __ID__ = 461260756;

		public string UIName
		{
			get
			{
				return __UIName;
			}
			set
			{
				__UIName = value;
			}
		}

		public CTransitionCloseUI(ByteBuf _buf)
		{
			((CTransitionCloseUI)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CTransitionCloseUI)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CTransitionCloseUI DeserializeCTransitionCloseUI(ByteBuf _buf)
		{
			return new CTransitionCloseUI(_buf);
		}

		public override int GetTypeId()
		{
			return 461260756;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ UIName:" + ((CTransitionCloseUI)(this)).UIName + ",}";
		}

		public string DisplayName()
		{
			return ((CTransitionCloseUI)(this)).UIName.ToString();
		}
	}
}
