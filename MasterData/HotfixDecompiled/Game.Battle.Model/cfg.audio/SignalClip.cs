namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class SignalClip : BeanBase
	{
		[fsSerializeAs("TimelineFrame")]
		[LubanName("TimelineFrame")]
		private int __TimelineFrame;

		[fsSerializeAs("SignalList")]
		[LubanName("SignalList")]
		private List<AudioSignal> __SignalList;

		public const int __ID__ = -452219056;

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

		public List<AudioSignal> SignalList
		{
			get
			{
				return __SignalList;
			}
			set
			{
				__SignalList = value;
			}
		}

		public SignalClip(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((SignalClip)(this)).TimelineFrame = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((SignalClip)(this)).SignalList = (List<AudioSignal>)(new List<AudioSignal>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					AudioSignal item = (AudioSignal)((ByteBuf)(_buf)).ReadInt();
					((SignalClip)(this)).SignalList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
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
					((SignalClip)(this)).TimelineFrame = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((SignalClip)(this)).SignalList = (List<AudioSignal>)(new List<AudioSignal>(num3));
					num2 = 0;
					break;
				case 1:
				{
					AudioSignal item = (AudioSignal)((ByteBuf)(_buf)).ReadInt();
					((SignalClip)(this)).SignalList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 2;
			}
		}

		public static SignalClip DeserializeSignalClip(ByteBuf _buf)
		{
			return new SignalClip(_buf);
		}

		public override int GetTypeId()
		{
			return -452219056;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ TimelineFrame:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((SignalClip)(this)).TimelineFrame.ToString();
			array[2] = ",SignalList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<AudioSignal>)(((SignalClip)(this)).SignalList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
