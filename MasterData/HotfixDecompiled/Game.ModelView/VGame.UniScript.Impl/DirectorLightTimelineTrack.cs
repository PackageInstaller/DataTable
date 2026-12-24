namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("DirectorLight Timeline Track", 0)]
	[ViewScript]
	[ExecuteInEdit]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class DirectorLightTimelineTrack : LightTimelineTrack, IMemoryPackable<DirectorLightTimelineTrack>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DirectorLightTimelineTrackFormatter : MemoryPackFormatter<DirectorLightTimelineTrack>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectorLightTimelineTrack value)
			{
				DirectorLightTimelineTrack.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DirectorLightTimelineTrack value)
			{
				DirectorLightTimelineTrack.Deserialize(ref reader, ref value);
			}
		}

		internal static GameObject GetSceneRoot(DirectorLightTimelineTrack track)
		{
			int num = 1;
			ET.Scene scene = default;
			TerrainViewComponent terrainViewComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = ((Entity)(scene)).GetComponent<TerrainViewComponent>();
					goto IL_006e;
				case 0:
					terrainViewComponent = (TerrainViewComponent)obj2;
					if (terrainViewComponent == null)
					{
						return null;
					}
					num = 2;
					continue;
				case 4:
					obj = null;
					goto IL_006e;
				case 2:
					{
						return ((TerrainViewComponent)(terrainViewComponent)).TerrainRoot;
					}
					IL_006e:
					obj2 = obj;
					num = 0;
					continue;
				}
				ET.Scene scene2 = SceneUtil.FirstCurrentScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 4;
				}
				else
				{
					scene = scene2;
					num = 3;
				}
			}
		}

		static DirectorLightTimelineTrack()
		{
			DirectorLightTimelineTrack.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_831_default;
			__obf_state_831_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectorLightTimelineTrack[]>)(new ArrayFormatter<DirectorLightTimelineTrack>()));
				goto IL_004d;
			__obf_state_831_4:
				if (!MemoryPackFormatterProvider.IsRegistered<DirectorLightTimelineTrack[]>())
				{
					goto __obf_state_831_3;
				}
				goto IL_004d;
			__obf_state_831_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Game.Base.UniScript.TL.ActionClip>>)(new ListFormatter<Game.Base.UniScript.TL.ActionClip>()));
				return;
			__obf_state_831_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectorLightTimelineTrack>)(new DirectorLightTimelineTrackFormatter()));
				goto IL_00b1;
			__obf_state_831_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Game.Base.UniScript.TL.ActionClip>>())
				{
					goto __obf_state_831_0;
				}
				return;
			__obf_state_831_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DirectorLightTimelineTrack>())
					{
						goto __obf_state_831_2;
					}
					goto IL_00b1;
				}
			IL_004d:
				goto __obf_state_831_1;
			IL_00b1:
				goto __obf_state_831_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectorLightTimelineTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2121671537), (-2121671549)) : (12));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
			writer.WriteUnmanaged(in value.bChangeBybEnemy);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DirectorLightTimelineTrack? value)
		{
			int num = 6;
			byte b = default;
			bool flag5 = default;
			ConditionList conditionList = default;
			List<Game.Base.UniScript.TL.ActionClip> serializeActionClips = default;
			bool flag4 = default;
			bool flag = default;
			bool flag2 = default;
			int uid = default;
			int id = default;
			bool active = default;
			bool flag3 = default;
			string text = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 16:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_04c7;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_02dd;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					_ = 12;
					goto IL_02dd;
				case 45:
					num = ((value != null) ? 29 : 21);
					break;
				case 3:
					value = new DirectorLightTimelineTrack();
					num = ((!MemoryPackSerializer.release) ? 28 : 25);
					break;
				case 75:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_01c6;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_02dd;
				case 85:
					value.bChangeBybEnemy = flag5;
					return;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 68;
						break;
					}
					goto IL_02dd;
				case 57:
					value._serializeActionClips = serializeActionClips;
					goto IL_0b12;
				case 32:
					if (10 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0690;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 58;
						break;
					}
					goto IL_02dd;
				case 80:
					value._name = text2;
					goto IL_096d;
				case 84:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_01fe;
				case 66:
					num = ((value != null) ? 39 : 53);
					break;
				case 53:
					flag4 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					text = null;
					flag2 = (byte)(0) != 0;
					conditionList = null;
					uid = 0;
					id = 0;
					text2 = null;
					active = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					serializeActionClips = null;
					flag5 = (byte)(0) != 0;
					goto IL_0823;
				case 61:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0cec;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
					}
					goto IL_02dd;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_02dd;
				case 49:
					value._id = id;
					goto IL_0c49;
				case 13:
					num2 = 12;
					goto IL_0f5e;
				case 74:
					if (value == null)
					{
						goto IL_0674;
					}
					goto IL_0eb7;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_02dd;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 86;
						break;
					}
					goto IL_02dd;
				case 35:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0632;
				case 22:
					value.bOnlyCheckOwner = flag;
					goto IL_0706;
				case 81:
					value = null;
					return;
				case 69:
					value.bConditionTrigger = flag4;
					goto IL_02f5;
				case 25:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0216;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 60;
						break;
					}
					goto IL_02dd;
				case 2:
					value._serializeActionClips = serializeActionClips;
					goto IL_0237;
				case 43:
					value._active = active;
					goto IL_03a1;
				case 31:
					if (8 <= b)
					{
						num = 80;
						break;
					}
					goto IL_096d;
				case 77:
					value._name = text2;
					goto IL_0d15;
				case 79:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0477;
				case 15:
					value._condition = conditionList;
					goto IL_0af9;
				case 0:
					value._id = id;
					goto IL_0192;
				case 41:
					if (9 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03a1;
				case 4:
					value.bEvtTrigger = flag2;
					goto IL_01c6;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 47;
						break;
					}
					goto IL_02dd;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_02dd;
				case 8:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0c49;
				case 10:
					value._isLocked = flag3;
					goto IL_0690;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 13 : 65);
					}
					else
					{
						num = 81;
					}
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_02dd;
				case 9:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_0b12;
				case 64:
					if (6 <= b)
					{
						num = 76;
						break;
					}
					goto IL_01f2;
				case 42:
					value.bChangeBybEnemy = flag5;
					return;
				case 29:
					flag4 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag2 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag3 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag5 = value.bChangeBybEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					goto IL_0eb7;
				case 44:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0706;
				case 63:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_02dd;
				case 51:
					b2 = (byte)num3;
					num = ((b != b2) ? 55 : 45);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 54;
						break;
					}
					goto IL_02dd;
				case 72:
					if ((12) <= b)
					{
						num = 42;
						break;
					}
					return;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 37;
						break;
					}
					goto IL_02dd;
				case 70:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DirectorLightTimelineTrack)), ((b2)), ((b)));
					return;
				case 20:
					value._isLocked = flag3;
					goto IL_04c7;
				case 18:
					value.bConditionTrigger = flag4;
					goto IL_0216;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag3)));
					serializeActionClips = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<Game.Base.UniScript.TL.ActionClip>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					goto IL_0674;
				case 82:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0af9;
				case 33:
					value.bOnlyCheckOwner = flag;
					goto IL_0cec;
				case 73:
					if (8 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0d15;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 78;
						break;
					}
					goto IL_02dd;
				case 59:
					value.bConditionTrigger = flag4;
					value.bOnlyCheckOwner = flag;
					value.evt = text;
					value.bEvtTrigger = flag2;
					value._condition = conditionList;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag3;
					value._serializeActionClips = serializeActionClips;
					value.bChangeBybEnemy = flag5;
					return;
				case 52:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0532;
				case 17:
					if (9 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0c20;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 63;
						break;
					}
					goto IL_02dd;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_02dd;
				case 39:
					flag4 = value.bConditionTrigger;
					flag = value.bOnlyCheckOwner;
					text = value.evt;
					flag2 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag3 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag5 = value.bChangeBybEnemy;
					goto IL_0823;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_02dd;
				case 34:
					value._active = active;
					goto IL_0c20;
				case 26:
					value._uid = uid;
					goto IL_0632;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 19;
						break;
					}
					goto IL_02dd;
				case 27:
					value.evt = text;
					goto IL_01fe;
				case 67:
					if (11 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0237;
				case 12:
					if (3 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0d72;
				case 28:
					if ((1) <= b)
					{
						num = 69;
						break;
					}
					goto IL_02f5;
				case 76:
					value._uid = uid;
					goto IL_01f2;
				case 55:
					num = ((b <= b2) ? 66 : 70);
					break;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 62;
						break;
					}
					goto IL_02dd;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_02dd;
				case 71:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0192;
				case 30:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 85;
						break;
					}
					return;
				case 1:
					value.bEvtTrigger = flag2;
					goto IL_0532;
				case 83:
					value.evt = text;
					goto IL_0d72;
				case 46:
					value._condition = conditionList;
					goto IL_0477;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 56;
						break;
					}
					goto IL_02dd;
				case 65:
					{
						num2 = 12;
						goto IL_0f5e;
					}
					IL_0706:
					num = 12;
					break;
					IL_0b12:
					num = 30;
					break;
					IL_0632:
					num = 71;
					break;
					IL_02dd:
					num = 74;
					break;
					IL_0d72:
					num = 52;
					break;
					IL_0eb7:
					num = 59;
					break;
					IL_0674:
					num = 3;
					break;
					IL_0f5e:
					num3 = num2;
					num = 51;
					break;
					IL_0c20:
					num = 32;
					break;
					IL_0c49:
					num = 31;
					break;
					IL_0532:
					num = 79;
					break;
					IL_0cec:
					num = 84;
					break;
					IL_0823:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 87);
						break;
					}
					goto IL_02dd;
					IL_01f2:
					num = 8;
					break;
					IL_01c6:
					num = 82;
					break;
					IL_01fe:
					num = 75;
					break;
					IL_096d:
					num = 17;
					break;
					IL_04c7:
					num = 9;
					break;
					IL_0192:
					num = 73;
					break;
					IL_0af9:
					num = 64;
					break;
					IL_0477:
					num = 35;
					break;
					IL_0d15:
					num = 41;
					break;
					IL_03a1:
					num = 16;
					break;
					IL_0237:
					num = 72;
					break;
					IL_0690:
					num = 67;
					break;
					IL_0216:
					num = 61;
					break;
					IL_02f5:
					num = 44;
					break;
				}
			}
		}
	}
}
