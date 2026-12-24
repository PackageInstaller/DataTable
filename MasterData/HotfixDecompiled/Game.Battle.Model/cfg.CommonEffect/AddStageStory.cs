namespace cfg.CommonEffect
{
	[Serializable]
	[Name("阶段插入剧情", 0)]
	public sealed class AddStageStory : CultivationEffectBase
	{
		[fsSerializeAs("LogicIDList")]
		[LubanName("LogicIDList")]
		private List<int> __LogicIDList;

		public const int __ID__ = -276062970;

		public List<int> LogicIDList
		{
			get
			{
				return __LogicIDList;
			}
			set
			{
				__LogicIDList = value;
			}
		}

		public List<cfg.story.CTbStoryLogic> LogicIDList_Ref { get; private set; }

		public AddStageStory(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddStageStory)(this)).LogicIDList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddStageStory)(this)).LogicIDList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				case 2:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddStageStory)(this)).LogicIDList = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.AddStageStory)(this)).LogicIDList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 0;
			}
		}

		public static AddStageStory DeserializeAddStageStory(ByteBuf _buf)
		{
			return new AddStageStory(_buf);
		}

		public override int GetTypeId()
		{
			return -276062970;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				cfg.story.TbStoryLogic tbStoryLogic = (cfg.story.TbStoryLogic)_tables["story.TbStoryLogic"];
				((cfg.CommonEffect.AddStageStory)(this)).LogicIDList_Ref = (List<cfg.story.CTbStoryLogic>)(new List<cfg.story.CTbStoryLogic>());
				List<int>.Enumerator enumerator = ((cfg.CommonEffect.AddStageStory)(this)).LogicIDList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						int current = enumerator.Current;
						((cfg.CommonEffect.AddStageStory)(this)).LogicIDList_Ref.Add(((cfg.story.TbStoryLogic)(tbStoryLogic)).GetOrDefault((current)));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ LogicIDList:" + StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.AddStageStory)(this)).LogicIDList)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
