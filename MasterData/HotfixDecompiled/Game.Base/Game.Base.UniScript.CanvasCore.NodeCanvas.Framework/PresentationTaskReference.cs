namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[DoNotList]
	[MemoryPackable(GenerateType.Object)]
	public class PresentationTaskReference : SimpleTask, IMemoryPackable<PresentationTaskReference>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PresentationTaskReferenceFormatter : MemoryPackFormatter<PresentationTaskReference>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PresentationTaskReference value)
			{
				PresentationTaskReference.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PresentationTaskReference value)
			{
				PresentationTaskReference.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(PresentationTaskReference?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("presentationType")]
		[MemoryPackOrder(0)]
		public int TypeId;

		public override int PresentationType => TypeId;

		internal static fsData RewriteUnavailableTask(Type storageType, fsData data, Func<Type, bool> ignoreType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 16;
				goto IL_000c;
			}
			goto IL_01f8;
			IL_01f8:
			num = 21;
			goto IL_000c;
			IL_000c:
			fsData fsData13 = default;
			Dictionary<string, fsData> dictionary5 = default;
			object obj5 = default;
			fsData fsData11 = default;
			fsData fsData19 = default;
			fsData fsData8 = default;
			Dictionary<string, fsData> dictionary4 = default;
			object obj4 = default;
			fsData fsData10 = default;
			Dictionary<string, fsData> dictionary10 = default;
			fsData value2 = default;
			fsData fsData21 = default;
			fsData value = default;
			fsData fsData2 = default;
			fsData fsData18 = default;
			Dictionary<string, fsData> dictionary9 = default;
			object obj8 = default;
			fsData fsData17 = default;
			Dictionary<string, fsData> dictionary7 = default;
			fsData fsData4 = default;
			Dictionary<string, fsData> dictionary2 = default;
			object obj2 = default;
			fsData fsData6 = default;
			long num3 = default;
			Type type = default;
			int num2 = default;
			while (true)
			{
				fsData fsData22;
				int num4;
				fsData fsData20;
				fsData fsData15;
				Dictionary<string, fsData> dictionary8;
				object obj7;
				fsData fsData16;
				fsData fsData14;
				Dictionary<string, fsData> dictionary6;
				object obj6;
				fsData fsData12;
				fsData fsData3;
				Dictionary<string, fsData> dictionary;
				object obj;
				fsData fsData5;
				fsData fsData7;
				Dictionary<string, fsData> dictionary3;
				object obj3;
				fsData fsData9;
				switch (num)
				{
				case 18:
					fsData22 = fsData13;
					dictionary5[(string)obj5] = fsData11;
					goto IL_0476;
				case 17:
					if (!Enum.IsDefined(typeof(PresentationTaskKind), (int)((fsData)(fsData19)).AsInt64))
					{
						goto IL_03a3;
					}
					num = 5;
					continue;
				case 9:
					fsData22 = fsData8;
					dictionary4[(string)obj4] = fsData10;
					if (dictionary10.TryGetValue("_isDisabled", out value2))
					{
						fsData21 = fsData22;
						num = 6;
						continue;
					}
					goto IL_0476;
				case 14:
					num4 = 1;
					goto IL_03e2;
				case 11:
					fsData20 = fsData21;
					if (dictionary10.TryGetValue("$id", out value))
					{
						fsData2 = fsData20;
						num = 1;
						continue;
					}
					goto IL_04ba;
				case 0:
					fsData15 = fsData18;
					dictionary8 = dictionary9;
					obj7 = obj8;
					fsData16 = fsData17;
					TraceRt.WS((142443022));
					goto IL_0404;
				case 6:
					fsData14 = fsData21;
					dictionary6 = dictionary7;
					obj6 = "_isDisabled";
					fsData12 = value2;
					if (TraceRt.On)
					{
						fsData11 = fsData12;
						obj5 = obj6;
						dictionary5 = dictionary6;
						fsData13 = fsData14;
						num = 22;
						continue;
					}
					goto IL_0462;
				case 23:
					fsData20 = fsData4;
					dictionary2[(string)obj2] = fsData6;
					goto IL_04ba;
				case 22:
					fsData14 = fsData13;
					dictionary6 = dictionary5;
					obj6 = obj5;
					fsData12 = fsData11;
					TraceRt.WS((ExprUtility.Add((1421625932), (-903805209))));
					goto IL_0462;
				case 3:
					if (fsSerializer.IsTypeSpecified((fsData)(data)))
					{
						num = 19;
						continue;
					}
					goto IL_036b;
				case 21:
					if (!(storageType != typeof(SimpleTask)))
					{
						num = 3;
						continue;
					}
					goto IL_036b;
				case 20:
					num3 = ((fsData)(fsData19)).AsInt64;
					if (num3 >= 0)
					{
						num = 15;
						continue;
					}
					goto IL_03a3;
				case 7:
					num4 = (((ignoreType(type) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_03e2;
				case 1:
					fsData3 = fsData2;
					dictionary = dictionary7;
					obj = "$id";
					fsData5 = value;
					if (TraceRt.On)
					{
						fsData6 = fsData5;
						obj2 = obj;
						dictionary2 = dictionary;
						fsData4 = fsData3;
						num = 10;
						continue;
					}
					goto IL_04a6;
				case 19:
					dictionary10 = ((fsData)(data)).AsDictionary;
					fsData19 = dictionary10["$type"];
					if (((fsData)(fsData19)).IsInt64)
					{
						num = 20;
						continue;
					}
					goto IL_03a3;
				case 8:
					fsData7 = fsData18;
					dictionary9[(string)obj8] = fsData17;
					dictionary3 = dictionary7;
					obj3 = "presentationType";
					fsData9 = fsData19;
					if (TraceRt.On)
					{
						fsData10 = fsData9;
						obj4 = obj3;
						dictionary4 = dictionary3;
						fsData8 = fsData7;
						num = 4;
						continue;
					}
					goto IL_042c;
				case 5:
					type = TypeIdResolver.GetTypeById((Type)(storageType), (((ushort)((fsData)(fsData19)).AsInt64)));
					if (type != null)
					{
						num = ((ignoreType != null) ? 7 : 14);
						continue;
					}
					goto IL_0179;
				case 2:
					fsData15 = fsData.CreateDictionary();
					dictionary7 = ((fsData)(fsData15)).AsDictionary;
					dictionary8 = dictionary7;
					obj7 = "$type";
					fsData16 = new fsData(TypeIdResolver.GetIdByType((Type)(storageType), (Type)(typeof(PresentationTaskReference))));
					if (TraceRt.On)
					{
						fsData17 = fsData16;
						obj8 = obj7;
						dictionary9 = dictionary8;
						fsData18 = fsData15;
						num = 0;
						continue;
					}
					goto IL_0404;
				case 15:
					if (num3 <= 65535)
					{
						num = 17;
						continue;
					}
					goto IL_03a3;
				case 12:
					if (num2 != 0)
					{
						return data;
					}
					goto IL_0179;
				case 4:
					fsData7 = fsData8;
					dictionary3 = dictionary4;
					obj3 = obj4;
					fsData9 = fsData10;
					TraceRt.WS((ExprUtility.Xor((1996539510), (2071218011))));
					goto IL_042c;
				case 10:
					fsData3 = fsData4;
					dictionary = dictionary2;
					obj = obj2;
					fsData5 = fsData6;
					TraceRt.WS((247656361));
					goto IL_04a6;
				case 13:
					{
						return fsData2;
					}
					IL_03a3:
					return data;
					IL_0462:
					fsData11 = fsData12;
					obj5 = obj6;
					dictionary5 = dictionary6;
					fsData13 = fsData14;
					num = 18;
					continue;
					IL_0404:
					fsData17 = fsData16;
					obj8 = obj7;
					dictionary9 = dictionary8;
					fsData18 = fsData15;
					num = 8;
					continue;
					IL_0476:
					fsData21 = fsData22;
					num = 11;
					continue;
					IL_0179:
					num = 2;
					continue;
					IL_04ba:
					fsData2 = fsData20;
					num = 13;
					continue;
					IL_042c:
					fsData10 = fsData9;
					obj4 = obj3;
					dictionary4 = dictionary3;
					fsData8 = fsData7;
					num = 9;
					continue;
					IL_03e2:
					num2 = num4;
					num = 12;
					continue;
					IL_04a6:
					fsData6 = fsData5;
					obj2 = obj;
					dictionary2 = dictionary;
					fsData4 = fsData3;
					num = 23;
					continue;
					IL_036b:
					return data;
				}
				break;
			}
			TraceRt.E0((116733706));
			goto IL_01f8;
		}

		static PresentationTaskReference()
		{
			PresentationTaskReference.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_242_default;
			__obf_state_242_2:
				if (!MemoryPackFormatterProvider.IsRegistered<PresentationTaskReference[]>())
				{
					goto __obf_state_242_3;
				}
				return;
			__obf_state_242_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PresentationTaskReference>())
				{
					goto __obf_state_242_1;
				}
				goto IL_0064;
			__obf_state_242_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PresentationTaskReference>)(new PresentationTaskReferenceFormatter()));
				goto IL_0064;
			__obf_state_242_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PresentationTaskReference[]>)(new ArrayFormatter<PresentationTaskReference>()));
					return;
				}
			IL_0064:
				goto __obf_state_242_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PresentationTaskReference? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.TypeId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PresentationTaskReference? value)
		{
			int num = 8;
			int typeId = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			bool isUserDisabled = default;
			PresentationTaskReference presentationTaskReference = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					value.TypeId = typeId;
					goto IL_009d;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 20 : 22);
					break;
				case 26:
					return;
				case 6:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					typeId = 0;
					goto IL_01d3;
				case 24:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_02fe;
				case 12:
					value._isUserDisabled = isUserDisabled;
					value.TypeId = typeId;
					goto IL_009d;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&typeId)));
					_ = 2;
					goto IL_01e7;
				case 14:
					value = null;
					goto IL_009d;
				case 3:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_009d;
				case 22:
					num = ((b <= b2) ? 19 : 4);
					break;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_02fe;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 14;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 2;
					break;
				case 20:
					num = ((value != null) ? 18 : 7);
					break;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_023e;
				case 15:
					value.TypeId = typeId;
					goto IL_009d;
				case 0:
					isUserDisabled = value._isUserDisabled;
					typeId = value.TypeId;
					goto IL_01d3;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&typeId)));
					goto IL_01a6;
				case 18:
					isUserDisabled = value._isUserDisabled;
					typeId = value.TypeId;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&typeId)));
					goto IL_01db;
				case 19:
					num = ((value != null) ? 0 : 6);
					break;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&typeId)));
					if (b != 2)
					{
					}
					goto IL_01e7;
				case 1:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_023e;
				case 17:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_009d;
				case 10:
					value = new PresentationTaskReference();
					num = (MemoryPackSerializer.release ? 24 : 1);
					break;
				case 5:
					if (value == null)
					{
						goto IL_01a6;
					}
					goto IL_01db;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(PresentationTaskReference)), ((b2)), ((b)));
					goto IL_009d;
				case 25:
				{
					PresentationTaskReference? obj = value;
					if (obj == null)
					{
						presentationTaskReference = obj;
						num = 26;
					}
					else
					{
						presentationTaskReference = obj;
						num = 23;
					}
					break;
				}
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_01e7;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_01e7;
				case 23:
					{
						((Task)(presentationTaskReference)).OnAfterDeserialize();
						return;
					}
					IL_01d3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 27);
						break;
					}
					goto IL_01e7;
					IL_02fe:
					num = 3;
					break;
					IL_009d:
					num = 25;
					break;
					IL_01db:
					num = 12;
					break;
					IL_01a6:
					num = 10;
					break;
					IL_023e:
					num = 17;
					break;
					IL_01e7:
					num = 5;
					break;
				}
			}
		}
	}
}
