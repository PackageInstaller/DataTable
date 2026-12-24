namespace cfg.StoryConst
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTransitionUI : BeanBase
	{
		[fsSerializeAs("UIName")]
		[LubanName("UIName")]
		private string __UIName;

		public const int __ID__ = -966728660;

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

		public CTransitionUI(ByteBuf _buf)
		{
			((CTransitionUI)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CTransitionUI)(this)).UIName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CTransitionUI DeserializeCTransitionUI(ByteBuf _buf)
		{
			return new CTransitionUI(_buf);
		}

		public override int GetTypeId()
		{
			return -966728660;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ UIName:" + ((CTransitionUI)(this)).UIName + ",}";
		}

		public string DisplayName()
		{
			return ((CTransitionUI)(this)).UIName.ToString();
		}
	}
}
