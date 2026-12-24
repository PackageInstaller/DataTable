namespace IFix
{
	public class ILFixDynamicMethodWrapper
	{
		private VirtualMachine virtualMachine;

		private int methodId;

		private object anonObj;

		public static ILFixDynamicMethodWrapper[] wrapperArray;

		public ILFixDynamicMethodWrapper(VirtualMachine virtualMachine, int methodId, object anonObj)
		{
			this.virtualMachine = virtualMachine;
			this.methodId = methodId;
			this.anonObj = anonObj;
		}

		public void __Gen_Wrap_0(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Playable __Gen_Wrap_1(object P0, PlayableGraph P1, object P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Playable>();
		}

		public void __Gen_Wrap_2(object P0, object P1, object P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_3(object P0, object P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public bool __Gen_Wrap_4(Playable P0, LegacyAnimPlayable P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_5(object P0, Playable P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_6(object P0, Playable P1, object P2, double P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushDouble(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_7(object P0, Playable P1, FrameData P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public Playable __Gen_Wrap_8(object P0, PlayableGraph P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Playable>();
		}

		public void __Gen_Wrap_9(object P0, Playable P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_10(object P0, Playable P1, FrameData P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_11(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_12(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public Matrix4x4 __Gen_Wrap_13(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Matrix4x4>();
		}

		public RectTransform __Gen_Wrap_14(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RectTransform>();
		}

		public float __Gen_Wrap_15(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public void __Gen_Wrap_16(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public Vector2 __Gen_Wrap_17(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector2>();
		}

		public void __Gen_Wrap_18(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public float __Gen_Wrap_19()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetSingle();
		}

		public Vector2 __Gen_Wrap_20()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Vector2>();
		}

		public bool __Gen_Wrap_21(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_22(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_23(object P0, Vector2 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_24(object P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_25(object P0, Color P1, Color P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Timing __Gen_Wrap_26()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Timing>();
		}

		public float __Gen_Wrap_27(float P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public IEnumerator<float> __Gen_Wrap_28(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator<float>>();
		}

		public IEnumerator<float> __Gen_Wrap_29(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator<float>>();
		}

		public IEnumerator<float> __Gen_Wrap_30(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator<float>>();
		}

		public IEnumerator<float> __Gen_Wrap_31(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator<float>>();
		}

		public byte __Gen_Wrap_32(ref CoroutineHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetByte(1);
		}

		public Timing __Gen_Wrap_33(byte P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushByte(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Timing>();
		}

		public bool __Gen_Wrap_34(object P0, Timing.ProcessIndex P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_35(CoroutineHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_36(ref CoroutineHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetBoolean(1);
		}

		public IEnumerator<float> __Gen_Wrap_37(object P0, CoroutineHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator<float>>();
		}

		public SerializationData __Gen_Wrap_38(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<SerializationData>();
		}

		public void __Gen_Wrap_39(object P0, SerializationData P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public CoroutineHandle __Gen_Wrap_40()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<CoroutineHandle>();
		}

		public bool __Gen_Wrap_41(object P0, Segment P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_42(object P0, CoroutineHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public IEnumerator<float> __Gen_Wrap_43(object P0, Timing.ProcessIndex P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator<float>>();
		}

		public float __Gen_Wrap_44(object P0, Segment P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_45(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public IEnumerator<float> __Gen_Wrap_46(object P0, object P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator<float>>();
		}

		public bool __Gen_Wrap_47(object P0, Timing.ProcessIndex P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_48(object P0, CoroutineHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public int __Gen_Wrap_49(CoroutineHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public int __Gen_Wrap_50(object P0, CoroutineHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public IEnumerator __Gen_Wrap_51(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public IEnumerator<float> __Gen_Wrap_52(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerator<float>>();
		}

		public int __Gen_Wrap_53(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_54(object P0, object P1, CoroutineHandle P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_55(object P0, int P1, CoroutineHandle P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public bool __Gen_Wrap_56(CoroutineHandle P0, CoroutineHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public IEnumerator<float> __Gen_Wrap_57(object P0, CoroutineHandle P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator<float>>();
		}

		public void __Gen_Wrap_58(object P0, Timing.ProcessIndex P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_59(object P0, CoroutineHandle P1, CoroutineHandle P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_60(CoroutineHandle P0, CoroutineHandle P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public CoroutineHandle __Gen_Wrap_61(object P0, object P1, CoroutineHandle P2, SingletonBehavior P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_62(object P0, object P1, Segment P2, int P3, bool P4, object P5, CoroutineHandle P6, bool P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			call.PushBoolean(P4);
			call.PushObject(P5);
			call.PushValueType(P6);
			call.PushBoolean(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
			return call.GetAsType<CoroutineHandle>();
		}

		public void __Gen_Wrap_63(CoroutineHandle P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public CoroutineHandle __Gen_Wrap_64(object P0, object P1, object P2, SingletonBehavior P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_65(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_66(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_67(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_68(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_69(object P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_70(object P0, Segment P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_71(object P0, Segment P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_72(object P0, Segment P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_73(object P0, Segment P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_74(object P0, Segment P1, int P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_75(object P0, object P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_76(object P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_77(object P0, object P1, int P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_78(object P0, object P1, Segment P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_79(object P0, object P1, Segment P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_80(object P0, object P1, Segment P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_81(object P0, object P1, Segment P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_82(object P0, object P1, Segment P2, int P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_83(object P0, CoroutineHandle P1, SingletonBehavior P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public int __Gen_Wrap_84(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public int __Gen_Wrap_85(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public CoroutineHandle __Gen_Wrap_86(object P0, int P1, SingletonBehavior P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_87(object P0, object P1, SingletonBehavior P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public int __Gen_Wrap_88(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public int __Gen_Wrap_89(object P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public int __Gen_Wrap_90(int P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public CoroutineHandle __Gen_Wrap_91(object P0, int P1, object P2, SingletonBehavior P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_92(object P0, CoroutineHandle P1, Segment P2, SingletonBehavior P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_93(object P0, Segment P1, int P2, SingletonBehavior P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_94(object P0, Segment P1, object P2, SingletonBehavior P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_95(object P0, Segment P1, int P2, object P3, SingletonBehavior P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_96(object P0, Segment P1, object P2, object P3, SingletonBehavior P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_97(object P0, object P1, int P2, SingletonBehavior P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_98(object P0, object P1, int P2, object P3, SingletonBehavior P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_99(object P0, object P1, object P2, object P3, SingletonBehavior P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_100(object P0, object P1, Segment P2, int P3, SingletonBehavior P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_101(object P0, object P1, Segment P2, object P3, SingletonBehavior P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_102(object P0, object P1, Segment P2, int P3, object P4, SingletonBehavior P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			call.PushInt32((int)P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_103(object P0, object P1, Segment P2, object P3, object P4, SingletonBehavior P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			call.PushObject(P4);
			call.PushInt32((int)P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<CoroutineHandle>();
		}

		public int __Gen_Wrap_104()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetInt32();
		}

		public int __Gen_Wrap_105(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public string __Gen_Wrap_106(CoroutineHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public int? __Gen_Wrap_107(CoroutineHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<int?>();
		}

		public Segment __Gen_Wrap_108(CoroutineHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (Segment)call.GetInt32();
		}

		public bool __Gen_Wrap_109(CoroutineHandle P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_110(CoroutineHandle P0, int P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_111(CoroutineHandle P0, Segment P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public IEnumerator<float> __Gen_Wrap_112(object P0, Timing.ProcessIndex P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator<float>>();
		}

		public Segment __Gen_Wrap_113(ref CoroutineHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return (Segment)call.GetInt32(1);
		}

		public float __Gen_Wrap_114(CoroutineHandle P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_115(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_116(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_117(object P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public float __Gen_Wrap_118(object P0, Segment P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public float __Gen_Wrap_119(object P0, Segment P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public float __Gen_Wrap_120(object P0, Segment P1, int P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetSingle();
		}

		public float __Gen_Wrap_121(CoroutineHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public IEnumerator<float> __Gen_Wrap_122(object P0, bool P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<IEnumerator<float>>();
		}

		public bool __Gen_Wrap_123(object P0, CoroutineHandle P1, CoroutineHandle P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public int __Gen_Wrap_124(CoroutineHandle P0, CoroutineHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public int __Gen_Wrap_125(CoroutineHandle P0, CoroutineHandle P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public float __Gen_Wrap_126(Segment P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_127(Segment P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_128(Segment P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_129(Segment P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public float __Gen_Wrap_130(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_131(int P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public IEnumerator<float> __Gen_Wrap_132(object P0, float P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<IEnumerator<float>>();
		}

		public CoroutineHandle __Gen_Wrap_133(float P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_134(object P0, float P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_135(float P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_136(object P0, float P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_137(float P0, Segment P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_138(object P0, float P1, Segment P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_139(float P0, Segment P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_140(object P0, float P1, Segment P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public IEnumerator<float> __Gen_Wrap_141(object P0, float P1, CoroutineHandle P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<IEnumerator<float>>();
		}

		public CoroutineHandle __Gen_Wrap_142(float P0, float P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_143(object P0, float P1, float P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_144(float P0, float P1, object P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_145(object P0, float P1, float P2, object P3, object P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_146(float P0, float P1, object P2, Segment P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_147(object P0, float P1, float P2, object P3, Segment P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_148(float P0, float P1, object P2, Segment P3, object P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_149(object P0, float P1, float P2, object P3, Segment P4, object P5, object P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_150(float P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_151(object P0, float P1, object P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_152(float P0, object P1, Segment P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_153(object P0, float P1, object P2, Segment P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_154(float P0, object P1, Segment P2, object P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<CoroutineHandle>();
		}

		public CoroutineHandle __Gen_Wrap_155(object P0, float P1, object P2, Segment P3, object P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<CoroutineHandle>();
		}

		public Coroutine __Gen_Wrap_156(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Coroutine>();
		}

		public Coroutine __Gen_Wrap_157(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Coroutine>();
		}

		public void __Gen_Wrap_158(object P0, Vector3 P1, Quaternion P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public UnityEngine.Object __Gen_Wrap_159(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UnityEngine.Object>();
		}

		public UnityEngine.Object[] __Gen_Wrap_160(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UnityEngine.Object[]>();
		}

		public bool __Gen_Wrap_161(ref Timing.ProcessIndex P0, Timing.ProcessIndex P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<Timing.ProcessIndex>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_162(ref Timing.ProcessIndex P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<Timing.ProcessIndex>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_163(Timing.ProcessIndex P0, Timing.ProcessIndex P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public int __Gen_Wrap_164(ref Timing.ProcessIndex P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Timing.ProcessIndex>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_165(ref CoroutineHandle P0, CoroutineHandle P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_166(ref CoroutineHandle P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_167(ref CoroutineHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetInt32(1);
		}

		public string __Gen_Wrap_168(ref CoroutineHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetAsType<string>(1);
		}

		public void __Gen_Wrap_169(ref CoroutineHandle P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
		}

		public int? __Gen_Wrap_170(ref CoroutineHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetAsType<int?>(1);
		}

		public void __Gen_Wrap_171(ref CoroutineHandle P0, int? P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
		}

		public void __Gen_Wrap_172(ref CoroutineHandle P0, Segment P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
		}

		public void __Gen_Wrap_173(ref CoroutineHandle P0, bool P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<CoroutineHandle>();
		}

		public IEnumerator<float> __Gen_Wrap_174(CoroutineHandle P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator<float>>();
		}

		public CoroutineHandle __Gen_Wrap_175(ref CoroutineHandle P0, object P1, Segment P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<CoroutineHandle>();
			return call.GetAsType<CoroutineHandle>(1);
		}

		public Sprite __Gen_Wrap_176(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Sprite>();
		}

		public SlicedFilledImage.FillDirection __Gen_Wrap_177(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (SlicedFilledImage.FillDirection)call.GetInt32();
		}

		public void __Gen_Wrap_178(object P0, SlicedFilledImage.FillDirection P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public Texture __Gen_Wrap_179(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Texture>();
		}

		public Material __Gen_Wrap_180(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Material>();
		}

		public void __Gen_Wrap_181(object P0, object P1, Vector4 P2, Vector4 P3, float P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushSingle(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public Vector4 __Gen_Wrap_182(object P0, Vector4 P1, Rect P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Vector4>();
		}

		public bool __Gen_Wrap_183(object P0, Vector2 P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_184(object P0, object P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public RectTransform __Gen_Wrap_185(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RectTransform>();
		}

		public void __Gen_Wrap_186(object P0, bool P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public float __Gen_Wrap_187(ILayoutElement P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_188(object P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public float __Gen_Wrap_189(object P0, Vector2 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public Vector2 __Gen_Wrap_190(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector2>();
		}

		public float __Gen_Wrap_191(object P0, bool P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public float __Gen_Wrap_192(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public bool __Gen_Wrap_193(object P0, ref Bounds P1, ref Bounds P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P1 = call.GetAsType<Bounds>();
			P2 = call.GetAsType<Bounds>(1);
			return call.GetBoolean(2);
		}

		public LoopScrollRectBase.MovementType __Gen_Wrap_194(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (LoopScrollRectBase.MovementType)call.GetInt32();
		}

		public void __Gen_Wrap_195(object P0, LoopScrollRectBase.MovementType P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public Scrollbar __Gen_Wrap_196(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Scrollbar>();
		}

		public Bounds __Gen_Wrap_197(object P0, ref Matrix4x4 P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<Matrix4x4>();
			return call.GetAsType<Bounds>(1);
		}

		public Bounds __Gen_Wrap_198(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Bounds>();
		}

		public void __Gen_Wrap_199(ref Bounds P0, ref Vector2 P1, ref Vector3 P2, ref Vector3 P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 4);
			P0 = call.GetAsType<Bounds>();
			P1 = call.GetAsType<Vector2>(1);
			P2 = call.GetAsType<Vector3>(2);
			P3 = call.GetAsType<Vector3>(3);
		}

		public void __Gen_Wrap_200(object P0, out float P1, out float P2)
		{
			Call call = Call.Begin();
			call.PushSingle(0f);
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P1 = call.GetSingle();
			P2 = call.GetSingle(1);
		}

		public void __Gen_Wrap_201(object P0, float P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public LoopScrollRectBase.ScrollbarVisibility __Gen_Wrap_202(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (LoopScrollRectBase.ScrollbarVisibility)call.GetInt32();
		}

		public void __Gen_Wrap_203(object P0, LoopScrollRectBase.ScrollbarVisibility P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public LoopScrollRectBase.ScrollRectEvent __Gen_Wrap_204(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LoopScrollRectBase.ScrollRectEvent>();
		}

		public int __Gen_Wrap_205(object P0, out float P1)
		{
			Call call = Call.Begin();
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetSingle();
			return call.GetInt32(1);
		}

		public Bounds __Gen_Wrap_206(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Bounds>();
		}

		public IEnumerator __Gen_Wrap_207(object P0, int P1, float P2, float P3, LoopScrollRectBase.ScrollMode P4, object P5, LoopScrollRectBase.ScrollCurve P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			call.PushInt32((int)P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<IEnumerator>();
		}

		public void __Gen_Wrap_208(object P0, int P1, float P2, float P3, LoopScrollRectBase.ScrollMode P4, LoopScrollRectBase.ScrollCurve P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_209(object P0, int P1, float P2, float P3, LoopScrollRectBase.ScrollMode P4, object P5, LoopScrollRectBase.ScrollCurve P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			call.PushInt32((int)P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_210(object P0, int P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_211(object P0, CanvasUpdate P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public Vector2 __Gen_Wrap_212(ref Bounds P0, ref Bounds P1, bool P2, bool P3, LoopScrollRectBase.MovementType P4, ref Vector2 P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushInt32((int)P4);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 3);
			P0 = call.GetAsType<Bounds>();
			P1 = call.GetAsType<Bounds>(1);
			P5 = call.GetAsType<Vector2>(2);
			return call.GetAsType<Vector2>(3);
		}

		public Vector2 __Gen_Wrap_213(object P0, Vector2 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector2>();
		}

		public float __Gen_Wrap_214(float P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public void __Gen_Wrap_215(bool P0, bool P1, LoopScrollRectBase.ScrollbarVisibility P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			call.PushBoolean(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public Transform __Gen_Wrap_216(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Transform>();
		}

		public SnapScrollController __Gen_Wrap_217(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<SnapScrollController>();
		}

		public SnapScrollSettings __Gen_Wrap_218(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<SnapScrollSettings>();
		}

		public Bounds __Gen_Wrap_219(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Bounds>();
		}

		public void __Gen_Wrap_220(float P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_221()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
		}

		public void __Gen_Wrap_222(object P0, int P1, float P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public bool __Gen_Wrap_223(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public Dict_String_Component __Gen_Wrap_224(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Dict_String_Component>();
		}

		public UnityEngine.Component __Gen_Wrap_225(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UnityEngine.Component>();
		}

		public bool __Gen_Wrap_226(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public int __Gen_Wrap_227(ref UIDataKey P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<UIDataKey>();
			return call.GetInt32(1);
		}

		public UIDataValue __Gen_Wrap_228(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIDataValue>();
		}

		public string __Gen_Wrap_229(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public UIDataValue __Gen_Wrap_230(EUIBindDataType P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIDataValue>();
		}

		public string __Gen_Wrap_231(ref UIDataKey P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<UIDataKey>();
			return call.GetAsType<string>(1);
		}

		public UIData __Gen_Wrap_232(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIData>();
		}

		public UIBindDataTable __Gen_Wrap_233(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBindDataTable>();
		}

		public UIData __Gen_Wrap_234(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UIData>();
		}

		public RefDict_String_UIDataSelect __Gen_Wrap_235(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RefDict_String_UIDataSelect>();
		}

		public UIData __Gen_Wrap_236(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UIData>();
		}

		public Type __Gen_Wrap_237(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Type>();
		}

		public EUIBindDataType __Gen_Wrap_238(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EUIBindDataType)call.GetInt32();
		}

		public bool __Gen_Wrap_239(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_240(object P0, Color P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_241(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_242(int P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_243(long P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt64(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_244(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_245(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_246(object P0, Vector2 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_247(object P0, Vector3 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public object __Gen_Wrap_248(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<object>();
		}

		public Dict_String_UIData __Gen_Wrap_249(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Dict_String_UIData>();
		}

		public UIBindEventTable __Gen_Wrap_250(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBindEventTable>();
		}

		public UIEventBase __Gen_Wrap_251(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UIEventBase>();
		}

		public LinkedList<UIEventHandleP0> __Gen_Wrap_252(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LinkedList<UIEventHandleP0>>();
		}

		public UIEventDelegate __Gen_Wrap_253(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIEventDelegate>();
		}

		public UIEventHandleP0 __Gen_Wrap_254(object P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<UIEventHandleP0>();
		}

		public UIEventHandleP0 __Gen_Wrap_255(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UIEventHandleP0>();
		}

		public UIBindParamVo __Gen_Wrap_256(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBindParamVo>();
		}

		public Type __Gen_Wrap_257(EUIEventParamType P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Type>();
		}

		public string __Gen_Wrap_258(EUIEventParamType P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public UIEventBase __Gen_Wrap_259()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<UIEventBase>();
		}

		public UIEventBase __Gen_Wrap_260(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIEventBase>();
		}

		public List<string> __Gen_Wrap_261(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<string>>();
		}

		public RefDict_String_UIEventBase __Gen_Wrap_262(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RefDict_String_UIEventBase>();
		}

		public LinkedList<UITaskEventHandleP0> __Gen_Wrap_263(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LinkedList<UITaskEventHandleP0>>();
		}

		public UITaskEventDelegate __Gen_Wrap_264(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UITaskEventDelegate>();
		}

		public ETTask __Gen_Wrap_265(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ETTask>();
		}

		public UITaskEventHandleP0 __Gen_Wrap_266(object P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<UITaskEventHandleP0>();
		}

		public UITaskEventHandleP0 __Gen_Wrap_267(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UITaskEventHandleP0>();
		}

		public IEnumerator __Gen_Wrap_268(object P0, object P1, float P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<IEnumerator>();
		}

		public IEnumerator __Gen_Wrap_269(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public UIEffectMaterialKey __Gen_Wrap_270(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIEffectMaterialKey>();
		}

		public bool __Gen_Wrap_271(ref UIEffectMaterialKey P0, UIEffectMaterialKey P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<UIEffectMaterialKey>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_272(object P0, UIEffectMaterialKey P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public string __Gen_Wrap_273(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public List<EUIEventParamType> __Gen_Wrap_274(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<EUIEventParamType>>();
		}

		public ETTask __Gen_Wrap_275(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask>();
		}

		public void __Gen_Wrap_276(object P0, int P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Transform __Gen_Wrap_277(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Transform>();
		}

		public GameObject __Gen_Wrap_278(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<GameObject>();
		}

		public UIBase __Gen_Wrap_279(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UIBase>();
		}

		public void __Gen_Wrap_280(object P0, ScrollOrientation P1, object P2, object P3, object P4, object P5, object P6, float P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			call.PushObject(P5);
			call.PushObject(P6);
			call.PushSingle(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public MultiScrollItem __Gen_Wrap_281(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<MultiScrollItem>();
		}

		public void __Gen_Wrap_282(Vector2 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public TweenerCore<Vector2, Vector2, VectorOptions> __Gen_Wrap_283(object P0, Vector2 P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<TweenerCore<Vector2, Vector2, VectorOptions>>();
		}

		public void __Gen_Wrap_284(object P0, int P1, float P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public DestroyMonitor __Gen_Wrap_285(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DestroyMonitor>();
		}

		public RefPool.RefCollection __Gen_Wrap_286(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RefPool.RefCollection>();
		}

		public LinkedListNode<Action> __Gen_Wrap_287(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LinkedListNode<Action>>();
		}

		public RepeatedTimer __Gen_Wrap_288(float P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RepeatedTimer>();
		}

		public ETTask __Gen_Wrap_289(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public ETTask<GameObject> __Gen_Wrap_290(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ETTask<GameObject>>();
		}

		public UIBindVo __Gen_Wrap_291(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBindVo>();
		}

		public UIBindCDETable __Gen_Wrap_292(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBindCDETable>();
		}

		public UIBindVo? __Gen_Wrap_293(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UIBindVo?>();
		}

		public UIBase __Gen_Wrap_294(UIBindVo P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBase>();
		}

		public UIBase __Gen_Wrap_295(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBase>();
		}

		public bool __Gen_Wrap_296(object P0, UIBindVo P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_297(object P0, out UIBindVo P1)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<UIBindVo>();
			return call.GetBoolean(1);
		}

		public UIBindVo? __Gen_Wrap_298(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBindVo?>();
		}

		public RectTransform __Gen_Wrap_299(object P0, EPanelLayer P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RectTransform>();
		}

		public UIBase __Gen_Wrap_300(UIBindVo P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UIBase>();
		}

		public UIBase __Gen_Wrap_301(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<UIBase>();
		}

		public void __Gen_Wrap_302(out int P0, out int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetInt32();
			P1 = call.GetInt32(1);
		}

		public void __Gen_Wrap_303(object P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public YIUIAsyncMatchResult __Gen_Wrap_304(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (YIUIAsyncMatchResult)call.GetInt32();
		}

		public bool __Gen_Wrap_305(object P0, object P1, out YIUIAsyncMatchResult P2)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = (YIUIAsyncMatchResult)call.GetInt32();
			return call.GetBoolean(1);
		}

		public UIBindComponentTable __Gen_Wrap_306(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UIBindComponentTable>();
		}

		public ETTask __Gen_Wrap_307(object P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public bool __Gen_Wrap_308(int P0, out CurveSetter P1)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<CurveSetter>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_309(int P0, out CurvePointSetter P1)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<CurvePointSetter>();
			return call.GetBoolean(1);
		}

		public Animation __Gen_Wrap_310(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Animation>();
		}

		public ETTask __Gen_Wrap_311(object P0, object P1, object P2, object P3, bool P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_312(object P0, object P1, bool P2, object P3, int P4, float P5, bool P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			call.PushSingle(P5);
			call.PushBoolean(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_313(object P0, object P1, bool P2, int P3, bool P4, int P5, object P6, float P7, bool P8)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushInt32(P3);
			call.PushBoolean(P4);
			call.PushInt32(P5);
			call.PushObject(P6);
			call.PushSingle(P7);
			call.PushBoolean(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_314(object P0, object P1, bool P2, int P3, bool P4, int P5, float P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushInt32(P3);
			call.PushBoolean(P4);
			call.PushInt32(P5);
			call.PushSingle(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<ETTask>();
		}

		public int __Gen_Wrap_315(object P0, UIAnimationAdapter.UIAnimEvent P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public ETTask __Gen_Wrap_316(object P0, UIAnimationAdapter.UIAnimEvent P1, object P2, int P3, int P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_317(object P0, UIAnimationAdapter.UIAnimEvent P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public void __Gen_Wrap_318(object P0, UIAnimationAdapter.UIAnimEvent P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public EPanelLayer __Gen_Wrap_319(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EPanelLayer)call.GetInt32();
		}

		public EPanelOption __Gen_Wrap_320(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EPanelOption)call.GetInt32();
		}

		public EPanelStackOption __Gen_Wrap_321(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EPanelStackOption)call.GetInt32();
		}

		public RectTransform __Gen_Wrap_322(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RectTransform>();
		}

		public void __Gen_Wrap_323(object P0, long P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public ETTask<AsyncLockComponent> __Gen_Wrap_324(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ETTask<AsyncLockComponent>>();
		}

		public ETTask<AsyncLockComponent> __Gen_Wrap_325(object P0, long P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask<AsyncLockComponent>>();
		}

		public ETTask<BaseView> __Gen_Wrap_326(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask<BaseView>>();
		}

		public EViewWindowType __Gen_Wrap_327(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EViewWindowType)call.GetInt32();
		}

		public EViewStackOption __Gen_Wrap_328(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EViewStackOption)call.GetInt32();
		}

		public ETTask __Gen_Wrap_329(object P0, bool P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_330(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask>();
		}

		public ETTask<bool> __Gen_Wrap_331(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ETTask<bool>>();
		}

		public void __Gen_Wrap_332(object P0, bool P1, bool P2, EWindowCloseOption P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public ETTask __Gen_Wrap_333(object P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public EWindowOption __Gen_Wrap_334(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EWindowOption)call.GetInt32();
		}

		public int __Gen_Wrap_335(object P0, UIAnimationAdapter.UIAnimEvent P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public int[] __Gen_Wrap_336(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<int[]>();
		}

		public void __Gen_Wrap_337(object P0, BaseWindow.OpenBlockToken P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public ETTask __Gen_Wrap_338(object P0, BaseWindow.OpenBlockToken P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public BaseWindow.OpenBlockToken __Gen_Wrap_339(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<BaseWindow.OpenBlockToken>();
		}

		public int __Gen_Wrap_340(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public int __Gen_Wrap_341(object P0, EPanelLayer P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public List<PanelInfo> __Gen_Wrap_342(object P0, EPanelLayer P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<PanelInfo>>();
		}

		public bool __Gen_Wrap_343(EPanelLayer P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public PanelInfo __Gen_Wrap_344(object P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<PanelInfo>();
		}

		public bool __Gen_Wrap_345(object P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public EPanelCoverType __Gen_Wrap_346(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EPanelCoverType)call.GetInt32();
		}

		public bool __Gen_Wrap_347(object P0, EPanelLayer P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_348(object P0, EPanelLayer P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public PanelInfo __Gen_Wrap_349(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<PanelInfo>();
		}

		public ETTask __Gen_Wrap_350(object P0, object P1, bool P2, EWindowCloseOption P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_351(object P0, object P1, bool P2, bool P3, EWindowCloseOption P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<ETTask>();
		}

		public ETTask __Gen_Wrap_352(object P0, bool P1, bool P2, EWindowCloseOption P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask>();
		}

		public bool __Gen_Wrap_353(object P0, object P1, EPanelLayer P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_354(object P0, object P1, bool P2, bool P3, EWindowCloseOption P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public ETTask __Gen_Wrap_355(object P0, object P1, bool P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask>();
		}

		public ParamVo __Gen_Wrap_356(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ParamVo>();
		}

		public ETTask<PanelInfo> __Gen_Wrap_357(object P0, object P1, object P2, EWindowOpenOption P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask<PanelInfo>>();
		}

		public ETTask<bool> __Gen_Wrap_358(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask<bool>>();
		}

		public ETTask __Gen_Wrap_359(object P0, object P1, EWindowOpenOption P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask>();
		}

		public (bool, BaseView) __Gen_Wrap_360(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<(bool, BaseView)>();
		}

		public ETTask<bool> __Gen_Wrap_361(object P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask<bool>>();
		}

		public EUICategory __Gen_Wrap_362(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EUICategory)call.GetInt32();
		}

		public void __Gen_Wrap_363(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_364(UIBindVo P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public bool __Gen_Wrap_365(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_366(ref EPanelOption P0, EPanelOption P1)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = (EPanelOption)call.GetInt32();
		}

		public void __Gen_Wrap_367(ref EWindowOption P0, EWindowOption P1)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = (EWindowOption)call.GetInt32();
		}

		public bool __Gen_Wrap_368(EPanelCoverType P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public IManagedPooledCollection[] __Gen_Wrap_369(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IManagedPooledCollection[]>();
		}

		public bool __Gen_Wrap_370(object P0, ref int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_371(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_372(object P0, double P1, double P2, double P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushDouble(P1);
			call.PushDouble(P2);
			call.PushDouble(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_373(object P0, double P1, double P2, object P3, bool P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushDouble(P1);
			call.PushDouble(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public bool __Gen_Wrap_374(object P0, ref int P1, double P2, double P3, object P4, bool P5)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushDouble(P2);
			call.PushDouble(P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P1 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_375(object P0, ref int P1, double P2, object P3, bool P4)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushDouble(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public PanelInfo __Gen_Wrap_376(object P0, EPanelLayer P1, EPanelOption P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<PanelInfo>();
		}

		public ETTask<bool> __Gen_Wrap_377(object P0, EPanelLayer P1, EPanelOption P2, EWindowCloseOption P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask<bool>>();
		}

		public void __Gen_Wrap_378(object P0, EPanelLayer P1, EPanelOption P2, EWindowCloseOption P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public ETTask<bool> __Gen_Wrap_379(object P0, EPanelOption P1, EWindowCloseOption P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask<bool>>();
		}

		public void __Gen_Wrap_380(object P0, EPanelOption P1, EWindowCloseOption P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public BasePanel __Gen_Wrap_381(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BasePanel>();
		}

		public ETTask<BasePanel> __Gen_Wrap_382(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask<BasePanel>>();
		}

		public BaseView __Gen_Wrap_383(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<BaseView>();
		}

		public ETTask __Gen_Wrap_384(object P0, object P1, object P2, EWindowOpenOption P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ETTask>();
		}

		public void __Gen_Wrap_385(object P0, EPanelLayer P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public bool __Gen_Wrap_386(object P0, EPanelLayer P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public Tween __Gen_Wrap_387(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Tween>();
		}

		public bool __Gen_Wrap_388((string, string) P0, out CurveSetter P1)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<CurveSetter>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_389((string, string) P0, out CurvePointSetter P1)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<CurvePointSetter>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_390(object P0, UIAnimationAdapter.UIAnimEvent P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public ETTask __Gen_Wrap_391(object P0, object P1, bool P2, int P3, bool P4, int P5, object P6, float P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushInt32(P3);
			call.PushBoolean(P4);
			call.PushInt32(P5);
			call.PushObject(P6);
			call.PushSingle(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
			return call.GetAsType<ETTask>();
		}

		public List<ValueDropdownItem> __Gen_Wrap_392(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<ValueDropdownItem>>();
		}

		public CameraPreviewManager __Gen_Wrap_393()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<CameraPreviewManager>();
		}

		public Vector2Int __Gen_Wrap_394(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector2Int>();
		}

		public void __Gen_Wrap_395(object P0, object P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public int __Gen_Wrap_396(object P0, object P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetInt32();
		}

		public UGUICameraLivePreview __Gen_Wrap_397(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UGUICameraLivePreview>();
		}

		public Vector2 __Gen_Wrap_398(Vector2 P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Vector2>();
		}

		public void __Gen_Wrap_399(object P0, Vector2 P1, Vector2 P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public CanvasSafeAreaAdapter.ChildOffset __Gen_Wrap_400(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<CanvasSafeAreaAdapter.ChildOffset>();
		}

		public void __Gen_Wrap_401(object P0, Vector2 P1, Rect P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public Vector4 __Gen_Wrap_402(object P0, Vector2 P1, Rect P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Vector4>();
		}

		public void __Gen_Wrap_403(object P0, object P1, Vector4 P2, Vector2 P3, bool P4, Vector2 P5, Vector2 P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushBoolean(P4);
			call.PushValueType(P5);
			call.PushValueType(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_404(object P0, SafeAreaDirection P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Rect __Gen_Wrap_405(object P0, Rect P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Rect>();
		}

		public UI3DDisplay __Gen_Wrap_406(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UI3DDisplay>();
		}

		public ETTask<GameObject> __Gen_Wrap_407(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ETTask<GameObject>>();
		}

		public Camera __Gen_Wrap_408(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Camera>();
		}

		public Camera __Gen_Wrap_409(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Camera>();
		}

		public GameObject __Gen_Wrap_410(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<GameObject>();
		}

		public ETTask<GameObject> __Gen_Wrap_411(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<ETTask<GameObject>>();
		}

		public GameObject __Gen_Wrap_412(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<GameObject>();
		}

		public void __Gen_Wrap_413(object P0, Vector3 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_414(object P0, Vector2 P1, out RaycastHit P2)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<RaycastHit>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_415(object P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_416(UnityEngine.SceneManagement.Scene P0, LoadSceneMode P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public IRefPool __Gen_Wrap_417(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IRefPool>();
		}

		public StringBuilder __Gen_Wrap_418()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<StringBuilder>();
		}

		public Color[] __Gen_Wrap_419(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Color[]>();
		}

		public Color __Gen_Wrap_420(Color P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Color>();
		}

		public Color __Gen_Wrap_421(Color P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Color>();
		}

		public float __Gen_Wrap_422(Color P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public Color __Gen_Wrap_423(Color P0, Color P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Color>();
		}

		public bool __Gen_Wrap_424(uint P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_425(object P0, int P1, out int P2)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_426(object P0, int P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public Quaternion __Gen_Wrap_427(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Quaternion>();
		}

		public bool __Gen_Wrap_428(object P0, out Rect P1)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<Rect>();
			return call.GetBoolean(1);
		}

		public Rect __Gen_Wrap_429(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Rect>();
		}

		public Vector3 __Gen_Wrap_430(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector3>();
		}

		public StringBuilder __Gen_Wrap_431(object P0, uint P1, uint P2, char P3, uint P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			call.PushUInt32(P2);
			call.PushChar(P3);
			call.PushUInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_432(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_433(object P0, uint P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_434(object P0, uint P1, uint P2, char P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			call.PushUInt32(P2);
			call.PushChar(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_435(object P0, int P1, uint P2, char P3, uint P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushUInt32(P2);
			call.PushChar(P3);
			call.PushUInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_436(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_437(object P0, int P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_438(object P0, int P1, uint P2, char P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushUInt32(P2);
			call.PushChar(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_439(object P0, float P1, uint P2, uint P3, char P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushUInt32(P2);
			call.PushUInt32(P3);
			call.PushChar(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_440(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_441(object P0, float P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<StringBuilder>();
		}

		public StringBuilder __Gen_Wrap_442(object P0, float P1, uint P2, uint P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushUInt32(P2);
			call.PushUInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<StringBuilder>();
		}

		public void __Gen_Wrap_443(object P0, float P1, float P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public Transform __Gen_Wrap_444(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Transform>();
		}

		public Transform __Gen_Wrap_445(object P0, object P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Transform>();
		}

		public FieldInfo[] __Gen_Wrap_446(object P0, BindingFlags P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<FieldInfo[]>();
		}

		public bool __Gen_Wrap_447(object P0, out Vector2 P1)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<Vector2>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_448(object P0, out Vector3 P1)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<Vector3>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_449(object P0, out Vector4 P1)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public Vector4 __Gen_Wrap_450(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector4>();
		}

		public bool __Gen_Wrap_451()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetBoolean();
		}

		public Type[] __Gen_Wrap_452(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Type[]>();
		}

		public bool __Gen_Wrap_453(Type P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public IEnumerable<Type> __Gen_Wrap_454(Assembly P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerable<Type>>();
		}

		public DelayTimer __Gen_Wrap_455(float P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DelayTimer>();
		}

		public ushort __Gen_Wrap_456(ushort P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt16(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetUInt16();
		}

		public uint __Gen_Wrap_457(uint P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetUInt32();
		}

		public ulong __Gen_Wrap_458(ulong P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt64(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetUInt64();
		}

		public void __Gen_Wrap_459(object P0, Matrix4x4 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public double __Gen_Wrap_460(double P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushDouble(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetDouble();
		}

		public float __Gen_Wrap_461(float P0, float P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public int __Gen_Wrap_462(int P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public float __Gen_Wrap_463(float P0, float P1, float P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetSingle();
		}

		public double __Gen_Wrap_464(double P0, double P1, double P2, double P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushDouble(P0);
			call.PushDouble(P1);
			call.PushDouble(P2);
			call.PushDouble(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetDouble();
		}

		public int __Gen_Wrap_465(int P0, int P1, int P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetInt32();
		}

		public bool __Gen_Wrap_466(int P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_467(ref float P0, float P1, float P2)
		{
			Call call = Call.Begin();
			call.PushSingle(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetSingle();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_468(ref int P0, int P1, int P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_469(ref double P0, double P1, double P2)
		{
			Call call = Call.Begin();
			call.PushDouble(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushDouble(P1);
			call.PushDouble(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetDouble();
			return call.GetBoolean(1);
		}

		public double __Gen_Wrap_470(double P0, double P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushDouble(P0);
			call.PushDouble(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetDouble();
		}

		public string __Gen_Wrap_471(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public int __Gen_Wrap_472(ref IntPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<IntPrefs>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_473(ref IntPrefs P0, int P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<IntPrefs>();
		}

		public void __Gen_Wrap_474(ref IntPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<IntPrefs>();
		}

		public int __Gen_Wrap_475(IntPrefs P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public float __Gen_Wrap_476(ref FloatPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<FloatPrefs>();
			return call.GetSingle(1);
		}

		public void __Gen_Wrap_477(ref FloatPrefs P0, float P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<FloatPrefs>();
		}

		public void __Gen_Wrap_478(ref FloatPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<FloatPrefs>();
		}

		public float __Gen_Wrap_479(FloatPrefs P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetSingle();
		}

		public string __Gen_Wrap_480(ref StringPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<StringPrefs>();
			return call.GetAsType<string>(1);
		}

		public void __Gen_Wrap_481(ref StringPrefs P0, object P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<StringPrefs>();
		}

		public void __Gen_Wrap_482(ref StringPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<StringPrefs>();
		}

		public string __Gen_Wrap_483(StringPrefs P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string>();
		}

		public bool __Gen_Wrap_484(ref BoolPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BoolPrefs>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_485(ref BoolPrefs P0, bool P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BoolPrefs>();
		}

		public void __Gen_Wrap_486(ref BoolPrefs P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BoolPrefs>();
		}

		public bool __Gen_Wrap_487(BoolPrefs P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public RwFlag __Gen_Wrap_488(RwFlag P0, RwFlag P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (RwFlag)call.GetInt32();
		}

		public void __Gen_Wrap_489(ref RwFlag P0, RwFlag P1)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = (RwFlag)call.GetInt32();
		}

		public bool __Gen_Wrap_490(RwFlag P0, RwFlag P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public RepeatedTimer __Gen_Wrap_491(float P0, float P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<RepeatedTimer>();
		}

		public Coroutine __Gen_Wrap_492(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Coroutine>();
		}

		public int __Gen_Wrap_493(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public bool __Gen_Wrap_494(ref SphereBounds P0, SphereBounds P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<SphereBounds>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_495(ref SphereBounds P0, Bounds P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<SphereBounds>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_496(object P0, out ushort P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetUInt16();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_497(object P0, out uint P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetUInt32();
			return call.GetBoolean(1);
		}

		public uint __Gen_Wrap_498(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetUInt32();
		}

		public ulong __Gen_Wrap_499(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetUInt64();
		}

		public bool __Gen_Wrap_500(object P0, out int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_501(object P0, out float P1, float P2)
		{
			Call call = Call.Begin();
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetSingle();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_502(object P0, out byte P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetByte();
			return call.GetBoolean(1);
		}

		public HashSet<string> __Gen_Wrap_503(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<HashSet<string>>();
		}

		public string __Gen_Wrap_504(object P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<string>();
		}

		public StrChunk[] __Gen_Wrap_505(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<StrChunk[]>();
		}

		public Texture2D __Gen_Wrap_506(Color P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Texture2D>();
		}

		public Texture2D __Gen_Wrap_507(float P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Texture2D>();
		}

		public Texture2D __Gen_Wrap_508(int P0, Color P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Texture2D>();
		}

		public Texture2D __Gen_Wrap_509(int P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Texture2D>();
		}

		public Texture2D __Gen_Wrap_510(int P0, Color P1, Color P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Texture2D>();
		}

		public Texture2D __Gen_Wrap_511(int P0, int P1, Color P2, Color P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Texture2D>();
		}

		public NumericType __Gen_Wrap_512(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (NumericType)call.GetInt32();
		}

		public bool __Gen_Wrap_513(object P0, object P1, object P2, object P3, BindingFlags P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public object __Gen_Wrap_514(object P0, object P1, object P2, BindingFlags P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<object>();
		}

		public bool __Gen_Wrap_515(object P0, object P1, double P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushDouble(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_516(object P0, object P1, double P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushDouble(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public bool __Gen_Wrap_517(object P0, double P1, double P2, object P3, bool P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushDouble(P1);
			call.PushDouble(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_518(object P0, double P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushDouble(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_519(object P0, ref int P1, double P2, double P3, object P4, bool P5, bool P6)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushDouble(P2);
			call.PushDouble(P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			call.PushBoolean(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P1 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_520(object P0, int P1, double P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushDouble(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public double __Gen_Wrap_521(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetDouble();
		}

		public bool __Gen_Wrap_522(object P0, object P1, double P2, double P3, bool P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushDouble(P2);
			call.PushDouble(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_523(object P0, object P1, double P2, double P3, bool P4, bool P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushDouble(P2);
			call.PushDouble(P3);
			call.PushBoolean(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_524(object P0, object P1, double P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushDouble(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public double __Gen_Wrap_525(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetDouble();
		}

		public void __Gen_Wrap_526(object P0, bool P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_527(object P0, bool P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public int __Gen_Wrap_528(object P0, int P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public int __Gen_Wrap_529(object P0, int P1, bool P2, object P3, float P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			call.PushObject(P3);
			call.PushSingle(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetInt32();
		}

		public int __Gen_Wrap_530(object P0, bool P1, object P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushObject(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetInt32();
		}

		public int __Gen_Wrap_531(object P0, int P1, bool P2, object P3, bool P4, float P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			call.PushSingle(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetInt32();
		}

		public List<ParticleSystem> __Gen_Wrap_532(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<ParticleSystem>>();
		}

		public List<Animator> __Gen_Wrap_533(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<Animator>>();
		}

		public List<Animation> __Gen_Wrap_534(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<Animation>>();
		}

		public int __Gen_Wrap_535(ref UIEffectMaterialKey P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<UIEffectMaterialKey>();
			return call.GetInt32(1);
		}

		public Material __Gen_Wrap_536(ref UIEffectMaterialKey P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<UIEffectMaterialKey>();
			return call.GetAsType<Material>(1);
		}

		public Material __Gen_Wrap_537(UIEffectMaterialKey P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Material>();
		}

		public bool __Gen_Wrap_538(object P0, UIEffectMaterialKey P1, UIEffectMaterialKey P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public int __Gen_Wrap_539(object P0, UIEffectMaterialKey P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public Material __Gen_Wrap_540(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Material>();
		}

		public ContentSizeFilterByChildren.FitMode __Gen_Wrap_541(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ContentSizeFilterByChildren.FitMode)call.GetInt32();
		}

		public void __Gen_Wrap_542(object P0, ContentSizeFilterByChildren.FitMode P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public ContentSizeFilterByRect.FitMode __Gen_Wrap_543(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ContentSizeFilterByRect.FitMode)call.GetInt32();
		}

		public void __Gen_Wrap_544(object P0, ContentSizeFilterByRect.FitMode P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public PolygonCollider2D __Gen_Wrap_545(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PolygonCollider2D>();
		}

		public IReadOnlyDictionary<int, RedDotConfigData> __Gen_Wrap_546(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IReadOnlyDictionary<int, RedDotConfigData>>();
		}

		public RedDotConfigData __Gen_Wrap_547(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RedDotConfigData>();
		}

		public IManager __Gen_Wrap_548(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IManager>();
		}

		public List<IManager> __Gen_Wrap_549(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<IManager>>();
		}

		public AsyncMatchRequest __Gen_Wrap_550(object P0, CancellationToken P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<AsyncMatchRequest>();
		}

		public IAsyncCreationGate __Gen_Wrap_551(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IAsyncCreationGate>();
		}

		public Task<IDisposable> __Gen_Wrap_552(object P0, object P1, CancellationToken P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Task<IDisposable>>();
		}

		public bool __Gen_Wrap_553(object P0, out YIUIAsyncPrewarmScheduler.Waiter P1)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<YIUIAsyncPrewarmScheduler.Waiter>();
			return call.GetBoolean(1);
		}

		public Task<IDisposable> __Gen_Wrap_554(object P0, CancellationToken P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Task<IDisposable>>();
		}

		static ILFixDynamicMethodWrapper()
		{
			wrapperArray = new ILFixDynamicMethodWrapper[0];
		}
	}
}
