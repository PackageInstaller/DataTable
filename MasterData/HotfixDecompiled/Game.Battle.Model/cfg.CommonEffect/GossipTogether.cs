namespace cfg.CommonEffect
{
	[Serializable]
	[Name("一起八卦", 0)]
	public sealed class GossipTogether : CultivationEffectBase
	{
		[fsSerializeAs("StepProbabilityList")]
		[LubanName("StepProbabilityList")]
		private List<int> __StepProbabilityList;

		[fsSerializeAs("Unified")]
		[LubanName("Unified")]
		private int __Unified;

		[fsSerializeAs("AttrPool")]
		[LubanName("AttrPool")]
		private List<GossipAttrRow> __AttrPool;

		public const int __ID__ = 1244485787;

		public List<int> StepProbabilityList
		{
			get
			{
				return __StepProbabilityList;
			}
			set
			{
				__StepProbabilityList = value;
			}
		}

		public int Unified
		{
			get
			{
				return __Unified;
			}
			set
			{
				__Unified = value;
			}
		}

		public List<GossipAttrRow> AttrPool
		{
			get
			{
				return __AttrPool;
			}
			set
			{
				__AttrPool = value;
			}
		}

		public GossipTogether(ByteBuf _buf)
		{
			int num = 4;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.GossipTogether)(this)).StepProbabilityList = (List<int>)(new List<int>(num4));
					num3 = 0;
					goto IL_0123;
				case 1:
					((cfg.CommonEffect.GossipTogether)(this)).Unified = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.GossipTogether)(this)).AttrPool = (List<cfg.CommonEffect.GossipAttrRow>)(new List<GossipAttrRow>(num5));
					num2 = 0;
					goto IL_0117;
				case 2:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.GossipTogether)(this)).StepProbabilityList.Add(item2);
					num3 += 1;
					goto IL_0123;
				}
				case 5:
					if (num2 >= num5)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					num = ((num3 < num4) ? 2 : 1);
					break;
				case 3:
					{
						GossipAttrRow item = cfg.CommonEffect.GossipAttrRow.DeserializeGossipAttrRow((ByteBuf)(_buf));
						((cfg.CommonEffect.GossipTogether)(this)).AttrPool.Add(item);
						num2 += 1;
						goto IL_0117;
					}
					IL_0117:
					num = 5;
					break;
					IL_0123:
					num = 0;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((cfg.CommonEffect.GossipTogether)(this)).Unified = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.GossipTogether)(this)).AttrPool = (List<cfg.CommonEffect.GossipAttrRow>)(new List<GossipAttrRow>(num5));
					num4 = 0;
					goto IL_002b;
				case 5:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.GossipTogether)(this)).StepProbabilityList.Add(item2);
					num3 += 1;
					goto IL_0086;
				}
				case 1:
				{
					GossipAttrRow item = cfg.CommonEffect.GossipAttrRow.DeserializeGossipAttrRow((ByteBuf)(_buf));
					((cfg.CommonEffect.GossipTogether)(this)).AttrPool.Add(item);
					num4 += 1;
					goto IL_002b;
				}
				case 4:
					num = ((num3 < num2) ? 5 : 2);
					break;
				case 0:
					if (num4 < num5)
					{
						num = 1;
						break;
					}
					return;
				default:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.CommonEffect.GossipTogether)(this)).StepProbabilityList = (List<int>)(new List<int>(num2));
						num3 = 0;
						goto IL_0086;
					}
					IL_0086:
					num = 4;
					break;
					IL_002b:
					num = 0;
					break;
				}
			}
		}

		public static GossipTogether DeserializeGossipTogether(ByteBuf _buf)
		{
			return new GossipTogether(_buf);
		}

		public override int GetTypeId()
		{
			return 1244485787;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				List<GossipAttrRow>.Enumerator enumerator = ((cfg.CommonEffect.GossipTogether)(this)).AttrPool.GetEnumerator();
				try
				{
					GossipAttrRow gossipAttrRow = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							default:
							{
								GossipAttrRow current = enumerator.Current;
								if (current == null)
								{
									gossipAttrRow = current;
									num = 0;
								}
								else
								{
									gossipAttrRow = current;
									num = 1;
								}
								continue;
							}
							case 0:
								break;
							case 1:
								((cfg.CommonEffect.GossipAttrRow)(gossipAttrRow)).Resolve((Dictionary<string, object>)(_tables));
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

		public override void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
				List<GossipAttrRow>.Enumerator enumerator = ((cfg.CommonEffect.GossipTogether)(this)).AttrPool.GetEnumerator();
				try
				{
					GossipAttrRow gossipAttrRow = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								GossipAttrRow current = enumerator.Current;
								if (current == null)
								{
									gossipAttrRow = current;
									num = 2;
								}
								else
								{
									gossipAttrRow = current;
									num = 0;
								}
								continue;
							}
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								break;
							case 0:
								((cfg.CommonEffect.GossipAttrRow)(gossipAttrRow)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[7];
			array[0] = "{ StepProbabilityList:";
			array[1] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.GossipTogether)(this)).StepProbabilityList));
			array[2] = ",Unified:";
			array[3] = ((cfg.CommonEffect.GossipTogether)(this)).Unified.ToString();
			array[4] = ",AttrPool:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.CommonEffect.GossipAttrRow>)(((cfg.CommonEffect.GossipTogether)(this)).AttrPool));
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
