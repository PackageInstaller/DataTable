namespace VGame.ModelView.UniScript.Timeline
{
	[Game.Base.UniScript.CanvasCore.Design.Name("PointLight Timeline Track", 0)]
	[ViewScript]
	[ExecuteInEdit]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class PointLightTimelineTrack : PooledLightTimelineTrack, IfsSerializationCallbackReceiver, IMemoryPackable<PointLightTimelineTrack>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PointLightTimelineTrackFormatter : MemoryPackFormatter<PointLightTimelineTrack>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PointLightTimelineTrack value)
			{
				PointLightTimelineTrack.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PointLightTimelineTrack value)
			{
				PointLightTimelineTrack.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("InitDataConfig")]
		[MemoryPackOrder(0)]
		[ResourceMapping(EResourceMappingType.Asset, 0)]
		public string InitDataConfig;

		[fsSerializeAs("bKeepLightOnExit")]
		[MemoryPackOrder(1)]
		public bool bKeepLightOnExit;

		public static string PointLightPrefabPath;

		private GameObject _pointLightGo;

		public PointLightInitData InitData
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(InitDataConfig))
						{
							return null;
						}
						break;
					case 1:
						return AssetCache.GetCachedAssetAutoLoad<PointLightInitData>((string)(InitDataConfig));
					}
					num = 1;
				}
			}
		}

		[HideInInspector]
		public GameObject PointLightGo
		{
			get
			{
				return _pointLightGo;
			}
			private set
			{
				_pointLightGo = value;
			}
		}

		[HideInInspector]
		public Light PointLight { get; private set; }

		protected override GameObject CreateLightGo(GameObject actorGo)
		{
			int num = 3;
			PointLightTimelineTrack pointLightTimelineTrack3 = default;
			object obj2 = default;
			LightGOCollectorComponent lightGOCollectorComponent2 = default;
			PointLightTimelineTrack pointLightTimelineTrack = default;
			while (true)
			{
				PointLightTimelineTrack pointLightTimelineTrack2;
				object obj;
				switch (num)
				{
				case 6:
					num = ((!(UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo) == (UnityEngine.Object)(null)) ? 10 : 8);
					break;
				case 0:
					((PointLightTimelineTrack)(pointLightTimelineTrack3)).PointLightGo = (GameObject)(obj2);
					if ((UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_017d;
				case 1:
				{
					LightGOCollectorComponent lightGOCollectorComponent = ((PooledLightTimelineTrack)(this)).GetLightCollector();
					if (lightGOCollectorComponent == null)
					{
						lightGOCollectorComponent2 = lightGOCollectorComponent;
						pointLightTimelineTrack = this;
						num = 5;
					}
					else
					{
						lightGOCollectorComponent2 = lightGOCollectorComponent;
						pointLightTimelineTrack = this;
						num = 9;
					}
					break;
				}
				case 8:
					Log.Warning((string)("[PointLightTimelineTrack] PointLightGo is null, cannot create point light"));
					return null;
				case 2:
					((PointLightTimelineTrack)(this)).PointLightGo = (GameObject)(UnityEngine.Object.Instantiate((GameObject)(ResManager.LoadPrefab((string)(PointLightPrefabPath)))));
					goto IL_017d;
				case 11:
					((PointLightTimelineTrack)(this)).PointLightGo = (GameObject)(GameObjectPoolHelper.GetObjectFromPool((string)(PointLightPrefabPath), (((byte)(0))) != 0, (5)));
					goto IL_017d;
				case 7:
					Log.Warning((string)("[PointLightTimelineTrack] PointLightGo is not null, cannot create point light"));
					return ((PointLightTimelineTrack)(this)).PointLightGo;
				case 4:
					num = (Threader.applicationIsPlaying ? 1 : 2);
					break;
				case 9:
					pointLightTimelineTrack2 = pointLightTimelineTrack;
					obj = ((LightGOCollectorComponent)(lightGOCollectorComponent2)).TakeParkedLightGo((string)(PointLightPrefabPath));
					goto IL_01d8;
				case 5:
					pointLightTimelineTrack2 = pointLightTimelineTrack;
					obj = null;
					goto IL_01d8;
				default:
					num = ((UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo) != (UnityEngine.Object)(null) ? 7 : 4);
					break;
				case 10:
					{
						((UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo)).name = (string)(ZString.Format((string)("PointLight {0} {1}"), (GameObject)(actorGo), (((TimelineTrack)(this)).ID)));
						((GameObject)(((PointLightTimelineTrack)(this)).PointLightGo)).SetActive((((byte)(0))) != 0);
						((PointLightTimelineTrack)(this)).PointLight = (Light)(((GameObject)(((PointLightTimelineTrack)(this)).PointLightGo)).GetComponent<Light>());
						((Transform)(((GameObject)(((PointLightTimelineTrack)(this)).PointLightGo)).transform)).SetParent((Transform)(((GameObject)(actorGo)).transform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((PointLightTimelineTrack)(this)).ApplyInitData();
						return ((PointLightTimelineTrack)(this)).PointLightGo;
					}
					IL_01d8:
					obj2 = obj;
					pointLightTimelineTrack3 = pointLightTimelineTrack2;
					num = 0;
					break;
					IL_017d:
					num = 6;
					break;
				}
			}
		}

		private void DestroyPointLightGo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((PointLightTimelineTrack)(this)).PointLightGo), (((byte)(1))) != 0);
					goto IL_003e;
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo));
					goto IL_003e;
				case 4:
					num = ((!Threader.applicationIsPlaying) ? 3 : 1);
					break;
				default:
					Log.Info((string)("<color=orange>DestroyPointLightGo</color>"));
					if ((UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0026;
				case 2:
					((PointLightTimelineTrack)(this)).PointLightGo = (GameObject)(null);
					goto IL_0026;
				case 5:
					{
						((PointLightTimelineTrack)(this)).PointLight = (Light)(null);
						return;
					}
					IL_0026:
					num = 5;
					break;
					IL_003e:
					num = 2;
					break;
				}
			}
		}

		private void HandOverOrDestroyPointLightGo()
		{
			LightGOCollectorComponent lightGOCollectorComponent = default;
						goto __obf_state_1082_default;
			__obf_state_1082_1:
				((LightGOCollectorComponent)(lightGOCollectorComponent)).ParkLightGo((string)(PointLightPrefabPath), (GameObject)(((PointLightTimelineTrack)(this)).PointLightGo));
				((PointLightTimelineTrack)(this)).PointLightGo = (GameObject)(null);
				((PointLightTimelineTrack)(this)).PointLight = (Light)(null);
				return;
			__obf_state_1082_default:
				if ((UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1082_5;
				}
				goto IL_00a0;
			__obf_state_1082_4:
				lightGOCollectorComponent = ((PooledLightTimelineTrack)(this)).GetLightCollector();
				if (lightGOCollectorComponent != null)
				{
					goto __obf_state_1082_1;
				}
				goto IL_00a0;
			__obf_state_1082_2:
				if (Threader.applicationIsPlaying)
				{
					goto __obf_state_1082_4;
				}
				goto IL_00a0;
			__obf_state_1082_5:
				if (((GameObject)(((PointLightTimelineTrack)(this)).PointLightGo)).activeSelf)
				{
					goto __obf_state_1082_2;
				}
				goto IL_00a0;
			__obf_state_1082_3:
				{
					((PointLightTimelineTrack)(this)).DestroyPointLightGo();
					return;
				}
			IL_00a0:
				goto __obf_state_1082_3;


		}

		private void ApplyInitData()
		{
			int num = 10;
			CameraComponent cameraComponent = default;
			object obj = default;
			IViewMirrorSource viewMirrorSource = default;
			Vector3 localPosition = default;
			Vector3 localRotation = default;
			int unitId = default;
			ET.Scene scene2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 7:
					obj2 = null;
					goto IL_022a;
				case 5:
					cameraComponent = (CameraComponent)obj;
					if (cameraComponent != null)
					{
						num = 11;
						break;
					}
					goto IL_007e;
				case 0:
					viewMirrorSource = ((IActor)(((TimelineTrack)(this)).actor)).Agent as IViewMirrorSource;
					if (viewMirrorSource != null)
					{
						num = 6;
						break;
					}
					goto IL_007e;
				case 2:
					localPosition = ((PointLightTimelineTrack)(this)).InitData.localPosition;
					localRotation = ((PointLightTimelineTrack)(this)).InitData.localRotation;
					if (bChangeBybEnemy)
					{
						num = 0;
						break;
					}
					goto IL_007e;
				case 11:
					if (((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke<Evt_DetermineIsOnRightSide, bool>((new Evt_DetermineIsOnRightSide
					{
						camSys = cameraComponent,
						UnitId = unitId
					})))
					{
						num = 4;
						break;
					}
					goto IL_007e;
				case 1:
					obj2 = ((Entity)(scene2)).GetComponent<CameraComponent>();
					goto IL_022a;
				case 4:
					localPosition.x = ExprUtility.Multiply((943836882), (localPosition.x));
					localRotation.y = ExprUtility.Multiply((943836882), (localPosition.y));
					goto IL_007e;
				case 9:
					if (!(UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLight) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				default:
					if (!(UnityEngine.Object)(((PointLightTimelineTrack)(this)).InitData) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 6:
				{
					unitId = ((IViewMirrorSource)(viewMirrorSource)).ViewId;
					ET.Scene scene = BattleViewActor.Scene;
					if (scene == null)
					{
						scene2 = scene;
						num = 7;
					}
					else
					{
						scene2 = scene;
						num = 1;
					}
					break;
				}
				case 8:
					{
						((Transform)(((GameObject)(((PointLightTimelineTrack)(this)).PointLightGo)).transform)).localPosition = (localPosition);
						((Transform)(((GameObject)(((PointLightTimelineTrack)(this)).PointLightGo)).transform)).localRotation = (Quaternion.Euler((localRotation)));
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).color = (((PointLightTimelineTrack)(this)).InitData.color);
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).range = (((PointLightTimelineTrack)(this)).InitData.range);
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).intensity = (((PointLightTimelineTrack)(this)).InitData.intensity);
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).shadows = (LightShadows)((int)((PointLightTimelineTrack)(this)).InitData.shadows);
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).shadowStrength = (((PointLightTimelineTrack)(this)).InitData.shadowStrength);
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).shadowBias = (((PointLightTimelineTrack)(this)).InitData.shadowBias);
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).shadowNormalBias = (((PointLightTimelineTrack)(this)).InitData.shadowNormalBias);
						((Light)(((PointLightTimelineTrack)(this)).PointLight)).shadowNearPlane = (((PointLightTimelineTrack)(this)).InitData.shadowNearPlane);
						return;
					}
					IL_022a:
					obj = obj2;
					num = 5;
					break;
					IL_007e:
					num = 8;
					break;
				}
			}
		}

		protected override void ReleaseLightGo()
		{
			int num = 1;
			LightGOCollectorComponent lightGOCollectorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (bKeepLightOnExit ? 0 : 2);
					break;
				case 0:
					lightGOCollectorComponent = ((PooledLightTimelineTrack)(this)).GetLightCollector();
					if (lightGOCollectorComponent == null)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					((PointLightTimelineTrack)(this)).HandOverOrDestroyPointLightGo();
					return;
				default:
					if (!(UnityEngine.Object)(((PointLightTimelineTrack)(this)).PointLightGo) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 4:
					((LightGOCollectorComponent)(lightGOCollectorComponent)).RecordLightGo((string)(PointLightPrefabPath), (GameObject)(((PointLightTimelineTrack)(this)).PointLightGo));
					((PointLightTimelineTrack)(this)).PointLightGo = (GameObject)(null);
					((PointLightTimelineTrack)(this)).PointLight = (Light)(null);
					return;
				}
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		static PointLightTimelineTrack()
		{
			PointLightPrefabPath = "Lights/PointLight.prefab";
			PointLightTimelineTrack.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_1083_default;
			__obf_state_1083_1:
				if (!MemoryPackFormatterProvider.IsRegistered<PointLightTimelineTrack[]>())
				{
					goto __obf_state_1083_2;
				}
				goto IL_0047;
			__obf_state_1083_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Game.Base.UniScript.TL.ActionClip>>)(new ListFormatter<Game.Base.UniScript.TL.ActionClip>()));
				return;
			__obf_state_1083_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PointLightTimelineTrack>)(new PointLightTimelineTrackFormatter()));
				goto IL_0029;
			__obf_state_1083_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Game.Base.UniScript.TL.ActionClip>>())
				{
					goto __obf_state_1083_5;
				}
				return;
			__obf_state_1083_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PointLightTimelineTrack[]>)(new ArrayFormatter<PointLightTimelineTrack>()));
				goto IL_0047;
			__obf_state_1083_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<PointLightTimelineTrack>())
					{
						goto __obf_state_1083_0;
					}
					goto IL_0029;
				}
			IL_0047:
				goto __obf_state_1083_4;
			IL_0029:
				goto __obf_state_1083_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PointLightTimelineTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((1343776737), (-1343776723)) : (14));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
			writer.WriteUnmanaged(in value.bChangeBybEnemy);
			writer.WriteString(value.InitDataConfig);
			writer.WriteUnmanaged(in value.bKeepLightOnExit);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PointLightTimelineTrack? value)
		{
			int num = 64;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			ConditionList conditionList = default;
			int uid = default;
			int id = default;
			bool active = default;
			bool flag4 = default;
			List<Game.Base.UniScript.TL.ActionClip> serializeActionClips = default;
			bool flag5 = default;
			bool flag6 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			string text = default;
			string text2 = default;
			string initDataConfig = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 47:
					flag = value.bConditionTrigger;
					flag2 = value.bOnlyCheckOwner;
					text = value.evt;
					flag3 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag4 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag5 = value.bChangeBybEnemy;
					initDataConfig = value.InitDataConfig;
					flag6 = value.bKeepLightOnExit;
					goto IL_07c5;
				case 72:
					value._id = id;
					goto IL_0cdb;
				case 34:
					value = null;
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_04da;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 9;
						break;
					}
					goto IL_04da;
				case 70:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 75;
						break;
					}
					goto IL_0fa2;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_04da;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 37;
						break;
					}
					goto IL_04da;
				case 8:
					value.bConditionTrigger = flag;
					value.bOnlyCheckOwner = flag2;
					value.evt = text;
					value.bEvtTrigger = flag3;
					value._condition = conditionList;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag4;
					value._serializeActionClips = serializeActionClips;
					value.bChangeBybEnemy = flag5;
					value.InitDataConfig = initDataConfig;
					value.bKeepLightOnExit = flag6;
					return;
				case 3:
					if (13 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0e62;
				case 57:
					num2 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_11a8;
				case 93:
					value.bChangeBybEnemy = flag5;
					goto IL_0a68;
				case 76:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_1012;
				case 24:
					num = ((b > b2) ? 83 : 13);
					break;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 77;
						break;
					}
					goto IL_04da;
				case 95:
					value._serializeActionClips = serializeActionClips;
					goto IL_0581;
				case 78:
					value.evt = text;
					goto IL_0fe3;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 2)
					{
						num = 94;
						break;
					}
					goto IL_04da;
				case 19:
					if (5 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0c6d;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 99;
						break;
					}
					goto IL_04da;
				case 79:
					value._id = id;
					goto IL_0d53;
				case 96:
					if (11 <= b)
					{
						num = 95;
						break;
					}
					goto IL_0581;
				case 16:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0a16;
				case 39:
					initDataConfig = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 4;
						break;
					}
					goto IL_04da;
				case 71:
					value.bKeepLightOnExit = flag6;
					return;
				case 54:
					if (2 <= b)
					{
						num = 90;
						break;
					}
					goto IL_0b35;
				case 73:
					num2 = 14;
					goto IL_11a8;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 10)
					{
						num = 38;
						break;
					}
					goto IL_04da;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_04da;
				case 98:
					if (4 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0223;
				case 45:
					value._condition = conditionList;
					goto IL_0669;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 57 : 73);
					}
					else
					{
						num = 34;
					}
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_04da;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_04da;
				case 61:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0e0c;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_04da;
				case 92:
					num = ((value == null) ? 14 : 91);
					break;
				case 2:
					value.bConditionTrigger = flag;
					goto IL_0a16;
				case 27:
					if (10 <= b)
					{
						num = 87;
						break;
					}
					goto IL_04f9;
				case 81:
					if (13 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0cf3;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_04da;
				case 15:
					value.evt = text;
					goto IL_0e0c;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 14)
					{
					}
					goto IL_04da;
				case 90:
					value.bOnlyCheckOwner = flag2;
					goto IL_0b35;
				case 17:
					if (14 <= b)
					{
						num = 71;
						break;
					}
					return;
				case 35:
					value._name = text2;
					goto IL_0e6e;
				case 89:
					b2 = (byte)num3;
					num = ((b == b2) ? 92 : 24);
					break;
				case 32:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 69;
						break;
					}
					goto IL_0b88;
				case 55:
					if (8 <= b)
					{
						num = 42;
						break;
					}
					goto IL_09f0;
				case 67:
					value._condition = conditionList;
					goto IL_0c6d;
				case 46:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					text = null;
					flag3 = (byte)(0) != 0;
					conditionList = null;
					uid = 0;
					id = ExprUtility.Multiply((-1691519837), (0));
					text2 = null;
					active = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					serializeActionClips = null;
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					initDataConfig = null;
					flag6 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_07c5;
				case 28:
					value._active = active;
					goto IL_0b70;
				case 65:
					if (7 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0d53;
				case 33:
					if (9 <= b)
					{
						num = 85;
						break;
					}
					goto IL_02de;
				case 85:
					value._active = active;
					goto IL_02de;
				case 18:
					value.bOnlyCheckOwner = flag2;
					goto IL_0ab8;
				case 82:
					value.InitDataConfig = initDataConfig;
					goto IL_0cf3;
				case 99:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 60;
						break;
					}
					goto IL_04da;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 80;
						break;
					}
					goto IL_04da;
				case 88:
					value._isLocked = flag4;
					goto IL_0ba0;
				case 68:
					value.bKeepLightOnExit = flag6;
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					_ = 14;
					goto IL_04da;
				case 50:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 93;
						break;
					}
					goto IL_0a68;
				case 31:
					value.InitDataConfig = initDataConfig;
					goto IL_0e62;
				case 69:
					value.bChangeBybEnemy = flag5;
					goto IL_0b88;
				case 7:
					value.bConditionTrigger = flag;
					goto IL_0d25;
				case 48:
					value._serializeActionClips = serializeActionClips;
					goto IL_0718;
				case 75:
					value.bEvtTrigger = flag3;
					goto IL_0fa2;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_04da;
				case 94:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 62;
						break;
					}
					goto IL_04da;
				case 41:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0d25;
				case 97:
					initDataConfig = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 43;
						break;
					}
					goto IL_04da;
				case 42:
					value._name = text2;
					goto IL_09f0;
				case 10:
					if (8 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0e6e;
				case 66:
					value.bEvtTrigger = flag3;
					goto IL_0223;
				case 29:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0307;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 10)
					{
						num = 74;
						break;
					}
					goto IL_04da;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (12))
					{
						num = 39;
						break;
					}
					goto IL_04da;
				case 23:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0669;
				case 87:
					value._isLocked = flag4;
					goto IL_04f9;
				case 52:
					if (10 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0ba0;
				case 84:
					value = new PointLightTimelineTrack();
					num = ((!MemoryPackSerializer.release) ? 16 : 41);
					break;
				case 12:
					if (value != null)
					{
						goto IL_0b64;
					}
					goto IL_0e24;
				case 83:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PointLightTimelineTrack)), ((b2)), ((b)));
					return;
				case 21:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 68;
						break;
					}
					return;
				case 53:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0ab8;
				case 30:
					value._uid = uid;
					goto IL_0307;
				case 22:
					if (11 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0718;
				case 86:
					if (7 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0cdb;
				case 13:
					num = ((value != null) ? 47 : 46);
					break;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 58;
						break;
					}
					goto IL_04da;
				case 36:
					if (3 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0fe3;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag4)));
					serializeActionClips = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<Game.Base.UniScript.TL.ActionClip>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					initDataConfig = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					goto IL_0e24;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (12))
					{
						num = 97;
						break;
					}
					goto IL_04da;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_04da;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 49;
						break;
					}
					goto IL_04da;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 56;
						break;
					}
					goto IL_04da;
				case 26:
					value._uid = uid;
					goto IL_1012;
				case 59:
					if (9 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0b70;
				case 91:
					{
						flag = value.bConditionTrigger;
						flag2 = value.bOnlyCheckOwner;
						text = value.evt;
						flag3 = value.bEvtTrigger;
						conditionList = value._condition;
						uid = value._uid;
						id = value._id;
						text2 = value._name;
						active = value._active;
						flag4 = value._isLocked;
						serializeActionClips = value._serializeActionClips;
						flag5 = value.bChangeBybEnemy;
						initDataConfig = value.InitDataConfig;
						flag6 = value.bKeepLightOnExit;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
						initDataConfig = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
						goto IL_0b64;
					}
					IL_0669:
					num = 76;
					break;
					IL_0223:
					num = 23;
					break;
					IL_0e62:
					num = 21;
					break;
					IL_0b64:
					num = 8;
					break;
					IL_0e24:
					num = 84;
					break;
					IL_0b35:
					num = 36;
					break;
					IL_0a16:
					num = 54;
					break;
					IL_0307:
					num = 65;
					break;
					IL_0cdb:
					num = 10;
					break;
					IL_0d53:
					num = 55;
					break;
					IL_0718:
					num = 50;
					break;
					IL_0d25:
					num = 53;
					break;
					IL_0ba0:
					num = 22;
					break;
					IL_0ab8:
					num = 61;
					break;
					IL_0c6d:
					num = 29;
					break;
					IL_02de:
					num = 52;
					break;
					IL_0b70:
					num = 27;
					break;
					IL_0fa2:
					num = 19;
					break;
					IL_09f0:
					num = 33;
					break;
					IL_0b88:
					num = 3;
					break;
					IL_0fe3:
					num = 70;
					break;
					IL_0e6e:
					num = 59;
					break;
					IL_0581:
					num = 32;
					break;
					IL_0cf3:
					num = 17;
					break;
					IL_04f9:
					num = 96;
					break;
					IL_07c5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 40 : 63);
						break;
					}
					goto IL_04da;
					IL_04da:
					num = 12;
					break;
					IL_0e0c:
					num = 98;
					break;
					IL_1012:
					num = 86;
					break;
					IL_0a68:
					num = 81;
					break;
					IL_11a8:
					num3 = num2;
					num = 89;
					break;
				}
			}
		}
	}
}
