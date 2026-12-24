namespace cfg.Cultivation
{
	[Serializable]
	public abstract class CultivateStatusTypeBase : BeanBase
	{
		public CultivateStatusTypeBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CultivateStatusTypeBase DeserializeCultivateStatusTypeBase(ByteBuf _buf)
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((num2 > 341781644) ? 10 : 9);
					continue;
				case 13:
					return new CultivateStatusTypeCharacterRelation(_buf);
				case 9:
					num = ((num2 == 323123872) ? 12 : 15);
					continue;
				case 10:
					num = ((num2 == (390132350)) ? 8 : 5);
					continue;
				case 6:
					return new CultivateStatusTypeCharacterExclusive(_buf);
				case 15:
					if (num2 != ExprUtility.Multiply((-1665418225), (-85463372)))
					{
						break;
					}
					num = 6;
					continue;
				case 0:
					return new CultivateStatusTypeMemoryCardEffect(_buf);
				case 2:
					return new CultivateStatusTypeScriptExclusive(_buf);
				case 7:
					num = ((num2 == -1360233886) ? 1 : 4);
					continue;
				case 12:
					return new CultivateStatusTypeLeader(_buf);
				case 8:
					return new CultivateStatusTypeNormal(_buf);
				case 3:
					if (num2 != ExprUtility.Xor((-955574657), (982970403)))
					{
						break;
					}
					num = 2;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > ExprUtility.Xor((-955574657), (982970403))) ? 11 : 7);
					continue;
				case 4:
					num = ((num2 != ExprUtility.Add((2087696161), (1748000557))) ? 3 : 13);
					continue;
				case 5:
					if (num2 != 665322873)
					{
						break;
					}
					num = 0;
					continue;
				case 1:
					return new CultivateStatusTypeCharacterInit(_buf);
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
