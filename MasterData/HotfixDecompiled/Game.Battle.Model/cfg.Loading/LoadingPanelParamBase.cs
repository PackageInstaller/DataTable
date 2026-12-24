namespace cfg.Loading
{
	[Serializable]
	[Name("打开面板参数基类", 0)]
	public abstract class LoadingPanelParamBase : BeanBase
	{
		public LoadingPanelParamBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static LoadingPanelParamBase DeserializeLoadingPanelParamBase(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new ScreenTransitionParam(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 == 550848539) ? 0 : 1);
					break;
				case 1:
					if (num2 == 2144251578)
					{
						num = 2;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				case 0:
					return new CultivationDayEntryParam(_buf);
				}
			}
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ }";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
