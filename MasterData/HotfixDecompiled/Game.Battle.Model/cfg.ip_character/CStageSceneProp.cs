namespace cfg.ip_character
{
	[Serializable]
	[Name("详情演出场景物", 0)]
	public sealed class CStageSceneProp : BeanBase
	{
		[fsSerializeAs("Key")]
		[LubanName("Key")]
		private string __Key;

		[fsSerializeAs("Prefab")]
		[LubanName("Prefab")]
		private string __Prefab;

		[fsSerializeAs("Controller")]
		[LubanName("Controller")]
		private string __Controller;

		public const int __ID__ = 2100222455;

		public string Key
		{
			get
			{
				return __Key;
			}
			set
			{
				__Key = value;
			}
		}

		public string Prefab
		{
			get
			{
				return __Prefab;
			}
			set
			{
				__Prefab = value;
			}
		}

		public string Controller
		{
			get
			{
				return __Controller;
			}
			set
			{
				__Controller = value;
			}
		}

		public CStageSceneProp(ByteBuf _buf)
		{
			((cfg.ip_character.CStageSceneProp)(this)).Key = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.ip_character.CStageSceneProp)(this)).Prefab = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.ip_character.CStageSceneProp)(this)).Controller = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.CStageSceneProp)(this)).Key = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.ip_character.CStageSceneProp)(this)).Prefab = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.ip_character.CStageSceneProp)(this)).Controller = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CStageSceneProp DeserializeCStageSceneProp(ByteBuf _buf)
		{
			return new CStageSceneProp(_buf);
		}

		public override int GetTypeId()
		{
			return 2100222455;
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
			array[0] = "{ Key:";
			array[1] = ((cfg.ip_character.CStageSceneProp)(this)).Key;
			array[2] = ",Prefab:";
			array[3] = ((cfg.ip_character.CStageSceneProp)(this)).Prefab;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Controller:";
			array[5] = ((cfg.ip_character.CStageSceneProp)(this)).Controller;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
