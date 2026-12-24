namespace cfg.music
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMusic : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("event")]
		[LubanName("event")]
		private string __event;

		[fsSerializeAs("bank")]
		[LubanName("bank")]
		private string __bank;

		[fsSerializeAs("event_type")]
		[LubanName("event_type")]
		private EMusicType __event_type;

		[fsSerializeAs("follow_type")]
		[LubanName("follow_type")]
		private EMusicFollowType __follow_type;

		[fsSerializeAs("stop_fade_time")]
		[LubanName("stop_fade_time")]
		private int __stop_fade_time;

		[fsSerializeAs("stop_fade_curve")]
		[LubanName("stop_fade_curve")]
		private int __stop_fade_curve;

		[fsSerializeAs("play_cd")]
		[LubanName("play_cd")]
		private int __play_cd;

		public const int __ID__ = 74720139;

		public int Id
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

		public EMusicType EventType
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

		public EMusicFollowType FollowType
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

		public CMusic(ByteBuf _buf)
		{
			((CMusic)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((CMusic)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((CMusic)(this)).EventType = (EMusicType)(((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).FollowType = (EMusicFollowType)(((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).PlayCd = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CMusic)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((CMusic)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((CMusic)(this)).EventType = (EMusicType)(((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).FollowType = (EMusicFollowType)(((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((CMusic)(this)).PlayCd = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CMusic DeserializeCMusic(ByteBuf _buf)
		{
			return new CMusic(_buf);
		}

		public override int GetTypeId()
		{
			return 74720139;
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
			array[1] = ((CMusic)(this)).Id.ToString();
			array[2] = ",Event:";
			array[3] = ((CMusic)(this)).Event;
			array[4] = ",Bank:";
			array[5] = ((CMusic)(this)).Bank;
			array[6] = ",EventType:";
			array[7] = ((CMusic)(this)).EventType.ToString();
			array[8] = ",FollowType:";
			array[9] = ((CMusic)(this)).FollowType.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",StopFadeTime:";
			array[11] = ((CMusic)(this)).StopFadeTime.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",StopFadeCurve:";
			array[13] = ((CMusic)(this)).StopFadeCurve.ToString();
			array[14] = ",PlayCd:";
			array[0x7FE0CA88 ^ 2145438343] = ((CMusic)(this)).PlayCd.ToString();
			array[16] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
