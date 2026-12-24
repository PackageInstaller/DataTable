namespace cfg.scene
{
	[Serializable]
	[Name("场景分组光照和物体信息", 0)]
	public sealed class SceneLightData : BeanBase
	{
		[fsSerializeAs("sceneStateId")]
		[LubanName("sceneStateId")]
		private int __sceneStateId;

		[fsSerializeAs("sceneWeatherId")]
		[LubanName("sceneWeatherId")]
		private cfg.Cultivation.EWeatherType __sceneWeatherId;

		[fsSerializeAs("sceneLightInfoId")]
		[LubanName("sceneLightInfoId")]
		private int __sceneLightInfoId;

		[fsSerializeAs("sceneLightmapData")]
		[LubanName("sceneLightmapData")]
		private string __sceneLightmapData;

		[fsSerializeAs("sceneWeatherData")]
		[LubanName("sceneWeatherData")]
		private string __sceneWeatherData;

		[fsSerializeAs("comment")]
		[LubanName("comment")]
		private string __comment;

		public const int __ID__ = 1833837686;

		public int SceneStateId
		{
			get
			{
				return __sceneStateId;
			}
			set
			{
				__sceneStateId = value;
			}
		}

		public cfg.Cultivation.EWeatherType SceneWeatherId
		{
			get
			{
				return __sceneWeatherId;
			}
			set
			{
				__sceneWeatherId = value;
			}
		}

		public int SceneLightInfoId
		{
			get
			{
				return __sceneLightInfoId;
			}
			set
			{
				__sceneLightInfoId = value;
			}
		}

		public string SceneLightmapData
		{
			get
			{
				return __sceneLightmapData;
			}
			set
			{
				__sceneLightmapData = value;
			}
		}

		public string SceneWeatherData
		{
			get
			{
				return __sceneWeatherData;
			}
			set
			{
				__sceneWeatherData = value;
			}
		}

		public string Comment
		{
			get
			{
				return __comment;
			}
			set
			{
				__comment = value;
			}
		}

		public SceneLightData(ByteBuf _buf)
		{
			((SceneLightData)(this)).SceneStateId = (((ByteBuf)(_buf)).ReadInt());
			((SceneLightData)(this)).SceneWeatherId = (cfg.Cultivation.EWeatherType)(((ByteBuf)(_buf)).ReadInt());
			((SceneLightData)(this)).SceneLightInfoId = (((ByteBuf)(_buf)).ReadInt());
			((SceneLightData)(this)).SceneLightmapData = (string)(((ByteBuf)(_buf)).ReadString());
			((SceneLightData)(this)).SceneWeatherData = (string)(((ByteBuf)(_buf)).ReadString());
			((SceneLightData)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((SceneLightData)(this)).SceneStateId = (((ByteBuf)(_buf)).ReadInt());
			((SceneLightData)(this)).SceneWeatherId = (cfg.Cultivation.EWeatherType)(((ByteBuf)(_buf)).ReadInt());
			((SceneLightData)(this)).SceneLightInfoId = (((ByteBuf)(_buf)).ReadInt());
			((SceneLightData)(this)).SceneLightmapData = (string)(((ByteBuf)(_buf)).ReadString());
			((SceneLightData)(this)).SceneWeatherData = (string)(((ByteBuf)(_buf)).ReadString());
			((SceneLightData)(this)).Comment = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static SceneLightData DeserializeSceneLightData(ByteBuf _buf)
		{
			return new SceneLightData(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-995230071), (-1465899539));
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ SceneStateId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((SceneLightData)(this)).SceneStateId.ToString();
			array[2] = ",SceneWeatherId:";
			array[3] = ((SceneLightData)(this)).SceneWeatherId.ToString();
			array[4] = ",SceneLightInfoId:";
			array[5] = ((SceneLightData)(this)).SceneLightInfoId.ToString();
			array[6] = ",SceneLightmapData:";
			array[7] = ((SceneLightData)(this)).SceneLightmapData;
			array[8] = ",SceneWeatherData:";
			array[9] = ((SceneLightData)(this)).SceneWeatherData;
			array[10] = ",Comment:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((SceneLightData)(this)).Comment;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
