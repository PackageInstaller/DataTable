namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CDefaultAudioMusic : BeanBase
	{
		[fsSerializeAs("AudioSignal")]
		[LubanName("AudioSignal")]
		private AudioSignal __AudioSignal;

		[fsSerializeAs("AudioList")]
		[LubanName("AudioList")]
		private List<AudioPlayInfo> __AudioList;

		public const int __ID__ = 1257743397;

		public AudioSignal AudioSignal
		{
			get
			{
				return __AudioSignal;
			}
			set
			{
				__AudioSignal = value;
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

		public CDefaultAudioMusic(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1709_default;
			__obf_state_1709_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CDefaultAudioMusic)(this)).AudioList.Add(item);
					num3 += 1;
					goto IL_001a;
				}
			__obf_state_1709_1:
				if (num3 < num2)
				{
					goto __obf_state_1709_0;
				}
				return;
			__obf_state_1709_default:
				{
					base..ctor();
					((CDefaultAudioMusic)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CDefaultAudioMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num2));
					num3 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1709_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1710_default;
			__obf_state_1710_default:
				((CDefaultAudioMusic)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CDefaultAudioMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num3));
				num2 = 0;
				goto IL_006b;
			__obf_state_1710_2:
				if (num2 < num3)
				{
					goto __obf_state_1710_0;
				}
				return;
			__obf_state_1710_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CDefaultAudioMusic)(this)).AudioList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006b;
				}
			IL_006b:
				goto __obf_state_1710_2;


		}

		public static CDefaultAudioMusic DeserializeCDefaultAudioMusic(ByteBuf _buf)
		{
			return new CDefaultAudioMusic(_buf);
		}

		public override int GetTypeId()
		{
			return 1257743397;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((CDefaultAudioMusic)(this)).AudioList.GetEnumerator();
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
									num = 1;
									continue;
								}
								return;
							case 2:
								((AudioPlayInfo)(audioPlayInfo)).Resolve((Dictionary<string, object>)(_tables));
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
									num = 2;
								}
								continue;
							}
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((CDefaultAudioMusic)(this)).AudioList.GetEnumerator();
				try
				{
					AudioPlayInfo audioPlayInfo = default;
					while (true)
					{
						int num = 2;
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
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((AudioPlayInfo)(audioPlayInfo)).TranslateText((Func<string, string, string>)(translator));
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
			array[0] = "{ AudioSignal:";
			array[1] = ((CDefaultAudioMusic)(this)).AudioSignal.ToString();
			array[2] = ",AudioList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<AudioPlayInfo>)(((CDefaultAudioMusic)(this)).AudioList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
