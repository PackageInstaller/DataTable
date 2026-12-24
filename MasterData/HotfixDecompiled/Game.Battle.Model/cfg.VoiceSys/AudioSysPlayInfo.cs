namespace cfg.VoiceSys
{
	[Serializable]
	public sealed class AudioSysPlayInfo : BeanBase
	{
		[fsSerializeAs("AudioSignalDelay")]
		[LubanName("AudioSignalDelay")]
		private int __AudioSignalDelay;

		[fsSerializeAs("BankName")]
		[LubanName("BankName")]
		private string __BankName;

		[fsSerializeAs("EventName")]
		[LubanName("EventName")]
		private string __EventName;

		[fsSerializeAs("StateGroupName")]
		[LubanName("StateGroupName")]
		private string __StateGroupName;

		[fsSerializeAs("StateName")]
		[LubanName("StateName")]
		private string __StateName;

		[fsSerializeAs("StopFadeTime")]
		[LubanName("StopFadeTime")]
		private int __StopFadeTime;

		[fsSerializeAs("StopFadeCurve")]
		[LubanName("StopFadeCurve")]
		private int __StopFadeCurve;

		[fsSerializeAs("TextID")]
		[LubanName("TextID")]
		private int __TextID;

		[fsSerializeAs("GroupID")]
		[LubanName("GroupID")]
		private int __GroupID;

		[fsSerializeAs("Interval")]
		[LubanName("Interval")]
		private int __Interval;

		public const int __ID__ = -1149157492;

		public int AudioSignalDelay
		{
			get
			{
				return __AudioSignalDelay;
			}
			set
			{
				__AudioSignalDelay = value;
			}
		}

		public string BankName
		{
			get
			{
				return __BankName;
			}
			set
			{
				__BankName = value;
			}
		}

		public string EventName
		{
			get
			{
				return __EventName;
			}
			set
			{
				__EventName = value;
			}
		}

		public string StateGroupName
		{
			get
			{
				return __StateGroupName;
			}
			set
			{
				__StateGroupName = value;
			}
		}

		public string StateName
		{
			get
			{
				return __StateName;
			}
			set
			{
				__StateName = value;
			}
		}

		public int StopFadeTime
		{
			get
			{
				return __StopFadeTime;
			}
			set
			{
				__StopFadeTime = value;
			}
		}

		public int StopFadeCurve
		{
			get
			{
				return __StopFadeCurve;
			}
			set
			{
				__StopFadeCurve = value;
			}
		}

		public int TextID
		{
			get
			{
				return __TextID;
			}
			set
			{
				__TextID = value;
			}
		}

		public int GroupID
		{
			get
			{
				return __GroupID;
			}
			set
			{
				__GroupID = value;
			}
		}

		public int Interval
		{
			get
			{
				return __Interval;
			}
			set
			{
				__Interval = value;
			}
		}

		public AudioSysPlayInfo(ByteBuf _buf)
		{
			((AudioSysPlayInfo)(this)).AudioSignalDelay = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).StateGroupName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).StateName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).Interval = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((AudioSysPlayInfo)(this)).AudioSignalDelay = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).StateGroupName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).StateName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioSysPlayInfo)(this)).StopFadeTime = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).StopFadeCurve = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
			((AudioSysPlayInfo)(this)).Interval = (((ByteBuf)(_buf)).ReadInt());
		}

		public static AudioSysPlayInfo DeserializeAudioSysPlayInfo(ByteBuf _buf)
		{
			return new AudioSysPlayInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -1149157492;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-225272162), (225272183))];
			array[0] = "{ AudioSignalDelay:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((AudioSysPlayInfo)(this)).AudioSignalDelay.ToString();
			array[2] = ",BankName:";
			array[3] = ((AudioSysPlayInfo)(this)).BankName;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",EventName:";
			array[5] = ((AudioSysPlayInfo)(this)).EventName;
			array[6] = ",StateGroupName:";
			array[7] = ((AudioSysPlayInfo)(this)).StateGroupName;
			array[8] = ",StateName:";
			array[9] = ((AudioSysPlayInfo)(this)).StateName;
			array[10] = ",StopFadeTime:";
			array[11] = ((AudioSysPlayInfo)(this)).StopFadeTime.ToString();
			array[12] = ",StopFadeCurve:";
			array[13] = ((AudioSysPlayInfo)(this)).StopFadeCurve.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",TextID:";
			array[0x7FE0CA88 ^ 2145438343] = ((AudioSysPlayInfo)(this)).TextID.ToString();
			array[16] = ",GroupID:";
			array[17] = ((AudioSysPlayInfo)(this)).GroupID.ToString();
			array[18] = ",Interval:";
			array[19] = ((AudioSysPlayInfo)(this)).Interval.ToString();
			array[20] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((AudioSysPlayInfo)(this)).BankName.ToString();
		}
	}
}
