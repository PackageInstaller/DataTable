namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSceneTimePeriod : BeanBase
	{
		[fsSerializeAs("moment")]
		[LubanName("moment")]
		private cfg.Cultivation.EScheduleMomentType __moment;

		[fsSerializeAs("scene_id")]
		[LubanName("scene_id")]
		private int __scene_id;

		[fsSerializeAs("state_id")]
		[LubanName("state_id")]
		private int __state_id;

		public const int __ID__ = -1676763483;

		public cfg.Cultivation.EScheduleMomentType Moment
		{
			get
			{
				return __moment;
			}
			set
			{
				__moment = value;
			}
		}

		public int SceneId
		{
			get
			{
				return __scene_id;
			}
			set
			{
				__scene_id = value;
			}
		}

		public int StateId
		{
			get
			{
				return __state_id;
			}
			set
			{
				__state_id = value;
			}
		}

		public CSceneTimePeriod(ByteBuf _buf)
		{
			((cfg.MainInterface.CSceneTimePeriod)(this)).Moment = (cfg.Cultivation.EScheduleMomentType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MainInterface.CSceneTimePeriod)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MainInterface.CSceneTimePeriod)(this)).StateId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.MainInterface.CSceneTimePeriod)(this)).Moment = (cfg.Cultivation.EScheduleMomentType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MainInterface.CSceneTimePeriod)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MainInterface.CSceneTimePeriod)(this)).StateId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CSceneTimePeriod DeserializeCSceneTimePeriod(ByteBuf _buf)
		{
			return new CSceneTimePeriod(_buf);
		}

		public override int GetTypeId()
		{
			return -1676763483;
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
			array[0] = "{ Moment:";
			array[1] = ((cfg.MainInterface.CSceneTimePeriod)(this)).Moment.ToString();
			array[2] = ",SceneId:";
			array[3] = ((cfg.MainInterface.CSceneTimePeriod)(this)).SceneId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",StateId:";
			array[5] = ((cfg.MainInterface.CSceneTimePeriod)(this)).StateId.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
