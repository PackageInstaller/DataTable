namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("相机震动", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_CameraShake : SimpleTask, IResourceMapping, IMemoryPackable<AT_CameraShake>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_CameraShakeFormatter : MemoryPackFormatter<AT_CameraShake>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CameraShake value)
			{
				AT_CameraShake.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_CameraShake value)
			{
				AT_CameraShake.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("duration")]
		[MemoryPackOrder(0)]
		public float duration;

		[fsSerializeAs("dampDuration")]
		[MemoryPackOrder(1)]
		public float dampDuration;

		[fsSerializeAs("_camShakeProfileKey")]
		[MemoryPackOrder(2)]
		[ResourceMapping(EResourceMappingType.Asset, 0)]
		public string _camShakeProfileKey = "";

		[fsSerializeAs("amplitudePosX")]
		[MemoryPackOrder(3)]
		public float amplitudePosX = 1908845755;

		[fsSerializeAs("amplitudePosY")]
		[MemoryPackOrder(4)]
		public float amplitudePosY = 1908845755;

		[fsSerializeAs("amplitudePosZ")]
		[MemoryPackOrder(5)]
		public float amplitudePosZ = 1908845755;

		[fsSerializeAs("amplitudeRoTX")]
		[MemoryPackOrder(6)]
		public float amplitudeRoTX = 1908845755;

		[fsSerializeAs("amplitudeRoTY")]
		[MemoryPackOrder(7)]
		public float amplitudeRoTY = 1908845755;

		[fsSerializeAs("amplitudeRoTZ")]
		[MemoryPackOrder(8)]
		public float amplitudeRoTZ = 1908845755;

		public string CamShakeProfileKey => _camShakeProfileKey;

		public NoiseSettings NoiseProfile
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(((AT_CameraShake)(this)).CamShakeProfileKey))
						{
							return null;
						}
						break;
					case 0:
						return AssetCache.GetCachedAssetAutoLoad<NoiseSettings>((string)(((AT_CameraShake)(this)).CamShakeProfileKey));
					}
					num = 0;
				}
			}
		}

		static AT_CameraShake()
		{
			AT_CameraShake.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_720_default;
			__obf_state_720_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CameraShake[]>)(new ArrayFormatter<AT_CameraShake>()));
				return;
			__obf_state_720_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_CameraShake[]>())
				{
					goto __obf_state_720_1;
				}
				return;
			__obf_state_720_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_CameraShake>())
				{
					goto __obf_state_720_2;
				}
				goto IL_001e;
			__obf_state_720_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CameraShake>)(new AT_CameraShakeFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_720_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CameraShake? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.duration, in value.dampDuration);
			writer.WriteString(value._camShakeProfileKey);
			writer.WriteUnmanaged(in value.amplitudePosX, in value.amplitudePosY, in value.amplitudePosZ, in value.amplitudeRoTX, in value.amplitudeRoTY, in value.amplitudeRoTZ);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_CameraShake? value)
		{
			int num = 54;
			byte b = default;
			float num6 = default;
			bool isUserDisabled = default;
			float num5 = default;
			float num7 = default;
			float num8 = default;
			float num2 = default;
			float num9 = default;
			float num10 = default;
			float num11 = default;
			string camShakeProfileKey = default;
			byte b2 = default;
			int num4 = default;
			AT_CameraShake aT_CameraShake = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 55:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0c63;
				case 20:
					value.duration = num6;
					goto IL_0c2a;
				case 0:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_06ed;
				case 31:
					isUserDisabled = value._isUserDisabled;
					num6 = value.duration;
					num5 = value.dampDuration;
					camShakeProfileKey = value._camShakeProfileKey;
					num7 = value.amplitudePosX;
					num8 = value.amplitudePosY;
					num2 = value.amplitudePosZ;
					num9 = value.amplitudeRoTX;
					num10 = value.amplitudeRoTY;
					num11 = value.amplitudeRoTZ;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					camShakeProfileKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num11)));
					goto IL_0a7d;
				case 61:
					if (8 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0a58;
				case 11:
					value.amplitudeRoTX = num9;
					goto IL_095d;
				case 12:
					value.amplitudeRoTY = num10;
					goto IL_05b7;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_0c06;
				case 53:
					num = ((b > b2) ? 41 : 5);
					break;
				case 56:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0941;
				case 50:
					b2 = (byte)num4;
					num = ((b != b2) ? 53 : 75);
					break;
				case 30:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_06c4;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_0a89;
				case 67:
					camShakeProfileKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 59;
						break;
					}
					goto IL_0c06;
				case 76:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0c2a;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.duration = num6;
					value.dampDuration = num5;
					value._camShakeProfileKey = camShakeProfileKey;
					value.amplitudePosX = num7;
					value.amplitudePosY = num8;
					value.amplitudePosZ = num2;
					value.amplitudeRoTX = num9;
					value.amplitudeRoTY = num10;
					value.amplitudeRoTZ = num11;
					goto IL_05e7;
				case 62:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_098f;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0c06;
				case 16:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0765;
				case 78:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0434;
				case 63:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0a71;
				case 44:
					num3 = 10;
					goto IL_0cd0;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_0c06;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, float, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(float*)((UIntPtr)(&num6)), out *(float*)((UIntPtr)(&num5)));
					camShakeProfileKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, float, float, float, float, float>(out *(float*)((UIntPtr)(&num7)), out *(float*)((UIntPtr)(&num8)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num9)), out *(float*)((UIntPtr)(&num10)), out *(float*)((UIntPtr)(&num11)));
					goto IL_0167;
				case 45:
					value._isUserDisabled = isUserDisabled;
					goto IL_0c63;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0c06;
				case 48:
					if (8 <= b)
					{
						num = 11;
						break;
					}
					goto IL_095d;
				case 69:
					return;
				case 9:
					value.amplitudeRoTZ = num11;
					goto IL_05e7;
				case 64:
					value.amplitudePosY = num8;
					goto IL_0a95;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num11)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_0c06;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 3)
					{
						num = 67;
						break;
					}
					goto IL_0c06;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0c06;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0c06;
				case 37:
					value.amplitudeRoTY = num10;
					goto IL_05c3;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					if (b != 8)
					{
						num = 25;
						break;
					}
					goto IL_0c06;
				case 22:
					value.amplitudePosZ = num2;
					goto IL_04e3;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_0c06;
				case 43:
					if (value == null)
					{
						goto IL_0167;
					}
					goto IL_0a7d;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b != 9)
					{
						num = 70;
						break;
					}
					goto IL_0c06;
				case 74:
					value = new AT_CameraShake();
					num = ((!MemoryPackSerializer.release) ? 55 : 66);
					break;
				case 33:
					value._camShakeProfileKey = camShakeProfileKey;
					goto IL_098f;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					if (b != 8)
					{
						num = 29;
						break;
					}
					goto IL_0c06;
				case 1:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05b7;
				case 6:
					value.amplitudePosY = num8;
					goto IL_0941;
				case 39:
					value.dampDuration = num5;
					goto IL_015b;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b != 9)
					{
						num = 3;
						break;
					}
					goto IL_0c06;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_0c06;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num11)));
					_ = 10;
					goto IL_0c06;
				case 40:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05c3;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_CameraShake)), ((b2)), ((b)));
					goto IL_05e7;
				case 5:
					num = ((value != null) ? 23 : 58);
					break;
				case 8:
					if (10 <= b)
					{
						num = 9;
						break;
					}
					goto IL_05e7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 44);
					}
					else
					{
						num = 19;
					}
					break;
				case 38:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_015b;
				case 35:
					value._camShakeProfileKey = camShakeProfileKey;
					goto IL_0434;
				case 49:
					value.amplitudeRoTZ = num11;
					goto IL_05e7;
				case 66:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0a89;
				case 36:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_05db;
				case 7:
					value.duration = num6;
					goto IL_05db;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b != 6)
					{
						num = 21;
						break;
					}
					goto IL_0c06;
				case 68:
					value.amplitudeRoTX = num9;
					goto IL_0a58;
				case 72:
					if (6 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0a95;
				case 19:
					value = null;
					goto IL_05e7;
				case 58:
					isUserDisabled = (byte)(0) != 0;
					num6 = 1913848805;
					num5 = 1913848805;
					camShakeProfileKey = null;
					num7 = 1913848805;
					num8 = 1913848805;
					num2 = 1913848805;
					num9 = 1913848805;
					num10 = 1913848805;
					num11 = 1913848805;
					goto IL_038e;
				case 73:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_05e7;
				case 34:
					value.amplitudePosX = num7;
					goto IL_06c4;
				case 24:
					value.amplitudePosX = num7;
					goto IL_0a71;
				case 10:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04e3;
				case 13:
				{
					AT_CameraShake? obj = value;
					if (obj == null)
					{
						aT_CameraShake = obj;
						num = 69;
					}
					else
					{
						aT_CameraShake = obj;
						num = 65;
					}
					break;
				}
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_0c06;
				case 23:
					isUserDisabled = value._isUserDisabled;
					num6 = value.duration;
					num5 = value.dampDuration;
					camShakeProfileKey = value._camShakeProfileKey;
					num7 = value.amplitudePosX;
					num8 = value.amplitudePosY;
					num2 = value.amplitudePosZ;
					num9 = value.amplitudeRoTX;
					num10 = value.amplitudeRoTY;
					num11 = value.amplitudeRoTZ;
					goto IL_038e;
				case 14:
					num3 = 10;
					goto IL_0cd0;
				case 47:
					camShakeProfileKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_0c06;
				case 18:
					value.dampDuration = num5;
					goto IL_0765;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 77;
						break;
					}
					goto IL_0c06;
				case 75:
					num = ((value == null) ? 52 : 31);
					break;
				case 17:
					value.amplitudePosZ = num2;
					goto IL_06ed;
				case 65:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_CameraShake)).OnAfterDeserialize();
						return;
					}
					IL_0c06:
					num = 43;
					break;
					IL_0cd0:
					num4 = num3;
					num = 50;
					break;
					IL_0a71:
					num = 56;
					break;
					IL_05b7:
					num = 8;
					break;
					IL_0434:
					num = 30;
					break;
					IL_038e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 71 : 28);
						break;
					}
					goto IL_0c06;
					IL_0765:
					num = 78;
					break;
					IL_095d:
					num = 40;
					break;
					IL_05db:
					num = 16;
					break;
					IL_098f:
					num = 63;
					break;
					IL_05e7:
					num = 13;
					break;
					IL_0a58:
					num = 1;
					break;
					IL_0a89:
					num = 76;
					break;
					IL_015b:
					num = 62;
					break;
					IL_06c4:
					num = 72;
					break;
					IL_0a7d:
					num = 26;
					break;
					IL_0c63:
					num = 36;
					break;
					IL_04e3:
					num = 61;
					break;
					IL_0941:
					num = 0;
					break;
					IL_05c3:
					num = 73;
					break;
					IL_06ed:
					num = 48;
					break;
					IL_0a95:
					num = 10;
					break;
					IL_0c2a:
					num = 38;
					break;
					IL_0167:
					num = 74;
					break;
				}
			}
		}
	}
}
