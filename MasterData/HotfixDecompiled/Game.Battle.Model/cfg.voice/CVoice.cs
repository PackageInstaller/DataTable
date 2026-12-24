namespace cfg.voice
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVoice : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private string __id;

		[fsSerializeAs("event")]
		[LubanName("event")]
		private string __event;

		[fsSerializeAs("bank")]
		[LubanName("bank")]
		private string __bank;

		[fsSerializeAs("event_type")]
		[LubanName("event_type")]
		private EVoiceType __event_type;

		[fsSerializeAs("follow_type")]
		[LubanName("follow_type")]
		private EVoiceFollowType __follow_type;

		[fsSerializeAs("stop_fade_time")]
		[LubanName("stop_fade_time")]
		private int __stop_fade_time;

		[fsSerializeAs("stop_fade_curve")]
		[LubanName("stop_fade_curve")]
		private int __stop_fade_curve;

		[fsSerializeAs("play_cd")]
		[LubanName("play_cd")]
		private int __play_cd;

		public const int __ID__ = -1742992661;

		public string Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Event
		{
			get
			{
				return __event;
			}
			set
			{
				__event = value;
			}
		}

		public string Bank
		{
			get
			{
				return __bank;
			}
			set
			{
				__bank = value;
			}
		}

		public EVoiceType EventType
		{
			get
			{
				return __event_type;
			}
			set
			{
				__event_type = value;
			}
		}

		public EVoiceFollowType FollowType
		{
			get
			{
				return __follow_type;
			}
			set
			{
				__follow_type = value;
			}
		}

		public int StopFadeTime
		{
			get
			{
				return __stop_fade_time;
			}
			set
			{
				__stop_fade_time = value;
			}
		}

		public int StopFadeCurve
		{
			get
			{
				return __stop_fade_curve;
			}
			set
			{
				__stop_fade_curve = value;
			}
		}

		public int PlayCd
		{
			get
			{
				return __play_cd;
			}
			set
			{
				__play_cd = value;
			}
		}

		public CVoice(ByteBuf _buf)
		{
			((CVoice)(this)).Id = (string)(((ByteBuf)(_buf)).ReadString());
			((CVoice)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((CVoice)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((CVoice)(this)).EventType = (EVoiceType)(((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).FollowType = (EVoiceFollowType)(((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).PlayCd = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CVoice)(this)).Id = (string)(((ByteBuf)(_buf)).ReadString());
			((CVoice)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((CVoice)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((CVoice)(this)).EventType = (EVoiceType)(((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).FollowType = (EVoiceFollowType)(((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((CVoice)(this)).PlayCd = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CVoice DeserializeCVoice(ByteBuf _buf)
		{
			return new CVoice(_buf);
		}

		public override int GetTypeId()
		{
			return -1742992661;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CVoice)(this)).Id;
			array[2] = ",Event:";
			array[3] = ((CVoice)(this)).Event;
			array[4] = ",Bank:";
			array[5] = ((CVoice)(this)).Bank;
			array[6] = ",EventType:";
			array[7] = ((CVoice)(this)).EventType.ToString();
			array[8] = ",FollowType:";
			array[9] = ((CVoice)(this)).FollowType.ToString();
			array[10] = ",StopFadeTime:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CVoice)(this)).StopFadeTime.ToString();
			array[12] = ",StopFadeCurve:";
			array[13] = ((CVoice)(this)).StopFadeCurve.ToString();
			array[14] = ",PlayCd:";
			array[0x7FE0CA88 ^ 2145438343] = ((CVoice)(this)).PlayCd.ToString();
			array[16] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
