namespace cfg.News
{
	[Serializable]
	public abstract class NewsConditionBase : BeanBase
	{
		public NewsConditionBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static NewsConditionBase DeserializeNewsConditionBase(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 != -326235417)
					{
						break;
					}
					num = 1;
					continue;
				case 4:
					return new NewsLocalEvent(_buf);
				case 2:
					return new NewsLastMvp(_buf);
				case 6:
					num = ((num2 != (1249521734 ^ 0x1F6AB9DB)) ? 0 : 4);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= -326235417) ? 7 : 6);
					continue;
				case 10:
					return new NewsLastBattle(_buf);
				case 0:
					num = ((num2 != 1582957212) ? 9 : 10);
					continue;
				case 1:
					return new NewsNextEnemy(_buf);
				case 7:
					num = ((num2 == ExprUtility.Multiply((-785053329), (-988230837))) ? 8 : 3);
					continue;
				case 9:
					if (num2 == 1743511683)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					return new NewsConditionNone(_buf);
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
