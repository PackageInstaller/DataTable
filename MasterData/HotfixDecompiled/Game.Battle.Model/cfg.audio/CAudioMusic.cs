namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAudioMusic : BeanBase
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

		[fsSerializeAs("AudioList")]
		[LubanName("AudioList")]
		private List<AudioPlayInfo> __AudioList;

		public const int __ID__ = -59163014;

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

		public CAudioMusic(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CAudioMusic)(this)).AudioList.Add(item);
					num3 += 1;
					break;
				}
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((CAudioMusic)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).SystemID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAudioMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num2));
					num3 = 0;
					break;
				}
				num = 0;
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
					((CAudioMusic)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).SystemID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
					((CAudioMusic)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAudioMusic)(this)).AudioList = (List<AudioPlayInfo>)(new List<AudioPlayInfo>(num3));
					num2 = 0;
					break;
				case 1:
				{
					AudioPlayInfo item = AudioPlayInfo.DeserializeAudioPlayInfo((ByteBuf)(_buf));
					((CAudioMusic)(this)).AudioList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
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

		public static CAudioMusic DeserializeCAudioMusic(ByteBuf _buf)
		{
			return new CAudioMusic(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-100441555), (-1157474654));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = ((CAudioMusic)(this)).AudioList.GetEnumerator();
				try
				{
					AudioPlayInfo audioPlayInfo = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								((AudioPlayInfo)(audioPlayInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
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
									num = 3;
								}
								continue;
							}
							case 2:
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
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
				List<AudioPlayInfo>.Enumerator enumerator = ((CAudioMusic)(this)).AudioList.GetEnumerator();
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
								((AudioPlayInfo)(audioPlayInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 1:
								break;
							default:
							{
								AudioPlayInfo current = enumerator.Current;
								if (current == null)
								{
									audioPlayInfo = current;
									num = 1;
								}
								else
								{
									audioPlayInfo = current;
									num = 3;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ DungeonID:";
			array[1] = ((CAudioMusic)(this)).DungeonID.ToString();
			array[2] = ",SystemID:";
			array[3] = ((CAudioMusic)(this)).SystemID.ToString();
			array[4] = ",StoryID:";
			array[5] = ((CAudioMusic)(this)).StoryID.ToString();
			array[6] = ",ScheduleID:";
			array[7] = ((CAudioMusic)(this)).ScheduleID.ToString();
			array[8] = ",AudioSignal:";
			array[9] = ((CAudioMusic)(this)).AudioSignal.ToString();
			array[10] = ",AudioList:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = StringUtil.CollectionToString((IEnumerable<AudioPlayInfo>)(((CAudioMusic)(this)).AudioList));
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
