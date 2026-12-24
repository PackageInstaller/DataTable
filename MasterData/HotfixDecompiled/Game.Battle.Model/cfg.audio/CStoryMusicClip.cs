namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStoryMusicClip : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("DialogueNode")]
		[LubanName("DialogueNode")]
		private string __DialogueNode;

		[fsSerializeAs("WwiseClipInfoList")]
		[LubanName("WwiseClipInfoList")]
		private List<WwiseClipInfo> __WwiseClipInfoList;

		public const int __ID__ = -1759412565;

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public string DialogueNode
		{
			get
			{
				return __DialogueNode;
			}
			set
			{
				__DialogueNode = value;
			}
		}

		public List<WwiseClipInfo> WwiseClipInfoList
		{
			get
			{
				return __WwiseClipInfoList;
			}
			set
			{
				__WwiseClipInfoList = value;
			}
		}

		public CStoryMusicClip(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1713_default;
			__obf_state_1713_default:
				base..ctor();
				((CStoryMusicClip)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
				((CStoryMusicClip)(this)).DialogueNode = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CStoryMusicClip)(this)).WwiseClipInfoList = (List<WwiseClipInfo>)(new List<WwiseClipInfo>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a6;
			__obf_state_1713_2:
				{
					WwiseClipInfo item = WwiseClipInfo.DeserializeWwiseClipInfo((ByteBuf)(_buf));
					((CStoryMusicClip)(this)).WwiseClipInfoList.Add(item);
					num2 += 1;
					goto IL_00a6;
				}
			__obf_state_1713_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1713_2;
					}
					return;
				}
			IL_00a6:
				goto __obf_state_1713_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1714_default;
			__obf_state_1714_default:
				((CStoryMusicClip)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
				((CStoryMusicClip)(this)).DialogueNode = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CStoryMusicClip)(this)).WwiseClipInfoList = (List<WwiseClipInfo>)(new List<WwiseClipInfo>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1714_2:
				{
					WwiseClipInfo item = WwiseClipInfo.DeserializeWwiseClipInfo((ByteBuf)(_buf));
					((CStoryMusicClip)(this)).WwiseClipInfoList.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			__obf_state_1714_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1714_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1714_0;


		}

		public static CStoryMusicClip DeserializeCStoryMusicClip(ByteBuf _buf)
		{
			return new CStoryMusicClip(_buf);
		}

		public override int GetTypeId()
		{
			return -1759412565;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<WwiseClipInfo>.Enumerator enumerator = ((CStoryMusicClip)(this)).WwiseClipInfoList.GetEnumerator();
				try
				{
					WwiseClipInfo wwiseClipInfo = default;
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
									num = 2;
									continue;
								}
								return;
							case 1:
								((WwiseClipInfo)(wwiseClipInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								break;
							default:
							{
								WwiseClipInfo current = enumerator.Current;
								if (current == null)
								{
									wwiseClipInfo = current;
									num = 3;
								}
								else
								{
									wwiseClipInfo = current;
									num = 1;
								}
								continue;
							}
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
				List<WwiseClipInfo>.Enumerator enumerator = ((CStoryMusicClip)(this)).WwiseClipInfoList.GetEnumerator();
				try
				{
					WwiseClipInfo wwiseClipInfo = default;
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
							default:
							{
								WwiseClipInfo current = enumerator.Current;
								if (current == null)
								{
									wwiseClipInfo = current;
									num = 3;
								}
								else
								{
									wwiseClipInfo = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((WwiseClipInfo)(wwiseClipInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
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
			array[0] = "{ StoryID:";
			array[1] = ((CStoryMusicClip)(this)).StoryID.ToString();
			array[2] = ",DialogueNode:";
			array[3] = ((CStoryMusicClip)(this)).DialogueNode;
			array[4] = ",WwiseClipInfoList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<WwiseClipInfo>)(((CStoryMusicClip)(this)).WwiseClipInfoList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
