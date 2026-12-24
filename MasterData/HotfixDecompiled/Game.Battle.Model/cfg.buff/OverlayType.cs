namespace cfg.buff
{
	[Serializable]
	public abstract class OverlayType : BeanBase
	{
		public OverlayType(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static OverlayType DeserializeOverlayType(ByteBuf _buf)
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return new IdLimitedOverlay(_buf);
				case 5:
					if (num2 != -1272773951)
					{
						break;
					}
					num = 0;
					continue;
				case 7:
					num = ((num2 != -1854002552) ? 5 : 3);
					continue;
				case 4:
					if (num2 != -20227156)
					{
						break;
					}
					num = 1;
					continue;
				case 6:
					return new IdAndFromExclusive(_buf);
				case 0:
					return new IdAndFromLimitedOverlay(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= -1272773951) ? 7 : 2);
					continue;
				case 2:
					num = ((num2 == -429544877) ? 6 : 4);
					continue;
				case 3:
					return new IdExclusive(_buf);
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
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
