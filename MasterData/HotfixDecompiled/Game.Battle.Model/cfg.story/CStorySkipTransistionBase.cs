namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public abstract class CStorySkipTransistionBase : BeanBase
	{
		public CStorySkipTransistionBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CStorySkipTransistionBase DeserializeCStorySkipTransistionBase(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 != ExprUtility.Add((357605299), (-1496426563))) ? 1 : 2);
					break;
				case 0:
					return new CStorySkipTransistionNone(_buf);
				case 1:
					if (num2 == 809257268)
					{
						num = 0;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				case 2:
					return new CStorySkipTransistionUI(_buf);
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
