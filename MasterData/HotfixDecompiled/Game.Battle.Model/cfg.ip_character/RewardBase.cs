namespace cfg.ip_character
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return new CaptainStatus(_buf);
				case 4:
					if (num2 != ExprUtility.Add((472680039), (98217149)))
					{
						break;
					}
					num = 3;
					continue;
				case 2:
					num = ((num2 != -342680624) ? 4 : 0);
					continue;
				case 5:
					if (num2 != -1161231623)
					{
						break;
					}
					num = 6;
					continue;
				case 7:
					num = ((num2 != -2066916450) ? 5 : 8);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > -1161231623) ? 2 : 7);
					continue;
				case 0:
					return new CharacterModelItem(_buf);
				case 3:
					return new CharacterExclusiveStatus(_buf);
				case 8:
					return new VtypeSkill(_buf);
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
