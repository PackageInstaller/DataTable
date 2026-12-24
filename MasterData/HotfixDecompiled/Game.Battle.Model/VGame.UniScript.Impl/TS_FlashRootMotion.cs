namespace VGame.UniScript.Impl
{
	[Name("快速rootmotion", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner立即播放一段动画位移(rootmotion)，bMoveToMain=true时播放完毕后归位到主位。", "")]
	[MemoryPackable(GenerateType.Object)]
	[ExecuteInEdit]
	public class TS_FlashRootMotion : ATargetScriptBase, IMemoryPackable<TS_FlashRootMotion>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_FlashRootMotionFormatter : MemoryPackFormatter<TS_FlashRootMotion>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_FlashRootMotion value)
			{
				TS_FlashRootMotion.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_FlashRootMotion value)
			{
				TS_FlashRootMotion.Deserialize(ref reader, ref value);
			}
		}

		public FlowOutput output;

		[fsSerializeAs("aid")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		public int animId;

		[fsSerializeAs("bfm")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		public bool bMoveToMain;

		private string animationClipName
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0079;
				IL_0079:
				num = 1;
				goto IL_0008;
				IL_0008:
				TS_FlashRootMotion tS_FlashRootMotion2 = default;
				TS_FlashRootMotion tS_FlashRootMotion = default;
				object obj = default;
				while (true)
				{
					TS_FlashRootMotion tS_FlashRootMotion3;
					string text;
					switch (num)
					{
					case 0:
						tS_FlashRootMotion3 = tS_FlashRootMotion2;
						text = ZString.Format((string)("{0}-{1}"), (((CAnimation)(((TS_FlashRootMotion)(this)).animConf)).AnimId), (string)(((CAnimation)(((TS_FlashRootMotion)(this)).animConf)).AnimName));
						goto IL_00bb;
					case 3:
						tS_FlashRootMotion3 = tS_FlashRootMotion2;
						text = "Play Animation Null";
						goto IL_00bb;
					case 1:
						if (((TS_FlashRootMotion)(this)).animConf != null)
						{
							tS_FlashRootMotion2 = this;
							num = 0;
						}
						else
						{
							tS_FlashRootMotion2 = this;
							num = 3;
						}
						continue;
					case 4:
						{
							string result;
							((TS_FlashRootMotion)(tS_FlashRootMotion)).animationClipName = (string)(result = (string)obj);
							return result;
						}
						IL_00bb:
						obj = text;
						tS_FlashRootMotion = tS_FlashRootMotion3;
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((401088439));
				goto IL_0079;
			}
			set
			{
			}
		}

		public CAnimation animConf
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((animId));
				}
				TraceRt.E0((385409506));
				goto IL_0040;
			}
		}

		static TS_FlashRootMotion()
		{
			TS_FlashRootMotion.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2220_default;
			__obf_state_2220_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_FlashRootMotion>)(new TS_FlashRootMotionFormatter()));
				goto IL_00ae;
			__obf_state_2220_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_FlashRootMotion[]>)(new ArrayFormatter<TS_FlashRootMotion>()));
				goto IL_005e;
			__obf_state_2220_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2220_4;
				}
				return;
			__obf_state_2220_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_FlashRootMotion>())
				{
					goto __obf_state_2220_2;
				}
				goto IL_00ae;
			__obf_state_2220_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2220_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_FlashRootMotion[]>())
					{
						goto __obf_state_2220_3;
					}
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_2220_5;
			IL_00ae:
				goto __obf_state_2220_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_FlashRootMotion? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.animId, in value.bMoveToMain, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_FlashRootMotion? value)
		{
			int num = 4;
			byte b = default;
			int num4 = default;
			int num2 = default;
			bool flag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 62;
					}
					else
					{
						num = 13;
					}
					break;
				case 67:
					value.nodeIndex = num2;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 9)
					{
					}
					goto IL_098f;
				case 19:
					value._grouptag = grouptag;
					goto IL_07a0;
				case 41:
					if (2 <= b)
					{
						num = 64;
						break;
					}
					goto IL_043c;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_098f;
				case 7:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0137;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_098f;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 16;
						break;
					}
					goto IL_098f;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out num3, out flag, out num2);
					goto IL_08aa;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_077b;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_098f;
				case 56:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_0756;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_098f;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_0ac6;
				case 34:
					value.bMoveToMain = flag;
					goto IL_04be;
				case 61:
					value.bMoveToMain = flag;
					goto IL_09c0;
				case 37:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_084a;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_098f;
				case 36:
					value.animId = num3;
					goto IL_084a;
				case 59:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_098f;
				case 48:
					num = ((b <= b2) ? 23 : 32);
					break;
				case 35:
					num = ((value != null) ? 24 : 11);
					break;
				case 9:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_077b;
				case 50:
					value._tag = text;
					goto IL_0724;
				case 15:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0724;
				case 24:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.animId;
					flag = value.bMoveToMain;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_09cc;
				case 64:
					value._name = text2;
					goto IL_043c;
				case 40:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0708;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 45;
						break;
					}
					goto IL_098f;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 14;
						break;
					}
					goto IL_098f;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_098f;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 66;
						break;
					}
					goto IL_098f;
				case 20:
					value._ID = iD;
					goto IL_08dc;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_098f;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_098f;
				case 30:
					value._grouptag = grouptag;
					goto IL_049a;
				case 27:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04a6;
				case 22:
					value._ID = iD;
					goto IL_04a6;
				case 53:
					value._tag = text;
					goto IL_0690;
				case 2:
					value._UID = uID;
					goto IL_0a5b;
				case 23:
					num = ((value == null) ? 56 : 42);
					break;
				case 31:
					value._UID = uID;
					goto IL_0708;
				case 17:
					value._name = text2;
					goto IL_0137;
				case 21:
					value.animId = num3;
					goto IL_0ad2;
				case 3:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04be;
				case 33:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_07a0;
				case 25:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0ad2;
				case 49:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0ac6;
				case 62:
					b2 = (byte)num4;
					num = ((b != b2) ? 48 : 35);
					break;
				case 54:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_08dc;
				case 18:
					if (value == null)
					{
						goto IL_08aa;
					}
					goto IL_09cc;
				case 5:
					value.nodeIndex = num2;
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 9;
					goto IL_098f;
				case 26:
					value = new TS_FlashRootMotion();
					num = ((!MemoryPackSerializer.release) ? 46 : 40);
					break;
				case 46:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0a5b;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 57;
						break;
					}
					goto IL_098f;
				case 28:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					goto IL_09c0;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_098f;
				case 63:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_049a;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 59;
						break;
					}
					goto IL_098f;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_FlashRootMotion)), ((b2)), ((b)));
					return;
				case 42:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.animId;
					flag = value.bMoveToMain;
					num2 = value.nodeIndex;
					goto IL_0756;
				case 13:
					value = null;
					return;
				case 38:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.animId = num3;
					value.bMoveToMain = flag;
					value.nodeIndex = num2;
					return;
				case 6:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0690;
				case 58:
					if (9 <= b)
					{
						num = 67;
						break;
					}
					return;
				case 65:
					{
						if (9 <= b)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_098f:
					num = 18;
					break;
					IL_0137:
					num = 63;
					break;
					IL_084a:
					num = 3;
					break;
					IL_09c0:
					num = 58;
					break;
					IL_04be:
					num = 65;
					break;
					IL_0ac6:
					num = 37;
					break;
					IL_0ad2:
					num = 28;
					break;
					IL_0756:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 44);
						break;
					}
					goto IL_098f;
					IL_0a5b:
					num = 41;
					break;
					IL_0690:
					num = 54;
					break;
					IL_04a6:
					num = 9;
					break;
					IL_049a:
					num = 6;
					break;
					IL_043c:
					num = 33;
					break;
					IL_08dc:
					num = 49;
					break;
					IL_077b:
					num = 25;
					break;
					IL_0708:
					num = 7;
					break;
					IL_09cc:
					num = 38;
					break;
					IL_08aa:
					num = 26;
					break;
					IL_0724:
					num = 27;
					break;
					IL_07a0:
					num = 15;
					break;
				}
			}
		}
	}
}
