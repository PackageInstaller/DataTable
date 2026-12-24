namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStoryAudioSignal : BeanBase
	{
		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private cfg.Cultivation.EScheduleStageType __Name;

		[fsSerializeAs("State")]
		[LubanName("State")]
		private SignalStateType __State;

		[fsSerializeAs("AudioSignal")]
		[LubanName("AudioSignal")]
		private AudioSignal __AudioSignal;

		public const int __ID__ = 1072612404;

		public cfg.Cultivation.EScheduleStageType Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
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

		public CStoryAudioSignal(ByteBuf _buf)
		{
			((CStoryAudioSignal)(this)).Name = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
			((CStoryAudioSignal)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
			((CStoryAudioSignal)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CStoryAudioSignal)(this)).Name = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
			((CStoryAudioSignal)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
			((CStoryAudioSignal)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CStoryAudioSignal DeserializeCStoryAudioSignal(ByteBuf _buf)
		{
			return new CStoryAudioSignal(_buf);
		}

		public override int GetTypeId()
		{
			return 1072612404;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Name:";
			array[1] = ((CStoryAudioSignal)(this)).Name.ToString();
			array[2] = ",State:";
			array[3] = ((CStoryAudioSignal)(this)).State.ToString();
			array[4] = ",AudioSignal:";
			array[5] = ((CStoryAudioSignal)(this)).AudioSignal.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CStoryAudioSignal)(this)).Name.ToString();
		}
	}
}
