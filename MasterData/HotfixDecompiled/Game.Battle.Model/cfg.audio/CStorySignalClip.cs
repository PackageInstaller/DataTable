namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStorySignalClip : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("DialogueNode")]
		[LubanName("DialogueNode")]
		private string __DialogueNode;

		[fsSerializeAs("SignalClipInfoList")]
		[LubanName("SignalClipInfoList")]
		private List<SignalClip> __SignalClipInfoList;

		public const int __ID__ = 1011372354;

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

		public List<SignalClip> SignalClipInfoList
		{
			get
			{
				return __SignalClipInfoList;
			}
			set
			{
				__SignalClipInfoList = value;
			}
		}

		public CStorySignalClip(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 >= num2)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					SignalClip item = SignalClip.DeserializeSignalClip((ByteBuf)(_buf));
					((CStorySignalClip)(this)).SignalClipInfoList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				default:
					base..ctor();
					((CStorySignalClip)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((CStorySignalClip)(this)).DialogueNode = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStorySignalClip)(this)).SignalClipInfoList = (List<SignalClip>)(new List<SignalClip>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1715_default;
			__obf_state_1715_1:
				{
					SignalClip item = SignalClip.DeserializeSignalClip((ByteBuf)(_buf));
					((CStorySignalClip)(this)).SignalClipInfoList.Add(item);
					num3 += 1;
					goto IL_0022;
				}
			__obf_state_1715_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1715_1;
			__obf_state_1715_default:
				{
					((CStorySignalClip)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((CStorySignalClip)(this)).DialogueNode = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CStorySignalClip)(this)).SignalClipInfoList = (List<SignalClip>)(new List<SignalClip>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1715_0;


		}

		public static CStorySignalClip DeserializeCStorySignalClip(ByteBuf _buf)
		{
			return new CStorySignalClip(_buf);
		}

		public override int GetTypeId()
		{
			return 0x18CCD855 ^ 612665623;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SignalClip>.Enumerator enumerator = ((CStorySignalClip)(this)).SignalClipInfoList.GetEnumerator();
				try
				{
					SignalClip signalClip = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								((SignalClip)(signalClip)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								SignalClip current = enumerator.Current;
								if (current == null)
								{
									signalClip = current;
									num = 2;
								}
								else
								{
									signalClip = current;
									num = 3;
								}
								continue;
							}
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 2:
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<SignalClip>.Enumerator enumerator = ((CStorySignalClip)(this)).SignalClipInfoList.GetEnumerator();
				try
				{
					SignalClip signalClip = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								SignalClip current = enumerator.Current;
								if (current == null)
								{
									signalClip = current;
									num = 2;
								}
								else
								{
									signalClip = current;
									num = 3;
								}
								continue;
							}
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 3:
								((SignalClip)(signalClip)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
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
			array[1] = ((CStorySignalClip)(this)).StoryID.ToString();
			array[2] = ",DialogueNode:";
			array[3] = ((CStorySignalClip)(this)).DialogueNode;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",SignalClipInfoList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<SignalClip>)(((CStorySignalClip)(this)).SignalClipInfoList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
