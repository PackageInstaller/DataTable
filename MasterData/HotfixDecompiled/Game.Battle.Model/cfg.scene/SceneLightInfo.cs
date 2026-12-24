namespace cfg.scene
{
	[Serializable]
	[Name("场景光照和物体信息", 0)]
	public sealed class SceneLightInfo : BeanBase
	{
		[fsSerializeAs("sceneId")]
		[LubanName("sceneId")]
		private int __sceneId;

		[fsSerializeAs("sceneLightDataList")]
		[LubanName("sceneLightDataList")]
		private SceneLightData[] __sceneLightDataList;

		public const int __ID__ = 1833998714;

		public int SceneId
		{
			get
			{
				return __sceneId;
			}
			set
			{
				__sceneId = value;
			}
		}

		public CBasesScene SceneId_Ref { get; private set; }

		public SceneLightData[] SceneLightDataList
		{
			get
			{
				return __sceneLightDataList;
			}
			set
			{
				__sceneLightDataList = value;
			}
		}

		public SceneLightInfo(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					SceneLightData sceneLightData = SceneLightData.DeserializeSceneLightData((ByteBuf)(_buf));
					((SceneLightInfo)(this)).SceneLightDataList[num3] = sceneLightData;
					num3 += 1;
					break;
				}
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((SceneLightInfo)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((SceneLightInfo)(this)).SceneLightDataList = (new SceneLightData[num2]);
					num3 = 0;
					break;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1553_default;
			__obf_state_1553_1:
				{
					SceneLightData sceneLightData = SceneLightData.DeserializeSceneLightData((ByteBuf)(_buf));
					((SceneLightInfo)(this)).SceneLightDataList[num2] = sceneLightData;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a7;
				}
			__obf_state_1553_default:
				((SceneLightInfo)(this)).SceneId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((SceneLightInfo)(this)).SceneLightDataList = (new SceneLightData[num3]);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a7;
			__obf_state_1553_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1553_1;
				}
			IL_00a7:
				goto __obf_state_1553_0;


		}

		public static SceneLightInfo DeserializeSceneLightInfo(ByteBuf _buf)
		{
			return new SceneLightInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 757075757 ^ 0x40709657;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 5;
			SceneLightData[] array = default;
			int num2 = default;
			SceneLightData sceneLightData = default;
			while (true)
			{
				switch (num)
				{
				default:
					((SceneLightInfo)(this)).SceneId_Ref = (CBasesScene)(((TbScene)(_tables["scene.TbScene"] as TbScene)).GetOrDefault((((SceneLightInfo)(this)).SceneId)));
					array = ((SceneLightInfo)(this)).SceneLightDataList;
					num2 = 0;
					goto IL_00b0;
				case 0:
				{
					SceneLightData obj = array[num2];
					if (obj == null)
					{
						sceneLightData = obj;
						num = 1;
					}
					else
					{
						sceneLightData = obj;
						num = 3;
					}
					break;
				}
				case 2:
					if (num2 < array.Length)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					num = 4;
					break;
				case 3:
					((SceneLightData)(sceneLightData)).Resolve((Dictionary<string, object>)(_tables));
					goto case 1;
				case 4:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00b0;
					}
					IL_00b0:
					num = 2;
					break;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 5;
			SceneLightData[] array = default;
			int num2 = default;
			SceneLightData sceneLightData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					SceneLightData obj = array[num2];
					if (obj == null)
					{
						sceneLightData = obj;
						num = 2;
					}
					else
					{
						sceneLightData = obj;
						num = 3;
					}
					continue;
				}
				case 1:
					if (num2 < array.Length)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					num = 4;
					continue;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 3:
					((SceneLightData)(sceneLightData)).TranslateText((Func<string, string, string>)(translator));
					goto case 2;
				default:
					array = ((SceneLightInfo)(this)).SceneLightDataList;
					num2 = 0;
					break;
				}
				num = 1;
			}
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ SceneId:";
			array[1] = ((SceneLightInfo)(this)).SceneId.ToString();
			array[2] = ",SceneLightDataList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<SceneLightData>)(((SceneLightInfo)(this)).SceneLightDataList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
