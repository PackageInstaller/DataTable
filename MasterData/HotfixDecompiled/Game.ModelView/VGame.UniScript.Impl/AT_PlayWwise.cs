namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放Wwise音频", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlayWwise : SimpleTask, IMemoryPackable<AT_PlayWwise>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayWwiseFormatter : MemoryPackFormatter<AT_PlayWwise>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayWwise value)
			{
				AT_PlayWwise.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayWwise value)
			{
				AT_PlayWwise.Deserialize(ref reader, ref value);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<KeyValuePair<string, string>, string> <>9__9_0;

			public static Func<KeyValuePair<string, string>, string> <>9__10_1;

			internal string <SoundBankConfig>b__9_0(KeyValuePair<string, string> item)
			{
				return item.Value;
			}

			internal string <SoundEventConfig>b__10_1(KeyValuePair<string, string> item)
			{
				return item.Key;
			}
		}

		[fsSerializeAs("_soundBank")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private string _soundBank;

		[fsSerializeAs("_soundEvent")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		private string _soundEvent;

		private Dictionary<string, string> eventBankMap = new Dictionary<string, string>();

		public string soundBank
		{
			get
			{
				return _soundBank;
			}
			set
			{
				_soundBank = value;
			}
		}

		public string soundEvent
		{
			get
			{
				return _soundEvent;
			}
			set
			{
				_soundEvent = value;
			}
		}

		private IEnumerable SoundBankConfig()
		{
			int num = 1;
			Func<KeyValuePair<string, string>, string> func = default;
			Dictionary<string, string> dictionary = default;
			while (true)
			{
				Dictionary<string, string> dictionary2;
				Func<KeyValuePair<string, string>, string> func2;
				switch (num)
				{
				case 2:
					((AT_PlayWwise)(this)).LoadBankInfoFromXml();
					goto IL_004f;
				case 3:
					dictionary2 = eventBankMap;
					func2 = <>c.<>9__9_0;
					if (func2 == null)
					{
						func = func2;
						dictionary = dictionary2;
						num = 4;
						break;
					}
					goto IL_008e;
				default:
					if (eventBankMap.Count == 0)
					{
						num = 2;
						break;
					}
					goto IL_004f;
				case 4:
					dictionary2 = dictionary;
					func2 = (<>c.<>9__9_0 = (KeyValuePair<string, string> item) => item.Value);
					goto IL_008e;
				case 0:
					{
						List<string> list = new List<string>(((IEnumerable<string>)(((IEnumerable<KeyValuePair<string, string>>)(dictionary)).Select((Func<KeyValuePair<string, string>, string>)(func)))).Distinct());
						list.Insert(0, null);
						return list;
					}
					IL_004f:
					num = 3;
					break;
					IL_008e:
					func = func2;
					dictionary = dictionary2;
					num = 0;
					break;
				}
			}
		}

		private IEnumerable SoundEventConfig()
		{
			int num = 3;
			Func<KeyValuePair<string, string>, string> func = default;
			IEnumerable<KeyValuePair<string, string>> enumerable = default;
			while (true)
			{
				IEnumerable<KeyValuePair<string, string>> enumerable2;
				Func<KeyValuePair<string, string>, string> func2;
				switch (num)
				{
				case 2:
					enumerable2 = ((IEnumerable<KeyValuePair<string, string>>)(eventBankMap)).Where((Func<KeyValuePair<string, string>, bool>)((Func<KeyValuePair<string, string>, bool>)((KeyValuePair<string, string> item) => item.Value == ((AT_PlayWwise)(this)).soundBank)));
					func2 = <>c.<>9__10_1;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_0092;
				default:
					if (string.IsNullOrEmpty(((AT_PlayWwise)(this)).soundBank))
					{
						return null;
					}
					num = 2;
					break;
				case 0:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__10_1 = (KeyValuePair<string, string> item) => item.Key);
					goto IL_0092;
				case 1:
					{
						List<string> list = new List<string>(((IEnumerable<string>)(((IEnumerable<KeyValuePair<string, string>>)(enumerable)).Select((Func<KeyValuePair<string, string>, string>)(func)))).Distinct());
						list.Insert(0, null);
						return list;
					}
					IL_0092:
					func = func2;
					enumerable = enumerable2;
					num = 1;
					break;
				}
			}
		}

		private void LoadBankInfoFromXml()
		{
			eventBankMap.Clear();
		}

		public void OnSoundBankChange()
		{
			((AT_PlayWwise)(this)).soundEvent = (string)(null);
		}

		public void OnSoundEventChange()
		{
		}

		private void RefreshBankInfo()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (eventBankMap.ContainsKey(((AT_PlayWwise)(this)).soundEvent))
					{
						num = 3;
						continue;
					}
					goto IL_0029;
				case 2:
					((AT_PlayWwise)(this)).soundBank = (string)(null);
					((AT_PlayWwise)(this)).soundEvent = (string)(null);
					return;
				case 3:
					{
						if (eventBankMap[((AT_PlayWwise)(this)).soundEvent] != ((AT_PlayWwise)(this)).soundBank)
						{
							goto IL_0029;
						}
						return;
					}
					IL_0029:
					num = 2;
					continue;
				}
				((AT_PlayWwise)(this)).LoadBankInfoFromXml();
				if (!string.IsNullOrEmpty(((AT_PlayWwise)(this)).soundEvent))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		static AT_PlayWwise()
		{
			AT_PlayWwise.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_742_default;
			__obf_state_742_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayWwise>)(new AT_PlayWwiseFormatter()));
				goto IL_0037;
			__obf_state_742_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayWwise[]>())
				{
					goto __obf_state_742_0;
				}
				return;
			__obf_state_742_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayWwise[]>)(new ArrayFormatter<AT_PlayWwise>()));
				return;
			__obf_state_742_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayWwise>())
					{
						goto __obf_state_742_2;
					}
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_742_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayWwise? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value._soundBank);
			writer.WriteString(value._soundEvent);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayWwise? value)
		{
			int num = 19;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			bool isUserDisabled = default;
			string text2 = default;
			string text = default;
			AT_PlayWwise aT_PlayWwise = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0308;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 7;
					}
					else
					{
						num = 27;
					}
					break;
				case 4:
					value._soundBank = text2;
					goto IL_03ec;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0442;
				case 13:
					num = ((b > b2) ? 9 : 18);
					break;
				case 2:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_03ec;
				case 23:
					isUserDisabled = value._isUserDisabled;
					text2 = value._soundBank;
					text = value._soundEvent;
					goto IL_0161;
				case 12:
					return;
				case 31:
					isUserDisabled = (byte)(0) != 0;
					text2 = null;
					text = null;
					goto IL_0161;
				case 27:
					value = null;
					goto IL_0308;
				case 1:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_01fb;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_0442;
				case 18:
					num = ((value == null) ? 31 : 23);
					break;
				case 8:
					isUserDisabled = value._isUserDisabled;
					text2 = value._soundBank;
					text = value._soundEvent;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_03b8;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_041e;
				case 7:
					b2 = (byte)num2;
					num = ((b != b2) ? 13 : 30);
					break;
				case 33:
					value = new AT_PlayWwise();
					num = (MemoryPackSerializer.release ? 17 : 3);
					break;
				case 17:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_041e;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0329;
				case 28:
					if (value == null)
					{
						goto IL_0329;
					}
					goto IL_03b8;
				case 30:
					num = ((value != null) ? 8 : 26);
					break;
				case 29:
					value._soundEvent = text;
					goto IL_0308;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0436;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value._soundBank = text2;
					value._soundEvent = text;
					goto IL_0308;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0436;
				case 5:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0308;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
					}
					goto IL_0442;
				case 22:
				{
					AT_PlayWwise? obj = value;
					if (obj == null)
					{
						aT_PlayWwise = obj;
						num = 12;
					}
					else
					{
						aT_PlayWwise = obj;
						num = 20;
					}
					break;
				}
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_0442;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_0442;
				case 6:
					value._soundBank = text2;
					goto IL_01fb;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayWwise)), ((b2)), ((b)));
					goto IL_0308;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0442;
				case 11:
					value._soundEvent = text;
					goto IL_0308;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayWwise)).OnAfterDeserialize();
						return;
					}
					IL_01fb:
					num = 5;
					break;
					IL_0436:
					num = 1;
					break;
					IL_0161:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 15);
						break;
					}
					goto IL_0442;
					IL_0329:
					num = 33;
					break;
					IL_0308:
					num = 22;
					break;
					IL_0442:
					num = 28;
					break;
					IL_03ec:
					num = 10;
					break;
					IL_041e:
					num = 2;
					break;
					IL_03b8:
					num = 0;
					break;
				}
			}
		}
	}
}
