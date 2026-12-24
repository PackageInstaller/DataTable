namespace VGame.ModelView.UniScript.Timeline
{
	[Game.Base.UniScript.CanvasCore.Design.Name("SpotLight Timeline Track", 0)]
	[ViewScript]
	[ExecuteInEdit]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class SpotLightTimelineTrack : PooledLightTimelineTrack, IfsSerializationCallbackReceiver, IMemoryPackable<SpotLightTimelineTrack>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SpotLightTimelineTrackFormatter : MemoryPackFormatter<SpotLightTimelineTrack>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SpotLightTimelineTrack value)
			{
				SpotLightTimelineTrack.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SpotLightTimelineTrack value)
			{
				SpotLightTimelineTrack.Deserialize(ref reader, ref value);
			}
		}

		public static string LightPrefabPath;

		[fsSerializeAs("bKeepLightOnExit")]
		[MemoryPackOrder(1)]
		public bool bKeepLightOnExit;

		private GameObject _lightGo;

		[HideInInspector]
		public GameObject LightGo
		{
			get
			{
				return _lightGo;
			}
			private set
			{
				_lightGo = value;
			}
		}

		[HideInInspector]
		public Light Light { get; private set; }

		protected override GameObject CreateLightGo(GameObject actorGo)
		{
			int num = 2;
			SpotLightTimelineTrack spotLightTimelineTrack2 = default;
			LightGOCollectorComponent lightGOCollectorComponent = default;
			SpotLightTimelineTrack spotLightTimelineTrack3 = default;
			object obj2 = default;
			while (true)
			{
				SpotLightTimelineTrack spotLightTimelineTrack;
				object obj;
				switch (num)
				{
				case 0:
					spotLightTimelineTrack = spotLightTimelineTrack2;
					obj = null;
					goto IL_01f3;
				case 1:
				{
					LightGOCollectorComponent lightGOCollectorComponent2 = ((PooledLightTimelineTrack)(this)).GetLightCollector();
					if (lightGOCollectorComponent2 == null)
					{
						lightGOCollectorComponent = lightGOCollectorComponent2;
						spotLightTimelineTrack2 = this;
						num = 0;
					}
					else
					{
						lightGOCollectorComponent = lightGOCollectorComponent2;
						spotLightTimelineTrack2 = this;
						num = 11;
					}
					break;
				}
				case 8:
					num = ((UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo) == (UnityEngine.Object)(null) ? 7 : 4);
					break;
				case 10:
					((SpotLightTimelineTrack)(this)).LightGo = (GameObject)(UnityEngine.Object.Instantiate((GameObject)(ResManager.LoadPrefab((string)(LightPrefabPath)))));
					goto IL_01bb;
				case 7:
					Log.Warning((string)("[SpotLightTimelineTrack] LightGo is null, cannot create light"));
					return null;
				case 6:
					((SpotLightTimelineTrack)(spotLightTimelineTrack3)).LightGo = (GameObject)(obj2);
					if ((UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01bb;
				case 9:
					num = (Threader.applicationIsPlaying ? 1 : 10);
					break;
				case 5:
					Log.Warning((string)("[SpotLightTimelineTrack] LightGo is not null, cannot create light"));
					return ((SpotLightTimelineTrack)(this)).LightGo;
				case 3:
					((SpotLightTimelineTrack)(this)).LightGo = (GameObject)(GameObjectPoolHelper.GetObjectFromPool((string)(LightPrefabPath), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (5)));
					goto IL_01bb;
				default:
					num = ((!(UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo) != (UnityEngine.Object)(null)) ? 9 : 5);
					break;
				case 11:
					spotLightTimelineTrack = spotLightTimelineTrack2;
					obj = ((LightGOCollectorComponent)(lightGOCollectorComponent)).TakeParkedLightGo((string)(LightPrefabPath));
					goto IL_01f3;
				case 4:
					{
						((UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo)).name = (string)(ZString.Format((string)("SpotLight {0} {1}"), (GameObject)(actorGo), (((TimelineTrack)(this)).ID)));
						((GameObject)(((SpotLightTimelineTrack)(this)).LightGo)).SetActive((((byte)(0))) != 0);
						((SpotLightTimelineTrack)(this)).Light = (Light)(((GameObject)(((SpotLightTimelineTrack)(this)).LightGo)).GetComponent<Light>());
						((Transform)(((GameObject)(((SpotLightTimelineTrack)(this)).LightGo)).transform)).SetParent((Transform)(((GameObject)(actorGo)).transform), (((byte)(0))) != 0);
						return ((SpotLightTimelineTrack)(this)).LightGo;
					}
					IL_01bb:
					num = 8;
					break;
					IL_01f3:
					obj2 = obj;
					spotLightTimelineTrack3 = spotLightTimelineTrack;
					num = 6;
					break;
				}
			}
		}

		private void DestroyLightGo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo));
					goto IL_00d9;
				default:
					Log.Info((string)("[SpotLightTimelineTrack] <color=orange>DestroyLightGo</color>"));
					if ((UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00b5;
				case 1:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((SpotLightTimelineTrack)(this)).LightGo), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_00d9;
				case 5:
					num = ((!Threader.applicationIsPlaying) ? 3 : 1);
					break;
				case 2:
					((SpotLightTimelineTrack)(this)).LightGo = (GameObject)(null);
					goto IL_00b5;
				case 4:
					{
						((SpotLightTimelineTrack)(this)).Light = (Light)(null);
						return;
					}
					IL_00b5:
					num = 4;
					break;
					IL_00d9:
					num = 2;
					break;
				}
			}
		}

		private void HandOverOrDestroyLightGo()
		{
			LightGOCollectorComponent lightGOCollectorComponent = default;
						goto __obf_state_1084_default;
			__obf_state_1084_2:
				lightGOCollectorComponent = ((PooledLightTimelineTrack)(this)).GetLightCollector();
				if (lightGOCollectorComponent != null)
				{
					goto __obf_state_1084_4;
				}
				goto IL_007a;
			__obf_state_1084_default:
				if ((UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1084_5;
				}
				goto IL_007a;
			__obf_state_1084_5:
				if (((GameObject)(((SpotLightTimelineTrack)(this)).LightGo)).activeSelf)
				{
					goto __obf_state_1084_1;
				}
				goto IL_007a;
			__obf_state_1084_4:
				((LightGOCollectorComponent)(lightGOCollectorComponent)).ParkLightGo((string)(LightPrefabPath), (GameObject)(((SpotLightTimelineTrack)(this)).LightGo));
				((SpotLightTimelineTrack)(this)).LightGo = (GameObject)(null);
				((SpotLightTimelineTrack)(this)).Light = (Light)(null);
				return;
			__obf_state_1084_1:
				if (Threader.applicationIsPlaying)
				{
					goto __obf_state_1084_2;
				}
				goto IL_007a;
			__obf_state_1084_3:
				{
					((SpotLightTimelineTrack)(this)).DestroyLightGo();
					return;
				}
			IL_007a:
				goto __obf_state_1084_3;


		}

		protected override void ReleaseLightGo()
		{
			int num = 2;
			LightGOCollectorComponent lightGOCollectorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					lightGOCollectorComponent = ((PooledLightTimelineTrack)(this)).GetLightCollector();
					if (lightGOCollectorComponent == null)
					{
						return;
					}
					num = 1;
					break;
				case 4:
					((SpotLightTimelineTrack)(this)).HandOverOrDestroyLightGo();
					return;
				case 0:
					num = (bKeepLightOnExit ? 3 : 4);
					break;
				default:
					if (!(UnityEngine.Object)(((SpotLightTimelineTrack)(this)).LightGo) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					((LightGOCollectorComponent)(lightGOCollectorComponent)).RecordLightGo((string)(LightPrefabPath), (GameObject)(((SpotLightTimelineTrack)(this)).LightGo));
					((SpotLightTimelineTrack)(this)).LightGo = (GameObject)(null);
					((SpotLightTimelineTrack)(this)).Light = (Light)(null);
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

		static SpotLightTimelineTrack()
		{
			LightPrefabPath = "Lights/SpotLight.prefab";
			SpotLightTimelineTrack.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_1085_default;
			__obf_state_1085_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SpotLightTimelineTrack[]>)(new ArrayFormatter<SpotLightTimelineTrack>()));
				goto IL_0026;
			__obf_state_1085_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SpotLightTimelineTrack>)(new SpotLightTimelineTrackFormatter()));
				goto IL_0084;
			__obf_state_1085_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SpotLightTimelineTrack>())
				{
					goto __obf_state_1085_5;
				}
				goto IL_0084;
			__obf_state_1085_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SpotLightTimelineTrack[]>())
				{
					goto __obf_state_1085_1;
				}
				goto IL_0026;
			__obf_state_1085_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Game.Base.UniScript.TL.ActionClip>>())
				{
					goto __obf_state_1085_0;
				}
				return;
			__obf_state_1085_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Game.Base.UniScript.TL.ActionClip>>)(new ListFormatter<Game.Base.UniScript.TL.ActionClip>()));
					return;
				}
			IL_0084:
				goto __obf_state_1085_3;
			IL_0026:
				goto __obf_state_1085_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SpotLightTimelineTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
			writer.WriteUnmanaged(in value.bChangeBybEnemy, in value.bKeepLightOnExit);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SpotLightTimelineTrack? value)
		{
			int num = 33;
			byte b = default;
			bool flag5 = default;
			bool flag6 = default;
			ConditionList conditionList = default;
			bool flag4 = default;
			bool flag = default;
			bool flag2 = default;
			bool active = default;
			int id = default;
			byte b2 = default;
			int num2 = default;
			bool flag3 = default;
			int uid = default;
			List<Game.Base.UniScript.TL.ActionClip> serializeActionClips = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0211;
				case 42:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0404;
				case 85:
					value.bChangeBybEnemy = flag5;
					goto IL_0cbe;
				case 62:
					if (4 <= b)
					{
						num = 87;
						break;
					}
					goto IL_024f;
				case 70:
					num = ((value != null) ? 68 : 54);
					break;
				case 0:
					value.bKeepLightOnExit = flag6;
					return;
				case 19:
					value._name = text2;
					goto IL_0918;
				case 47:
					value._condition = conditionList;
					goto IL_071f;
				case 75:
					if (value == null)
					{
						goto IL_0a49;
					}
					goto IL_0b45;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0211;
				case 56:
					num = ((value != null) ? 73 : 91);
					break;
				case 78:
					value.bEvtTrigger = flag4;
					goto IL_08be;
				case 59:
					if (3 <= b)
					{
						num = 57;
						break;
					}
					goto IL_049e;
				case 81:
					value._isLocked = flag;
					goto IL_0d6e;
				case 82:
					value.bConditionTrigger = flag2;
					goto IL_0388;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0211;
				case 76:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0ae9;
				case 90:
					value._active = active;
					goto IL_0526;
				case 39:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0532;
				case 84:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 3;
						break;
					}
					goto IL_0211;
				case 14:
					value._id = id;
					goto IL_0ae9;
				case 57:
					value.evt = text;
					goto IL_049e;
				case 15:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_07c8;
				case 32:
					if (13 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 84;
						break;
					}
					goto IL_0211;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 41;
						break;
					}
					goto IL_0211;
				case 26:
					if (8 <= b)
					{
						num = 86;
						break;
					}
					goto IL_07b0;
				case 63:
					value._isLocked = flag;
					goto IL_097a;
				case 67:
					b2 = (byte)num2;
					num = ((b == b2) ? 56 : 83);
					break;
				case 2:
					value._id = id;
					goto IL_06a5;
				case 22:
					if (4 <= b)
					{
						num = 78;
						break;
					}
					goto IL_08be;
				case 20:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0e64;
				case 17:
					if ((12) <= b)
					{
						num = 85;
						break;
					}
					goto IL_0cbe;
				case 72:
					if (10 <= b)
					{
						num = 63;
						break;
					}
					goto IL_097a;
				case 87:
					value.bEvtTrigger = flag4;
					goto IL_024f;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SpotLightTimelineTrack)), ((b2)), ((b)));
					return;
				case 51:
					value.bConditionTrigger = flag2;
					value.bOnlyCheckOwner = flag3;
					value.evt = text;
					value.bEvtTrigger = flag4;
					value._condition = conditionList;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag;
					value._serializeActionClips = serializeActionClips;
					value.bChangeBybEnemy = flag5;
					value.bKeepLightOnExit = flag6;
					return;
				case 49:
					if (9 <= b)
					{
						num = 71;
						break;
					}
					goto IL_04e6;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 65;
						break;
					}
					goto IL_0211;
				case 55:
					if (5 <= b)
					{
						num = 89;
						break;
					}
					goto IL_02be;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 9;
						break;
					}
					goto IL_0211;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 13)
					{
					}
					goto IL_0211;
				case 5:
					if (3 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0737;
				case 18:
					value = new SpotLightTimelineTrack();
					num = ((!MemoryPackSerializer.release) ? 15 : 23);
					break;
				case 35:
					value._serializeActionClips = serializeActionClips;
					goto IL_02ca;
				case 6:
					value._serializeActionClips = serializeActionClips;
					goto IL_0b19;
				case 28:
					value.bConditionTrigger = flag2;
					goto IL_07c8;
				case 37:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_071f;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_0211;
				case 74:
					value.bChangeBybEnemy = flag5;
					goto IL_0d86;
				case 4:
					if (9 <= b)
					{
						num = 90;
						break;
					}
					goto IL_0526;
				case 68:
					flag2 = value.bConditionTrigger;
					flag3 = value.bOnlyCheckOwner;
					text = value.evt;
					flag4 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag5 = value.bChangeBybEnemy;
					flag6 = value.bKeepLightOnExit;
					goto IL_08b3;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0211;
				case 8:
					value.bOnlyCheckOwner = flag3;
					goto IL_0404;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0211;
				case 50:
					value.bOnlyCheckOwner = flag3;
					goto IL_0a30;
				case 89:
					value._condition = conditionList;
					goto IL_02be;
				case 46:
					if (8 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0918;
				case 71:
					value._active = active;
					goto IL_04e6;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (12))
					{
						num = 31;
						break;
					}
					goto IL_0211;
				case 86:
					value._name = text2;
					goto IL_07b0;
				case 66:
					value.evt = text;
					goto IL_0737;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_0211;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 29;
						break;
					}
					goto IL_0211;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 40;
						break;
					}
					goto IL_0211;
				case 25:
					value.bKeepLightOnExit = flag6;
					return;
				case 83:
					num = ((b <= b2) ? 70 : 44);
					break;
				case 53:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_06a5;
				case 7:
					value._uid = uid;
					goto IL_0e64;
				case 79:
					if (10 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0d6e;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 82;
						break;
					}
					goto IL_0388;
				case 77:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 74;
						break;
					}
					goto IL_0d86;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0211;
				case 10:
					if (13 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 12:
					value._uid = uid;
					goto IL_0532;
				case 21:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0a30;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_0211;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0211;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 88;
						break;
					}
					goto IL_0211;
				case 80:
					if (11 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0b19;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 4)
					{
						num = 61;
						break;
					}
					goto IL_0211;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_0211;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					_ = 13;
					goto IL_0211;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag)));
					serializeActionClips = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<Game.Base.UniScript.TL.ActionClip>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag5)), out *(bool*)((UIntPtr)(&flag6)));
					goto IL_0a49;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 43;
						break;
					}
					goto IL_0211;
				case 30:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_02ca;
				case 54:
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					text = null;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					conditionList = null;
					uid = ExprUtility.Multiply((-1691519837), (0));
					id = 0;
					text2 = null;
					active = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					serializeActionClips = null;
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag6 = (byte)(0) != 0;
					goto IL_08b3;
				case 69:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 13 : 13);
						num = 67;
					}
					else
					{
						num = 69;
					}
					break;
				case 73:
					flag2 = value.bConditionTrigger;
					flag3 = value.bOnlyCheckOwner;
					text = value.evt;
					flag4 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag5 = value.bChangeBybEnemy;
					flag6 = value.bKeepLightOnExit;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					goto IL_0b45;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 11;
						break;
					}
					goto IL_0211;
				case 64:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
						if (b != 7)
						{
							num = 13;
							break;
						}
						goto IL_0211;
					}
					IL_06a5:
					num = 26;
					break;
					IL_0a49:
					num = 18;
					break;
					IL_097a:
					num = 80;
					break;
					IL_071f:
					num = 39;
					break;
					IL_07b0:
					num = 4;
					break;
					IL_0918:
					num = 49;
					break;
					IL_07c8:
					num = 42;
					break;
					IL_0211:
					num = 75;
					break;
					IL_0404:
					num = 59;
					break;
					IL_0532:
					num = 76;
					break;
					IL_0526:
					num = 79;
					break;
					IL_0a30:
					num = 5;
					break;
					IL_0ae9:
					num = 46;
					break;
					IL_08b3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 60 : 52);
						break;
					}
					goto IL_0211;
					IL_0388:
					num = 21;
					break;
					IL_0d86:
					num = 32;
					break;
					IL_0d6e:
					num = 30;
					break;
					IL_0b19:
					num = 17;
					break;
					IL_02ca:
					num = 77;
					break;
					IL_024f:
					num = 37;
					break;
					IL_049e:
					num = 62;
					break;
					IL_0737:
					num = 22;
					break;
					IL_08be:
					num = 55;
					break;
					IL_02be:
					num = 20;
					break;
					IL_0cbe:
					num = 10;
					break;
					IL_04e6:
					num = 72;
					break;
					IL_0e64:
					num = 53;
					break;
					IL_0b45:
					num = 51;
					break;
				}
			}
		}
	}
}
