namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("养成初始化", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CultivationDisplayInitNode : TriggerNode, IMemoryPackable<CultivationDisplayInitNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationDisplayInitNodeFormatter : MemoryPackFormatter<CultivationDisplayInitNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayInitNode value)
			{
				CultivationDisplayInitNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayInitNode value)
			{
				CultivationDisplayInitNode.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnBeforeGraphPrepare>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDisplayInitNode <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CultivationDisplayInitNode cultivationDisplayInitNode = <>4__this;
				try
				{
					switch (0)
					{
					default:
					{
						TraceRt.ViewEnter((222099044));
						AFlowNodeHandler aFlowNodeHandler = default;
						((Node)(cultivationDisplayInitNode)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler)));
						TraceRt.ViewExit();
						((AFlowNodeHandler)(aFlowNodeHandler)).OnGraphPrepareStart((Node)(cultivationDisplayInitNode));
						break;
					}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<OnBeforeGraphPrepare>d__0))]
		public unsafe override ETTask OnBeforeGraphPrepare()
		{
			<OnBeforeGraphPrepare>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDisplayInitNode.<OnBeforeGraphPrepare>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		static CultivationDisplayInitNode()
		{
			CultivationDisplayInitNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_911_default;
			__obf_state_911_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayInitNode[]>())
				{
					goto __obf_state_911_5;
				}
				goto IL_005d;
			__obf_state_911_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayInitNode>)(new CultivationDisplayInitNodeFormatter()));
				goto IL_0076;
			__obf_state_911_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayInitNode[]>)(new ArrayFormatter<CultivationDisplayInitNode>()));
				goto IL_005d;
			__obf_state_911_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayInitNode>())
				{
					goto __obf_state_911_0;
				}
				goto IL_0076;
			__obf_state_911_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_911_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_911_2;
					}
					return;
				}
			IL_005d:
				goto __obf_state_911_3;
			IL_0076:
				goto __obf_state_911_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayInitNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayInitNode? value)
		{
			int num = 7;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_01c8;
				case 33:
					value._name = text2;
					goto IL_049a;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0140;
				case 25:
					value.nodeIndex = num2;
					return;
				case 17:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0711;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 36;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 32;
					break;
				case 23:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_0140;
				case 8:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_08fc;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0140;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0472;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0140;
				case 13:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0140;
				case 49:
					value.nodeIndex = num2;
					return;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationDisplayInitNode)), ((b2)), ((b)));
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0140;
				case 36:
					value = null;
					return;
				case 10:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07f8;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_0140;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0140;
				case 34:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0188;
				case 0:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 6:
					num = ((b <= b2) ? 16 : 27);
					break;
				case 38:
					value = new CultivationDisplayInitNode();
					num = ((!MemoryPackSerializer.release) ? 17 : 30);
					break;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0140;
				case 43:
					value._UID = uID;
					goto IL_0711;
				case 29:
					value._name = text2;
					goto IL_078e;
				case 52:
					if (value == null)
					{
						goto IL_0472;
					}
					goto IL_0705;
				case 53:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_049a;
				case 30:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_060e;
				case 15:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_026e;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 48;
						break;
					}
					goto IL_0140;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_0140;
				case 44:
					value._grouptag = grouptag;
					goto IL_07f8;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0140;
				case 16:
					num = ((value != null) ? 15 : 14);
					break;
				case 39:
					value._UID = uID;
					goto IL_060e;
				case 46:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_01c8;
				case 14:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_026e;
				case 19:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0158;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0140;
				case 32:
					b2 = (byte)num3;
					num = ((b == b2) ? 35 : 6);
					break;
				case 50:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_017c;
				case 51:
					value._tag = text;
					goto IL_017c;
				case 42:
					value._ID = iD;
					goto IL_08fc;
				case 54:
					value._tag = text;
					goto IL_0158;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_08c9;
				case 37:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_078e;
				case 35:
					num = ((value != null) ? 1 : 24);
					break;
				case 55:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0602;
				case 1:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0705;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0140;
				case 20:
					value._grouptag = grouptag;
					goto IL_0188;
				case 28:
					value._ID = iD;
					goto IL_0602;
				case 21:
					{
						if (6 <= b)
						{
							num = 3;
							break;
						}
						goto IL_08c9;
					}
					IL_0602:
					num = 46;
					break;
					IL_07f8:
					num = 19;
					break;
					IL_08c9:
					num = 13;
					break;
					IL_017c:
					num = 8;
					break;
					IL_0140:
					num = 52;
					break;
					IL_0158:
					num = 55;
					break;
					IL_049a:
					num = 34;
					break;
					IL_026e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 40 : 4);
						break;
					}
					goto IL_0140;
					IL_0472:
					num = 38;
					break;
					IL_060e:
					num = 37;
					break;
					IL_0705:
					num = 0;
					break;
					IL_078e:
					num = 10;
					break;
					IL_01c8:
					num = 23;
					break;
					IL_08fc:
					num = 21;
					break;
					IL_0711:
					num = 53;
					break;
					IL_0188:
					num = 50;
					break;
				}
			}
		}
	}
}
