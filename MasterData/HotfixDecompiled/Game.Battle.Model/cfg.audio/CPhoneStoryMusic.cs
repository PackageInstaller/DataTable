namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPhoneStoryMusic : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("NodeUID")]
		[LubanName("NodeUID")]
		private long __NodeUID;

		[fsSerializeAs("AudioList")]
		[LubanName("AudioList")]
		private List<AudioPlayInfo> __AudioList;

		public const int __ID__ = 1888843411;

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

		public long NodeUID
		{
			get
			{
				return __NodeUID;
			}
			set
			{
				__NodeUID = value;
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

		public CPhoneStoryMusic(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1711_default;
			__obf_state_1711_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CPhoneStoryMusic)(this)).AudioList.Add(item);
					num2 += 1;
					goto IL_00c4;
				}
			__obf_state_1711_default:
				base..ctor();
				((CPhoneStoryMusic)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
				((CPhoneStoryMusic)(this)).NodeUID = (((ByteBuf)(_buf)).ReadLong());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CPhoneStoryMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num3));
				num2 = 0;
				goto IL_00c4;
			__obf_state_1711_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1711_0;
					}
					return;
				}
			IL_00c4:
				goto __obf_state_1711_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1712_default;
			__obf_state_1712_2:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CPhoneStoryMusic)(this)).AudioList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0058;
				}
			__obf_state_1712_default:
				((CPhoneStoryMusic)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
				((CPhoneStoryMusic)(this)).NodeUID = (((ByteBuf)(_buf)).ReadLong());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CPhoneStoryMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num3));
				num2 = 0;
				goto IL_0058;
			__obf_state_1712_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1712_2;
					}
					return;
				}
			IL_0058:
				goto __obf_state_1712_0;


		}

		public static CPhoneStoryMusic DeserializeCPhoneStoryMusic(ByteBuf _buf)
		{
			return new CPhoneStoryMusic(_buf);
		}

		public override int GetTypeId()
		{
			return 1888843411;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((CPhoneStoryMusic)(this)).AudioList.GetEnumerator();
				try
				{
					AudioPlayInfo audioPlayInfo = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								AudioPlayInfo current = enumerator.Current;
								if (current == null)
								{
									audioPlayInfo = current;
									num = 0;
								}
								else
								{
									audioPlayInfo = current;
									num = 2;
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
							case 0:
								break;
							case 2:
								((AudioPlayInfo)(audioPlayInfo)).Resolve((Dictionary<string, object>)(_tables));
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
				List<AudioPlayInfo>.Enumerator enumerator = ((CPhoneStoryMusic)(this)).AudioList.GetEnumerator();
				try
				{
					AudioPlayInfo audioPlayInfo = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							case 0:
								((AudioPlayInfo)(audioPlayInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
							{
								AudioPlayInfo current = enumerator.Current;
								if (current == null)
								{
									audioPlayInfo = current;
									num = 2;
								}
								else
								{
									audioPlayInfo = current;
									num = 0;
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

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ StoryID:";
			array[1] = ((CPhoneStoryMusic)(this)).StoryID.ToString();
			array[2] = ",NodeUID:";
			array[3] = ((CPhoneStoryMusic)(this)).NodeUID.ToString();
			array[4] = ",AudioList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<AudioPlayInfo>)(((CPhoneStoryMusic)(this)).AudioList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
