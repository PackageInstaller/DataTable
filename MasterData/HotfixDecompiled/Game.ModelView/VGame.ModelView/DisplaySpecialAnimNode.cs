namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Display特殊动画触发器", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplaySpecialAnimNode : TriggerNode, IMemoryPackable<DisplaySpecialAnimNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplaySpecialAnimNodeFormatter : MemoryPackFormatter<DisplaySpecialAnimNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplaySpecialAnimNode value)
			{
				DisplaySpecialAnimNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplaySpecialAnimNode value)
			{
				DisplaySpecialAnimNode.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnBeforeGraphPrepare>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DisplaySpecialAnimNode <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DisplaySpecialAnimNode displaySpecialAnimNode = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c6;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c6;
						default:
							if (displaySpecialAnimNode.initedProperty)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								displaySpecialAnimNode.timer = 943836882;
								displaySpecialAnimNode.times = 0;
								displaySpecialAnimNode.initedProperty = (byte)(1) != 0;
								break;
							}
							IL_00c6:
							num2 = 3;
							continue;
						}
						break;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[Game.Base.UniScript.CanvasCore.Design.Name("槽位索引", 0)]
		[fsSerializeAs("slotIndex")]
		[MemoryPackOrder(0)]
		public int slotIndex;

		[NonSerialized]
		public float waitTime;

		[NonSerialized]
		public float specialRate;

		[NonSerialized]
		public float timer = 943836882;

		[NonSerialized]
		public int times;

		[NonSerialized]
		public bool initedProperty;

		public EventDispatcherComponent eventDispatcherComp => YIUIComponent.EventDispatcher;

		public override void OnGraphStarted()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (initedProperty)
					{
						return;
					}
					break;
				case 0:
					timer = 943836882;
					times = ExprUtility.Multiply((-1691519837), (0));
					initedProperty = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<OnBeforeGraphPrepare>d__9))]
		public unsafe override ETTask OnBeforeGraphPrepare()
		{
			<OnBeforeGraphPrepare>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DisplaySpecialAnimNode.<OnBeforeGraphPrepare>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		static DisplaySpecialAnimNode()
		{
			DisplaySpecialAnimNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_959_default;
			__obf_state_959_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplaySpecialAnimNode>())
				{
					goto __obf_state_959_2;
				}
				goto IL_0026;
			__obf_state_959_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplaySpecialAnimNode[]>)(new ArrayFormatter<DisplaySpecialAnimNode>()));
				goto IL_0036;
			__obf_state_959_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplaySpecialAnimNode>)(new DisplaySpecialAnimNodeFormatter()));
				goto IL_0026;
			__obf_state_959_4:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplaySpecialAnimNode[]>())
				{
					goto __obf_state_959_5;
				}
				goto IL_0036;
			__obf_state_959_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_959_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_959_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_959_4;
			IL_0036:
				goto __obf_state_959_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplaySpecialAnimNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.slotIndex, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplaySpecialAnimNode? value)
		{
			int num = 36;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0a49;
				case 58:
					value._inputPortValues = inputPortValues;
					goto IL_08ac;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05ce;
				case 26:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0333;
				case 3:
					value._name = text;
					goto IL_06ce;
				case 5:
					if (6 <= b)
					{
						num = 58;
						break;
					}
					goto IL_08ac;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_07f0;
				case 4:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_08eb;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_07f0;
				case 11:
					value._ID = iD;
					goto IL_03c7;
				case 51:
					num = ((value != null) ? 22 : 29);
					break;
				case 28:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_03c7;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplaySpecialAnimNode)), ((b2)), ((b)));
					return;
				case 32:
					value = new DisplaySpecialAnimNode();
					num = ((!MemoryPackSerializer.release) ? 26 : 60);
					break;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_07f0;
				case 13:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 8 : 8);
						num = 52;
					}
					else
					{
						num = 13;
					}
					break;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_07f0;
				case 45:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_08eb;
				case 15:
					value._tag = text2;
					goto IL_096a;
				case 43:
					value.slotIndex = num2;
					goto IL_02d2;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_07f0;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_07f0;
				case 22:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.slotIndex;
					num3 = value.nodeIndex;
					goto IL_05ce;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 41;
						break;
					}
					goto IL_07f0;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_07f0;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_07f0;
				case 16:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_014d;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_07f0;
				case 60:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_02c6;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_07f0;
				case 39:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_07fc;
				case 1:
					num = ((b > b2) ? 33 : 51);
					break;
				case 25:
					value._ID = iD;
					goto IL_07fc;
				case 37:
					value._name = text;
					goto IL_014d;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_02ba;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_07f0;
				case 31:
					value.nodeIndex = num3;
					return;
				case 47:
					value._tag = text2;
					goto IL_021e;
				case 20:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_06ce;
				case 2:
					value._grouptag = grouptag;
					goto IL_0159;
				case 21:
					value._UID = uID;
					goto IL_0333;
				case 7:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0946;
				case 53:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0159;
				case 61:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_096a;
				case 23:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_021e;
				case 38:
					value.slotIndex = num2;
					goto IL_0a49;
				case 48:
					num = ((value != null) ? 10 : 24);
					break;
				case 19:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.slotIndex = num2;
					value.nodeIndex = num3;
					return;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_07f0;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_07f0;
				case 12:
					value._grouptag = grouptag;
					goto IL_0946;
				case 56:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 59;
						break;
					}
					goto IL_07f0;
				case 55:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 35:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_02d2;
				case 17:
					value._UID = uID;
					goto IL_02c6;
				case 54:
					value.nodeIndex = num3;
					return;
				case 52:
					b2 = (byte)num4;
					num = ((b != b2) ? 1 : 48);
					break;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_07f0;
				case 14:
					if (value == null)
					{
						goto IL_02ba;
					}
					goto IL_04ae;
				case 10:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.slotIndex;
						num3 = value.nodeIndex;
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
						goto IL_04ae;
					}
					IL_04ae:
					num = 19;
					break;
					IL_0a49:
					num = 55;
					break;
					IL_06ce:
					num = 7;
					break;
					IL_07f0:
					num = 14;
					break;
					IL_0946:
					num = 61;
					break;
					IL_0159:
					num = 23;
					break;
					IL_021e:
					num = 28;
					break;
					IL_02ba:
					num = 32;
					break;
					IL_0333:
					num = 20;
					break;
					IL_07fc:
					num = 5;
					break;
					IL_05ce:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 49);
						break;
					}
					goto IL_07f0;
					IL_02c6:
					num = 16;
					break;
					IL_03c7:
					num = 45;
					break;
					IL_014d:
					num = 53;
					break;
					IL_08ac:
					num = 18;
					break;
					IL_08eb:
					num = 35;
					break;
					IL_02d2:
					num = 4;
					break;
					IL_096a:
					num = 39;
					break;
				}
			}
		}
	}
}
