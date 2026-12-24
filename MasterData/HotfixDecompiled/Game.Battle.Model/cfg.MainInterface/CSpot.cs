namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSpot : BeanBase
	{
		[fsSerializeAs("spot_id")]
		[LubanName("spot_id")]
		private int __spot_id;

		[fsSerializeAs("scene_id")]
		[LubanName("scene_id")]
		private int __scene_id;

		[fsSerializeAs("specific_spot_id")]
		[LubanName("specific_spot_id")]
		private int __specific_spot_id;

		public const int __ID__ = 1367052247;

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

		public int SpecificSpotId
		{
			get
			{
				return __specific_spot_id;
			}
			set
			{
				__specific_spot_id = value;
			}
		}

		public CSpot(ByteBuf _buf)
		{
			((CSpot)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CSpot)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
			((CSpot)(this)).SpecificSpotId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSpot)(this)).SpotId = (((ByteBuf)(_buf)).ReadInt());
			((CSpot)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
			((CSpot)(this)).SpecificSpotId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CSpot DeserializeCSpot(ByteBuf _buf)
		{
			return new CSpot(_buf);
		}

		public override int GetTypeId()
		{
			return 1367052247;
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
			array[0] = "{ SpotId:";
			array[1] = ((CSpot)(this)).SpotId.ToString();
			array[2] = ",SceneId:";
			array[3] = ((CSpot)(this)).SceneId.ToString();
			array[4] = ",SpecificSpotId:";
			array[5] = ((CSpot)(this)).SpecificSpotId.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
