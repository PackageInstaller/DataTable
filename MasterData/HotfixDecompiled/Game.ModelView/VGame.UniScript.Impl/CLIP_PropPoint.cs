namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("挂点行为", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_PropPoint : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_PropPoint>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_PropPointFormatter : MemoryPackFormatter<CLIP_PropPoint>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PropPoint value)
			{
				CLIP_PropPoint.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PropPoint value)
			{
				CLIP_PropPoint.Deserialize(ref reader, ref value);
			}
		}

		public GameObject propPointGameObject;

		public string propPointType;

		public string propPointName;

		public GameObject targetActor
		{
			get
			{
				int num = 0;
				Game.Base.UniScript.TL.ActorGroup actorGroup = default;
				while (true)
				{
					switch (num)
					{
					default:
						actorGroup = ((Game.Base.UniScript.TL.ActionClip)(this)).Group as Game.Base.UniScript.TL.ActorGroup;
						if (actorGroup != null)
						{
							break;
						}
						return null;
					case 1:
						return ((IActor)(((TimelineGroup)(actorGroup)).actor)).GameObject();
					}
					num = 1;
				}
			}
		}

		public int startCutFrame { get; set; }

		public int endCutFrame { get; set; }

		public override FP length
		{
			get
			{
				int num = 1;
				FP fP;
				while (true)
				{
					switch (num)
					{
					default:
					{
						FP fP2 = ((FP)(((CLIP_PropPoint)(this)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						fP = (((FP)(((CLIP_PropPoint)(this)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)) - (fP2);
						if ((fP) < ((FP)(0)))
						{
							goto IL_00b2;
						}
						break;
					}
					case 0:
						fP = (FP)(0);
						break;
					}
					break;
					IL_00b2:
					num = 0;
				}
				return fP;
			}
		}

		private Transform propParent => ((GameObject)(GameObject.Find((string)("TimelineOwner")))).transform;

		public void Init()
		{
			GameObject gameObject = default;
						goto __obf_state_797_default;
			__obf_state_797_default:
				if ((UnityEngine.Object)(propPointGameObject) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_797_0;
			__obf_state_797_0:
				gameObject = ((CLIP_PropPoint)(this)).LoadProp((string)(propPointName));
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_797_1;
			__obf_state_797_1:
				propPointGameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(((CLIP_PropPoint)(this)).propParent));
				((UnityEngine.Object)(propPointGameObject)).name = (string)(propPointName);
				((Transform)(((GameObject)(propPointGameObject)).transform)).localPosition = (Vector3.zero);
				((Transform)(((GameObject)(propPointGameObject)).transform)).localRotation = (Quaternion.identity);
				return;


		}

		private GameObject LoadProp(string fileName)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(fileName) ? 0 : 3);
					break;
				case 0:
					UnityEngine.Debug.LogWarning(("[CLIP_PropPoint] LoadProp: fileName 为空"));
					return null;
				case 3:
				{
					GameObject gameObject = ResManager.Load<GameObject>((string)(System.IO.Path.GetFileNameWithoutExtension(fileName)));
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return gameObject;
				}
				case 1:
					UnityEngine.Debug.LogWarning((ZString.Format((string)("[CLIP_PropPoint] LoadProp: 无法找到道具预制体: {0}"), (string)(fileName))));
					return null;
				}
			}
		}

		public void UpdateTransform()
		{
			int num = 1;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Transform)(((GameObject)(propPointGameObject)).transform)).parent = (Transform)(transform);
					((Transform)(((GameObject)(propPointGameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(propPointGameObject)).transform)).localRotation = (Quaternion.identity);
					return;
				case 3:
					transform = ((Transform)(((GameObject)(((CLIP_PropPoint)(this)).targetActor)).transform)).FindChildByName((string)(propPointType));
					num = ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) ? 5 : 2);
					break;
				case 6:
					if ((UnityEngine.Object)(propPointGameObject) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					UnityEngine.Debug.LogError((ZString.Format((string)("[CLIP_PropPoint] UpdateTransform: 未找到道具挂点，propPointType={0}"), (string)(propPointType))));
					return;
				case 0:
					((GameObject)(propPointGameObject)).SetActive((((byte)(1))) != 0);
					if ((UnityEngine.Object)(((CLIP_PropPoint)(this)).targetActor) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 4:
					((CLIP_PropPoint)(this)).Init();
					goto IL_012c;
				default:
					{
						if ((UnityEngine.Object)(propPointGameObject) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_012c;
					}
					IL_012c:
					num = 0;
					break;
				}
			}
		}

		public void ResetTransform()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(propPointGameObject) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(propPointGameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		static CLIP_PropPoint()
		{
			CLIP_PropPoint.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_798_default;
			__obf_state_798_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PropPoint[]>())
				{
					goto __obf_state_798_3;
				}
				return;
			__obf_state_798_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PropPoint[]>)(new ArrayFormatter<CLIP_PropPoint>()));
				return;
			__obf_state_798_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PropPoint>)(new CLIP_PropPointFormatter()));
				goto IL_0056;
			__obf_state_798_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PropPoint>())
					{
						goto __obf_state_798_2;
					}
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_798_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PropPoint? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PropPoint? value)
		{
			int num = 38;
			FP fP = default;
			byte b = default;
			int id = default;
			bool enable = default;
			int uid = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_03a5;
				case 27:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					goto IL_0642;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_03a5;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PropPoint)), ((b2)), ((b)));
					return;
				case 33:
					num = ((value == null) ? 6 : 27);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_03a5;
				case 2:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					goto IL_016b;
				case 29:
					value._id = id;
					goto IL_0345;
				case 23:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 22;
						break;
					}
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					_ = 4;
					goto IL_03a5;
				case 36:
					num = ((b > b2) ? 15 : 9);
					break;
				case 22:
					value._uid = uid;
					return;
				case 4:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_03fd;
				case 37:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0399;
				case 12:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_00b8;
				case 21:
					value._enable = enable;
					goto IL_00b8;
				case 9:
					num = ((value == null) ? 17 : 2);
					break;
				case 10:
					value._id = id;
					goto IL_03fd;
				case 34:
					if (value == null)
					{
						goto IL_01e1;
					}
					goto IL_0642;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_03a5;
				case 16:
					num3 = 4;
					goto IL_065d;
				case 30:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_065d;
				case 3:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 24:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04e4;
				case 5:
					value._startTime = fP;
					goto IL_0309;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
					}
					goto IL_03a5;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 30);
					}
					else
					{
						num = 14;
					}
					break;
				case 26:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_03a5;
				case 8:
					b2 = (byte)num2;
					num = ((b != b2) ? 36 : 33);
					break;
				case 28:
					value._uid = uid;
					return;
				case 14:
					value = null;
					return;
				case 17:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016b;
				case 7:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0345;
				case 35:
					value._enable = enable;
					goto IL_0399;
				case 20:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0309;
				case 39:
					value._startTime = fP;
					goto IL_04e4;
				case 11:
					value = new CLIP_PropPoint();
					num = (MemoryPackSerializer.release ? 4 : 7);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_03a5;
				case 6:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
						goto IL_01e1;
					}
					IL_0399:
					num = 23;
					break;
					IL_03fd:
					num = 24;
					break;
					IL_0642:
					num = 26;
					break;
					IL_0309:
					num = 37;
					break;
					IL_0345:
					num = 20;
					break;
					IL_04e4:
					num = 12;
					break;
					IL_065d:
					num2 = num3;
					num = 8;
					break;
					IL_016b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 19);
						break;
					}
					goto IL_03a5;
					IL_01e1:
					num = 11;
					break;
					IL_03a5:
					num = 34;
					break;
					IL_00b8:
					num = 3;
					break;
				}
			}
		}
	}
}
