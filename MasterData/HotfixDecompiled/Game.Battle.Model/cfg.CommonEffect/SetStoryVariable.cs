namespace cfg.CommonEffect
{
	[Serializable]
	[Name("修改剧情变量黑板值", 0)]
	public sealed class SetStoryVariable : CultivationEffectBase
	{
		[fsSerializeAs("StoryVariableList")]
		[LubanName("StoryVariableList")]
		private List<StoryVariablePair> __StoryVariableList;

		public const int __ID__ = 68507041;

		public List<StoryVariablePair> StoryVariableList
		{
			get
			{
				return __StoryVariableList;
			}
			set
			{
				__StoryVariableList = value;
			}
		}

		public SetStoryVariable(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1656_default;
			__obf_state_1656_2:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1656_0;
			__obf_state_1656_default:
				base..ctor(_buf);
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonEffect.SetStoryVariable)(this)).StoryVariableList = (List<cfg.CommonEffect.StoryVariablePair>)(new List<StoryVariablePair>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1656_0:
				{
					StoryVariablePair item = cfg.CommonEffect.StoryVariablePair.DeserializeStoryVariablePair((ByteBuf)(_buf));
					((cfg.CommonEffect.SetStoryVariable)(this)).StoryVariableList.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1656_2;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1657_default;
			__obf_state_1657_default:
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.CommonEffect.SetStoryVariable)(this)).StoryVariableList = (List<cfg.CommonEffect.StoryVariablePair>)(new List<StoryVariablePair>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1657_0:
				{
					StoryVariablePair item = cfg.CommonEffect.StoryVariablePair.DeserializeStoryVariablePair((ByteBuf)(_buf));
					((cfg.CommonEffect.SetStoryVariable)(this)).StoryVariableList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1657_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1657_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1657_2;


		}

		public static SetStoryVariable DeserializeSetStoryVariable(ByteBuf _buf)
		{
			return new SetStoryVariable(_buf);
		}

		public override int GetTypeId()
		{
			return 68507041;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				List<StoryVariablePair>.Enumerator enumerator = ((cfg.CommonEffect.SetStoryVariable)(this)).StoryVariableList.GetEnumerator();
				try
				{
					StoryVariablePair storyVariablePair = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								StoryVariablePair current = enumerator.Current;
								if (current == null)
								{
									storyVariablePair = current;
									num = 0;
								}
								else
								{
									storyVariablePair = current;
									num = 1;
								}
								continue;
							}
							case 0:
								break;
							case 1:
								((cfg.CommonEffect.StoryVariablePair)(storyVariablePair)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							}
							break;
						}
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
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
				List<StoryVariablePair>.Enumerator enumerator = ((cfg.CommonEffect.SetStoryVariable)(this)).StoryVariableList.GetEnumerator();
				try
				{
					StoryVariablePair storyVariablePair = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								StoryVariablePair current = enumerator.Current;
								if (current == null)
								{
									storyVariablePair = current;
									num = 0;
								}
								else
								{
									storyVariablePair = current;
									num = 1;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 0:
								break;
							case 1:
								((cfg.CommonEffect.StoryVariablePair)(storyVariablePair)).TranslateText((Func<string, string, string>)(translator));
								break;
							}
							break;
						}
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

		public override string ToString()
		{
			return "{ StoryVariableList:" + StringUtil.CollectionToString((IEnumerable<cfg.CommonEffect.StoryVariablePair>)(((cfg.CommonEffect.SetStoryVariable)(this)).StoryVariableList)) + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
