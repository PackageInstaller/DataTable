namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStorySkip : BeanBase
	{
		[fsSerializeAs("StoryId")]
		[LubanName("StoryId")]
		private int __StoryId;

		[fsSerializeAs("SkipType")]
		[LubanName("SkipType")]
		private skipType __SkipType;

		[fsSerializeAs("IsShowPopUpPanel")]
		[LubanName("IsShowPopUpPanel")]
		private bool __IsShowPopUpPanel;

		[fsSerializeAs("SkipTextId")]
		[LubanName("SkipTextId")]
		private int __SkipTextId;

		[fsSerializeAs("SkipTransition")]
		[LubanName("SkipTransition")]
		private List<CStorySkipTransistionBase> __SkipTransition;

		public const int __ID__ = 1646458282;

		public int StoryId
		{
			get
			{
				return __StoryId;
			}
			set
			{
				__StoryId = value;
			}
		}

		public skipType SkipType
		{
			get
			{
				return __SkipType;
			}
			set
			{
				__SkipType = value;
			}
		}

		public bool IsShowPopUpPanel
		{
			get
			{
				return __IsShowPopUpPanel;
			}
			set
			{
				__IsShowPopUpPanel = value;
			}
		}

		public int SkipTextId
		{
			get
			{
				return __SkipTextId;
			}
			set
			{
				__SkipTextId = value;
			}
		}

		public List<CStorySkipTransistionBase> SkipTransition
		{
			get
			{
				return __SkipTransition;
			}
			set
			{
				__SkipTransition = value;
			}
		}

		public CStorySkip(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((CStorySkip)(this)).StoryId = (((ByteBuf)(_buf)).ReadInt());
					((CStorySkip)(this)).SkipType = (cfg.story.skipType)(((ByteBuf)(_buf)).ReadInt());
					((CStorySkip)(this)).IsShowPopUpPanel = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CStorySkip)(this)).SkipTextId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStorySkip)(this)).SkipTransition = (List<CStorySkipTransistionBase>)(new List<CStorySkipTransistionBase>(num3));
					num2 = 0;
					break;
				case 1:
				{
					CStorySkipTransistionBase item = CStorySkipTransistionBase.DeserializeCStorySkipTransistionBase((ByteBuf)(_buf));
					((CStorySkip)(this)).SkipTransition.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CStorySkip)(this)).StoryId = (((ByteBuf)(_buf)).ReadInt());
					((CStorySkip)(this)).SkipType = (cfg.story.skipType)(((ByteBuf)(_buf)).ReadInt());
					((CStorySkip)(this)).IsShowPopUpPanel = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CStorySkip)(this)).SkipTextId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStorySkip)(this)).SkipTransition = (List<CStorySkipTransistionBase>)(new List<CStorySkipTransistionBase>(num3));
					num2 = 0;
					break;
				case 1:
				{
					CStorySkipTransistionBase item = CStorySkipTransistionBase.DeserializeCStorySkipTransistionBase((ByteBuf)(_buf));
					((CStorySkip)(this)).SkipTransition.Add(item);
					num2 += 1;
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

		public static CStorySkip DeserializeCStorySkip(ByteBuf _buf)
		{
			return new CStorySkip(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((2141205501), (495109719));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStorySkipTransistionBase>.Enumerator enumerator = ((CStorySkip)(this)).SkipTransition.GetEnumerator();
				try
				{
					CStorySkipTransistionBase cStorySkipTransistionBase = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CStorySkipTransistionBase current = enumerator.Current;
								if (current == null)
								{
									cStorySkipTransistionBase = current;
									num = 1;
								}
								else
								{
									cStorySkipTransistionBase = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((CStorySkipTransistionBase)(cStorySkipTransistionBase)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CStorySkipTransistionBase>.Enumerator enumerator = ((CStorySkip)(this)).SkipTransition.GetEnumerator();
				try
				{
					CStorySkipTransistionBase cStorySkipTransistionBase = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((CStorySkipTransistionBase)(cStorySkipTransistionBase)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							default:
							{
								CStorySkipTransistionBase current = enumerator.Current;
								if (current == null)
								{
									cStorySkipTransistionBase = current;
									num = 1;
								}
								else
								{
									cStorySkipTransistionBase = current;
									num = 0;
								}
								continue;
							}
							case 1:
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
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ StoryId:";
			array[1] = ((CStorySkip)(this)).StoryId.ToString();
			array[2] = ",SkipType:";
			array[3] = ((CStorySkip)(this)).SkipType.ToString();
			array[4] = ",IsShowPopUpPanel:";
			array[5] = ((CStorySkip)(this)).IsShowPopUpPanel.ToString();
			array[6] = ",SkipTextId:";
			array[7] = ((CStorySkip)(this)).SkipTextId.ToString();
			array[8] = ",SkipTransition:";
			array[9] = StringUtil.CollectionToString((IEnumerable<CStorySkipTransistionBase>)(((CStorySkip)(this)).SkipTransition));
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
