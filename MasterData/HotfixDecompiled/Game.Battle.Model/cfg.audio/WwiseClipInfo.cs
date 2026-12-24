namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class WwiseClipInfo : BeanBase
	{
		[fsSerializeAs("TimelineFrame")]
		[LubanName("TimelineFrame")]
		private int __TimelineFrame;

		[fsSerializeAs("AudioList")]
		[LubanName("AudioList")]
		private List<AudioPlayInfo> __AudioList;

		public const int __ID__ = -2116607327;

		public int TimelineFrame
		{
			get
			{
				return __TimelineFrame;
			}
			set
			{
				__TimelineFrame = value;
			}
		}

		public List<AudioPlayInfo> AudioList
		{
			get
			{
				return __AudioList;
			}
			set
			{
				__AudioList = value;
			}
		}

		public WwiseClipInfo(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1734_default;
			__obf_state_1734_0:
				if (num2 < num3)
				{
					goto __obf_state_1734_2;
				}
				return;
			__obf_state_1734_default:
				base..ctor();
				((WwiseClipInfo)(this)).TimelineFrame = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((WwiseClipInfo)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1734_2:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((WwiseClipInfo)(this)).AudioList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1734_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1735_default;
			__obf_state_1735_default:
				((WwiseClipInfo)(this)).TimelineFrame = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((WwiseClipInfo)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num3));
				num2 = 0;
				goto IL_006b;
			__obf_state_1735_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((WwiseClipInfo)(this)).AudioList.Add(item);
					num2 += 1;
					goto IL_006b;
				}
			__obf_state_1735_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1735_0;
					}
					return;
				}
			IL_006b:
				goto __obf_state_1735_1;


		}

		public static WwiseClipInfo DeserializeWwiseClipInfo(ByteBuf _buf)
		{
			return new WwiseClipInfo(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-2071806741), (801131427));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((WwiseClipInfo)(this)).AudioList.GetEnumerator();
				try
				{
					AudioPlayInfo audioPlayInfo = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								AudioPlayInfo current = enumerator.Current;
								if (current == null)
								{
									audioPlayInfo = current;
									num = 3;
								}
								else
								{
									audioPlayInfo = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((AudioPlayInfo)(audioPlayInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((WwiseClipInfo)(this)).AudioList.GetEnumerator();
				try
				{
					AudioPlayInfo audioPlayInfo = default;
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
							default:
							{
								AudioPlayInfo current = enumerator.Current;
								if (current == null)
								{
									audioPlayInfo = current;
									num = 3;
								}
								else
								{
									audioPlayInfo = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((AudioPlayInfo)(audioPlayInfo)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[5];
			array[0] = "{ TimelineFrame:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((WwiseClipInfo)(this)).TimelineFrame.ToString();
			array[2] = ",AudioList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<AudioPlayInfo>)(((WwiseClipInfo)(this)).AudioList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
