namespace cfg.sound
{
	[Serializable]
	public sealed class Sound : BeanBase
	{
		[fsSerializeAs("event")]
		[LubanName("event")]
		private string __event;

		[fsSerializeAs("bank")]
		[LubanName("bank")]
		private string __bank;

		[fsSerializeAs("event_type")]
		[LubanName("event_type")]
		private ESoundType __event_type;

		[fsSerializeAs("follow_type")]
		[LubanName("follow_type")]
		private ESoundFollowType __follow_type;

		[fsSerializeAs("stop_fade_time")]
		[LubanName("stop_fade_time")]
		private int __stop_fade_time;

		[fsSerializeAs("stop_fade_curve")]
		[LubanName("stop_fade_curve")]
		private int __stop_fade_curve;

		[fsSerializeAs("play_cd")]
		[LubanName("play_cd")]
		private int __play_cd;

		public const int __ID__ = 835733328;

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

		public ESoundType EventType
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

		public ESoundFollowType FollowType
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

		public Sound(ByteBuf _buf)
		{
			((Sound)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((Sound)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((Sound)(this)).EventType = (cfg.sound.ESoundType)(((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).FollowType = (cfg.sound.ESoundFollowType)(((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).PlayCd = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((Sound)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((Sound)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((Sound)(this)).EventType = (cfg.sound.ESoundType)(((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).FollowType = (cfg.sound.ESoundFollowType)(((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((Sound)(this)).PlayCd = (((ByteBuf)(_buf)).ReadInt());
		}

		public static Sound DeserializeSound(ByteBuf _buf)
		{
			return new Sound(_buf);
		}

		public override int GetTypeId()
		{
			return 835733328;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ Event:";
			array[1] = ((Sound)(this)).Event;
			array[2] = ",Bank:";
			array[3] = ((Sound)(this)).Bank;
			array[4] = ",EventType:";
			array[5] = ((Sound)(this)).EventType.ToString();
			array[6] = ",FollowType:";
			array[7] = ((Sound)(this)).FollowType.ToString();
			array[8] = ",StopFadeTime:";
			array[9] = ((Sound)(this)).StopFadeTime.ToString();
			array[10] = ",StopFadeCurve:";
			array[11] = ((Sound)(this)).StopFadeCurve.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",PlayCd:";
			array[13] = ((Sound)(this)).PlayCd.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
