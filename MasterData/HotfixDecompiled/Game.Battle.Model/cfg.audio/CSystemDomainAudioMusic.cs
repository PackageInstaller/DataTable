namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSystemDomainAudioMusic : BeanBase
	{
		[fsSerializeAs("PrevSystemDomain")]
		[LubanName("PrevSystemDomain")]
		private cfg.SysCommon.ESystemDomainType __PrevSystemDomain;

		[fsSerializeAs("NextSystemDomain")]
		[LubanName("NextSystemDomain")]
		private cfg.SysCommon.ESystemDomainType __NextSystemDomain;

		[fsSerializeAs("AudioSignal")]
		[LubanName("AudioSignal")]
		private AudioSignal __AudioSignal;

		[fsSerializeAs("AudioList")]
		[LubanName("AudioList")]
		private List<AudioPlayInfo> __AudioList;

		public const int __ID__ = -142161363;

		public cfg.SysCommon.ESystemDomainType PrevSystemDomain
		{
			get
			{
				return __PrevSystemDomain;
			}
			set
			{
				__PrevSystemDomain = value;
			}
		}

		public cfg.SysCommon.ESystemDomainType NextSystemDomain
		{
			get
			{
				return __NextSystemDomain;
			}
			set
			{
				__NextSystemDomain = value;
			}
		}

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

		public CSystemDomainAudioMusic(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1716_default;
			__obf_state_1716_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CSystemDomainAudioMusic)(this)).AudioList.Add(item);
					num3 += 1;
					goto IL_0022;
				}
			__obf_state_1716_1:
				if (num3 < num2)
				{
					goto __obf_state_1716_0;
				}
				return;
			__obf_state_1716_default:
				{
					base..ctor();
					((CSystemDomainAudioMusic)(this)).PrevSystemDomain = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
					((CSystemDomainAudioMusic)(this)).NextSystemDomain = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
					((CSystemDomainAudioMusic)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSystemDomainAudioMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num2));
					num3 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1716_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1717_default;
			__obf_state_1717_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CSystemDomainAudioMusic)(this)).AudioList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0050;
				}
			__obf_state_1717_1:
				if (num3 < num2)
				{
					goto __obf_state_1717_0;
				}
				return;
			__obf_state_1717_default:
				{
					((CSystemDomainAudioMusic)(this)).PrevSystemDomain = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
					((CSystemDomainAudioMusic)(this)).NextSystemDomain = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
					((CSystemDomainAudioMusic)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSystemDomainAudioMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num2));
					num3 = 0;
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_1717_1;


		}

		public static CSystemDomainAudioMusic DeserializeCSystemDomainAudioMusic(ByteBuf _buf)
		{
			return new CSystemDomainAudioMusic(_buf);
		}

		public override int GetTypeId()
		{
			return -142161363;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((CSystemDomainAudioMusic)(this)).AudioList.GetEnumerator();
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
							case 2:
								break;
							case 0:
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
				List<AudioPlayInfo>.Enumerator enumerator = ((CSystemDomainAudioMusic)(this)).AudioList.GetEnumerator();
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
							case 0:
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								((AudioPlayInfo)(audioPlayInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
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
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ PrevSystemDomain:";
			array[1] = ((CSystemDomainAudioMusic)(this)).PrevSystemDomain.ToString();
			array[2] = ",NextSystemDomain:";
			array[3] = ((CSystemDomainAudioMusic)(this)).NextSystemDomain.ToString();
			array[4] = ",AudioSignal:";
			array[5] = ((CSystemDomainAudioMusic)(this)).AudioSignal.ToString();
			array[6] = ",AudioList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<AudioPlayInfo>)(((CSystemDomainAudioMusic)(this)).AudioList));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
