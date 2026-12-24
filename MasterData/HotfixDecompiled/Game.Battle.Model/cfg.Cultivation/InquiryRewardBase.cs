namespace cfg.Cultivation
{
	[Serializable]
	public abstract class InquiryRewardBase : BeanBase
	{
		public InquiryRewardBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static InquiryRewardBase DeserializeInquiryRewardBase(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > 1073931753) ? 5 : 8);
					continue;
				case 5:
					num = ((num2 != 1112782767) ? 6 : 2);
					continue;
				case 1:
					return new UnlockBoard(_buf);
				case 6:
					if (num2 != (0x1888CF45 ^ 2034712727))
					{
						break;
					}
					num = 3;
					continue;
				case 8:
					num = ((num2 == -1084077310) ? 1 : 0);
					continue;
				case 0:
					if (num2 != 1073931753)
					{
						break;
					}
					num = 7;
					continue;
				case 2:
					return new StoreNewCard(_buf);
				case 7:
					return new UnlockTask(_buf);
				case 3:
					return new UnlockInquiryStory(_buf);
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
