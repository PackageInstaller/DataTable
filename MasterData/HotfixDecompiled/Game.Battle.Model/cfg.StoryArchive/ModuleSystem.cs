namespace cfg.StoryArchive
{
	[Serializable]
	[Name("子模块系统", 0)]
	public abstract class ModuleSystem : BeanBase
	{
		public ModuleSystem(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ModuleSystem DeserializeModuleSystem(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 == ExprUtility.Add((1949598747), (194529405)))
					{
						num = 3;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				case 3:
					return new ModuleScript(_buf);
				case 1:
					return new ModuleDorm(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 == 122466067) ? 1 : 0);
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
