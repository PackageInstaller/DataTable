namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CLobbyLivePerformance : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private cfg.ip_character.IPCharacterEnum __id;

		[fsSerializeAs("spot_id")]
		[LubanName("spot_id")]
		private int __spot_id;

		[fsSerializeAs("station_template")]
		[LubanName("station_template")]
		private string __station_template;

		[fsSerializeAs("live_idle")]
		[LubanName("live_idle")]
		private string __live_idle;

		public const int __ID__ = -966083133;

		public cfg.ip_character.IPCharacterEnum Id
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

		public int SpotId
		{
			get
			{
				return __spot_id;
			}
			set
			{
				__spot_id = value;
			}
		}

		public CSpot SpotId_Ref { get; private set; }

		public string StationTemplate
		{
			get
			{
				return __station_template;
			}
			set
			{
				__station_template = value;
			}
		}

		public string LiveIdle
		{
			get
			{
				return __live_idle;
			}
			set
			{
				__live_idle = value;
			}
		}

		public CLobbyLivePerformance(ByteBuf _buf)
		{
			((CLobbyLivePerformance)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CLobbyLivePerformance)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CLobbyLivePerformance)(this)).StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CLobbyLivePerformance)(this)).LiveIdle = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CLobbyLivePerformance)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CLobbyLivePerformance)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CLobbyLivePerformance)(this)).StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CLobbyLivePerformance)(this)).LiveIdle = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CLobbyLivePerformance DeserializeCLobbyLivePerformance(ByteBuf _buf)
		{
			return new CLobbyLivePerformance(_buf);
		}

		public override int GetTypeId()
		{
			return -966083133;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CLobbyLivePerformance)(this)).SpotId_Ref = (CSpot)(((TbSpot)(_tables["MainInterface.TbSpot"] as TbSpot)).GetOrDefault((((CLobbyLivePerformance)(this)).SpotId)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((CLobbyLivePerformance)(this)).Id.ToString();
			array[2] = ",SpotId:";
			array[3] = ((CLobbyLivePerformance)(this)).SpotId.ToString();
			array[4] = ",StationTemplate:";
			array[5] = ((CLobbyLivePerformance)(this)).StationTemplate;
			array[6] = ",LiveIdle:";
			array[7] = ((CLobbyLivePerformance)(this)).LiveIdle;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
