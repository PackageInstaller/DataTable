namespace cfg.StoryReward
{
	[Serializable]
	public abstract class RewardBase : BeanBase
	{
		public RewardBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static RewardBase DeserializeRewardBase(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 == 1614154618) ? 12 : 4);
					continue;
				case 10:
					return new AddOrRemoveStatus(_buf);
				case 5:
					if (num2 != 2044714239)
					{
						break;
					}
					num = 0;
					continue;
				case 4:
					num = ((num2 != 1972627486) ? 5 : 2);
					continue;
				case 2:
					return new ChangePT(_buf);
				case 8:
					num = ((num2 != -1528446794) ? 6 : 9);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > ExprUtility.Xor((94554074), (1102610731))) ? 7 : 8);
					continue;
				case 9:
					return new ChangeRelation(_buf);
				case 6:
					num = ((num2 == 954703600) ? 10 : 11);
					continue;
				case 1:
					return new RewardNone(_buf);
				case 12:
					return new ChangeFans(_buf);
				case 11:
					if (num2 != (0x5A2C7DA ^ 1102610731))
					{
						break;
					}
					num = 1;
					continue;
				case 0:
					return new ChangePressure(_buf);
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
