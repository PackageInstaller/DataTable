namespace cfg.character
{
	[Serializable]
	public abstract class CharacterConditionBase : BeanBase
	{
		public CharacterConditionBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CharacterConditionBase DeserializeCharacterConditionBase(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 == (2108521983))
					{
						num = 2;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				case 1:
					return new IpIdCondition(_buf);
				case 2:
					return new NpcCondition(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 == -508648332) ? 1 : 4);
					break;
				case 0:
					return new CharacterCondition(_buf);
				case 4:
					num = ((num2 == ExprUtility.Add((369953744), (-429831385))) ? 0 : 3);
					break;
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
