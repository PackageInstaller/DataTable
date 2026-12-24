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

		public float __Gen_Wrap_0(object P0)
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

		public float __Gen_Wrap_1(float P0)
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

		public void __Gen_Wrap_2(object P0, float P1)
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

		public LightAnchor.UpDirection __Gen_Wrap_3(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (LightAnchor.UpDirection)call.GetInt32();
		}

		public void __Gen_Wrap_4(object P0, LightAnchor.UpDirection P1)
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

		public Transform __Gen_Wrap_5(object P0)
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

		public Vector3 __Gen_Wrap_6(object P0)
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

		public void __Gen_Wrap_7(object P0, object P1)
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

		public void __Gen_Wrap_8(object P0, Vector3 P1)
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

		public LightAnchor.Axes __Gen_Wrap_9(object P0, object P1, Vector3 P2)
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
			return call.GetAsType<LightAnchor.Axes>();
		}

		public void __Gen_Wrap_10(object P0, Vector3 P1, Vector3 P2, Vector3 P3, Vector3 P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_11(object P0, object P1, Vector3 P2)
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

		public void __Gen_Wrap_12(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_13(Matrix4x4 P0, Matrix4x4 P1, bool P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushBoolean(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_14(object P0, object P1, bool P2)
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

		public bool __Gen_Wrap_15()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_16(float P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_17(object P0)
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

		public int __Gen_Wrap_18(object P0)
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

		public Mesh __Gen_Wrap_19(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Mesh>();
		}

		public bool __Gen_Wrap_20(object P0, out int P1)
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

		public void __Gen_Wrap_21(object P0, object P1, object P2)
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

		public List<(Camera, XRPass)> __Gen_Wrap_22(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<(Camera, XRPass)>>();
		}

		public Rect __Gen_Wrap_23(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Rect>();
		}

		public int __Gen_Wrap_24(object P0, int P1)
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

		public int __Gen_Wrap_25()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetInt32();
		}

		public void __Gen_Wrap_26(ref ProfilingScope P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ProfilingScope>();
		}

		public void __Gen_Wrap_27(object P0, int P1, ScriptableCullingParameters P2)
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

		public void __Gen_Wrap_28(object P0, XRPassCreateInfo P1)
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

		public XRPass __Gen_Wrap_29(XRPassCreateInfo P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<XRPass>();
		}

		public ColorGamut __Gen_Wrap_30(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ColorGamut)call.GetInt32();
		}

		public HDROutputUtils.HDRDisplayInformation __Gen_Wrap_31(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<HDROutputUtils.HDRDisplayInformation>();
		}

		public Matrix4x4 __Gen_Wrap_32(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Matrix4x4>();
		}

		public Vector4 __Gen_Wrap_33(object P0, Vector2 P1)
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

		public void __Gen_Wrap_34(object P0, int P1, XRView P2)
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

		public void __Gen_Wrap_35(object P0, XRView P1)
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

		public void __Gen_Wrap_36()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
		}

		public Material __Gen_Wrap_37(object P0)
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

		public void __Gen_Wrap_38(MSAASamples P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public MSAASamples __Gen_Wrap_39()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return (MSAASamples)call.GetInt32();
		}

		public void __Gen_Wrap_40(float P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public XRLayout __Gen_Wrap_41()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<XRLayout>();
		}

		public Vector2 __Gen_Wrap_42(Matrix4x4 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector2>();
		}

		public int __Gen_Wrap_43(object P0, RenderGraphResourceType P1)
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

		public void __Gen_Wrap_44(ref RenderGraph.CompiledResourceInfo P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderGraph.CompiledResourceInfo>();
		}

		public void __Gen_Wrap_45(object P0, object P1, int P2)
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

		public void __Gen_Wrap_46(ref RenderGraph.CompiledPassInfo P0, object P1)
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
			P0 = call.GetAsType<RenderGraph.CompiledPassInfo>();
		}

		public int __Gen_Wrap_47(ref ResourceHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ResourceHandle>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_48(ResourceHandle P0)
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

		public void __Gen_Wrap_49(object P0, RenderGraphResourceType P1, int P2)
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

		public void __Gen_Wrap_50(object P0, [In] ref ResourceHandle P1)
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
		}

		public bool __Gen_Wrap_51(object P0, [In] ref ResourceHandle P1)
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
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_52(ref RenderGraph.CompiledPassInfo P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderGraph.CompiledPassInfo>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_53(object P0, int P1)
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

		public void __Gen_Wrap_54(ref RenderGraphLogIndent P0, bool P1)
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
			P0 = call.GetAsType<RenderGraphLogIndent>();
		}

		public void __Gen_Wrap_55(ref RenderGraphLogIndent P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderGraphLogIndent>();
		}

		public int __Gen_Wrap_56(RendererListHandle P0)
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

		public void __Gen_Wrap_57(object P0, object P1, ScriptableRenderContext P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public bool __Gen_Wrap_58(ref RendererListHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RendererListHandle>();
			return call.GetBoolean(1);
		}

		public RendererList __Gen_Wrap_59(object P0, [In] ref RendererListHandle P1)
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
			return call.GetAsType<RendererList>(1);
		}

		public bool __Gen_Wrap_60(object P0, object P1)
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

		public int __Gen_Wrap_61(object P0, int P1, [In] ref RenderGraph.CompiledResourceInfo P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_62(object P0, int P1, [In] ref RenderGraph.CompiledResourceInfo P2, out int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P3 = call.GetInt32(1);
			return call.GetInt32(2);
		}

		public TextureResource __Gen_Wrap_63(object P0, [In] ref ResourceHandle P1)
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
			return call.GetAsType<TextureResource>(1);
		}

		public TextureHandle __Gen_Wrap_64()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<TextureHandle>();
		}

		public RenderGraphDefaultResources __Gen_Wrap_65(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderGraphDefaultResources>();
		}

		public TextureDimension __Gen_Wrap_66()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return (TextureDimension)call.GetInt32();
		}

		public bool __Gen_Wrap_67(ref ResourceHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ResourceHandle>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_68(ref TextureHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<TextureHandle>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_69(object P0, TextureDesc P1, out TextureHandle P2)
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
			P2 = call.GetAsType<TextureHandle>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_70(object P0)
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

		public RTHandle __Gen_Wrap_71(object P0, [In] ref TextureHandle P1)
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
			return call.GetAsType<RTHandle>(1);
		}

		public void __Gen_Wrap_72(object P0, ref RenderGraph.CompiledPassInfo P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<RenderGraph.CompiledPassInfo>();
		}

		public void __Gen_Wrap_73(object P0, ref RenderGraph.CompiledPassInfo P1, ref RenderGraph.CompiledPassInfo P2, int P3, int P4, ref int P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushInt32(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P3);
			call.PushInt32(P4);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 3);
			P1 = call.GetAsType<RenderGraph.CompiledPassInfo>();
			P2 = call.GetAsType<RenderGraph.CompiledPassInfo>(1);
			P5 = call.GetInt32(2);
		}

		public void __Gen_Wrap_74(object P0, ref int P1, ref int P2, int P3, [In] ref RenderGraph.CompiledResourceInfo P4)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P3);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P1 = call.GetInt32();
			P2 = call.GetInt32(1);
		}

		public bool __Gen_Wrap_75(object P0, RenderGraphResourceType P1, int P2)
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
			return call.GetBoolean();
		}

		public int __Gen_Wrap_76(object P0, [In] ref RenderGraph.CompiledResourceInfo P1)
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
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_77(object P0, int P1, int P2)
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

		public void __Gen_Wrap_78(object P0, [In] ref RenderGraph.CompiledPassInfo P1)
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
		}

		public void __Gen_Wrap_79(object P0, object P1, int P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public RenderTargetIdentifier __Gen_Wrap_80(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderTargetIdentifier>();
		}

		public void __Gen_Wrap_81(object P0, ClearFlag P1, Color P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_82(object P0, object P1, RenderTargetIdentifier P2, ClearFlag P3, Color P4)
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
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public RTHandleProperties __Gen_Wrap_83(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RTHandleProperties>();
		}

		public Vector2Int __Gen_Wrap_84(object P0, Vector2Int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector2Int>();
		}

		public RenderTexture __Gen_Wrap_85(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderTexture>();
		}

		public int __Gen_Wrap_86(int P0, CubemapFace P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_87(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, ClearFlag P3, Color P4, int P5, CubemapFace P6, int P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushInt32((int)P3);
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushInt32((int)P6);
			call.PushInt32(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public void __Gen_Wrap_88(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, int P3, CubemapFace P4, int P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushInt32((int)P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_89(object P0, object P1, ClearFlag P2, Color P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_90(object P0, object P1, object P2, ClearFlag P3, Color P4, int P5, CubemapFace P6, int P7)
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
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushInt32((int)P6);
			call.PushInt32(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public void __Gen_Wrap_91(object P0, object P1, object P2, int P3, CubemapFace P4, int P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			call.PushInt32((int)P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public int __Gen_Wrap_92(int P0, object P1)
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

		public void __Gen_Wrap_93(object P0, object P1, ClearFlag P2, Color P3, int P4, CubemapFace P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_94(object P0, object P1, ClearFlag P2, int P3, CubemapFace P4, int P5)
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
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_95(object P0, [In] ref RenderGraph.CompiledPassInfo P1, object P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
		}

		public CommandBuffer __Gen_Wrap_96(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<CommandBuffer>();
		}

		public void __Gen_Wrap_97(object P0, ref RenderGraph.CompiledPassInfo P1, object P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<RenderGraph.CompiledPassInfo>();
		}

		public string __Gen_Wrap_98(object P0, RenderGraphResourceType P1, int P2)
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
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_99(object P0, ref RenderGraphDebugData.ResourceDebugData P1, object P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<RenderGraphDebugData.ResourceDebugData>();
		}

		public void __Gen_Wrap_100(object P0, bool P1, int P2)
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

		public void __Gen_Wrap_101(object P0, bool P1)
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

		public void __Gen_Wrap_102(ref RenderGraphExecution P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderGraphExecution>();
		}

		public void __Gen_Wrap_103(object P0, DebugUI.Widget.NameAndTooltip P1)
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

		public void __Gen_Wrap_104(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public DebugManager __Gen_Wrap_105()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<DebugManager>();
		}

		public int __Gen_Wrap_106(object P0, object P1)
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

		public DebugUI.Panel __Gen_Wrap_107(object P0, object P1, bool P2, int P3, bool P4)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<DebugUI.Panel>();
		}

		public List<RenderGraph> __Gen_Wrap_108()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<RenderGraph>>();
		}

		public RenderGraphDebugData __Gen_Wrap_109(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RenderGraphDebugData>();
		}

		public TextureHandle __Gen_Wrap_110(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<TextureHandle>();
		}

		public void __Gen_Wrap_111(object P0, RenderTargetIdentifier P1)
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

		public RTHandle __Gen_Wrap_112(object P0, RenderTargetIdentifier P1, object P2)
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
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_113(RenderTargetIdentifier P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RTHandle>();
		}

		public TextureHandle __Gen_Wrap_114(object P0, RenderTargetIdentifier P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<TextureHandle>();
		}

		public void __Gen_Wrap_115(object P0, [In] ref TextureDesc P1)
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
		}

		public TextureHandle __Gen_Wrap_116(object P0, [In] ref TextureDesc P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			return call.GetAsType<TextureHandle>(1);
		}

		public TextureHandle __Gen_Wrap_117(object P0, [In] ref TextureDesc P1)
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
			return call.GetAsType<TextureHandle>(1);
		}

		public TextureHandle __Gen_Wrap_118(object P0, [In] ref TextureDesc P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			return call.GetAsType<TextureHandle>(1);
		}

		public void __Gen_Wrap_119(object P0, TextureHandle P1, [In] ref TextureDesc P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
		}

		public void __Gen_Wrap_120(object P0, TextureHandle P1)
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

		public TextureDesc __Gen_Wrap_121(object P0, [In] ref ResourceHandle P1)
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
			return call.GetAsType<TextureDesc>(1);
		}

		public TextureHandle __Gen_Wrap_122(object P0, TextureHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<TextureHandle>();
		}

		public void __Gen_Wrap_123(object P0, [In] ref TextureDesc P1, ref TextureHandle P2)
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
			P2 = call.GetAsType<TextureHandle>(1);
		}

		public TextureDesc __Gen_Wrap_124(object P0, TextureHandle P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<TextureDesc>();
		}

		public void __Gen_Wrap_125(object P0, [In] ref RendererListDesc P1)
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
		}

		public RendererListHandle __Gen_Wrap_126(object P0, [In] ref RendererListDesc P1)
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
			return call.GetAsType<RendererListHandle>(1);
		}

		public ComputeBufferHandle __Gen_Wrap_127(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ComputeBufferHandle>();
		}

		public void __Gen_Wrap_128(object P0, [In] ref ComputeBufferDesc P1)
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
		}

		public ComputeBufferHandle __Gen_Wrap_129(object P0, [In] ref ComputeBufferDesc P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			return call.GetAsType<ComputeBufferHandle>(1);
		}

		public ComputeBufferHandle __Gen_Wrap_130(object P0, [In] ref ComputeBufferDesc P1)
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
			return call.GetAsType<ComputeBufferHandle>(1);
		}

		public ComputeBufferDesc __Gen_Wrap_131(object P0, [In] ref ResourceHandle P1)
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
			return call.GetAsType<ComputeBufferDesc>(1);
		}

		public ComputeBufferHandle __Gen_Wrap_132(object P0, [In] ref ComputeBufferHandle P1)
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
			return call.GetAsType<ComputeBufferHandle>(1);
		}

		public ComputeBufferDesc __Gen_Wrap_133(object P0, [In] ref ComputeBufferHandle P1)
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
			return call.GetAsType<ComputeBufferDesc>(1);
		}

		public void __Gen_Wrap_134(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public RTHandle __Gen_Wrap_135()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<RTHandle>();
		}

		public RenderGraphExecution __Gen_Wrap_136(object P0, [In] ref RenderGraphParameters P1)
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
			return call.GetAsType<RenderGraphExecution>(1);
		}

		public void __Gen_Wrap_137(ref RenderGraphBuilder P0, bool P1)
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
			P0 = call.GetAsType<RenderGraphBuilder>();
		}

		public void __Gen_Wrap_138(RenderGraph.ProfilingScopePassData P0, RenderGraphContext P1)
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

		public bool __Gen_Wrap_139(object P0, [In] ref RendererListHandle P1)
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
			return call.GetBoolean(1);
		}

		public ref RenderGraph.CompiledPassInfo __Gen_Wrap_140(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return ref call.GetAsType<ref RenderGraph.CompiledPassInfo>(0);
		}

		public void __Gen_Wrap_141(ref RenderGraphBuilder P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderGraphBuilder>();
		}

		public DynamicArray<RenderGraph.CompiledPassInfo> __Gen_Wrap_142(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DynamicArray<RenderGraph.CompiledPassInfo>>();
		}

		public ProfilingSampler __Gen_Wrap_143(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ProfilingSampler>();
		}

		public void __Gen_Wrap_144(ref RenderGraphProfilingScope P0, bool P1)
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
			P0 = call.GetAsType<RenderGraphProfilingScope>();
		}

		public void __Gen_Wrap_145(ref RenderGraphProfilingScope P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderGraphProfilingScope>();
		}

		public void __Gen_Wrap_146(ref RenderGraphBuilder P0, [In] ref ResourceHandle P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
		}

		public void __Gen_Wrap_147(object P0, TextureHandle P1, int P2)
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
		}

		public TextureHandle __Gen_Wrap_148(ref RenderGraphBuilder P0, [In] ref TextureHandle P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
			return call.GetAsType<TextureHandle>(2);
		}

		public bool __Gen_Wrap_149(object P0, [In] ref TextureHandle P1)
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
			return call.GetBoolean(1);
		}

		public TextureHandle __Gen_Wrap_150(ref RenderGraphBuilder P0, [In] ref TextureHandle P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
			return call.GetAsType<TextureHandle>(2);
		}

		public void __Gen_Wrap_151(object P0, TextureHandle P1, DepthAccess P2)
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
		}

		public TextureHandle __Gen_Wrap_152(ref RenderGraphBuilder P0, [In] ref TextureHandle P1, DepthAccess P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
			return call.GetAsType<TextureHandle>(2);
		}

		public TextureHandle __Gen_Wrap_153(ref RenderGraphBuilder P0, [In] ref TextureDesc P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
			return call.GetAsType<TextureHandle>(2);
		}

		public void __Gen_Wrap_154(object P0, RendererListHandle P1)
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

		public RendererListHandle __Gen_Wrap_155(ref RenderGraphBuilder P0, [In] ref RendererListHandle P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
			return call.GetAsType<RendererListHandle>(2);
		}

		public ComputeBufferHandle __Gen_Wrap_156(ref RenderGraphBuilder P0, [In] ref ComputeBufferHandle P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
			return call.GetAsType<ComputeBufferHandle>(2);
		}

		public ComputeBufferHandle __Gen_Wrap_157(ref RenderGraphBuilder P0, [In] ref ComputeBufferDesc P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<RenderGraphBuilder>();
			return call.GetAsType<ComputeBufferHandle>(2);
		}

		public string __Gen_Wrap_158(object P0, object P1)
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

		public MaterialPropertyBlock __Gen_Wrap_159(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<MaterialPropertyBlock>();
		}

		public ComputeBufferHandle __Gen_Wrap_160()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ComputeBufferHandle>();
		}

		public bool __Gen_Wrap_161(ref ComputeBufferHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ComputeBufferHandle>();
			return call.GetBoolean(1);
		}

		public RenderGraphResourceRegistry __Gen_Wrap_162()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<RenderGraphResourceRegistry>();
		}

		public ComputeBufferResource __Gen_Wrap_163(object P0, [In] ref ResourceHandle P1)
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
			return call.GetAsType<ComputeBufferResource>(1);
		}

		public ComputeBuffer __Gen_Wrap_164(object P0, [In] ref ComputeBufferHandle P1)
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
			return call.GetAsType<ComputeBuffer>(1);
		}

		public ComputeBuffer __Gen_Wrap_165(ComputeBufferHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ComputeBuffer>();
		}

		public int __Gen_Wrap_166(ref ComputeBufferDesc P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ComputeBufferDesc>();
			return call.GetInt32(1);
		}

		public long __Gen_Wrap_167(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt64();
		}

		public string __Gen_Wrap_168(object P0, [In] ref ResourceHandle P1)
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
			return call.GetAsType<string>(1);
		}

		public int __Gen_Wrap_169(object P0, [In] ref ResourceHandle P1)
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
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_170(object P0, object P1, ResourceHandle P2)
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

		public void __Gen_Wrap_171(object P0, object P1, float P2, FastMemoryFlags P3, bool P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			call.PushInt32((int)P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public RendererList __Gen_Wrap_172(RendererListHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RendererList>();
		}

		public RenderTargetIdentifier __Gen_Wrap_173(TextureHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderTargetIdentifier>();
		}

		public Texture __Gen_Wrap_174(object P0)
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

		public Texture __Gen_Wrap_175(TextureHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Texture>();
		}

		public RenderTexture __Gen_Wrap_176(TextureHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderTexture>();
		}

		public RTHandle __Gen_Wrap_177(TextureHandle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RTHandle>();
		}

		public void __Gen_Wrap_178(ref TextureDesc P0, bool P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<TextureDesc>();
		}

		public int __Gen_Wrap_179(ref TextureDesc P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<TextureDesc>();
			return call.GetInt32(1);
		}

		public string __Gen_Wrap_180(int P0, int P1, int P2, object P3, TextureDimension P4, object P5, bool P6, bool P7, MSAASamples P8, bool P9)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			call.PushBoolean(P6);
			call.PushBoolean(P7);
			call.PushInt32((int)P8);
			call.PushBoolean(P9);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 11 : 10);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_181(int P0, int P1, int P2, RenderTextureFormat P3, object P4, bool P5, bool P6, MSAASamples P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			call.PushBoolean(P6);
			call.PushInt32((int)P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_182(int P0, int P1, int P2, GraphicsFormat P3, TextureDimension P4, object P5, bool P6, bool P7, MSAASamples P8, bool P9)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			call.PushBoolean(P6);
			call.PushBoolean(P7);
			call.PushInt32((int)P8);
			call.PushBoolean(P9);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 11 : 10);
			return call.GetAsType<string>();
		}

		public RTHandle __Gen_Wrap_183(object P0, int P1, int P2, TextureWrapMode P3, TextureWrapMode P4, TextureWrapMode P5, int P6, DepthBits P7, GraphicsFormat P8, FilterMode P9, TextureDimension P10, bool P11, bool P12, bool P13, bool P14, int P15, float P16, MSAASamples P17, bool P18, bool P19, RenderTextureMemoryless P20, VRTextureUsage P21, object P22)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			call.PushInt32((int)P7);
			call.PushInt32((int)P8);
			call.PushInt32((int)P9);
			call.PushInt32((int)P10);
			call.PushBoolean(P11);
			call.PushBoolean(P12);
			call.PushBoolean(P13);
			call.PushBoolean(P14);
			call.PushInt32(P15);
			call.PushSingle(P16);
			call.PushInt32((int)P17);
			call.PushBoolean(P18);
			call.PushBoolean(P19);
			call.PushInt32((int)P20);
			call.PushInt32((int)P21);
			call.PushObject(P22);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 24 : 23);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_184(object P0, int P1, int P2, int P3, DepthBits P4, GraphicsFormat P5, FilterMode P6, TextureWrapMode P7, TextureDimension P8, bool P9, bool P10, bool P11, bool P12, int P13, float P14, MSAASamples P15, bool P16, bool P17, RenderTextureMemoryless P18, VRTextureUsage P19, object P20)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushInt32((int)P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			call.PushBoolean(P11);
			call.PushBoolean(P12);
			call.PushInt32(P13);
			call.PushSingle(P14);
			call.PushInt32((int)P15);
			call.PushBoolean(P16);
			call.PushBoolean(P17);
			call.PushInt32((int)P18);
			call.PushInt32((int)P19);
			call.PushObject(P20);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 22 : 21);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_185(int P0, int P1, int P2, DepthBits P3, GraphicsFormat P4, FilterMode P5, TextureWrapMode P6, TextureDimension P7, bool P8, bool P9, bool P10, bool P11, int P12, float P13, MSAASamples P14, bool P15, bool P16, RenderTextureMemoryless P17, VRTextureUsage P18, object P19)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushBoolean(P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			call.PushBoolean(P11);
			call.PushInt32(P12);
			call.PushSingle(P13);
			call.PushInt32((int)P14);
			call.PushBoolean(P15);
			call.PushBoolean(P16);
			call.PushInt32((int)P17);
			call.PushInt32((int)P18);
			call.PushObject(P19);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 21 : 20);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_186(object P0, Vector2 P1, int P2, DepthBits P3, GraphicsFormat P4, FilterMode P5, TextureWrapMode P6, TextureDimension P7, bool P8, bool P9, bool P10, bool P11, int P12, float P13, MSAASamples P14, bool P15, bool P16, RenderTextureMemoryless P17, VRTextureUsage P18, object P19)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushBoolean(P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			call.PushBoolean(P11);
			call.PushInt32(P12);
			call.PushSingle(P13);
			call.PushInt32((int)P14);
			call.PushBoolean(P15);
			call.PushBoolean(P16);
			call.PushInt32((int)P17);
			call.PushInt32((int)P18);
			call.PushObject(P19);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 21 : 20);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_187(Vector2 P0, int P1, DepthBits P2, GraphicsFormat P3, FilterMode P4, TextureWrapMode P5, TextureDimension P6, bool P7, bool P8, bool P9, bool P10, int P11, float P12, MSAASamples P13, bool P14, bool P15, RenderTextureMemoryless P16, VRTextureUsage P17, object P18)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushBoolean(P7);
			call.PushBoolean(P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			call.PushInt32(P11);
			call.PushSingle(P12);
			call.PushInt32((int)P13);
			call.PushBoolean(P14);
			call.PushBoolean(P15);
			call.PushInt32((int)P16);
			call.PushInt32((int)P17);
			call.PushObject(P18);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 20 : 19);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_188(object P0, object P1, int P2, DepthBits P3, GraphicsFormat P4, FilterMode P5, TextureWrapMode P6, TextureDimension P7, bool P8, bool P9, bool P10, bool P11, int P12, float P13, MSAASamples P14, bool P15, bool P16, RenderTextureMemoryless P17, VRTextureUsage P18, object P19)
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
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushBoolean(P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			call.PushBoolean(P11);
			call.PushInt32(P12);
			call.PushSingle(P13);
			call.PushInt32((int)P14);
			call.PushBoolean(P15);
			call.PushBoolean(P16);
			call.PushInt32((int)P17);
			call.PushInt32((int)P18);
			call.PushObject(P19);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 21 : 20);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_189(object P0, int P1, DepthBits P2, GraphicsFormat P3, FilterMode P4, TextureWrapMode P5, TextureDimension P6, bool P7, bool P8, bool P9, bool P10, int P11, float P12, MSAASamples P13, bool P14, bool P15, RenderTextureMemoryless P16, VRTextureUsage P17, object P18)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushBoolean(P7);
			call.PushBoolean(P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			call.PushInt32(P11);
			call.PushSingle(P12);
			call.PushInt32((int)P13);
			call.PushBoolean(P14);
			call.PushBoolean(P15);
			call.PushInt32((int)P16);
			call.PushInt32((int)P17);
			call.PushObject(P18);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 20 : 19);
			return call.GetAsType<RTHandle>();
		}

		public Camera __Gen_Wrap_190(object P0)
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

		public DebugUI.Panel __Gen_Wrap_191(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugUI.Panel>();
		}

		public CommandBuffer __Gen_Wrap_192()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<CommandBuffer>();
		}

		public void __Gen_Wrap_193(int P0, out int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt32();
		}

		public int __Gen_Wrap_194(int P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_195(object P0, int P1, ref uint[] P2)
		{
			Call call = Call.Begin();
			call.PushObject(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<uint[]>();
		}

		public void __Gen_Wrap_196(NativeArray<uint> P0, int P1, ref NativeArray<uint> P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<NativeArray<uint>>();
		}

		public void __Gen_Wrap_197(NativeArray<uint> P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_198(object P0, int P1, ref uint[] P2, int P3)
		{
			Call call = Call.Begin();
			call.PushObject(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<uint[]>();
		}

		public void __Gen_Wrap_199(NativeArray<uint> P0, int P1, ref NativeArray<uint> P2, int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<NativeArray<uint>>();
		}

		public bool __Gen_Wrap_200(ref CoreUnsafeUtils.FixedBufferStringQueue P0, object P1)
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
			P0 = call.GetAsType<CoreUnsafeUtils.FixedBufferStringQueue>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_201(ref CoreUnsafeUtils.FixedBufferStringQueue P0, out string P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<CoreUnsafeUtils.FixedBufferStringQueue>();
			P1 = call.GetAsType<string>(1);
			return call.GetBoolean(2);
		}

		public void __Gen_Wrap_202(ref CoreUnsafeUtils.FixedBufferStringQueue P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CoreUnsafeUtils.FixedBufferStringQueue>();
		}

		public uint __Gen_Wrap_203(ref CoreUnsafeUtils.UintKeyGetter P0, ref uint P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushUInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<CoreUnsafeUtils.UintKeyGetter>();
			P1 = call.GetUInt32(1);
			return call.GetUInt32(2);
		}

		public DynamicResolutionHandler __Gen_Wrap_204(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DynamicResolutionHandler>();
		}

		public void __Gen_Wrap_205(object P0, DynamicResolutionHandler.UpsamplerScheduleType P1)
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

		public DynamicResolutionHandler.UpsamplerScheduleType __Gen_Wrap_206(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (DynamicResolutionHandler.UpsamplerScheduleType)call.GetInt32();
		}

		public DynamicResolutionHandler __Gen_Wrap_207()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<DynamicResolutionHandler>();
		}

		public float __Gen_Wrap_208()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetSingle();
		}

		public void __Gen_Wrap_209(object P0, GlobalDynamicResolutionSettings P1)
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

		public Vector2 __Gen_Wrap_210(object P0)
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

		public float __Gen_Wrap_211(object P0, Vector2Int P1, Vector2Int P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetSingle();
		}

		public void __Gen_Wrap_212(object P0, DynamicResScalePolicyType P1)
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

		public void __Gen_Wrap_213(DynamicResScalerSlot P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_214(object P0, DynamicResUpscaleFilter P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushByte((byte)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_215(object P0, GlobalDynamicResolutionSettings P1, object P2)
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

		public void __Gen_Wrap_216(object P0, GlobalDynamicResolutionSettings? P1, object P2)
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

		public Vector2Int __Gen_Wrap_217(object P0, Vector2Int P1, Vector2 P2)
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
			return call.GetAsType<Vector2Int>();
		}

		public Vector2Int __Gen_Wrap_218(object P0)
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

		public float __Gen_Wrap_219(object P0, float P1)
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

		public GlobalDynamicResolutionSettings __Gen_Wrap_220()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<GlobalDynamicResolutionSettings>();
		}

		public Enum __Gen_Wrap_221(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Enum>();
		}

		public string __Gen_Wrap_222()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<string>();
		}

		public string[] __Gen_Wrap_223()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<string[]>();
		}

		public XRGraphics.StereoRenderingMode __Gen_Wrap_224()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return (XRGraphics.StereoRenderingMode)call.GetInt32();
		}

		public RenderTextureDescriptor __Gen_Wrap_225()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<RenderTextureDescriptor>();
		}

		public DebugUI.Widget[] __Gen_Wrap_226(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugUI.Widget[]>();
		}

		public DebugUI.Flags __Gen_Wrap_227(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (DebugUI.Flags)call.GetInt32();
		}

		public void __Gen_Wrap_228(IDebugDisplaySettingsData P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public Action __Gen_Wrap_229(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Action>();
		}

		public bool __Gen_Wrap_230(object P0, ref Color P1)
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
			P1 = call.GetAsType<Color>();
			return call.GetBoolean(1);
		}

		public IDebugDisplaySettingsPanelDisposable __Gen_Wrap_231(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IDebugDisplaySettingsPanelDisposable>();
		}

		public DebugUI.EnumField __Gen_Wrap_232(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DebugUI.EnumField>();
		}

		public UnityEngine.Object __Gen_Wrap_233()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<UnityEngine.Object>();
		}

		public void __Gen_Wrap_234(UnityEngine.Object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public IEnumerable<UnityEngine.Object> __Gen_Wrap_235()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<IEnumerable<UnityEngine.Object>>();
		}

		public DebugUI.ObjectPopupField __Gen_Wrap_236(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DebugUI.ObjectPopupField>();
		}

		public object __Gen_Wrap_237()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<object>();
		}

		public Color __Gen_Wrap_238()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Color>();
		}

		public void __Gen_Wrap_239(Color P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public UnityEngine.Object[] __Gen_Wrap_240()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<UnityEngine.Object[]>();
		}

		public DebugUI.Widget __Gen_Wrap_241(object P0, object P1, object P2)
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
			return call.GetAsType<DebugUI.Widget>();
		}

		public int __Gen_Wrap_242(FieldInfo P0)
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

		public VolumeProfile __Gen_Wrap_243(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<VolumeProfile>();
		}

		public bool[] __Gen_Wrap_244(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<bool[]>();
		}

		public void __Gen_Wrap_245(object P0, int P1, bool P2)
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

		public VolumeManager __Gen_Wrap_246()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<VolumeManager>();
		}

		public VolumeComponent __Gen_Wrap_247(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<VolumeComponent>();
		}

		public string __Gen_Wrap_248(DebugUI.Table.Row P0)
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

		public DebugUI.Table __Gen_Wrap_249(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugUI.Table>();
		}

		public void __Gen_Wrap_250(object P0, FrameTimeSample P1)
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

		public PerformanceBottleneck __Gen_Wrap_251(FrameTimeSample P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (PerformanceBottleneck)call.GetInt32();
		}

		public void __Gen_Wrap_252(object P0, DebugAction P1, object P2)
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
		}

		public void __Gen_Wrap_253(object P0, int P1, float P2)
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

		public void __Gen_Wrap_254(object P0, object P1, float P2)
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

		public float __Gen_Wrap_255(object P0, DebugAction P1)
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

		public ReadOnlyCollection<DebugUI.Panel> __Gen_Wrap_256(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ReadOnlyCollection<DebugUI.Panel>>();
		}

		public bool __Gen_Wrap_257(object P0, bool P1, object P2)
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
			return call.GetBoolean();
		}

		public DebugUIHandlerWidget __Gen_Wrap_258(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugUIHandlerWidget>();
		}

		public DebugUI.Widget __Gen_Wrap_259(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugUI.Widget>();
		}

		public bool __Gen_Wrap_260(DebugUIHandlerValue P0)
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

		public bool __Gen_Wrap_261(DebugUI.ValueTuple P0)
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

		public DebugUI.IContainer __Gen_Wrap_262(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugUI.IContainer>();
		}

		public void __Gen_Wrap_263(object P0, object P1, int? P2)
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

		public int __Gen_Wrap_264(DebugUI.Widget P0)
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

		public int? __Gen_Wrap_265(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<int?>();
		}

		public bool __Gen_Wrap_266(DebugUI.Panel P0)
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

		public DebugUI.Widget[] __Gen_Wrap_267(object P0, DebugUI.Flags P1, object P2)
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
			return call.GetAsType<DebugUI.Widget[]>();
		}

		public DebugUI.Widget[] __Gen_Wrap_268(object P0, DebugUI.Flags P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DebugUI.Widget[]>();
		}

		public DebugUI.Widget __Gen_Wrap_269(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DebugUI.Widget>();
		}

		public IEnumerator __Gen_Wrap_270(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<IEnumerator>();
		}

		public DebugShapes __Gen_Wrap_271()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<DebugShapes>();
		}

		public void __Gen_Wrap_272(object P0, ref Mesh P1, float P2, uint P3, uint P4)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushSingle(P2);
			call.PushUInt32(P3);
			call.PushUInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<Mesh>();
		}

		public void __Gen_Wrap_273(object P0, ref Mesh P1, float P2, float P3, float P4)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushSingle(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<Mesh>();
		}

		public void __Gen_Wrap_274(object P0, ref Mesh P1, float P2, float P3, float P4, int P5)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushSingle(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P1 = call.GetAsType<Mesh>();
		}

		public Mesh __Gen_Wrap_275(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Mesh>();
		}

		public object __Gen_Wrap_276(object P0)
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

		public object __Gen_Wrap_277(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<object>();
		}

		public bool __Gen_Wrap_278(object P0, int P1)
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

		public uint __Gen_Wrap_279(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetUInt32();
		}

		public int[] __Gen_Wrap_280(object P0)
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

		public string __Gen_Wrap_281(GUIContent P0)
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

		public Type __Gen_Wrap_282(object P0)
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

		public Color __Gen_Wrap_283(object P0, Color P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Color>();
		}

		public IEnumerator __Gen_Wrap_284()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<IEnumerator>();
		}

		public MousePositionDebug __Gen_Wrap_285()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<MousePositionDebug>();
		}

		public Vector2 __Gen_Wrap_286(object P0, float P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<Vector2>();
		}

		public Vector2 __Gen_Wrap_287(object P0, float P1)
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

		public void __Gen_Wrap_288(ref ProfilingSample P0, bool P1)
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
			P0 = call.GetAsType<ProfilingSample>();
		}

		public void __Gen_Wrap_289(ref ProfilingSample P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ProfilingSample>();
		}

		public int __Gen_Wrap_290(object P0, ShaderDebugPrintManager.DebugValueType P1)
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

		public ShaderDebugPrintManager __Gen_Wrap_291()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ShaderDebugPrintManager>();
		}

		public void __Gen_Wrap_292(object P0, object P1, ShaderDebugPrintInput P2)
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

		public void __Gen_Wrap_293(object P0, AsyncGPUReadbackRequest P1)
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

		public string __Gen_Wrap_294(ref ShaderDebugPrintInput P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ShaderDebugPrintInput>();
			return call.GetAsType<string>(1);
		}

		public ShaderDebugPrintInput __Gen_Wrap_295()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ShaderDebugPrintInput>();
		}

		public string __Gen_Wrap_296(object P0, object P1, object P2)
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

		public bool __Gen_Wrap_297(object P0, out string P1)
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
			P1 = call.GetAsType<string>();
			return call.GetBoolean(1);
		}

		public ProbeReferenceVolume __Gen_Wrap_298()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ProbeReferenceVolume>();
		}

		public int __Gen_Wrap_299(object P0, ProbeVolumeTextureMemoryBudget P1)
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

		public int __Gen_Wrap_300(int P0)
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

		public void __Gen_Wrap_301(object P0, ProbeBrickIndex.Brick P1, object P2)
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

		public void __Gen_Wrap_302(object P0, Vector3Int P1, int P2, out Vector3Int P3, out Vector3Int P4, ProbeBrickIndex.CellIndexUpdateInfo P5)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P3 = call.GetAsType<Vector3Int>();
			P4 = call.GetAsType<Vector3Int>(1);
		}

		public void __Gen_Wrap_303(object P0, Vector3Int P1, Vector3Int P2, int P3, ProbeBrickIndex.CellIndexUpdateInfo P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_304(object P0, Vector3Int P1, ProbeBrickIndex.CellIndexUpdateInfo P2)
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

		public void __Gen_Wrap_305(object P0, ref ProbeReferenceVolume.RuntimeResources P1)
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
			P1 = call.GetAsType<ProbeReferenceVolume.RuntimeResources>();
		}

		public int __Gen_Wrap_306(object P0, int P1, int P2)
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
			return call.GetInt32();
		}

		public bool __Gen_Wrap_307(object P0, int P1, ref ProbeBrickIndex.CellIndexUpdateInfo P2, bool P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<ProbeBrickIndex.CellIndexUpdateInfo>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_308(ref ProbeBrickPool.BrickChunkAlloc P0, int P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<ProbeBrickPool.BrickChunkAlloc>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_309(ProbeBrickIndex.VoxelMeta P0)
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

		public void __Gen_Wrap_310(object P0, Vector3Int P1, object P2, object P3, ProbeBrickIndex.CellIndexUpdateInfo P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_311(object P0, object P1, NativeArray<ProbeBrickIndex.Brick> P2, object P3, int P4, int P5, int P6, ProbeBrickIndex.CellIndexUpdateInfo P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public bool __Gen_Wrap_312(ref ProbeBrickIndex.Brick P0, ProbeBrickIndex.Brick P1)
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
			P0 = call.GetAsType<ProbeBrickIndex.Brick>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_313(ref ProbeBrickPool.DataLocation P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ProbeBrickPool.DataLocation>();
		}

		public Vector3Int __Gen_Wrap_314(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector3Int>();
		}

		public Texture __Gen_Wrap_315(int P0, int P1, int P2, GraphicsFormat P3, object P4, bool P5, ref int P6)
		{
			Call call = Call.Begin();
			call.PushInt32(P6);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P6 = call.GetInt32();
			return call.GetAsType<Texture>(1);
		}

		public ProbeBrickPool.DataLocation __Gen_Wrap_316(int P0, bool P1, ProbeVolumeSHBands P2, object P3, bool P4, bool P5, out int P6)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushBoolean(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			call.PushBoolean(P5);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P6 = call.GetInt32();
			return call.GetAsType<ProbeBrickPool.DataLocation>(1);
		}

		public Vector3Int __Gen_Wrap_317(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector3Int>();
		}

		public bool __Gen_Wrap_318(object P0, int P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_319(object P0, ProbeBrickPool.DataLocation P1, object P2, object P3, int P4, ProbeVolumeSHBands P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_320(object P0, ProbeBrickPool.DataLocation P1, object P2, object P3, int P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_321(object P0, ProbeVolumeTextureMemoryBudget P1, out int P2, out int P3, out int P4)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P2 = call.GetInt32();
			P3 = call.GetInt32(1);
			P4 = call.GetInt32(2);
		}

		public void __Gen_Wrap_322([In] ref ProbeVolumeSystemParameters P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
		}

		public void __Gen_Wrap_323(object P0, ProbeBrickPool.DataLocation P1, object P2, object P3, int P4, ProbeVolumeSHBands P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_324(object P0, object P1, float P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public bool __Gen_Wrap_325(object P0, int P1, object P2)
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

		public int __Gen_Wrap_326(object P0, Vector3Int P1)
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

		public void __Gen_Wrap_327(ref ProbeCellIndices.IndexMetaData P0, out uint[] P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<ProbeCellIndices.IndexMetaData>();
			P1 = call.GetAsType<uint[]>(1);
		}

		public void __Gen_Wrap_328(object P0, int P1, ProbeBrickIndex.CellIndexUpdateInfo P2)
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

		public Bounds __Gen_Wrap_329(object P0)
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

		public void __Gen_Wrap_330(object P0, Bounds P1)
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

		public ProbeVolumeSHBands __Gen_Wrap_331(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ProbeVolumeSHBands)call.GetInt32();
		}

		public void __Gen_Wrap_332(ref ProbeVolumeAsset.CellCounts P0, ProbeVolumeAsset.CellCounts P1)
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
			P0 = call.GetAsType<ProbeVolumeAsset.CellCounts>();
		}

		public bool __Gen_Wrap_333(object P0, object P1, object P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_334(object P0, object P1, object P2)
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

		public ProbeVolumeTextureMemoryBudget __Gen_Wrap_335(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ProbeVolumeTextureMemoryBudget)call.GetInt32();
		}

		public void __Gen_Wrap_336(object P0, ProbeVolumeSystemParameters P1)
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

		public void __Gen_Wrap_337(object P0, [In] ref ProbeVolumeSystemParameters P1)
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
		}

		public void __Gen_Wrap_338(object P0, ProbeVolumeTextureMemoryBudget P1, ProbeVolumeBlendingTextureMemoryBudget P2, ProbeVolumeSHBands P3)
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

		public void __Gen_Wrap_339(object P0, ProbeVolumeSHBands P1)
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

		public float __Gen_Wrap_340(object P0, int P1)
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

		public int __Gen_Wrap_341(object P0, Vector3Int P1, int P2, out Vector3Int P3, out Vector3Int P4)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P3 = call.GetAsType<Vector3Int>();
			P4 = call.GetAsType<Vector3Int>(1);
			return call.GetInt32(2);
		}

		public bool __Gen_Wrap_342(object P0, object P1, out ProbeBrickIndex.CellIndexUpdateInfo P2, bool P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<ProbeBrickIndex.CellIndexUpdateInfo>();
			return call.GetBoolean(1);
		}

		public List<ProbeBrickPool.BrickChunkAlloc> __Gen_Wrap_343(object P0, int P1, int P2, ProbeBrickPool.DataLocation P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<List<ProbeBrickPool.BrickChunkAlloc>>();
		}

		public void __Gen_Wrap_344(object P0, object P1, ProbeReferenceVolume.Cell.PerScenarioData P2, NativeArray<byte> P3, int P4, int P5)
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
			call.PushInt32(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public bool __Gen_Wrap_345(object P0, object P1, ProbeBrickIndex.CellIndexUpdateInfo P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_346(object P0, object P1, bool P2)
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

		public void __Gen_Wrap_347(object P0, Vector3 P1, Quaternion P2, float P3)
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

		public void __Gen_Wrap_348(object P0, float P1, int P2)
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

		public ProbeReferenceVolume.RuntimeResources __Gen_Wrap_349(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ProbeReferenceVolume.RuntimeResources>();
		}

		public ProbeReferenceVolume.RefVolTransform __Gen_Wrap_350(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ProbeReferenceVolume.RefVolTransform>();
		}

		public int __Gen_Wrap_351(object P0, float P1)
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

		public void __Gen_Wrap_352(object P0, object P1, ProbeReferenceVolume.Cell.PerScenarioData P2, NativeArray<byte> P3, int P4)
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
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_353(object P0, object P1, ProbeVolumeShadingParameters P2)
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

		public bool __Gen_Wrap_354(object P0, Vector3 P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public ProbeReferenceVolume.CellInstancedDebugProbes __Gen_Wrap_355(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ProbeReferenceVolume.CellInstancedDebugProbes>();
		}

		public void __Gen_Wrap_356(object P0, Vector3 P1, object P2)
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

		public bool __Gen_Wrap_357(object P0, object P1, ref int P2, ref int P3, object P4)
		{
			Call call = Call.Begin();
			call.PushInt32(P2);
			call.PushInt32(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P2 = call.GetInt32();
			P3 = call.GetInt32(1);
			return call.GetBoolean(2);
		}

		public ProbeReferenceVolume.Cell.PerScenarioData __Gen_Wrap_358(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ProbeReferenceVolume.Cell.PerScenarioData>();
		}

		public Bounds __Gen_Wrap_359(ref ProbeReferenceVolume.Volume P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ProbeReferenceVolume.Volume>();
			return call.GetAsType<Bounds>(1);
		}

		public void __Gen_Wrap_360(ref ProbeReferenceVolume.Volume P0, out Vector3 P1, out Vector3 P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 3);
			P0 = call.GetAsType<ProbeReferenceVolume.Volume>();
			P1 = call.GetAsType<Vector3>(1);
			P2 = call.GetAsType<Vector3>(2);
		}

		public void __Gen_Wrap_361(ref ProbeReferenceVolume.Volume P0, Matrix4x4 P1)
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
			P0 = call.GetAsType<ProbeReferenceVolume.Volume>();
		}

		public string __Gen_Wrap_362(ref ProbeReferenceVolume.Volume P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ProbeReferenceVolume.Volume>();
			return call.GetAsType<string>(1);
		}

		public bool __Gen_Wrap_363(ref ProbeReferenceVolume.Volume P0, ProbeReferenceVolume.Volume P1)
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
			P0 = call.GetAsType<ProbeReferenceVolume.Volume>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_364(ref ProbeDilationSettings P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ProbeDilationSettings>();
		}

		public void __Gen_Wrap_365(ref ProbeDilationSettings P0, ProbeVolumeBakingProcessSettings.SettingsVersion P1, ProbeVolumeBakingProcessSettings.SettingsVersion P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<ProbeDilationSettings>();
		}

		public void __Gen_Wrap_366(ref VirtualOffsetSettings P0, ProbeVolumeBakingProcessSettings.SettingsVersion P1, ProbeVolumeBakingProcessSettings.SettingsVersion P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<VirtualOffsetSettings>();
		}

		public void __Gen_Wrap_367(ref VirtualOffsetSettings P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<VirtualOffsetSettings>();
		}

		public void __Gen_Wrap_368(ref ProbeVolumeBakingProcessSettings P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ProbeVolumeBakingProcessSettings>();
		}

		public ProbeVolumeBakingProcessSettings __Gen_Wrap_369()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ProbeVolumeBakingProcessSettings>();
		}

		public string __Gen_Wrap_370(Scene P0)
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

		public ProbeVolumeSceneData.BakingSet __Gen_Wrap_371(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ProbeVolumeSceneData.BakingSet>();
		}

		public SphericalHarmonicsL1 __Gen_Wrap_372(SphericalHarmonicsL1 P0, SphericalHarmonicsL1 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<SphericalHarmonicsL1>();
		}

		public SphericalHarmonicsL1 __Gen_Wrap_373(SphericalHarmonicsL1 P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<SphericalHarmonicsL1>();
		}

		public bool __Gen_Wrap_374(SphericalHarmonicsL1 P0, SphericalHarmonicsL1 P1)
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

		public bool __Gen_Wrap_375(ref SphericalHarmonicsL1 P0, object P1)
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
			P0 = call.GetAsType<SphericalHarmonicsL1>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_376(ref SphericalHarmonicsL1 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<SphericalHarmonicsL1>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_377(SphericalHarmonicsL2 P0, out Vector3 P1, out Vector3 P2, out Vector3 P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P1 = call.GetAsType<Vector3>();
			P2 = call.GetAsType<Vector3>(1);
			P3 = call.GetAsType<Vector3>(2);
		}

		public void __Gen_Wrap_378(SphericalHarmonicsL2 P0, out Vector3 P1, out Vector3 P2, out Vector3 P3, out Vector3 P4, out Vector3 P5)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 5);
			P1 = call.GetAsType<Vector3>();
			P2 = call.GetAsType<Vector3>(1);
			P3 = call.GetAsType<Vector3>(2);
			P4 = call.GetAsType<Vector3>(3);
			P5 = call.GetAsType<Vector3>(4);
		}

		public void __Gen_Wrap_379(ref SphericalHarmonicsL2 P0, Vector3 P1)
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
			P0 = call.GetAsType<SphericalHarmonicsL2>();
		}

		public void __Gen_Wrap_380(ref SphericalHarmonicsL2 P0, Vector3 P1, Vector3 P2, Vector3 P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P0 = call.GetAsType<SphericalHarmonicsL2>();
		}

		public void __Gen_Wrap_381(ref SphericalHarmonicsL2 P0, int P1, Vector3 P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<SphericalHarmonicsL2>();
		}

		public Vector3 __Gen_Wrap_382(SphericalHarmonicsL2 P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector3>();
		}

		public LensFlareCommonSRP __Gen_Wrap_383()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<LensFlareCommonSRP>();
		}

		public List<LensFlareCommonSRP.LensFlareCompInfo> __Gen_Wrap_384(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<LensFlareCommonSRP.LensFlareCompInfo>>();
		}

		public bool __Gen_Wrap_385(LensFlareCommonSRP.LensFlareCompInfo P0)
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

		public float __Gen_Wrap_386(Vector3 P0, Vector3 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_387(Vector3 P0, Vector3 P1, float P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetSingle();
		}

		public float __Gen_Wrap_388(Vector3 P0, Vector3 P1, float P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushSingle(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetSingle();
		}

		public Vector4 __Gen_Wrap_389(Vector2 P0, Vector2 P1, Vector2 P2, Vector2 P3, float P4, float P5, float P6, Vector2 P7, bool P8)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushSingle(P4);
			call.PushSingle(P5);
			call.PushSingle(P6);
			call.PushValueType(P7);
			call.PushBoolean(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9);
			return call.GetAsType<Vector4>();
		}

		public Vector2 __Gen_Wrap_390(Vector2 P0, float P1, float P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Vector2>();
		}

		public Vector3 __Gen_Wrap_391(bool P0, Matrix4x4 P1, Vector3 P2, Vector3 P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Vector3>();
		}

		public Vector3 __Gen_Wrap_392(object P0, Vector3 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector3>();
		}

		public Vector3 __Gen_Wrap_393(object P0, bool P1, bool P2, Matrix4x4 P3, Vector3 P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<Vector3>();
		}

		public LensFlareDataSRP __Gen_Wrap_394(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LensFlareDataSRP>();
		}

		public void __Gen_Wrap_395(object P0, bool P1, bool P2, bool P3, int P4, int P5, object P6, object P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			call.PushObject(P6);
			call.PushObject(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public Vector2 __Gen_Wrap_396(float P0, float P1, float P2)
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
			return call.GetAsType<Vector2>();
		}

		public Vector2 __Gen_Wrap_397(float P0, float P1, float P2, float P3)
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
			return call.GetAsType<Vector2>();
		}

		public Vector2 __Gen_Wrap_398(Vector2 P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector2>();
		}

		public Vector2 __Gen_Wrap_399(Vector2 P0, float P1, float P2, float P3, float P4, float P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushSingle(P4);
			call.PushSingle(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<Vector2>();
		}

		public float __Gen_Wrap_400(object P0, object P1)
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

		public void __Gen_Wrap_401(object P0, object P1, float P2, float P3, bool P4, float P5, float P6, bool P7, Vector3 P8, Matrix4x4 P9, object P10, bool P11, bool P12, object P13, object P14, int P15, int P16, int P17, int P18, int P19, int P20, int P21, int P22, int P23, int P24, int P25)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushBoolean(P4);
			call.PushSingle(P5);
			call.PushSingle(P6);
			call.PushBoolean(P7);
			call.PushValueType(P8);
			call.PushValueType(P9);
			call.PushObject(P10);
			call.PushBoolean(P11);
			call.PushBoolean(P12);
			call.PushObject(P13);
			call.PushObject(P14);
			call.PushInt32(P15);
			call.PushInt32(P16);
			call.PushInt32(P17);
			call.PushInt32(P18);
			call.PushInt32(P19);
			call.PushInt32(P20);
			call.PushInt32(P21);
			call.PushInt32(P22);
			call.PushInt32(P23);
			call.PushInt32(P24);
			call.PushInt32(P25);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 27 : 26);
		}

		public void __Gen_Wrap_402(object P0, object P1, float P2, float P3, bool P4, float P5, float P6, bool P7, Vector3 P8, Matrix4x4 P9, object P10, bool P11, bool P12, object P13, object P14, RenderTargetIdentifier P15, object P16, int P17, int P18, int P19, int P20, int P21, int P22, int P23, int P24, int P25, int P26, int P27, int P28, bool P29)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			call.PushBoolean(P4);
			call.PushSingle(P5);
			call.PushSingle(P6);
			call.PushBoolean(P7);
			call.PushValueType(P8);
			call.PushValueType(P9);
			call.PushObject(P10);
			call.PushBoolean(P11);
			call.PushBoolean(P12);
			call.PushObject(P13);
			call.PushObject(P14);
			call.PushValueType(P15);
			call.PushObject(P16);
			call.PushInt32(P17);
			call.PushInt32(P18);
			call.PushInt32(P19);
			call.PushInt32(P20);
			call.PushInt32(P21);
			call.PushInt32(P22);
			call.PushInt32(P23);
			call.PushInt32(P24);
			call.PushInt32(P25);
			call.PushInt32(P26);
			call.PushInt32(P27);
			call.PushInt32(P28);
			call.PushBoolean(P29);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 31 : 30);
		}

		public RTHandle __Gen_Wrap_403(object P0, int P1, int P2)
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
			return call.GetAsType<RTHandle>();
		}

		public void __Gen_Wrap_404(object P0, object P1, RTHandleSystem.ResizeMode P2)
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
		}

		public void __Gen_Wrap_405(object P0, int P1, object P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_406(object P0, int P1, int P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public Vector2 __Gen_Wrap_407(object P0, [In] ref Vector2Int P1)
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
			return call.GetAsType<Vector2>(1);
		}

		public Vector2 __Gen_Wrap_408(object P0, int P1, int P2)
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
			return call.GetAsType<Vector2>();
		}

		public void __Gen_Wrap_409(object P0, object P1, ref int P2, ref int P3)
		{
			Call call = Call.Begin();
			call.PushInt32(P2);
			call.PushInt32(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetInt32();
			P3 = call.GetInt32(1);
		}

		public Vector2 __Gen_Wrap_410(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector2>();
		}

		public Vector4 __Gen_Wrap_411([In] ref Vector2 P0, [In] ref Vector2 P1, [In] ref Vector4 P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 3);
			return call.GetAsType<Vector4>(3);
		}

		public Vector4 __Gen_Wrap_412(object P0, object P1, [In] ref Vector4 P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			return call.GetAsType<Vector4>(1);
		}

		public Material __Gen_Wrap_413(TextureDimension P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Material>();
		}

		public void __Gen_Wrap_414(object P0, object P1, Vector2 P2, Vector4 P3, Vector4 P4, int P5, bool P6, int P7)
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
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushBoolean(P6);
			call.PushInt32(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public void __Gen_Wrap_415(object P0, object P1, Vector4 P2, object P3, Vector4 P4, bool P5, PowerOfTwoTextureAtlas.BlitType P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushValueType(P4);
			call.PushBoolean(P5);
			call.PushInt32((int)P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_416(object P0, object P1, Vector4 P2, object P3, Vector4 P4, bool P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushValueType(P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public AtlasAllocator.AtlasNode __Gen_Wrap_417(object P0, ref ObjectPool<AtlasAllocator.AtlasNode> P1, int P2, int P3, bool P4)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<ObjectPool<AtlasAllocator.AtlasNode>>();
			return call.GetAsType<AtlasAllocator.AtlasNode>(1);
		}

		public bool __Gen_Wrap_418(object P0, ref Vector4 P1, int P2, int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P1 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_419(object P0, int P1, int P2, int P3, ref Vector4 P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_420(object P0, object P1, Vector4 P2, Vector4 P3, int P4, bool P5)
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
			call.PushInt32(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_421(object P0, object P1, Vector4 P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_422(object P0, object P1, Vector4 P2, Vector4 P3, int P4)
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
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_423(object P0, object P1, Vector4 P2, object P3, Vector4 P4, bool P5, Texture2DAtlas.BlitType P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushValueType(P4);
			call.PushBoolean(P5);
			call.PushInt32((int)P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_424(object P0, object P1, Vector4 P2, object P3, bool P4, int P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public bool __Gen_Wrap_425(object P0, object P1, ref Vector4 P2, object P3, int P4, int P5, int P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushObject(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P2 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public Vector2Int __Gen_Wrap_426(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector2Int>();
		}

		public bool __Gen_Wrap_427(object P0, out Vector4 P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_428(object P0, int P1, int P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_429(object P0, object P1, int P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public int __Gen_Wrap_430(object P0, object P1, object P2)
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

		public bool __Gen_Wrap_431(object P0, object P1, object P2, int P3, int P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_432(object P0, ref ObjectPool<AtlasAllocator.AtlasNode> P1)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<ObjectPool<AtlasAllocator.AtlasNode>>();
		}

		public int __Gen_Wrap_433((int, Vector2Int) P0, (int, Vector2Int) P1)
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

		public long __Gen_Wrap_434(int P0, int P1, bool P2, GraphicsFormat P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetInt64();
		}

		public int __Gen_Wrap_435(int P0, bool P1, GraphicsFormat P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushBoolean(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public RTHandle __Gen_Wrap_436(object P0, RenderTargetIdentifier P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_437(RenderTargetIdentifier P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RTHandle>();
		}

		public void __Gen_Wrap_438(RenderTargetIdentifier P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_439(ref RTHandle P0, RenderTargetIdentifier P1)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<RTHandle>();
		}

		public void __Gen_Wrap_440(object P0, [In] ref RTHandleProperties P1)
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
		}

		public void __Gen_Wrap_441(object P0, object P1, float P2, FastMemoryFlags P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushSingle(P2);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public RTHandleProperties __Gen_Wrap_442()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<RTHandleProperties>();
		}

		public RTHandle __Gen_Wrap_443(int P0, int P1, TextureWrapMode P2, TextureWrapMode P3, TextureWrapMode P4, int P5, DepthBits P6, GraphicsFormat P7, FilterMode P8, TextureDimension P9, bool P10, bool P11, bool P12, bool P13, int P14, float P15, MSAASamples P16, bool P17, bool P18, RenderTextureMemoryless P19, VRTextureUsage P20, object P21)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushInt32(P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushInt32((int)P8);
			call.PushInt32((int)P9);
			call.PushBoolean(P10);
			call.PushBoolean(P11);
			call.PushBoolean(P12);
			call.PushBoolean(P13);
			call.PushInt32(P14);
			call.PushSingle(P15);
			call.PushInt32((int)P16);
			call.PushBoolean(P17);
			call.PushBoolean(P18);
			call.PushInt32((int)P19);
			call.PushInt32((int)P20);
			call.PushObject(P21);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 23 : 22);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_444([In] ref RenderTextureDescriptor P0, FilterMode P1, TextureWrapMode P2, bool P3, int P4, float P5, object P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushBoolean(P3);
			call.PushInt32(P4);
			call.PushSingle(P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			return call.GetAsType<RTHandle>(1);
		}

		public RTHandle __Gen_Wrap_445(Vector2 P0, [In] ref RenderTextureDescriptor P1, FilterMode P2, TextureWrapMode P3, bool P4, int P5, float P6, object P7)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushBoolean(P4);
			call.PushInt32(P5);
			call.PushSingle(P6);
			call.PushObject(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 1);
			return call.GetAsType<RTHandle>(1);
		}

		public RTHandle __Gen_Wrap_446(object P0, [In] ref RenderTextureDescriptor P1, FilterMode P2, TextureWrapMode P3, bool P4, int P5, float P6, object P7)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushBoolean(P4);
			call.PushInt32(P5);
			call.PushSingle(P6);
			call.PushObject(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 1);
			return call.GetAsType<RTHandle>(1);
		}

		public RTHandle __Gen_Wrap_447(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RTHandle>();
		}

		public RTHandle __Gen_Wrap_448(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RTHandle>();
		}

		public void __Gen_Wrap_449(int P0, int P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_450(int P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public Vector2 __Gen_Wrap_451(int P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector2>();
		}

		public bool __Gen_Wrap_452(object P0, object P1, int P2, int P3, ref Vector4 P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_453(object P0, out Vector4 P1, object P2, object P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P1 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_454(object P0, out Vector4 P1, object P2)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_455(object P0, object P1, object P2, bool P3)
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
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_456(object P0, object P1, ref Vector4 P2, object P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_457(object P0, object P1, object P2, object P3, ref Vector4 P4, Vector4 P5, bool P6, bool P7)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushRef(0);
			call.PushValueType(P5);
			call.PushBoolean(P6);
			call.PushBoolean(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 1);
			P4 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_458(object P0, object P1, object P2, ref Vector4 P3, bool P4, bool P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushRef(0);
			call.PushBoolean(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P3 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_459(object P0, out bool P1, ref Vector4 P2, int P3, int P4, int P5)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P1 = call.GetBoolean();
			P2 = call.GetAsType<Vector4>(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_460(ref AtlasAllocatorDynamic.AtlasNode P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<AtlasAllocatorDynamic.AtlasNode>();
			return call.GetBoolean(1);
		}

		public short __Gen_Wrap_461(object P0, short P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt16(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt16();
		}

		public void __Gen_Wrap_462(ref AtlasAllocatorDynamic.AtlasNode P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<AtlasAllocatorDynamic.AtlasNode>();
		}

		public short __Gen_Wrap_463(ref AtlasAllocatorDynamic.AtlasNode P0, object P1, int P2, int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P0 = call.GetAsType<AtlasAllocatorDynamic.AtlasNode>();
			return call.GetInt16(1);
		}

		public bool __Gen_Wrap_464(object P0, out Vector4 P1, int P2, int P3, int P4)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_465(object P0, short P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt16(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_466(ref AtlasAllocatorDynamic.AtlasNode P0, object P1)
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
			P0 = call.GetAsType<AtlasAllocatorDynamic.AtlasNode>();
		}

		public bool __Gen_Wrap_467(ref AtlasAllocatorDynamic.AtlasNode P0, object P1)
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
			P0 = call.GetAsType<AtlasAllocatorDynamic.AtlasNode>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_468(object P0, ref string P1, short P2, int P3, int P4)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushInt16(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<string>();
		}

		public string __Gen_Wrap_469(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<string>();
		}

		public bool __Gen_Wrap_470(object P0, object P1, out Vector4 P2, object P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<Vector4>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_471(object P0, out bool P1, out Vector4 P2, int P3, int P4, int P5)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P1 = call.GetBoolean();
			P2 = call.GetAsType<Vector4>(1);
			return call.GetBoolean(2);
		}

		public Texture __Gen_Wrap_472(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Texture>();
		}

		public Texture2DArray __Gen_Wrap_473(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Texture2DArray>();
		}

		public Texture3D __Gen_Wrap_474(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Texture3D>();
		}

		public void __Gen_Wrap_475(ref TransformAccessArray P0, int P1)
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
			P0 = call.GetAsType<TransformAccessArray>();
		}

		public Vector4 __Gen_Wrap_476(SphericalHarmonicsL2 P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector4>();
		}

		public Vector4 __Gen_Wrap_477(SphericalHarmonicsL2 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector4>();
		}

		public bool __Gen_Wrap_478(ref SHCoefficients P0, SHCoefficients P1)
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
			P0 = call.GetAsType<SHCoefficients>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_479(ref SHCoefficients P0, object P1)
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
			P0 = call.GetAsType<SHCoefficients>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_480(ref SHCoefficients P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<SHCoefficients>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_481(SHCoefficients P0, SHCoefficients P1)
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

		public BatchRendererGroupGlobals __Gen_Wrap_482()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<BatchRendererGroupGlobals>();
		}

		public bool __Gen_Wrap_483(ref BatchRendererGroupGlobals P0, BatchRendererGroupGlobals P1)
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
			P0 = call.GetAsType<BatchRendererGroupGlobals>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_484(ref BatchRendererGroupGlobals P0, object P1)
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
			P0 = call.GetAsType<BatchRendererGroupGlobals>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_485(ref BatchRendererGroupGlobals P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BatchRendererGroupGlobals>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_486(BatchRendererGroupGlobals P0, BatchRendererGroupGlobals P1)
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

		public uint __Gen_Wrap_487(ref BitArray8 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray8>();
			return call.GetUInt32(1);
		}

		public bool __Gen_Wrap_488(ref BitArray8 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray8>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_489(ref BitArray8 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray8>();
			return call.GetAsType<string>(1);
		}

		public bool __Gen_Wrap_490(uint P0, byte P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushByte(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_491(ref BitArray8 P0, uint P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitArray8>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_492(uint P0, ref byte P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushByte(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushRef(0);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetByte();
		}

		public void __Gen_Wrap_493(ref BitArray8 P0, uint P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<BitArray8>();
		}

		public BitArray8 __Gen_Wrap_494(BitArray8 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<BitArray8>();
		}

		public BitArray8 __Gen_Wrap_495(BitArray8 P0, BitArray8 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BitArray8>();
		}

		public IBitArray __Gen_Wrap_496(ref BitArray8 P0, object P1)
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
			P0 = call.GetAsType<BitArray8>();
			return call.GetAsType<IBitArray>(1);
		}

		public IBitArray __Gen_Wrap_497(ref BitArray8 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray8>();
			return call.GetAsType<IBitArray>(1);
		}

		public bool __Gen_Wrap_498(BitArray8 P0, BitArray8 P1)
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

		public bool __Gen_Wrap_499(ref BitArray8 P0, object P1)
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
			P0 = call.GetAsType<BitArray8>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_500(ref BitArray8 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray8>();
			return call.GetInt32(1);
		}

		public uint __Gen_Wrap_501(ref BitArray16 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray16>();
			return call.GetUInt32(1);
		}

		public bool __Gen_Wrap_502(ref BitArray16 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray16>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_503(ref BitArray16 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray16>();
			return call.GetAsType<string>(1);
		}

		public bool __Gen_Wrap_504(uint P0, ushort P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushUInt16(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_505(ref BitArray16 P0, uint P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitArray16>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_506(uint P0, ref ushort P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushUInt16(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushRef(0);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetUInt16();
		}

		public void __Gen_Wrap_507(ref BitArray16 P0, uint P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<BitArray16>();
		}

		public BitArray16 __Gen_Wrap_508(BitArray16 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<BitArray16>();
		}

		public BitArray16 __Gen_Wrap_509(BitArray16 P0, BitArray16 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BitArray16>();
		}

		public IBitArray __Gen_Wrap_510(ref BitArray16 P0, object P1)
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
			P0 = call.GetAsType<BitArray16>();
			return call.GetAsType<IBitArray>(1);
		}

		public IBitArray __Gen_Wrap_511(ref BitArray16 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray16>();
			return call.GetAsType<IBitArray>(1);
		}

		public bool __Gen_Wrap_512(BitArray16 P0, BitArray16 P1)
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

		public bool __Gen_Wrap_513(ref BitArray16 P0, object P1)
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
			P0 = call.GetAsType<BitArray16>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_514(ref BitArray16 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray16>();
			return call.GetInt32(1);
		}

		public uint __Gen_Wrap_515(ref BitArray32 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray32>();
			return call.GetUInt32(1);
		}

		public bool __Gen_Wrap_516(ref BitArray32 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray32>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_517(ref BitArray32 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray32>();
			return call.GetAsType<string>(1);
		}

		public bool __Gen_Wrap_518(uint P0, uint P1)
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

		public bool __Gen_Wrap_519(ref BitArray32 P0, uint P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitArray32>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_520(uint P0, ref uint P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushUInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushRef(0);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetUInt32();
		}

		public void __Gen_Wrap_521(ref BitArray32 P0, uint P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<BitArray32>();
		}

		public BitArray32 __Gen_Wrap_522(BitArray32 P0, BitArray32 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BitArray32>();
		}

		public IBitArray __Gen_Wrap_523(ref BitArray32 P0, object P1)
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
			P0 = call.GetAsType<BitArray32>();
			return call.GetAsType<IBitArray>(1);
		}

		public BitArray32 __Gen_Wrap_524(BitArray32 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<BitArray32>();
		}

		public IBitArray __Gen_Wrap_525(ref BitArray32 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray32>();
			return call.GetAsType<IBitArray>(1);
		}

		public bool __Gen_Wrap_526(BitArray32 P0, BitArray32 P1)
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

		public bool __Gen_Wrap_527(ref BitArray32 P0, object P1)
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
			P0 = call.GetAsType<BitArray32>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_528(ref BitArray32 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray32>();
			return call.GetInt32(1);
		}

		public uint __Gen_Wrap_529(ref BitArray64 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray64>();
			return call.GetUInt32(1);
		}

		public bool __Gen_Wrap_530(ref BitArray64 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray64>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_531(ref BitArray64 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray64>();
			return call.GetAsType<string>(1);
		}

		public bool __Gen_Wrap_532(uint P0, ulong P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushUInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_533(ref BitArray64 P0, uint P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitArray64>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_534(uint P0, ref ulong P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushUInt64(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushRef(0);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetUInt64();
		}

		public void __Gen_Wrap_535(ref BitArray64 P0, uint P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<BitArray64>();
		}

		public BitArray64 __Gen_Wrap_536(BitArray64 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<BitArray64>();
		}

		public BitArray64 __Gen_Wrap_537(BitArray64 P0, BitArray64 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BitArray64>();
		}

		public IBitArray __Gen_Wrap_538(ref BitArray64 P0, object P1)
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
			P0 = call.GetAsType<BitArray64>();
			return call.GetAsType<IBitArray>(1);
		}

		public IBitArray __Gen_Wrap_539(ref BitArray64 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray64>();
			return call.GetAsType<IBitArray>(1);
		}

		public bool __Gen_Wrap_540(BitArray64 P0, BitArray64 P1)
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

		public bool __Gen_Wrap_541(ref BitArray64 P0, object P1)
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
			P0 = call.GetAsType<BitArray64>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_542(ref BitArray64 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray64>();
			return call.GetInt32(1);
		}

		public uint __Gen_Wrap_543(ref BitArray128 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray128>();
			return call.GetUInt32(1);
		}

		public bool __Gen_Wrap_544(ref BitArray128 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray128>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_545(ref BitArray128 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray128>();
			return call.GetAsType<string>(1);
		}

		public bool __Gen_Wrap_546(uint P0, ulong P1, ulong P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushUInt64(P1);
			call.PushUInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_547(ref BitArray128 P0, uint P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitArray128>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_548(uint P0, ref ulong P1, ref ulong P2, bool P3)
		{
			Call call = Call.Begin();
			call.PushUInt64(P1);
			call.PushUInt64(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P1 = call.GetUInt64();
			P2 = call.GetUInt64(1);
		}

		public void __Gen_Wrap_549(ref BitArray128 P0, uint P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<BitArray128>();
		}

		public BitArray128 __Gen_Wrap_550(BitArray128 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<BitArray128>();
		}

		public BitArray128 __Gen_Wrap_551(BitArray128 P0, BitArray128 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BitArray128>();
		}

		public IBitArray __Gen_Wrap_552(ref BitArray128 P0, object P1)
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
			P0 = call.GetAsType<BitArray128>();
			return call.GetAsType<IBitArray>(1);
		}

		public IBitArray __Gen_Wrap_553(ref BitArray128 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray128>();
			return call.GetAsType<IBitArray>(1);
		}

		public bool __Gen_Wrap_554(BitArray128 P0, BitArray128 P1)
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

		public bool __Gen_Wrap_555(ref BitArray128 P0, object P1)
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
			P0 = call.GetAsType<BitArray128>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_556(ref BitArray128 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray128>();
			return call.GetInt32(1);
		}

		public uint __Gen_Wrap_557(ref BitArray256 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray256>();
			return call.GetUInt32(1);
		}

		public bool __Gen_Wrap_558(ref BitArray256 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray256>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_559(ref BitArray256 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray256>();
			return call.GetAsType<string>(1);
		}

		public bool __Gen_Wrap_560(uint P0, ulong P1, ulong P2, ulong P3, ulong P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushUInt64(P1);
			call.PushUInt64(P2);
			call.PushUInt64(P3);
			call.PushUInt64(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_561(ref BitArray256 P0, uint P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P0 = call.GetAsType<BitArray256>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_562(uint P0, ref ulong P1, ref ulong P2, ref ulong P3, ref ulong P4, bool P5)
		{
			Call call = Call.Begin();
			call.PushUInt64(P1);
			call.PushUInt64(P2);
			call.PushUInt64(P3);
			call.PushUInt64(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 4);
			P1 = call.GetUInt64();
			P2 = call.GetUInt64(1);
			P3 = call.GetUInt64(2);
			P4 = call.GetUInt64(3);
		}

		public void __Gen_Wrap_563(ref BitArray256 P0, uint P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushUInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<BitArray256>();
		}

		public BitArray256 __Gen_Wrap_564(BitArray256 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<BitArray256>();
		}

		public BitArray256 __Gen_Wrap_565(BitArray256 P0, BitArray256 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<BitArray256>();
		}

		public IBitArray __Gen_Wrap_566(ref BitArray256 P0, object P1)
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
			P0 = call.GetAsType<BitArray256>();
			return call.GetAsType<IBitArray>(1);
		}

		public IBitArray __Gen_Wrap_567(ref BitArray256 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray256>();
			return call.GetAsType<IBitArray>(1);
		}

		public bool __Gen_Wrap_568(BitArray256 P0, BitArray256 P1)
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

		public bool __Gen_Wrap_569(ref BitArray256 P0, object P1)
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
			P0 = call.GetAsType<BitArray256>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_570(ref BitArray256 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BitArray256>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_571(object P0, object P1, Vector4 P2, object P3, int P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_572(object P0, object P1, Vector4 P2, float P3, bool P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushSingle(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_573(object P0, object P1, object P2, Vector4 P3, float P4, bool P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushValueType(P3);
			call.PushSingle(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_574(object P0, RenderTargetIdentifier P1, Vector4 P2, object P3, int P4)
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
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_575(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, object P3, int P4)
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
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_576(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, RenderBufferLoadAction P3, RenderBufferStoreAction P4, object P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_577(object P0, Vector4 P1, object P2, int P3)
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
		}

		public void __Gen_Wrap_578(object P0, object P1, object P2, float P3, bool P4)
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
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_579(object P0, object P1, object P2, object P3, int P4)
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
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_580(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, int P4, CubemapFace P5, int P6)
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
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_581(object P0, object P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, ClearFlag P4, Color P5, int P6, CubemapFace P7, int P8)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushInt32((int)P7);
			call.PushInt32(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9);
		}

		public void __Gen_Wrap_582(object P0, object P1, object P2, RenderBufferLoadAction P3, RenderBufferStoreAction P4, object P5, int P6)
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
			call.PushInt32((int)P4);
			call.PushObject(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_583(object P0, object P1, object P2, Rect P3, float P4, bool P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushValueType(P3);
			call.PushSingle(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_584(object P0, object P1, Vector2 P2, Vector4 P3, int P4, bool P5, int P6, Vector4? P7)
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
			call.PushInt32(P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> __Gen_Wrap_585(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>>>();
		}

		public Vector3 __Gen_Wrap_586(float P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Vector3>();
		}

		public (Vector4, Vector4, Vector4) __Gen_Wrap_587([In] ref Vector4 P0, [In] ref Vector4 P1, [In] ref Vector4 P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 3);
			return call.GetAsType<(Vector4, Vector4, Vector4)>(3);
		}

		public float __Gen_Wrap_588([In] ref Color P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			return call.GetSingle(1);
		}

		public (Vector4, Vector4) __Gen_Wrap_589([In] ref Vector4 P0, [In] ref Vector4 P1, float P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			return call.GetAsType<(Vector4, Vector4)>(2);
		}

		public float __Gen_Wrap_590(float P0, float P1, float P2)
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

		public uint __Gen_Wrap_591(Color P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetUInt32();
		}

		public Color __Gen_Wrap_592(uint P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Color>();
		}

		public void __Gen_Wrap_593(ref Matrix4x4 P0, Vector3 P1)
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
			P0 = call.GetAsType<Matrix4x4>();
		}

		public Matrix4x4 __Gen_Wrap_594(Matrix4x4 P0, Matrix4x4 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Matrix4x4>();
		}

		public Matrix4x4 __Gen_Wrap_595(Matrix4x4 P0, Matrix4x4 P1, bool P2)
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
			return call.GetAsType<Matrix4x4>();
		}

		public Cubemap __Gen_Wrap_596()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Cubemap>();
		}

		public CubemapArray __Gen_Wrap_597()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<CubemapArray>();
		}

		public RenderTexture __Gen_Wrap_598()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<RenderTexture>();
		}

		public Texture3D __Gen_Wrap_599()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Texture3D>();
		}

		public void __Gen_Wrap_600(object P0, RenderTargetIdentifier P1, ClearFlag P2, Color P3, int P4, CubemapFace P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32((int)P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_601(object P0, RenderTargetIdentifier P1, ClearFlag P2, int P3, CubemapFace P4, int P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			call.PushInt32((int)P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_602(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, ClearFlag P3, int P4, CubemapFace P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushInt32((int)P3);
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_603(object P0, object P1, RenderTargetIdentifier P2)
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

		public void __Gen_Wrap_604(object P0, object P1, RenderTargetIdentifier P2, ClearFlag P3)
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
		}

		public void __Gen_Wrap_605(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, ClearFlag P4, Color P5)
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
			call.PushInt32((int)P4);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_606(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, ClearFlag P4, Color P5, int P6, CubemapFace P7, int P8)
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
			call.PushInt32((int)P4);
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushInt32((int)P7);
			call.PushInt32(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9);
		}

		public void __Gen_Wrap_607(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, ClearFlag P4)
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
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_608(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, RenderTargetIdentifier P4, RenderBufferLoadAction P5, RenderBufferStoreAction P6, ClearFlag P7, Color P8)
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
			call.PushValueType(P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushValueType(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9);
		}

		public void __Gen_Wrap_609(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, RenderTargetIdentifier P4, RenderBufferLoadAction P5, RenderBufferStoreAction P6, int P7, CubemapFace P8, int P9)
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
			call.PushValueType(P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32(P7);
			call.PushInt32((int)P8);
			call.PushInt32(P9);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 11 : 10);
		}

		public void __Gen_Wrap_610(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, RenderTargetIdentifier P4, RenderBufferLoadAction P5, RenderBufferStoreAction P6, ClearFlag P7, Color P8, int P9, CubemapFace P10, int P11)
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
			call.PushValueType(P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushValueType(P8);
			call.PushInt32(P9);
			call.PushInt32((int)P10);
			call.PushInt32(P11);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 13 : 12);
		}

		public void __Gen_Wrap_611(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, RenderBufferLoadAction P4, RenderBufferStoreAction P5, ClearFlag P6, Color P7)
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
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushValueType(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public void __Gen_Wrap_612(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, RenderTargetIdentifier P4, RenderBufferLoadAction P5, RenderBufferStoreAction P6, ClearFlag P7)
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
			call.PushValueType(P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public void __Gen_Wrap_613(object P0, object P1, object P2, ClearFlag P3, int P4, CubemapFace P5, int P6)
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
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_614(object P0, object P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, object P4, RenderBufferLoadAction P5, RenderBufferStoreAction P6, ClearFlag P7, Color P8, int P9, CubemapFace P10, int P11)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushInt32((int)P7);
			call.PushValueType(P8);
			call.PushInt32(P9);
			call.PushInt32((int)P10);
			call.PushInt32(P11);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 13 : 12);
		}

		public void __Gen_Wrap_615(object P0, object P1, object P2, ClearFlag P3)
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
		}

		public void __Gen_Wrap_616(object P0, object P1, object P2, ClearFlag P3, Color P4)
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
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public string __Gen_Wrap_617(int P0, int P1, int P2, GraphicsFormat P3, object P4, bool P5, bool P6, MSAASamples P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			call.PushBoolean(P6);
			call.PushInt32((int)P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_618(int P0, int P1, object P2, TextureDimension P3, object P4, bool P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_619(int P0, int P1, TextureFormat P2, TextureDimension P3, object P4, bool P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<string>();
		}

		public string __Gen_Wrap_620(int P0, int P1, GraphicsFormat P2, TextureDimension P3, object P4, bool P5, int P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushObject(P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_621(object P0, object P1, Color P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_622(object P0, object P1, object P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_623(object P0, object P1, RenderTargetIdentifier P2, object P3, int P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_624(object P0, object P1, RenderTargetIdentifier P2, RenderTargetIdentifier P3, object P4, int P5)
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
			call.PushObject(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_625(object P0, object P1, object P2, RenderTargetIdentifier P3, object P4, int P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushValueType(P3);
			call.PushObject(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public Color __Gen_Wrap_626(Color P0)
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

		public IEnumerable<Type> __Gen_Wrap_627(Assembly P0)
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

		public IEnumerable<Type> __Gen_Wrap_628()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<IEnumerable<Type>>();
		}

		public Mesh __Gen_Wrap_629(Vector3 P0, Vector3 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Mesh>();
		}

		public void __Gen_Wrap_630(ScriptableRenderContext P0, object P1, RendererList P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public Delegate __Gen_Wrap_631(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Delegate>();
		}

		public void __Gen_Wrap_632(object P0, Vector2 P1, Vector2 P2, Vector2 P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_633(object P0, out float P1, out float P2, float P3, float P4, float P5, float P6)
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
			call.PushSingle(P3);
			call.PushSingle(P4);
			call.PushSingle(P5);
			call.PushSingle(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 2);
			P1 = call.GetSingle();
			P2 = call.GetSingle(1);
		}

		public float __Gen_Wrap_634(object P0, float P1, float P2, float P3, float P4)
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
			call.PushSingle(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetSingle();
		}

		public void __Gen_Wrap_635(object P0, out float P1, out float P2, float P3, float P4, float P5)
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
			call.PushSingle(P3);
			call.PushSingle(P4);
			call.PushSingle(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P1 = call.GetSingle();
			P2 = call.GetSingle(1);
		}

		public void __Gen_Wrap_636(object P0, HableCurve.DirectParams P1)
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

		public void __Gen_Wrap_637(object P0, float P1, float P2, float P3, float P4, float P5, float P6)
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
			call.PushSingle(P4);
			call.PushSingle(P5);
			call.PushSingle(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public Vector4 __Gen_Wrap_638(object P0)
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

		public float __Gen_Wrap_639(int P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public bool __Gen_Wrap_640(ColorGamut P0, out int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_641(object P0, ColorGamut P1, HDROutputUtils.Operation P2)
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

		public void __Gen_Wrap_642(object P0, ColorGamut P1)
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

		public void __Gen_Wrap_643(object P0, HDROutputUtils.Operation P1)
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

		public bool __Gen_Wrap_644(ShaderKeywordSet P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public MaterialQuality __Gen_Wrap_645(MaterialQuality P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (MaterialQuality)call.GetInt32();
		}

		public int __Gen_Wrap_646(MaterialQuality P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public MaterialQuality __Gen_Wrap_647(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (MaterialQuality)call.GetInt32();
		}

		public MaterialQuality __Gen_Wrap_648(MaterialQuality P0, MaterialQuality P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (MaterialQuality)call.GetInt32();
		}

		public void __Gen_Wrap_649(MaterialQuality P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_650(MaterialQuality P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_651(object P0, Vector3 P1, Vector3 P2, Color P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_652(object P0, Matrix4x4 P1, object P2, MeshTopology P3, CompareFunction P4, object P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_653(object P0, Matrix4x4 P1, CompareFunction P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32((int)P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public Keyframe __Gen_Wrap_654(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Keyframe>();
		}

		public GraphicsFormat __Gen_Wrap_655()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return (GraphicsFormat)call.GetInt32();
		}

		public Texture2D __Gen_Wrap_656(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Texture2D>();
		}

		public int __Gen_Wrap_657(object P0, float P1, float P2)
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
			return call.GetInt32();
		}

		public int __Gen_Wrap_658(object P0, int P1, [In] ref Keyframe P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_659(RectInt P0, uint P1, out RectInt P2, out RectInt P3, out RectInt P4, out RectInt P5)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushUInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 4);
			P2 = call.GetAsType<RectInt>();
			P3 = call.GetAsType<RectInt>(1);
			P4 = call.GetAsType<RectInt>(2);
			P5 = call.GetAsType<RectInt>(3);
			return call.GetBoolean(4);
		}

		public bool __Gen_Wrap_660(RectInt P0, uint P1, out RectInt P2, out RectInt P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushUInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<RectInt>();
			P3 = call.GetAsType<RectInt>(1);
			return call.GetBoolean(2);
		}

		public Keyframe __Gen_Wrap_661(Keyframe P0, Keyframe P1, float P2)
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
			return call.GetAsType<Keyframe>();
		}

		public Keyframe __Gen_Wrap_662(NativeArray<Keyframe> P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Keyframe>();
		}

		public Keyframe __Gen_Wrap_663(NativeArray<Keyframe> P0, int P1, float P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<Keyframe>();
		}

		public void __Gen_Wrap_664(out float P0, out float P1, Keyframe P2, Keyframe P3, float P4)
		{
			Call call = Call.Begin();
			call.PushSingle(0f);
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushSingle(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P0 = call.GetSingle();
			P1 = call.GetSingle(1);
		}

		public Keyframe __Gen_Wrap_665(NativeArray<Keyframe> P0, int P1, int P2, float P3, float P4, float P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushSingle(P3);
			call.PushSingle(P4);
			call.PushSingle(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<Keyframe>();
		}

		public void __Gen_Wrap_666(ref AnimationCurve P0, object P1, float P2)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<AnimationCurve>();
		}

		public List<Collider> __Gen_Wrap_667(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<Collider>>();
		}

		public ReadOnlyCollection<VolumeParameter> __Gen_Wrap_668(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ReadOnlyCollection<VolumeParameter>>();
		}

		public IEnumerable<Type> __Gen_Wrap_669(object P0)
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

		public string __Gen_Wrap_670((string, Type) P0)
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

		public List<(string, Type)> __Gen_Wrap_671(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<(string, Type)>>();
		}

		public List<(string, Type)> __Gen_Wrap_672(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<(string, Type)>>();
		}

		public bool __Gen_Wrap_673(Type P0)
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

		public VolumeStack __Gen_Wrap_674(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<VolumeStack>();
		}

		public void __Gen_Wrap_675(object P0, object P1, object P2, float P3)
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

		public List<Volume> __Gen_Wrap_676(object P0, LayerMask P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<Volume>>();
		}

		public void __Gen_Wrap_677(object P0, object P1, object P2, LayerMask P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_678(object P0, object P1, LayerMask P2)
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

		public bool __Gen_Wrap_679(Volume P0)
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

		public Volume[] __Gen_Wrap_680(object P0, LayerMask P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Volume[]>();
		}

		public void __Gen_Wrap_681(ref VolumeIsolationScope P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<VolumeIsolationScope>();
		}

		public void __Gen_Wrap_682(object P0, int P1, int P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_683(object P0, float P1, float P2, float P3)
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

		public void __Gen_Wrap_684(object P0, Vector2 P1)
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

		public void __Gen_Wrap_685(object P0, Vector2 P1, Vector2 P2, float P3)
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

		public void __Gen_Wrap_686(object P0, Color P1, Color P2, float P3)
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

		public void __Gen_Wrap_687(object P0, Vector3 P1, Vector3 P2, float P3)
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

		public void __Gen_Wrap_688(object P0, Vector4 P1, Vector4 P2, float P3)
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

		public bool __Gen_Wrap_689(VolumeComponent P0)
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

		public VolumeComponent __Gen_Wrap_690(object P0, object P1, bool P2)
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
			return call.GetAsType<VolumeComponent>();
		}

		public GameObject __Gen_Wrap_691(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<GameObject>();
		}

		public Light __Gen_Wrap_692(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Light>();
		}

		public List<DebugUIHandlerWidget> __Gen_Wrap_693(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<DebugUIHandlerWidget>>();
		}

		public bool __Gen_Wrap_694(DebugUIHandlerWidget P0)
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

		public bool __Gen_Wrap_695(DebugUI.Widget P0)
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

		public void __Gen_Wrap_696(object P0, object P1, object P2, object P3, ref DebugUIHandlerWidget P4)
		{
			Call call = Call.Begin();
			call.PushObject(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<DebugUIHandlerWidget>();
		}

		public void __Gen_Wrap_697(DebugUIHandlerPanel P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_698(object P0, int P1, object P2)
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
		}

		public DebugUIHandlerWidget __Gen_Wrap_699(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DebugUIHandlerWidget>();
		}

		public void __Gen_Wrap_700(object P0, float P1, bool P2, bool P3, bool P4, bool P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public IEnumerator __Gen_Wrap_701(object P0)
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

		public void __Gen_Wrap_702(object P0, bool P1, float P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public GameObject __Gen_Wrap_703(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<GameObject>();
		}

		public bool __Gen_Wrap_704(object P0, int P1, out GameObject P2)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<GameObject>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_705(object P0, object P1, int P2, object P3)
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
			return call.GetBoolean();
		}

		public void __Gen_Wrap_706(object P0, float P1, bool P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_707(object P0, float P1, bool P2, bool P3, bool P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_708(object P0, bool P1, bool P2)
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
		}

		static ILFixDynamicMethodWrapper()
		{
			wrapperArray = new ILFixDynamicMethodWrapper[0];
		}
	}
}
