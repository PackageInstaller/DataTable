namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Filters")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Filters Out to be called only once. After the first call, Out is no longer called until Reset is called", "")]
	[MemoryPackable(GenerateType.Object)]
	public class DoOnce : FlowControlNode, IMemoryPackable<DoOnce>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DoOnceFormatter : MemoryPackFormatter<DoOnce>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DoOnce value)
			{
				DoOnce.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DoOnce value)
			{
				DoOnce.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(DoOnce?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private bool called;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0089;
			IL_0089:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			DoOnce doOnce = default;
			while (true)
			{
				DoOnce doOnce2;
				int num3;
				switch (num)
				{
				case 2:
					doOnce2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						doOnce = doOnce2;
						num = 3;
						continue;
					}
					goto IL_00a1;
				case 3:
					doOnce2 = doOnce;
					num3 = TraceRt.WI((num2), (461823877));
					goto IL_00a1;
				case 0:
					{
						doOnce.called = (byte)num2 != 0;
						return;
					}
					IL_00a1:
					num2 = num3;
					doOnce = doOnce2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-2017091589), (1005858280))));
			goto IL_0089;
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput o = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000b;
					}
					goto IL_004c;
					IL_004c:
					num2 = 0;
					goto IL_000b;
					IL_000b:
					int num3 = default;
					DoOnce doOnce = default;
					while (true)
					{
						DoOnce doOnce2;
						int num4;
						switch (num2)
						{
						case 2:
							doOnce2 = this;
							num4 = 1;
							if (TraceRt.On)
							{
								num3 = num4;
								doOnce = doOnce2;
								num2 = 4;
								continue;
							}
							goto IL_00cf;
						case 4:
							doOnce2 = doOnce;
							num4 = TraceRt.WI((num3), (ExprUtility.Multiply((-1886114551), (-667362874))));
							goto IL_00cf;
						case 0:
							if (!called)
							{
								num2 = 2;
								continue;
							}
							return;
						case 3:
							{
								doOnce.called = (byte)num3 != 0;
								((FlowOutput)(o)).Call((f));
								return;
							}
							IL_00cf:
							num3 = num4;
							doOnce = doOnce2;
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((178168901));
					goto IL_004c;
				})), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("Reset"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_0008;
					}
					goto IL_0055;
					IL_0055:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					int num3 = default;
					DoOnce doOnce = default;
					while (true)
					{
						DoOnce doOnce2;
						int num4;
						switch (num2)
						{
						case 0:
							doOnce2 = this;
							num4 = 0;
							if (TraceRt.On)
							{
								num3 = num4;
								doOnce = doOnce2;
								num2 = 2;
								continue;
							}
							goto IL_0094;
						case 2:
							doOnce2 = doOnce;
							num4 = TraceRt.WI((num3), (ExprUtility.Multiply((-1632947903), (-565005842))));
							goto IL_0094;
						case 1:
							{
								doOnce.called = (byte)num3 != 0;
								return;
							}
							IL_0094:
							num3 = num4;
							doOnce = doOnce2;
							num2 = 1;
							continue;
						}
						break;
					}
					TraceRt.E0((17436385));
					goto IL_0055;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((308034229));
			goto IL_0018;
		}

		static DoOnce()
		{
			DoOnce.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_87_default;
			__obf_state_87_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DoOnce>())
				{
					goto __obf_state_87_1;
				}
				goto IL_0026;
			__obf_state_87_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_87_3;
				}
				return;
			__obf_state_87_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DoOnce[]>)(new ArrayFormatter<DoOnce>()));
				goto IL_00b1;
			__obf_state_87_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DoOnce>)(new DoOnceFormatter()));
				goto IL_0026;
			__obf_state_87_2:
				if (!MemoryPackFormatterProvider.IsRegistered<DoOnce[]>())
				{
					goto __obf_state_87_4;
				}
				goto IL_00b1;
			__obf_state_87_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00b1:
				goto __obf_state_87_5;
			IL_0026:
				goto __obf_state_87_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DoOnce? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DoOnce? value)
		{
			int num = 51;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			string grouptag = default;
			string text2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_0296;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_02ca;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_02ca;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_02ca;
				case 20:
					value._grouptag = grouptag;
					goto IL_0143;
				case 43:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_019b;
				case 23:
					value._tag = text2;
					goto IL_081b;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_07b9;
				case 13:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_02ca;
				case 1:
					value._UID = uID;
					goto IL_08ce;
				case 19:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_02ca;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DoOnce)), ((b2)), ((b)));
					return;
				case 53:
					if (value != null)
					{
						goto IL_07b9;
					}
					goto IL_085a;
				case 9:
					num = ((value != null) ? 15 : 52);
					break;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_02ca;
				case 30:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0143;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_02ca;
				case 17:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_02ca;
				case 45:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0667;
				case 16:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_044f;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_02ca;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_05b6;
				case 42:
					value = null;
					return;
				case 44:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 41:
					value.nodeIndex = num2;
					return;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_02ca;
				case 52:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_085a;
				case 40:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_028a;
				case 3:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_011d;
				case 39:
					b2 = (byte)num3;
					num = ((b != b2) ? 49 : 9);
					break;
				case 2:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_081b;
				case 31:
					value._name = text;
					goto IL_019b;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_02ca;
				case 28:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					value._grouptag = grouptag;
					goto IL_0673;
				case 24:
					num = ((value != null) ? 33 : 36);
					break;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_02ca;
				case 55:
					value._ID = iD;
					goto IL_044f;
				case 32:
					value = new DoOnce();
					num = ((!MemoryPackSerializer.release) ? 47 : 45);
					break;
				case 35:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_02ca;
				case 21:
					value._ID = iD;
					goto IL_011d;
				case 0:
					value._name = text;
					goto IL_028a;
				case 7:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_02ca;
				case 54:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 49:
					num = ((b <= b2) ? 24 : 11);
					break;
				case 36:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08f2;
				case 22:
					value._UID = uID;
					goto IL_0667;
				case 12:
					value._tag = text2;
					goto IL_05b6;
				case 6:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0296;
				case 5:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_05cc;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 42;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 39;
					break;
				case 8:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0673;
				case 47:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_08ce;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_05cc;
				case 26:
					value.nodeIndex = num2;
					return;
				case 33:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.nodeIndex;
						goto IL_08f2;
					}
					IL_081b:
					num = 16;
					break;
					IL_044f:
					num = 6;
					break;
					IL_0667:
					num = 40;
					break;
					IL_05cc:
					num = 44;
					break;
					IL_08f2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 7);
						break;
					}
					goto IL_02ca;
					IL_019b:
					num = 8;
					break;
					IL_0143:
					num = 10;
					break;
					IL_085a:
					num = 32;
					break;
					IL_0673:
					num = 2;
					break;
					IL_0296:
					num = 54;
					break;
					IL_08ce:
					num = 43;
					break;
					IL_011d:
					num = 5;
					break;
					IL_02ca:
					num = 53;
					break;
					IL_028a:
					num = 30;
					break;
					IL_07b9:
					num = 28;
					break;
					IL_05b6:
					num = 3;
					break;
				}
			}
		}
	}
}
