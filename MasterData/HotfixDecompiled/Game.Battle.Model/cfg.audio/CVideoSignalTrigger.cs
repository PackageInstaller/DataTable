namespace cfg.audio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVideoSignalTrigger : BeanBase
	{
		[fsSerializeAs("VideoURL")]
		[LubanName("VideoURL")]
		private string __VideoURL;

		[fsSerializeAs("ESignal")]
		[LubanName("ESignal")]
		private AudioSignal __ESignal;

		public const int __ID__ = 1937955008;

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

		public CVideoSignalTrigger(ByteBuf _buf)
		{
			((CVideoSignalTrigger)(this)).VideoURL = (string)(((ByteBuf)(_buf)).ReadString());
			((CVideoSignalTrigger)(this)).ESignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CVideoSignalTrigger)(this)).VideoURL = (string)(((ByteBuf)(_buf)).ReadString());
			((CVideoSignalTrigger)(this)).ESignal = (AudioSignal)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CVideoSignalTrigger DeserializeCVideoSignalTrigger(ByteBuf _buf)
		{
			return new CVideoSignalTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return 1937955008;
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
			array[0] = "{ VideoURL:";
			array[1] = ((CVideoSignalTrigger)(this)).VideoURL;
			array[2] = ",ESignal:";
			array[3] = ((CVideoSignalTrigger)(this)).ESignal.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
