namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStoryAudioSignalTrigger : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("ESignal")]
		[LubanName("ESignal")]
		private AudioSignal __ESignal;

		public const int __ID__ = 1014351588;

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

		public AudioSignal ESignal
		{
			get
			{
				return __ESignal;
			}
			set
			{
				__ESignal = value;
			}
		}

		public CStoryAudioSignalTrigger(ByteBuf _buf)
		{
			((CStoryAudioSignalTrigger)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((CStoryAudioSignalTrigger)(this)).ESignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CStoryAudioSignalTrigger)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
			((CStoryAudioSignalTrigger)(this)).ESignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CStoryAudioSignalTrigger DeserializeCStoryAudioSignalTrigger(ByteBuf _buf)
		{
			return new CStoryAudioSignalTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return 0x5E173827 ^ 1650654915;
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
			array[0] = "{ StoryID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CStoryAudioSignalTrigger)(this)).StoryID.ToString();
			array[2] = ",ESignal:";
			array[3] = ((CStoryAudioSignalTrigger)(this)).ESignal.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
