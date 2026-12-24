namespace cfg.MainInterface
{
	[Serializable]
	[Name("大厅表演触发参数基类", 0)]
	public abstract class CMainPerformJudgeBaseItem : BeanBase
	{
		public CMainPerformJudgeBaseItem(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CMainPerformJudgeBaseItem DeserializeCMainPerformJudgeBaseItem(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return new CIpUnlockJudge(_buf);
				case 4:
					return new CFunsCardJudge(_buf);
				case 1:
					num = ((num2 == 1091936830) ? 4 : 2);
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 != -165904553) ? 1 : 5);
					break;
				case 3:
					return new CCurActNoneComplete(_buf);
				case 2:
					if (num2 == 1479145976)
					{
						num = 3;
						break;
					}
					throw new Bright.Serialization.SerializationException();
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
