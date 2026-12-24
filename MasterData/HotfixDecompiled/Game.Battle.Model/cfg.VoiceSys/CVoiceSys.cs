namespace cfg.VoiceSys
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVoiceSys : BeanBase
	{
		[fsSerializeAs("DungeonID")]
		[LubanName("DungeonID")]
		private int __DungeonID;

		[fsSerializeAs("SystemID")]
		[LubanName("SystemID")]
		private int __SystemID;

		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("ScheduleID")]
		[LubanName("ScheduleID")]
		private int __ScheduleID;

		[fsSerializeAs("AudioSignal")]
		[LubanName("AudioSignal")]
		private AudioSignal __AudioSignal;

		[fsSerializeAs("AudioSysList")]
		[LubanName("AudioSysList")]
		private List<AudioSysPlayInfo> __AudioSysList;

		public const int __ID__ = 2137633739;

		public int DungeonID
		{
			get
			{
				return __DungeonID;
			}
			set
			{
				__DungeonID = value;
			}
		}

		public int SystemID
		{
			get
			{
				return __SystemID;
			}
			set
			{
				__SystemID = value;
			}
		}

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

		public int ScheduleID
		{
			get
			{
				return __ScheduleID;
			}
			set
			{
				__ScheduleID = value;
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

		public List<AudioSysPlayInfo> AudioSysList
		{
			get
			{
				return __AudioSysList;
			}
			set
			{
				__AudioSysList = value;
			}
		}

		public CVoiceSys(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1486_default;
			__obf_state_1486_2:
				{
					AudioSysPlayInfo item = AudioSysPlayInfo.DeserializeAudioSysPlayInfo((ByteBuf)(_buf));
					((CVoiceSys)(this)).AudioSysList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_002a;
				}
			__obf_state_1486_0:
				if (num3 < num2)
				{
					goto __obf_state_1486_2;
				}
				return;
			__obf_state_1486_default:
				{
					base..ctor();
					((CVoiceSys)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
					((CVoiceSys)(this)).SystemID = (((ByteBuf)(_buf)).ReadInt());
					((CVoiceSys)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((CVoiceSys)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
					((CVoiceSys)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVoiceSys)(this)).AudioSysList = (List<AudioSysPlayInfo>)(new List<AudioSysPlayInfo>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1486_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1487_default;
			__obf_state_1487_default:
				((CVoiceSys)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
				((CVoiceSys)(this)).SystemID = (((ByteBuf)(_buf)).ReadInt());
				((CVoiceSys)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
				((CVoiceSys)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
				((CVoiceSys)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CVoiceSys)(this)).AudioSysList = (List<AudioSysPlayInfo>)(new List<AudioSysPlayInfo>(num3));
				num2 = 0;
				goto IL_0106;
			__obf_state_1487_2:
				{
					AudioSysPlayInfo item = AudioSysPlayInfo.DeserializeAudioSysPlayInfo((ByteBuf)(_buf));
					((CVoiceSys)(this)).AudioSysList.Add(item);
					num2 += 1;
					goto IL_0106;
				}
			__obf_state_1487_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1487_2;
					}
					return;
				}
			IL_0106:
				goto __obf_state_1487_0;


		}

		public static CVoiceSys DeserializeCVoiceSys(ByteBuf _buf)
		{
			return new CVoiceSys(_buf);
		}

		public override int GetTypeId()
		{
			return 2137633739;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AudioSysPlayInfo>.Enumerator enumerator = ((CVoiceSys)(this)).AudioSysList.GetEnumerator();
				try
				{
					AudioSysPlayInfo audioSysPlayInfo = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((AudioSysPlayInfo)(audioSysPlayInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 3:
								break;
							default:
							{
								AudioSysPlayInfo current = enumerator.Current;
								if (current == null)
								{
									audioSysPlayInfo = current;
									num = 3;
								}
								else
								{
									audioSysPlayInfo = current;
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
				List<AudioSysPlayInfo>.Enumerator enumerator = ((CVoiceSys)(this)).AudioSysList.GetEnumerator();
				try
				{
					AudioSysPlayInfo audioSysPlayInfo = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((AudioSysPlayInfo)(audioSysPlayInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								AudioSysPlayInfo current = enumerator.Current;
								if (current == null)
								{
									audioSysPlayInfo = current;
									num = 3;
								}
								else
								{
									audioSysPlayInfo = current;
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
			string[] array = new string[13];
			array[0] = "{ DungeonID:";
			array[1] = ((CVoiceSys)(this)).DungeonID.ToString();
			array[2] = ",SystemID:";
			array[3] = ((CVoiceSys)(this)).SystemID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",StoryID:";
			array[5] = ((CVoiceSys)(this)).StoryID.ToString();
			array[6] = ",ScheduleID:";
			array[7] = ((CVoiceSys)(this)).ScheduleID.ToString();
			array[8] = ",AudioSignal:";
			array[9] = ((CVoiceSys)(this)).AudioSignal.ToString();
			array[10] = ",AudioSysList:";
			array[11] = StringUtil.CollectionToString((IEnumerable<AudioSysPlayInfo>)(((CVoiceSys)(this)).AudioSysList));
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
