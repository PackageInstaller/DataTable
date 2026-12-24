namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVideoMusic : BeanBase
	{
		[fsSerializeAs("VideoURL")]
		[LubanName("VideoURL")]
		private string __VideoURL;

		[fsSerializeAs("State")]
		[LubanName("State")]
		private SignalStateType __State;

		[fsSerializeAs("AudioList")]
		[LubanName("AudioList")]
		private List<AudioPlayInfo> __AudioList;

		public const int __ID__ = 1068590325;

		public string VideoURL
		{
			get
			{
				return __VideoURL;
			}
			set
			{
				__VideoURL = value;
			}
		}

		public SignalStateType State
		{
			get
			{
				return __State;
			}
			set
			{
				__State = value;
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

		public CVideoMusic(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1718_default;
			__obf_state_1718_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CVideoMusic)(this)).AudioList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1718_default:
				base..ctor();
				((CVideoMusic)(this)).VideoURL = (string)(((ByteBuf)(_buf)).ReadString());
				((CVideoMusic)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CVideoMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1718_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1718_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1718_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1719_default;
			__obf_state_1719_1:
				if (num3 < num2)
				{
					goto __obf_state_1719_0;
				}
				return;
			__obf_state_1719_0:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CVideoMusic)(this)).AudioList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0022;
				}
			__obf_state_1719_default:
				{
					((CVideoMusic)(this)).VideoURL = (string)(((ByteBuf)(_buf)).ReadString());
					((CVideoMusic)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVideoMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num2));
					num3 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1719_1;


		}

		public static CVideoMusic DeserializeCVideoMusic(ByteBuf _buf)
		{
			return new CVideoMusic(_buf);
		}

		public override int GetTypeId()
		{
			return 1068590325;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((CVideoMusic)(this)).AudioList.GetEnumerator();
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
							case 2:
								((AudioPlayInfo)(audioPlayInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((CVideoMusic)(this)).AudioList.GetEnumerator();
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
							case 0:
								((AudioPlayInfo)(audioPlayInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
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
			array[0] = "{ VideoURL:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CVideoMusic)(this)).VideoURL;
			array[2] = ",State:";
			array[3] = ((CVideoMusic)(this)).State.ToString();
			array[4] = ",AudioList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<AudioPlayInfo>)(((CVideoMusic)(this)).AudioList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
