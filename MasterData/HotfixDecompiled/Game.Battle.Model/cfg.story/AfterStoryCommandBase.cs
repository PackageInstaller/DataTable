namespace cfg.story
{
	[Serializable]
	public abstract class AfterStoryCommandBase : BeanBase
	{
		public AfterStoryCommandBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static AfterStoryCommandBase DeserializeAfterStoryCommandBase(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 == ExprUtility.Multiply((-743289587), (-125276929))) ? 1 : 3);
					break;
				case 3:
					if (num2 == (0x5207E923 ^ 473577123))
					{
						num = 0;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				case 0:
					return new CAfterStoryCommandNone(_buf);
				case 1:
					return new CAfterStoryCommandOpenCultivationSchedule(_buf);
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
