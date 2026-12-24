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

		public Sprite __Gen_Wrap_0()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Sprite>();
		}

		public bool __Gen_Wrap_1(object P0)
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

		public Vector4 __Gen_Wrap_2(object P0)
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

		public Graphic __Gen_Wrap_3(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Graphic>();
		}

		public void __Gen_Wrap_4(object P0, Vector4 P1)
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

		public Vector4 __Gen_Wrap_5(object P0, Rect P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector4>();
		}

		public void __Gen_Wrap_6(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public float __Gen_Wrap_7(object P0)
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

		public void __Gen_Wrap_8(object P0, float P1)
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

		public OnlyOneEdgeModifier.ProceduralImageEdge __Gen_Wrap_9(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (OnlyOneEdgeModifier.ProceduralImageEdge)call.GetInt32();
		}

		public void __Gen_Wrap_10(object P0, OnlyOneEdgeModifier.ProceduralImageEdge P1)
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

		public List<Vector2> __Gen_Wrap_11(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<Vector2>>();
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

		public string __Gen_Wrap_13(object P0)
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

		public void __Gen_Wrap_14(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public Material __Gen_Wrap_15()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Material>();
		}

		public Vector2 __Gen_Wrap_16(object P0)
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

		public void __Gen_Wrap_17(object P0, Vector2 P1)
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

		public ProceduralImageModifier __Gen_Wrap_18(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ProceduralImageModifier>();
		}

		public Type __Gen_Wrap_19(object P0)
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

		public Vector4 __Gen_Wrap_20(object P0, Vector4 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector4>();
		}

		public void __Gen_Wrap_21(object P0, ref UIVertex P1, Vector2 P2, Vector2 P3, byte P4, Color32 P5, float P6, float P7, float P8, float P9)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushByte(P4);
			call.PushValueType(P5);
			call.PushSingle(P6);
			call.PushSingle(P7);
			call.PushSingle(P8);
			call.PushSingle(P9);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 11 : 10, 1);
			P1 = call.GetAsType<UIVertex>();
		}

		public void __Gen_Wrap_22(object P0, object P1, object P2)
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

		public ProceduralImageInfo __Gen_Wrap_23(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ProceduralImageInfo>();
		}

		public float __Gen_Wrap_24(object P0, float P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public void __Gen_Wrap_25(object P0, object P1, ProceduralImageInfo P2)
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

		public Material __Gen_Wrap_26(object P0)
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

		static ILFixDynamicMethodWrapper()
		{
			wrapperArray = new ILFixDynamicMethodWrapper[0];
		}
	}
}
