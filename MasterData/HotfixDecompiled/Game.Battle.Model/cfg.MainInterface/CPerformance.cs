namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPerformance : BeanBase
	{
		[fsSerializeAs("performId")]
		[LubanName("performId")]
		private int __performId;

		[fsSerializeAs("spotId")]
		[LubanName("spotId")]
		private int __spotId;

		[fsSerializeAs("stationTemplate")]
		[LubanName("stationTemplate")]
		private string __stationTemplate;

		[fsSerializeAs("idle")]
		[LubanName("idle")]
		private string __idle;

		[fsSerializeAs("show1")]
		[LubanName("show1")]
		private string __show1;

		[fsSerializeAs("show2SplitFrame")]
		[LubanName("show2SplitFrame")]
		private int __show2SplitFrame;

		[fsSerializeAs("show2")]
		[LubanName("show2")]
		private string __show2;

		[fsSerializeAs("ignoreTouchBegin")]
		[LubanName("ignoreTouchBegin")]
		private int __ignoreTouchBegin;

		[fsSerializeAs("ignoreTouchEnd")]
		[LubanName("ignoreTouchEnd")]
		private int __ignoreTouchEnd;

		[fsSerializeAs("show0")]
		[LubanName("show0")]
		private string __show0;

		[fsSerializeAs("show0StationTemplate")]
		[LubanName("show0StationTemplate")]
		private string __show0StationTemplate;

		[fsSerializeAs("show0StationTemplate2")]
		[LubanName("show0StationTemplate2")]
		private string __show0StationTemplate2;

		[fsSerializeAs("show0CameraSplitFrame")]
		[LubanName("show0CameraSplitFrame")]
		private int __show0CameraSplitFrame;

		[fsSerializeAs("passBy")]
		[LubanName("passBy")]
		private string __passBy;

		[fsSerializeAs("passByCharacterId")]
		[LubanName("passByCharacterId")]
		private int __passByCharacterId;

		[fsSerializeAs("passByStationTemplate")]
		[LubanName("passByStationTemplate")]
		private string __passByStationTemplate;

		[fsSerializeAs("passByWaitTime")]
		[LubanName("passByWaitTime")]
		private int __passByWaitTime;

		[fsSerializeAs("passByRate")]
		[LubanName("passByRate")]
		private int __passByRate;

		public const int __ID__ = -1383919685;

		public int PerformId
		{
			get
			{
				return __performId;
			}
			set
			{
				__performId = value;
			}
		}

		public int SpotId
		{
			get
			{
				return __spotId;
			}
			set
			{
				__spotId = value;
			}
		}

		public CSpot SpotId_Ref { get; private set; }

		public string StationTemplate
		{
			get
			{
				return __stationTemplate;
			}
			set
			{
				__stationTemplate = value;
			}
		}

		public string Idle
		{
			get
			{
				return __idle;
			}
			set
			{
				__idle = value;
			}
		}

		public string Show1
		{
			get
			{
				return __show1;
			}
			set
			{
				__show1 = value;
			}
		}

		public int Show2SplitFrame
		{
			get
			{
				return __show2SplitFrame;
			}
			set
			{
				__show2SplitFrame = value;
			}
		}

		public string Show2
		{
			get
			{
				return __show2;
			}
			set
			{
				__show2 = value;
			}
		}

		public int IgnoreTouchBegin
		{
			get
			{
				return __ignoreTouchBegin;
			}
			set
			{
				__ignoreTouchBegin = value;
			}
		}

		public int IgnoreTouchEnd
		{
			get
			{
				return __ignoreTouchEnd;
			}
			set
			{
				__ignoreTouchEnd = value;
			}
		}

		public string Show0
		{
			get
			{
				return __show0;
			}
			set
			{
				__show0 = value;
			}
		}

		public string Show0StationTemplate
		{
			get
			{
				return __show0StationTemplate;
			}
			set
			{
				__show0StationTemplate = value;
			}
		}

		public string Show0StationTemplate2
		{
			get
			{
				return __show0StationTemplate2;
			}
			set
			{
				__show0StationTemplate2 = value;
			}
		}

		public int Show0CameraSplitFrame
		{
			get
			{
				return __show0CameraSplitFrame;
			}
			set
			{
				__show0CameraSplitFrame = value;
			}
		}

		public string PassBy
		{
			get
			{
				return __passBy;
			}
			set
			{
				__passBy = value;
			}
		}

		public int PassByCharacterId
		{
			get
			{
				return __passByCharacterId;
			}
			set
			{
				__passByCharacterId = value;
			}
		}

		public cfg.unit.CUnit PassByCharacterId_Ref { get; private set; }

		public string PassByStationTemplate
		{
			get
			{
				return __passByStationTemplate;
			}
			set
			{
				__passByStationTemplate = value;
			}
		}

		public int PassByWaitTime
		{
			get
			{
				return __passByWaitTime;
			}
			set
			{
				__passByWaitTime = value;
			}
		}

		public int PassByRate
		{
			get
			{
				return __passByRate;
			}
			set
			{
				__passByRate = value;
			}
		}

		public CPerformance(ByteBuf _buf)
		{
			((CPerformance)(this)).PerformId = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Idle = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show2SplitFrame = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).Show2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).IgnoreTouchBegin = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).IgnoreTouchEnd = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).Show0 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show0StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show0StationTemplate2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show0CameraSplitFrame = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).PassBy = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).PassByCharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).PassByStationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).PassByWaitTime = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).PassByRate = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CPerformance)(this)).PerformId = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Idle = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show2SplitFrame = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).Show2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).IgnoreTouchBegin = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).IgnoreTouchEnd = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).Show0 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show0StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show0StationTemplate2 = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).Show0CameraSplitFrame = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).PassBy = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).PassByCharacterId = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).PassByStationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CPerformance)(this)).PassByWaitTime = (((ByteBuf)(_buf)).ReadInt());
			((CPerformance)(this)).PassByRate = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CPerformance DeserializeCPerformance(ByteBuf _buf)
		{
			return new CPerformance(_buf);
		}

		public override int GetTypeId()
		{
			return -1383919685;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CPerformance)(this)).SpotId_Ref = (CSpot)(((TbSpot)(_tables["MainInterface.TbSpot"] as TbSpot)).GetOrDefault((((CPerformance)(this)).SpotId)));
			((CPerformance)(this)).PassByCharacterId_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CPerformance)(this)).PassByCharacterId)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[37];
			array[0] = "{ PerformId:";
			array[1] = ((CPerformance)(this)).PerformId.ToString();
			array[2] = ",SpotId:";
			array[3] = ((CPerformance)(this)).SpotId.ToString();
			array[4] = ",StationTemplate:";
			array[5] = ((CPerformance)(this)).StationTemplate;
			array[6] = ",Idle:";
			array[7] = ((CPerformance)(this)).Idle;
			array[8] = ",Show1:";
			array[9] = ((CPerformance)(this)).Show1;
			array[ExprUtility.Add((-201418147), (201418157))] = ",Show2SplitFrame:";
			array[11] = ((CPerformance)(this)).Show2SplitFrame.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Show2:";
			array[13] = ((CPerformance)(this)).Show2;
			array[14] = ",IgnoreTouchBegin:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CPerformance)(this)).IgnoreTouchBegin.ToString();
			array[16] = ",IgnoreTouchEnd:";
			array[17] = ((CPerformance)(this)).IgnoreTouchEnd.ToString();
			array[18] = ",Show0:";
			array[19] = ((CPerformance)(this)).Show0;
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",Show0StationTemplate:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CPerformance)(this)).Show0StationTemplate;
			array[22] = ",Show0StationTemplate2:";
			array[23] = ((CPerformance)(this)).Show0StationTemplate2;
			array[24] = ",Show0CameraSplitFrame:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((CPerformance)(this)).Show0CameraSplitFrame.ToString();
			array[26] = ",PassBy:";
			array[0x663CB294 ^ 1715253903] = ((CPerformance)(this)).PassBy;
			array[28] = ",PassByCharacterId:";
			array[29] = ((CPerformance)(this)).PassByCharacterId.ToString();
			array[0x23965891 ^ 597055631] = ",PassByStationTemplate:";
			array[ExprUtility.Add((-883016648), (883016679))] = ((CPerformance)(this)).PassByStationTemplate;
			array[32] = ",PassByWaitTime:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = ((CPerformance)(this)).PassByWaitTime.ToString();
			array[34] = ",PassByRate:";
			array[35] = ((CPerformance)(this)).PassByRate.ToString();
			array[36] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
