namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("引导触发参数基类", 0)]
	public abstract class GuideTriggerBase : BeanBase
	{
		public GuideTriggerBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static GuideTriggerBase DeserializeGuideTriggerBase(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 != -568481232)
					{
						break;
					}
					num = 2;
					continue;
				case 9:
					num = ((num2 != ExprUtility.Xor((1640222857), (-1322832129))) ? 4 : 3);
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > -568481232) ? 1 : 5);
					continue;
				case 2:
					return new FunctionUnlockTrigger(_buf);
				case 5:
					num = ((num2 == -2098499747) ? 10 : 9);
					continue;
				case 12:
					num = ((num2 == 2007907263) ? 6 : 11);
					continue;
				case 6:
					return new GuideNotifyTrigger(_buf);
				case 1:
					num = ((num2 != -248816091) ? 12 : 8);
					continue;
				case 8:
					return new UIOpenTweenFinishedTrigger(_buf);
				case 7:
					return new UICloseTweenFinishedTrigger(_buf);
				case 11:
					if (num2 == 2099658579)
					{
						num = 7;
						continue;
					}
					break;
				case 10:
					return new StoryFinishedTrigger(_buf);
				case 3:
					return new GuideFinishedTrigger(_buf);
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
