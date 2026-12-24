namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class AudioSetting : IMemoryPackable<AudioSetting>, IMemoryPackFormatterRegister
	{
		public enum TriggerType
		{
			OnAwake,
			OnClick
		}

		[MemoryPack.Internal.Preserve]
		private sealed class AudioSettingFormatter : MemoryPackFormatter<AudioSetting>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AudioSetting value)
			{
				AudioSetting.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AudioSetting value)
			{
				AudioSetting.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("pos")]
		[MemoryPackOrder(0)]
		public Vector3 pos;

		[fsSerializeAs("rot")]
		[MemoryPackOrder(1)]
		public Quaternion rotation = Quaternion.identity;

		[UnityEngine.Header("音频设置")]
		[fsSerializeAs("bank")]
		[MemoryPackOrder(2)]
		public string soundBank = "";

		[Tooltip("支持搜索：点击下拉框后直接输入关键字即可快速筛选；下拉项悬浮时自动试听，离开/关闭下拉即停止")]
		[VGameOdinPopupAttr("SoundEventConfig", "(空)", "OnSoundEventChange", "OnSoundEventHoverEnter", "OnSoundEventHoverExit")]
		[fsSerializeAs("event")]
		[MemoryPackOrder(3)]
		public string soundEvent = "";

		[UnityEngine.Header("触发设置")]
		[fsSerializeAs("trigger")]
		[MemoryPackOrder(4)]
		public TriggerType triggerType;

		[fsSerializeAs("clickCenter")]
		[MemoryPackOrder(11)]
		public Vector3 clickColliderCenter = Vector3.zero;

		[fsSerializeAs("clickSize")]
		[MemoryPackOrder(12)]
		public Vector3 clickColliderSize = Vector3.one;

		public const float MIN_CLICK_COLLIDER_SIZE = 0.01f;

		[UnityEngine.Header("循环设置")]
		[fsSerializeAs("loop")]
		[MemoryPackOrder(5)]
		public bool loopEnabled;

		[fsSerializeAs("loopCount")]
		[MemoryPackOrder(6)]
		public int loopCount;

		[fsSerializeAs("loopDelay")]
		[MemoryPackOrder(7)]
		public int loopDelayMs;

		[UnityEngine.Header("场景管理")]
		[fsSerializeAs("stopOnLeave")]
		[MemoryPackOrder(8)]
		public bool stopOnSceneLeave = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[UnityEngine.Header("停播设置")]
		[fsSerializeAs("fadeMs")]
		[MemoryPackOrder(9)]
		public int stopFadeTimeMs = -1;

		[fsSerializeAs("fadeCurve")]
		[MemoryPackOrder(10)]
		public int fadeCurveType = 4;

		[MemoryPackIgnore]
		public string Summary
		{
			get
			{
				int num = 2;
				object obj = default;
				while (true)
				{
					string text;
					switch (num)
					{
					default:
						if (!string.IsNullOrEmpty(soundEvent))
						{
							num = 1;
							break;
						}
						text = "未设置事件";
						goto IL_0048;
					case 1:
						text = soundEvent;
						goto IL_0048;
					case 0:
						{
							return (string)obj + " ";
						}
						IL_0048:
						obj = text;
						num = 0;
						break;
					}
				}
			}
		}

		public GameObject CreateAudioGameObject(Transform parent = null, string name = "WwiseAudioPrefab")
		{
			GameObject gameObject = default;
						goto __obf_state_866_default;
			__obf_state_866_default:
				gameObject = new GameObject(name);
				((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if ((UnityEngine.Object)(parent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_866_1;
				}
				goto IL_0058;
			__obf_state_866_1:
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
				goto IL_0058;
			__obf_state_866_0:
				{
					((Transform)(((GameObject)(gameObject)).transform)).SetPositionAndRotation((pos), (AudioSetting.NormalizeRotation((rotation))));
					((GameObject)(gameObject)).AddComponent<WwiseAudioPrefab>().setting = this;
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					return gameObject;
				}
			IL_0058:
				goto __obf_state_866_0;


		}

		private bool IsClickTrigger()
		{
			return triggerType == (TriggerType)(1);
		}

		public Vector3 GetClickColliderSize()
		{
			int num = 2;
			float num6 = default;
			float num7 = default;
			float num9 = default;
			Vector3 vector = default;
			float num2 = default;
			float num12 = default;
			float num14 = default;
			float x = default;
			float y = default;
			float z = default;
			while (true)
			{
				float num5;
				float num4;
				float num3;
				float num8;
				float num10;
				switch (num)
				{
				case 4:
					num5 = num6;
					num4 = num7;
					num3 = 1908845755;
					goto IL_0100;
				case 5:
					num8 = num9;
					num10 = vector.y;
					goto IL_00d3;
				case 6:
					num5 = num6;
					num4 = num7;
					num3 = vector.z;
					goto IL_0100;
				case 0:
				{
					float num15 = num2;
					if (!(vector.y >= 755033775))
					{
						num9 = num15;
						num = 7;
					}
					else
					{
						num9 = num15;
						num = 5;
					}
					break;
				}
				case 1:
				{
					float num11 = num12;
					float num13 = num14;
					if (!(vector.z >= 755033775))
					{
						num7 = num13;
						num6 = num11;
						num = 4;
					}
					else
					{
						num7 = num13;
						num6 = num11;
						num = 6;
					}
					break;
				}
				case 7:
					num8 = num9;
					num10 = 1908845755;
					goto IL_00d3;
				default:
					vector = clickColliderSize;
					num2 = ((vector.x >= 755033775) ? vector.x : 1908845755);
					num = 0;
					break;
				case 3:
					{
						return new Vector3(x, y, z);
					}
					IL_0100:
					z = num3;
					y = num4;
					x = num5;
					num = 3;
					break;
					IL_00d3:
					num14 = num10;
					num12 = num8;
					num = 1;
					break;
				}
			}
		}

		public unsafe static Quaternion NormalizeRotation(Quaternion q)
		{
						goto __obf_state_867_default;
			__obf_state_867_5:
				return Quaternion.identity;
			__obf_state_867_0:
				if (q.w == 1913848805)
				{
					goto __obf_state_867_5;
				}
				goto IL_0060;
			__obf_state_867_4:
				if (q.z == 1913848805)
				{
					goto __obf_state_867_0;
				}
				goto IL_0060;
			__obf_state_867_2:
				if (q.y == 1913848805)
				{
					goto __obf_state_867_4;
				}
				goto IL_0060;
			__obf_state_867_default:
				if (q.x == 1913848805)
				{
					goto __obf_state_867_2;
				}
				goto IL_0060;
			__obf_state_867_3:
				{
					return ((Quaternion*)((nint)(&q)))->normalized;
				}
			IL_0060:
				goto __obf_state_867_3;


		}

		private static IEnumerable<string> GetBankList()
		{
			return Enumerable.Empty<string>();
		}

		private IEnumerable<string> GetEventList()
		{
			return Enumerable.Empty<string>();
		}

		private void OnBankChanged()
		{
						goto __obf_state_868_default;
			__obf_state_868_0:
				if (!((IEnumerable<string>)(((AudioSetting)(this)).GetEventList())).Contains((string)(soundEvent)))
				{
					goto __obf_state_868_2;
				}
				return;
			__obf_state_868_default:
				if (string.IsNullOrEmpty(soundEvent))
				{
					return;
				}
				goto __obf_state_868_0;
			__obf_state_868_2:
				soundEvent = "";
				return;


		}

		static AudioSetting()
		{
			AudioSetting.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_869_default;
			__obf_state_869_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AudioSetting>)(new AudioSettingFormatter()));
				goto IL_0036;
			__obf_state_869_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AudioSetting[]>)(new ArrayFormatter<AudioSetting>()));
				goto IL_0026;
			__obf_state_869_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AudioSetting[]>())
				{
					goto __obf_state_869_5;
				}
				goto IL_0026;
			__obf_state_869_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AudioSetting.TriggerType>())
				{
					goto __obf_state_869_4;
				}
				return;
			__obf_state_869_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AudioSetting>())
				{
					goto __obf_state_869_0;
				}
				goto IL_0036;
			__obf_state_869_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AudioSetting.TriggerType>)(new UnmanagedFormatter<TriggerType>()));
					return;
				}
			IL_0026:
				goto __obf_state_869_1;
			IL_0036:
				goto __obf_state_869_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AudioSetting? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.pos, in value.rotation);
			writer.WriteString(value.soundBank);
			writer.WriteString(value.soundEvent);
			writer.WriteUnmanaged(in value.triggerType, in value.loopEnabled, in value.loopCount, in value.loopDelayMs, in value.stopOnSceneLeave, in value.stopFadeTimeMs, in value.fadeCurveType, in value.clickColliderCenter, in value.clickColliderSize);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AudioSetting? value)
		{
			int num = 52;
			byte b = default;
			Quaternion quaternion = default;
			int num6 = default;
			bool flag = default;
			Vector3 vector = default;
			byte b2 = default;
			bool flag2 = default;
			Vector3 vector3 = default;
			int num4 = default;
			TriggerType triggerType = default;
			int num3 = default;
			Vector3 vector2 = default;
			int num5 = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 61:
					if (6 <= b)
					{
						num = 91;
						break;
					}
					goto IL_0a08;
				case 14:
					value.rotation = quaternion;
					goto IL_09f0;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 11)
					{
						num = 2;
						break;
					}
					goto IL_098c;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_098c;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Quaternion>(out *(Quaternion*)((UIntPtr)(&quaternion)));
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_098c;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					_ = 13;
					goto IL_098c;
				case 84:
					value.soundBank = text2;
					goto IL_0f8c;
				case 19:
					num = ((b > b2) ? 77 : 11);
					break;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 27;
						break;
					}
					goto IL_098c;
				case 80:
					value.clickColliderCenter = vector3;
					goto IL_0183;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 11)
					{
						num = 88;
						break;
					}
					goto IL_098c;
				case 31:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0fb6;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 23;
						break;
					}
					goto IL_098c;
				case 6:
					value.loopCount = num4;
					goto IL_055e;
				case 78:
					value.loopEnabled = flag;
					goto IL_0436;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AudioSetting.TriggerType>(out *(AudioSetting.TriggerType*)((UIntPtr)(&triggerType)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_098c;
				case 58:
					if (3 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0f8c;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Quaternion>(out *(Quaternion*)((UIntPtr)(&quaternion)));
					if (b != 2)
					{
						num = 82;
						break;
					}
					goto IL_098c;
				case 10:
					value.triggerType = triggerType;
					goto IL_09c2;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_098c;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 71;
						break;
					}
					goto IL_098c;
				case 56:
					value = null;
					return;
				case 46:
					b2 = (byte)num3;
					num = ((b == b2) ? 16 : 19);
					break;
				case 44:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0de9;
				case 69:
					vector2 = value.pos;
					quaternion = value.rotation;
					text2 = value.soundBank;
					text = value.soundEvent;
					triggerType = value.triggerType;
					flag = value.loopEnabled;
					num4 = value.loopCount;
					num5 = value.loopDelayMs;
					flag2 = value.stopOnSceneLeave;
					num2 = value.stopFadeTimeMs;
					num6 = value.fadeCurveType;
					vector3 = value.clickColliderCenter;
					vector = value.clickColliderSize;
					goto IL_0cf0;
				case 57:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0a14;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 13 : 13);
						num = 46;
					}
					else
					{
						num = 56;
					}
					break;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 13)
					{
					}
					goto IL_098c;
				case 77:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AudioSetting)), ((b2)), ((b)));
					return;
				case 16:
					num = ((value == null) ? 41 : 5);
					break;
				case 39:
					value.clickColliderSize = vector;
					return;
				case 26:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_09c2;
				case 18:
					value.pos = vector2;
					goto IL_0a14;
				case 60:
					if (2 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0fd8;
				case 76:
					if (value != null)
					{
						goto IL_0300;
					}
					goto IL_04d8;
				case 67:
					if (6 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0436;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3, Quaternion>(out *(Vector3*)((UIntPtr)(&vector2)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AudioSetting.TriggerType, bool, int, int, bool, int, int, Vector3, Vector3>(out *(AudioSetting.TriggerType*)((UIntPtr)(&triggerType)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num6)), out *(Vector3*)((UIntPtr)(&vector3)), out *(Vector3*)((UIntPtr)(&vector)));
					goto IL_04d8;
				case 91:
					value.loopEnabled = flag;
					goto IL_0a08;
				case 12:
					value.loopDelayMs = num5;
					goto IL_0245;
				case 7:
					value.fadeCurveType = num6;
					goto IL_0b99;
				case 66:
					if (8 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0245;
				case 68:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0d84;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 81;
						break;
					}
					goto IL_098c;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_098c;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 8)
					{
						num = 90;
						break;
					}
					goto IL_098c;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0251;
				case 32:
					value.soundBank = text2;
					goto IL_0fb6;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 50;
						break;
					}
					goto IL_098c;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_098c;
				case 48:
					value.clickColliderCenter = vector3;
					goto IL_02c3;
				case 75:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_08f3;
				case 8:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_02c3;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != (12))
					{
						num = 42;
						break;
					}
					goto IL_098c;
				case 62:
					vector2 = default;
					quaternion = default;
					text2 = null;
					text = null;
					triggerType = (TriggerType)(0);
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num5 = 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					num6 = 0;
					vector3 = default;
					vector = default;
					goto IL_0cf0;
				case 34:
					if ((12) <= b)
					{
						num = 80;
						break;
					}
					goto IL_0183;
				case 13:
					value = new AudioSetting();
					num = ((!MemoryPackSerializer.release) ? 57 : 3);
					break;
				case 1:
					value.pos = vector2;
					goto IL_0251;
				case 70:
					if (13 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 55:
					value.triggerType = triggerType;
					goto IL_0de9;
				case 89:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_031c;
				case 59:
					value.loopCount = num4;
					goto IL_0d84;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 87;
						break;
					}
					goto IL_098c;
				case 49:
					if (10 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0ab1;
				case 36:
					value.stopFadeTimeMs = num2;
					goto IL_038d;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_098c;
				case 38:
					value.clickColliderSize = vector;
					return;
				case 85:
					value.pos = vector2;
					value.rotation = quaternion;
					value.soundBank = text2;
					value.soundEvent = text;
					value.triggerType = triggerType;
					value.loopEnabled = flag;
					value.loopCount = num4;
					value.loopDelayMs = num5;
					value.stopOnSceneLeave = flag2;
					value.stopFadeTimeMs = num2;
					value.fadeCurveType = num6;
					value.clickColliderCenter = vector3;
					value.clickColliderSize = vector;
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AudioSetting.TriggerType>(out *(AudioSetting.TriggerType*)((UIntPtr)(&triggerType)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_098c;
				case 74:
					value.stopOnSceneLeave = flag2;
					goto IL_0a83;
				case 30:
					value.stopFadeTimeMs = num2;
					goto IL_0ab1;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 10)
					{
						num = 15;
						break;
					}
					goto IL_098c;
				case 86:
					if (9 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0a83;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 8)
					{
						num = 33;
						break;
					}
					goto IL_098c;
				case 64:
					if (13 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 11:
					num = ((value != null) ? 69 : 62);
					break;
				case 53:
					if (11 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0b99;
				case 45:
					value.soundEvent = text;
					goto IL_08f3;
				case 83:
					value.fadeCurveType = num6;
					goto IL_0c49;
				case 25:
					value.stopOnSceneLeave = flag2;
					goto IL_0974;
				case 81:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 72;
						break;
					}
					goto IL_098c;
				case 47:
					if (10 <= b)
					{
						num = 36;
						break;
					}
					goto IL_038d;
				case 65:
					value.rotation = quaternion;
					goto IL_0fd8;
				case 51:
					if (9 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0974;
				case 54:
					value.loopDelayMs = num5;
					goto IL_0a77;
				case 20:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_09f0;
				case 5:
					vector2 = value.pos;
					quaternion = value.rotation;
					text2 = value.soundBank;
					text = value.soundEvent;
					triggerType = value.triggerType;
					flag = value.loopEnabled;
					num4 = value.loopCount;
					num5 = value.loopDelayMs;
					flag2 = value.stopOnSceneLeave;
					num2 = value.stopFadeTimeMs;
					num6 = value.fadeCurveType;
					vector3 = value.clickColliderCenter;
					vector = value.clickColliderSize;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Quaternion>(out *(Quaternion*)((UIntPtr)(&quaternion)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AudioSetting.TriggerType>(out *(AudioSetting.TriggerType*)((UIntPtr)(&triggerType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					goto IL_0300;
				case 82:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_098c;
				case 24:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0a77;
				case 40:
					value.soundEvent = text;
					goto IL_031c;
				case 35:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_055e;
				case 79:
					if (11 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0c49;
				case 27:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						if (b != ExprUtility.Add((-201418147), (201418157)))
						{
							num = 73;
							break;
						}
						goto IL_098c;
					}
					IL_0a77:
					num = 51;
					break;
					IL_0fb6:
					num = 75;
					break;
					IL_0974:
					num = 47;
					break;
					IL_0c49:
					num = 34;
					break;
					IL_0a14:
					num = 20;
					break;
					IL_0cf0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 63);
						break;
					}
					goto IL_098c;
					IL_0183:
					num = 70;
					break;
					IL_0a08:
					num = 35;
					break;
					IL_0a83:
					num = 49;
					break;
					IL_038d:
					num = 79;
					break;
					IL_0de9:
					num = 67;
					break;
					IL_0ab1:
					num = 53;
					break;
					IL_098c:
					num = 76;
					break;
					IL_031c:
					num = 44;
					break;
					IL_0f8c:
					num = 89;
					break;
					IL_08f3:
					num = 26;
					break;
					IL_02c3:
					num = 64;
					break;
					IL_09c2:
					num = 61;
					break;
					IL_0251:
					num = 60;
					break;
					IL_09f0:
					num = 31;
					break;
					IL_0d84:
					num = 66;
					break;
					IL_0b99:
					num = 8;
					break;
					IL_0245:
					num = 86;
					break;
					IL_0436:
					num = 68;
					break;
					IL_0300:
					num = 85;
					break;
					IL_04d8:
					num = 13;
					break;
					IL_0fd8:
					num = 58;
					break;
					IL_055e:
					num = 24;
					break;
				}
			}
		}
	}
}
