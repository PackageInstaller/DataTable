namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStoryAvatarPerformance : BeanBase
	{
		[fsSerializeAs("perform_id")]
		[LubanName("perform_id")]
		private int __perform_id;

		[fsSerializeAs("spot_id")]
		[LubanName("spot_id")]
		private int __spot_id;

		[fsSerializeAs("station_template")]
		[LubanName("station_template")]
		private string __station_template;

		[fsSerializeAs("avatar_idle")]
		[LubanName("avatar_idle")]
		private string __avatar_idle;

		public const int __ID__ = 543092791;

		public int PerformId
		{
			get
			{
				return __perform_id;
			}
			set
			{
				__perform_id = value;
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

		public string AvatarIdle
		{
			get
			{
				return __avatar_idle;
			}
			set
			{
				__avatar_idle = value;
			}
		}

		public CStoryAvatarPerformance(ByteBuf _buf)
		{
			((CStoryAvatarPerformance)(this)).PerformId = (((ByteBuf)(_buf)).ReadInt());
			((CStoryAvatarPerformance)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CStoryAvatarPerformance)(this)).StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CStoryAvatarPerformance)(this)).AvatarIdle = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CStoryAvatarPerformance)(this)).PerformId = (((ByteBuf)(_buf)).ReadInt());
			((CStoryAvatarPerformance)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CStoryAvatarPerformance)(this)).StationTemplate = (string)(((ByteBuf)(_buf)).ReadString());
			((CStoryAvatarPerformance)(this)).AvatarIdle = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CStoryAvatarPerformance DeserializeCStoryAvatarPerformance(ByteBuf _buf)
		{
			return new CStoryAvatarPerformance(_buf);
		}

		public override int GetTypeId()
		{
			return 543092791;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CStoryAvatarPerformance)(this)).SpotId_Ref = (CSpot)(((TbSpot)(_tables["MainInterface.TbSpot"] as TbSpot)).GetOrDefault((((CStoryAvatarPerformance)(this)).SpotId)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ PerformId:";
			array[1] = ((CStoryAvatarPerformance)(this)).PerformId.ToString();
			array[2] = ",SpotId:";
			array[3] = ((CStoryAvatarPerformance)(this)).SpotId.ToString();
			array[4] = ",StationTemplate:";
			array[5] = ((CStoryAvatarPerformance)(this)).StationTemplate;
			array[6] = ",AvatarIdle:";
			array[7] = ((CStoryAvatarPerformance)(this)).AvatarIdle;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
