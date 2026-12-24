namespace VGame.UniScript.Impl
{
	[Name("ShowTeamEditor", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowTeamEditor : SimpleTask, IMemoryPackable<AT_ShowTeamEditor>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ShowTeamEditorFormatter : MemoryPackFormatter<AT_ShowTeamEditor>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowTeamEditor value)
			{
				AT_ShowTeamEditor.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowTeamEditor value)
			{
				AT_ShowTeamEditor.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("d")]
		[MemoryPackOrder(0)]
		public FP duration = (FP)(1);

		[fsSerializeAs("s1")]
		[MemoryPackOrder(1)]
		public int preStoryID;

		[fsSerializeAs("s2")]
		[MemoryPackOrder(2)]
		public int postStoryID;

		[fsSerializeAs("fo")]
		[MemoryPackOrder(3)]
		public bool bForceOpen;

		static AT_ShowTeamEditor()
		{
			AT_ShowTeamEditor.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2309_default;
			__obf_state_2309_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowTeamEditor[]>)(new ArrayFormatter<AT_ShowTeamEditor>()));
				return;
			__obf_state_2309_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowTeamEditor>())
				{
					goto __obf_state_2309_0;
				}
				goto IL_001e;
			__obf_state_2309_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowTeamEditor>)(new AT_ShowTeamEditorFormatter()));
				goto IL_001e;
			__obf_state_2309_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowTeamEditor[]>())
					{
						goto __obf_state_2309_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_2309_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowTeamEditor? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.duration, in value.preStoryID, in value.postStoryID, in value.bForceOpen);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowTeamEditor? value)
		{
			int num = 44;
			FP fP = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			int num3 = default;
			bool flag = default;
			bool isUserDisabled = default;
			int num2 = default;
			AT_ShowTeamEditor aT_ShowTeamEditor = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					value.duration = fP;
					goto IL_02e0;
				case 15:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_064f;
				case 23:
					b2 = (byte)num4;
					num = ((b != b2) ? 26 : 18);
					break;
				case 1:
					if (value != null)
					{
						goto IL_01da;
					}
					goto IL_075c;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_00fe;
				case 35:
					value.postStoryID = num3;
					goto IL_0738;
				case 9:
					value.bForceOpen = flag;
					goto IL_03c9;
				case 7:
					num = ((value == null) ? 8 : 3);
					break;
				case 39:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_03c9;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 5)
					{
					}
					goto IL_00fe;
				case 28:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0600;
				case 5:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0547;
				case 26:
					num = ((b <= b2) ? 7 : 10);
					break;
				case 6:
					value.duration = fP;
					goto IL_0547;
				case 4:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_02e0;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.duration = fP;
					value.preStoryID = num2;
					value.postStoryID = num3;
					value.bForceOpen = flag;
					goto IL_03c9;
				case 3:
					isUserDisabled = value._isUserDisabled;
					fP = value.duration;
					num2 = value.preStoryID;
					num3 = value.postStoryID;
					flag = value.bForceOpen;
					goto IL_0644;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 22;
						break;
					}
					goto IL_00fe;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_00fe;
				case 17:
					isUserDisabled = value._isUserDisabled;
					fP = value.duration;
					num2 = value.preStoryID;
					num3 = value.postStoryID;
					flag = value.bForceOpen;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_01da;
				case 32:
					value.preStoryID = num2;
					goto IL_0136;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_041c;
				case 20:
					value.bForceOpen = flag;
					goto IL_03c9;
				case 38:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_041c;
				case 30:
					return;
				case 43:
					value.postStoryID = num3;
					goto IL_03d5;
				case 13:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03d5;
				case 19:
					value = null;
					goto IL_03c9;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0738;
				case 37:
					value.preStoryID = num2;
					goto IL_064f;
				case 42:
					value = new AT_ShowTeamEditor();
					num = (MemoryPackSerializer.release ? 28 : 38);
					break;
				case 2:
				{
					AT_ShowTeamEditor? obj = value;
					if (obj == null)
					{
						aT_ShowTeamEditor = obj;
						num = 30;
					}
					else
					{
						aT_ShowTeamEditor = obj;
						num = 25;
					}
					break;
				}
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_00fe;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num4 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 23;
					}
					else
					{
						num = 19;
					}
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 5;
					goto IL_00fe;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_0600;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_00fe;
				case 18:
					num = ((value != null) ? 17 : 11);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP, int, int, bool>(out isUserDisabled, out fP, out num2, out num3, out flag);
					goto IL_075c;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowTeamEditor)), ((b2)), ((b)));
					goto IL_03c9;
				case 21:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_03c9;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					fP = default;
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0644;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_00fe;
				case 27:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0136;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_00fe;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_00fe;
				case 25:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowTeamEditor)).OnAfterDeserialize();
						return;
					}
					IL_02e0:
					num = 27;
					break;
					IL_00fe:
					num = 1;
					break;
					IL_01da:
					num = 0;
					break;
					IL_075c:
					num = 42;
					break;
					IL_0547:
					num = 15;
					break;
					IL_0600:
					num = 5;
					break;
					IL_064f:
					num = 13;
					break;
					IL_03d5:
					num = 39;
					break;
					IL_041c:
					num = 4;
					break;
					IL_0136:
					num = 14;
					break;
					IL_03c9:
					num = 2;
					break;
					IL_0644:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 29);
						break;
					}
					goto IL_00fe;
					IL_0738:
					num = 21;
					break;
				}
			}
		}
	}
}
