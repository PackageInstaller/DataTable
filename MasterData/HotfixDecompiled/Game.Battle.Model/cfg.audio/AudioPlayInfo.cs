namespace cfg.audio
{
	[Serializable]
	public sealed class AudioPlayInfo : BeanBase
	{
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

		[fsSerializeAs("StateGroupCheck")]
		[LubanName("StateGroupCheck")]
		private bool __StateGroupCheck;

		[fsSerializeAs("StateGroupEvent")]
		[LubanName("StateGroupEvent")]
		private string __StateGroupEvent;

		public const int __ID__ = -2083583040;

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

		public bool StateGroupCheck
		{
			get
			{
				return __StateGroupCheck;
			}
			set
			{
				__StateGroupCheck = value;
			}
		}

		public string StateGroupEvent
		{
			get
			{
				return __StateGroupEvent;
			}
			set
			{
				__StateGroupEvent = value;
			}
		}

		public AudioPlayInfo(ByteBuf _buf)
		{
			((AudioPlayInfo)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).StateGroupName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).StateName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).StateGroupCheck = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((AudioPlayInfo)(this)).StateGroupEvent = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((AudioPlayInfo)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).EventName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).StateGroupName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).StateName = (string)(((ByteBuf)(_buf)).ReadString());
			((AudioPlayInfo)(this)).StateGroupCheck = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((AudioPlayInfo)(this)).StateGroupEvent = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static AudioPlayInfo DeserializeAudioPlayInfo(ByteBuf _buf)
		{
			return new AudioPlayInfo(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1498068835), (713315421));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ BankName:";
			array[1] = ((AudioPlayInfo)(this)).BankName;
			array[2] = ",EventName:";
			array[3] = ((AudioPlayInfo)(this)).EventName;
			array[4] = ",StateGroupName:";
			array[5] = ((AudioPlayInfo)(this)).StateGroupName;
			array[6] = ",StateName:";
			array[7] = ((AudioPlayInfo)(this)).StateName;
			array[8] = ",StateGroupCheck:";
			array[9] = ((AudioPlayInfo)(this)).StateGroupCheck.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",StateGroupEvent:";
			array[11] = ((AudioPlayInfo)(this)).StateGroupEvent;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((AudioPlayInfo)(this)).BankName.ToString();
		}
	}
}
