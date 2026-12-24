namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCommonAudioSignal : BeanBase
	{
		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private CommonState __Name;

		[fsSerializeAs("State")]
		[LubanName("State")]
		private SignalStateType __State;

		[fsSerializeAs("AudioSignal")]
		[LubanName("AudioSignal")]
		private AudioSignal __AudioSignal;

		public const int __ID__ = -2129747384;

		public CommonState Name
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

		public CCommonAudioSignal(ByteBuf _buf)
		{
			((CCommonAudioSignal)(this)).Name = (CommonState)(((ByteBuf)(_buf)).ReadInt());
			((CCommonAudioSignal)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
			((CCommonAudioSignal)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCommonAudioSignal)(this)).Name = (CommonState)(((ByteBuf)(_buf)).ReadInt());
			((CCommonAudioSignal)(this)).State = (SignalStateType)(((ByteBuf)(_buf)).ReadInt());
			((CCommonAudioSignal)(this)).AudioSignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CCommonAudioSignal DeserializeCCommonAudioSignal(ByteBuf _buf)
		{
			return new CCommonAudioSignal(_buf);
		}

		public override int GetTypeId()
		{
			return -2129747384;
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
			array[1] = ((CCommonAudioSignal)(this)).Name.ToString();
			array[2] = ",State:";
			array[3] = ((CCommonAudioSignal)(this)).State.ToString();
			array[4] = ",AudioSignal:";
			array[5] = ((CCommonAudioSignal)(this)).AudioSignal.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CCommonAudioSignal)(this)).Name.ToString();
		}
	}
}
