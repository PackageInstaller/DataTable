namespace VGame.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class SettingsData : IMemoryPackable<SettingsData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SettingsDataFormatter : MemoryPackFormatter<SettingsData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SettingsData value)
			{
				SettingsData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SettingsData value)
			{
				SettingsData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public GraphicsLevel GraphicsLevel { get; set; }

		[MemoryPackOrder(1)]
		public float StrangeScreenAdp { get; set; }

		[MemoryPackOrder(2)]
		public bool AutoJumpReadPlot { get; set; }

		[MemoryPackOrder(3)]
		public float MainVolume { get; set; }

		[MemoryPackOrder(4)]
		public float SoundEffectVolume { get; set; }

		[MemoryPackOrder(5)]
		public float MusicVolume { get; set; }

		[MemoryPackOrder(6)]
		public float VoiceVolume { get; set; }

		[MemoryPackOrder(7)]
		public float UIVolume { get; set; }

		[MemoryPackOrder(9)]
		public List<QualityDetailRecord> QualityDetails { get; set; }

		public bool HasAnyQualityDetail()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((SettingsData)(this)).QualityDetails.Count > 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((((SettingsData)(this)).QualityDetails == null) ? 0 : 1);
			}
		}

		public bool TryGetQualityDetail(string name, out QualityDetailRecord record)
		{
			int num = 6;
			int num2 = default;
			QualityDetailRecord qualityDetailRecord = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0036;
				case 4:
					num = ((num2 >= ((SettingsData)(this)).QualityDetails.Count) ? 2 : 8);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					record = null;
					if (!string.IsNullOrEmpty(name))
					{
						num = 3;
						break;
					}
					goto IL_0067;
				case 5:
					if (!(((QualityDetailRecord)(qualityDetailRecord)).Name != name))
					{
						num = 7;
						break;
					}
					goto IL_003e;
				case 7:
					record = qualityDetailRecord;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0036;
				case 8:
					qualityDetailRecord = ((SettingsData)(this)).QualityDetails[num2];
					if (qualityDetailRecord != null)
					{
						num = 5;
						break;
					}
					goto IL_003e;
				case 3:
					if (((SettingsData)(this)).QualityDetails != null)
					{
						num = 9;
						break;
					}
					goto IL_0067;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_003e:
					num = 0;
					break;
					IL_0036:
					num = 4;
					break;
					IL_0067:
					num = 1;
					break;
				}
			}
		}

		public unsafe QualityDetailRecord GetOrAddQualityDetail(string name)
		{
			QualityDetailRecord qualityDetailRecord2 = default;
						goto __obf_state_1200_default;
			__obf_state_1200_3:
				((SettingsData)(this)).QualityDetails = (List<QualityDetailRecord>)(new List<QualityDetailRecord>());
				goto IL_001e;
			__obf_state_1200_2:
				if (((SettingsData)(this)).QualityDetails == null)
				{
					goto __obf_state_1200_3;
				}
				goto IL_001e;
			__obf_state_1200_default:
				if (((SettingsData)(this)).TryGetQualityDetail((string)(name), out *(QualityDetailRecord*)((UIntPtr)(&qualityDetailRecord2))))
				{
					return qualityDetailRecord2;
				}
				goto __obf_state_1200_2;
			__obf_state_1200_0:
				{
					QualityDetailRecord qualityDetailRecord = new QualityDetailRecord();
					((QualityDetailRecord)(qualityDetailRecord)).Name = (string)(name);
					((QualityDetailRecord)(qualityDetailRecord)).Level = (ExprUtility.Multiply((-1691519837), (0)));
					((QualityDetailRecord)(qualityDetailRecord)).ConfigJson = (string)(string.Empty);
					qualityDetailRecord2 = qualityDetailRecord;
					((SettingsData)(this)).QualityDetails.Add(qualityDetailRecord2);
					return qualityDetailRecord2;
				}
			IL_001e:
				goto __obf_state_1200_0;


		}

		public unsafe void ClearQualityDetailConfig(string name)
		{
			int num = 0;
			QualityDetailRecord qualityDetailRecord = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((SettingsData)(this)).TryGetQualityDetail((string)(name), out *(QualityDetailRecord*)((UIntPtr)(&qualityDetailRecord))))
					{
						return;
					}
					break;
				case 1:
					((QualityDetailRecord)(qualityDetailRecord)).ConfigJson = (string)(string.Empty);
					return;
				}
				num = 1;
			}
		}

		static SettingsData()
		{
			SettingsData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1201_default;
			__obf_state_1201_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SettingsData[]>())
				{
					goto __obf_state_1201_1;
				}
				goto IL_00c1;
			__obf_state_1201_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SettingsData>())
				{
					goto __obf_state_1201_6;
				}
				goto IL_00b6;
			__obf_state_1201_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SettingsData>)(new SettingsDataFormatter()));
				goto IL_00b6;
			__obf_state_1201_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SettingsData[]>)(new ArrayFormatter<SettingsData>()));
				goto IL_00c1;
			__obf_state_1201_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<QualityDetailRecord>>())
				{
					goto __obf_state_1201_3;
				}
				return;
			__obf_state_1201_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<QualityDetailRecord>>)(new ListFormatter<QualityDetailRecord>()));
				return;
			__obf_state_1201_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GraphicsLevel>)(new UnmanagedFormatter<GraphicsLevel>()));
				goto IL_002e;
			__obf_state_1201_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GraphicsLevel>())
					{
						goto __obf_state_1201_5;
					}
					goto IL_002e;
				}
			IL_00b6:
				goto __obf_state_1201_0;
			IL_002e:
				goto __obf_state_1201_4;
			IL_00c1:
				goto __obf_state_1201_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SettingsData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader<GraphicsLevel, float, bool, float, float, float, float, float>(propertyCount, ((SettingsData)(value)).GraphicsLevel, ((SettingsData)(value)).StrangeScreenAdp, ((SettingsData)(value)).AutoJumpReadPlot, ((SettingsData)(value)).MainVolume, ((SettingsData)(value)).SoundEffectVolume, ((SettingsData)(value)).MusicVolume, ((SettingsData)(value)).VoiceVolume, ((SettingsData)(value)).UIVolume);
			ListFormatter.SerializePackable(ref writer, ((SettingsData)(value)).QualityDetails);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SettingsData? value)
		{
			int num = 47;
			float num5 = default;
			byte b = default;
			bool flag = default;
			List<QualityDetailRecord> list = default;
			int num8 = default;
			float num6 = default;
			float num2 = default;
			GraphicsLevel graphicsLevel = default;
			float num4 = default;
			float num7 = default;
			float num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					num = ((value == null) ? 18 : 42);
					break;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 38;
						break;
					}
					goto IL_0696;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_0696;
				case 25:
					ListFormatter.DeserializePackable(ref reader, ref *(List<QualityDetailRecord?>?*)((UIntPtr)(&list)));
					if (b != 9)
					{
					}
					goto IL_0696;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 62;
						break;
					}
					num8 = (MemoryPackSerializer.release ? 9 : 9);
					num = 21;
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0696;
				case 24:
					if (3 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0b82;
				case 65:
					((SettingsData)(value)).SoundEffectVolume = (num6);
					goto IL_020c;
				case 56:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_02a2;
				case 12:
					((SettingsData)(value)).MainVolume = (num5);
					goto IL_0240;
				case 9:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0bc5;
				case 5:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0547;
				case 11:
					if (5 <= b)
					{
						num = 65;
						break;
					}
					goto IL_020c;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_0696;
				case 28:
					((SettingsData)(value)).MusicVolume = (num2);
					goto IL_0979;
				case 39:
					((SettingsData)(value)).SoundEffectVolume = (num6);
					goto IL_0a66;
				case 8:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0647;
				case 51:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0240;
				case 64:
					graphicsLevel = ((SettingsData)(value)).GraphicsLevel;
					num4 = ((SettingsData)(value)).StrangeScreenAdp;
					flag = ((SettingsData)(value)).AutoJumpReadPlot;
					num5 = ((SettingsData)(value)).MainVolume;
					num6 = ((SettingsData)(value)).SoundEffectVolume;
					num2 = ((SettingsData)(value)).MusicVolume;
					num7 = ((SettingsData)(value)).VoiceVolume;
					num3 = ((SettingsData)(value)).UIVolume;
					list = ((SettingsData)(value)).QualityDetails;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GraphicsLevel>(out *(GraphicsLevel*)((UIntPtr)(&graphicsLevel)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<QualityDetailRecord?>?*)((UIntPtr)(&list)));
					goto IL_073e;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0696;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0696;
				case 27:
					((SettingsData)(value)).MainVolume = (num5);
					goto IL_0781;
				case 44:
					((SettingsData)(value)).StrangeScreenAdp = (num4);
					goto IL_0bc5;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_0696;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_0696;
				case 62:
					value = null;
					return;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GraphicsLevel, float, bool, float, float, float, float, float>(out *(GraphicsLevel*)((UIntPtr)(&graphicsLevel)), out *(float*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag)), out *(float*)((UIntPtr)(&num5)), out *(float*)((UIntPtr)(&num6)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num7)), out *(float*)((UIntPtr)(&num3)));
					list = ListFormatter.DeserializePackable<QualityDetailRecord>(ref reader);
					goto IL_08f0;
				case 22:
					((SettingsData)(value)).MusicVolume = (num2);
					goto IL_0547;
				case 16:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0a66;
				case 23:
					if (8 <= b)
					{
						num = 53;
						break;
					}
					goto IL_067e;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 7)
					{
						num = 35;
						break;
					}
					goto IL_0696;
				case 26:
					((SettingsData)(value)).VoiceVolume = (num7);
					goto IL_018b;
				case 13:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_02d2;
				case 61:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03ca;
				case 15:
					((SettingsData)(value)).GraphicsLevel = (GraphicsLevel)((int)graphicsLevel);
					((SettingsData)(value)).StrangeScreenAdp = (num4);
					((SettingsData)(value)).AutoJumpReadPlot = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((SettingsData)(value)).MainVolume = (num5);
					((SettingsData)(value)).SoundEffectVolume = (num6);
					((SettingsData)(value)).MusicVolume = (num2);
					((SettingsData)(value)).VoiceVolume = (num7);
					((SettingsData)(value)).UIVolume = (num3);
					((SettingsData)(value)).QualityDetails = (List<QualityDetailRecord>)(list);
					return;
				case 63:
					num = ((value == null) ? 2 : 64);
					break;
				case 53:
					((SettingsData)(value)).UIVolume = (num3);
					goto IL_067e;
				case 20:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0781;
				case 32:
					((SettingsData)(value)).QualityDetails = (List<QualityDetailRecord>)(list);
					return;
				case 34:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0a05;
				case 1:
					((SettingsData)(value)).VoiceVolume = (num7);
					goto IL_035e;
				case 42:
					graphicsLevel = ((SettingsData)(value)).GraphicsLevel;
					num4 = ((SettingsData)(value)).StrangeScreenAdp;
					flag = ((SettingsData)(value)).AutoJumpReadPlot;
					num5 = ((SettingsData)(value)).MainVolume;
					num6 = ((SettingsData)(value)).SoundEffectVolume;
					num2 = ((SettingsData)(value)).MusicVolume;
					num7 = ((SettingsData)(value)).VoiceVolume;
					num3 = ((SettingsData)(value)).UIVolume;
					list = ((SettingsData)(value)).QualityDetails;
					goto IL_0235;
				case 49:
					((SettingsData)(value)).AutoJumpReadPlot = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_02d2;
				case 59:
					((SettingsData)(value)).GraphicsLevel = (GraphicsLevel)((int)graphicsLevel);
					goto IL_0a05;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0696;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SettingsData)), ((b2)), ((b)));
					return;
				case 3:
					((SettingsData)(value)).StrangeScreenAdp = (num4);
					goto IL_03ca;
				case 54:
					if (value != null)
					{
						goto IL_073e;
					}
					goto IL_08f0;
				case 10:
					if (9 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 57:
					((SettingsData)(value)).AutoJumpReadPlot = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0b82;
				case 21:
					b2 = (byte)num8;
					num = ((b != b2) ? 66 : 63);
					break;
				case 33:
					((SettingsData)(value)).GraphicsLevel = (GraphicsLevel)((int)graphicsLevel);
					goto IL_0647;
				case 40:
					((SettingsData)(value)).QualityDetails = (List<QualityDetailRecord>)(list);
					return;
				case 66:
					num = ((b > b2) ? 37 : 45);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_0696;
				case 18:
					graphicsLevel = (GraphicsLevel)(0);
					num4 = 1913848805;
					flag = (byte)(0) != 0;
					num5 = 1913848805;
					num6 = 1913848805;
					num2 = 1913848805;
					num7 = 1913848805;
					num3 = 1913848805;
					list = null;
					goto IL_0235;
				case 14:
					if (9 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_0696;
				case 67:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_035e;
				case 48:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0979;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GraphicsLevel>(out *(GraphicsLevel*)((UIntPtr)(&graphicsLevel)));
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0696;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 25;
						break;
					}
					goto IL_0696;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GraphicsLevel>(out *(GraphicsLevel*)((UIntPtr)(&graphicsLevel)));
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_0696;
				case 17:
					value = new SettingsData();
					num = ((!MemoryPackSerializer.release) ? 8 : 34);
					break;
				case 19:
					ListFormatter.DeserializePackable(ref reader, ref *(List<QualityDetailRecord?>?*)((UIntPtr)(&list)));
					_ = 9;
					goto IL_0696;
				case 31:
					((SettingsData)(value)).UIVolume = (num3);
					goto IL_02a2;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 19;
						break;
					}
					goto IL_0696;
				case 60:
					{
						if (7 <= b)
						{
							num = 26;
							break;
						}
						goto IL_018b;
					}
					IL_073e:
					num = 15;
					break;
					IL_0b82:
					num = 51;
					break;
					IL_0647:
					num = 61;
					break;
					IL_0a66:
					num = 5;
					break;
					IL_0979:
					num = 60;
					break;
					IL_0696:
					num = 54;
					break;
					IL_0235:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 43);
						break;
					}
					goto IL_0696;
					IL_035e:
					num = 56;
					break;
					IL_0547:
					num = 67;
					break;
					IL_0a05:
					num = 9;
					break;
					IL_0bc5:
					num = 24;
					break;
					IL_03ca:
					num = 13;
					break;
					IL_0240:
					num = 11;
					break;
					IL_02d2:
					num = 20;
					break;
					IL_018b:
					num = 23;
					break;
					IL_067e:
					num = 14;
					break;
					IL_02a2:
					num = 10;
					break;
					IL_08f0:
					num = 17;
					break;
					IL_020c:
					num = 48;
					break;
					IL_0781:
					num = 16;
					break;
				}
			}
		}
	}
}
