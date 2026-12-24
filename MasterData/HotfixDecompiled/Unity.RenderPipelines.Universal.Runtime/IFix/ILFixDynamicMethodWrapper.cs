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

		public bool __Gen_Wrap_0(object P0)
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

		public void __Gen_Wrap_1(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public RenderDimension __Gen_Wrap_2(ref RenderDimension P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderDimension>();
			return call.GetAsType<RenderDimension>(1);
		}

		public HighQualityBloom.DebugView __Gen_Wrap_3(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (HighQualityBloom.DebugView)call.GetInt32();
		}

		public HighQualityBloom.AntiFlickerMode __Gen_Wrap_4(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (HighQualityBloom.AntiFlickerMode)call.GetInt32();
		}

		public HighQualityBloom.Workflow __Gen_Wrap_5(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (HighQualityBloom.Workflow)call.GetInt32();
		}

		public LayerMask __Gen_Wrap_6(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LayerMask>();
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

		public MinMaxRange __Gen_Wrap_8(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<MinMaxRange>();
		}

		public Color __Gen_Wrap_9(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Color>();
		}

		public Texture2D __Gen_Wrap_10(object P0)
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

		public HighQualityBloom.LensFlareStyle __Gen_Wrap_11(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (HighQualityBloom.LensFlareStyle)call.GetInt32();
		}

		public int __Gen_Wrap_12(object P0)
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

		public void __Gen_Wrap_13(object P0, float P1)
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

		public void __Gen_Wrap_14(object P0, int P1)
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

		public HighQualityBloom.GlareStyle __Gen_Wrap_15(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (HighQualityBloom.GlareStyle)call.GetInt32();
		}

		public void __Gen_Wrap_16(object P0, HighQualityBloom.RenderPriority P1, HighQualityBloom.RenderPriority P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_17(object P0, object P1, object P2, float P3)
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

		public void __Gen_Wrap_18(object P0, HighQualityBloom.DebugView P1, HighQualityBloom.DebugView P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_19(object P0, HighQualityBloom.Quality P1, HighQualityBloom.Quality P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_20(object P0, HighQualityBloom.AntiFlickerMode P1, HighQualityBloom.AntiFlickerMode P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_21(object P0, HighQualityBloom.Workflow P1, HighQualityBloom.Workflow P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_22(object P0, LayerMask P1, LayerMask P2, float P3)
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

		public void __Gen_Wrap_23(object P0, MinMaxRange P1, MinMaxRange P2, float P3)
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

		public void __Gen_Wrap_24(object P0, HighQualityBloom.GlareStyle P1, HighQualityBloom.GlareStyle P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_25(object P0, HighQualityBloom.LensFlareStyle P1, HighQualityBloom.LensFlareStyle P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public Vector2 __Gen_Wrap_26(object P0)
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

		public void __Gen_Wrap_27(object P0, Vector2 P1)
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

		public Material __Gen_Wrap_28()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Material>();
		}

		public void __Gen_Wrap_29(object P0, object P1, ref RenderingData P2)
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
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_30(object P0, bool P1)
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

		public RTHandle __Gen_Wrap_31(object P0)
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

		public UnityEngine.Mesh __Gen_Wrap_32()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<UnityEngine.Mesh>();
		}

		public void __Gen_Wrap_33(object P0, ScriptableRenderContext P1, ref RenderingData P2)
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
			P2 = call.GetAsType<RenderingData>();
		}

		public RTHandle __Gen_Wrap_34(object P0, object P1)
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

		public bool __Gen_Wrap_35(object P0, bool P1, bool P2, out RenderingLayerUtils.Event P3, out RenderingLayerUtils.MaskSize P4)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P3 = (RenderingLayerUtils.Event)call.GetInt32();
			P4 = (RenderingLayerUtils.MaskSize)call.GetInt32(1);
			return call.GetBoolean(2);
		}

		public void __Gen_Wrap_36(object P0, ScriptableRenderPassInput P1)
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

		public void __Gen_Wrap_37(object P0, object P1, int P2, bool P3, bool P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_38(object P0, object P1)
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

		public TextureDesc __Gen_Wrap_39(RenderTextureDescriptor P0, TextureSizeMode P1, int P2, float P3, FilterMode P4, TextureWrapMode P5, object P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32((int)P1);
			call.PushInt32(P2);
			call.PushSingle(P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<TextureDesc>();
		}

		public bool __Gen_Wrap_40()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_41(ref TextureDesc P0, [In] ref RenderTextureDescriptor P1, bool P2)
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
			P0 = call.GetAsType<TextureDesc>();
		}

		public bool __Gen_Wrap_42(object P0, [In] ref TextureDesc P1, bool P2)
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
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_43(object P0, [In] ref TextureDesc P1)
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

		public bool __Gen_Wrap_44(object P0, [In] ref TextureDesc P1, object P2, int P3)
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
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_45(TextureDesc P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_46(object P0, [In] ref TextureDesc P1, out RTHandle P2, bool P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<RTHandle>(1);
			return call.GetBoolean(2);
		}

		public void __Gen_Wrap_47([In] ref RenderTextureDescriptor P0, bool P1, object P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushBoolean(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
		}

		public bool __Gen_Wrap_48(ref RTHandle P0, [In] ref RenderTextureDescriptor P1, FilterMode P2, TextureWrapMode P3, bool P4, int P5, float P6, object P7)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32((int)P2);
			call.PushInt32((int)P3);
			call.PushBoolean(P4);
			call.PushInt32(P5);
			call.PushSingle(P6);
			call.PushObject(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 2);
			P0 = call.GetAsType<RTHandle>();
			return call.GetBoolean(2);
		}

		public void __Gen_Wrap_49(object P0, RenderTextureDescriptor P1)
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

		public void __Gen_Wrap_50(object P0, object P1, object P2, int P3)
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

		public string __Gen_Wrap_51()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<string>();
		}

		public void __Gen_Wrap_52(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public MetalFX.ScalerType __Gen_Wrap_53()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return (MetalFX.ScalerType)call.GetInt32();
		}

		public void __Gen_Wrap_54(MetalFX.ScalerType P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public PixelPerfectCamera.CropFrame __Gen_Wrap_55(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (PixelPerfectCamera.CropFrame)call.GetInt32();
		}

		public void __Gen_Wrap_56(object P0, PixelPerfectCamera.CropFrame P1)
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

		public PixelPerfectCamera.GridSnapping __Gen_Wrap_57(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (PixelPerfectCamera.GridSnapping)call.GetInt32();
		}

		public void __Gen_Wrap_58(object P0, PixelPerfectCamera.GridSnapping P1)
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

		public Vector3 __Gen_Wrap_59(object P0, Vector3 P1)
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

		public float __Gen_Wrap_60(object P0, float P1)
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

		public FilterMode __Gen_Wrap_61(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (FilterMode)call.GetInt32();
		}

		public Vector2Int __Gen_Wrap_62(object P0)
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

		public void __Gen_Wrap_63(object P0, int P1, int P2)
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

		public Rect __Gen_Wrap_64(object P0, int P1, int P2)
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
			return call.GetAsType<Rect>();
		}

		public void __Gen_Wrap_65(object P0, ScriptableRenderContext P1, object P2)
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

		public void __Gen_Wrap_66(object P0, bool P1, CompareFunction P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_67(object P0, int P1, CompareFunction P2, StencilOp P3, StencilOp P4, StencilOp P5)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public DrawingSettings __Gen_Wrap_68(ShaderTagId P0, ref RenderingData P1, SortingCriteria P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<RenderingData>();
			return call.GetAsType<DrawingSettings>(1);
		}

		public DrawingSettings __Gen_Wrap_69(object P0, ref RenderingData P1, SortingCriteria P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<RenderingData>();
			return call.GetAsType<DrawingSettings>(1);
		}

		public DrawingSettings __Gen_Wrap_70(object P0, object P1, ref RenderingData P2, SortingCriteria P3)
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
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<RenderingData>();
			return call.GetAsType<DrawingSettings>(1);
		}

		public RenderTargetIdentifier __Gen_Wrap_71(object P0)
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

		public bool __Gen_Wrap_72(ref CameraData P0, object P1)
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
			P0 = call.GetAsType<CameraData>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_73(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetBoolean(1);
		}

		public Matrix4x4 __Gen_Wrap_74(ref CameraData P0, int P1)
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
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<Matrix4x4>(1);
		}

		public void __Gen_Wrap_75(object P0, Matrix4x4 P1, Matrix4x4 P2, bool P3)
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
		}

		public bool __Gen_Wrap_76(object P0, ref CameraData P1)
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
			P1 = call.GetAsType<CameraData>();
			return call.GetBoolean(1);
		}

		public DebugHandler __Gen_Wrap_77(ref RenderingData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderingData>();
			return call.GetAsType<DebugHandler>(1);
		}

		public void __Gen_Wrap_78(ScriptableRenderContext P0, ref RenderingData P1, ref DrawingSettings P2, ref FilteringSettings P3, ref RenderStateBlock P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 4);
			P1 = call.GetAsType<RenderingData>();
			P2 = call.GetAsType<DrawingSettings>(1);
			P3 = call.GetAsType<FilteringSettings>(2);
			P4 = call.GetAsType<RenderStateBlock>(3);
		}

		public IEnumerable<DebugRenderSetup> __Gen_Wrap_79(object P0, ScriptableRenderContext P1, object P2, FilteringSettings P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<IEnumerable<DebugRenderSetup>>();
		}

		public UniversalRenderPipelineDebugDisplaySettings __Gen_Wrap_80(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UniversalRenderPipelineDebugDisplaySettings>();
		}

		public DebugDisplaySettingsMaterial __Gen_Wrap_81(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugDisplaySettingsMaterial>();
		}

		public Material __Gen_Wrap_82(object P0)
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

		public DrawingSettings __Gen_Wrap_83(object P0, DrawingSettings P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DrawingSettings>();
		}

		public DebugDisplaySettingsRendering __Gen_Wrap_84(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugDisplaySettingsRendering>();
		}

		public DebugOverdrawMode __Gen_Wrap_85(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (DebugOverdrawMode)call.GetInt32();
		}

		public RenderStateBlock __Gen_Wrap_86(object P0, RenderStateBlock P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RenderStateBlock>();
		}

		public void __Gen_Wrap_87(object P0, ScriptableRenderContext P1, object P2, ref RenderingData P3, ref DrawingSettings P4, ref FilteringSettings P5, ref RenderStateBlock P6, object P7)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			call.PushValueType(P4);
			call.PushValueType(P5);
			call.PushValueType(P6);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushObject(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 4);
			P3 = call.GetAsType<RenderingData>();
			P4 = call.GetAsType<DrawingSettings>(1);
			P5 = call.GetAsType<FilteringSettings>(2);
			P6 = call.GetAsType<RenderStateBlock>(3);
		}

		public void __Gen_Wrap_88(RenderObjectsPass.PassData P0, RenderGraphContext P1)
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

		public PolyNode __Gen_Wrap_89(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PolyNode>();
		}

		public List<IntPoint> __Gen_Wrap_90(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<IntPoint>>();
		}

		public List<PolyNode> __Gen_Wrap_91(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<PolyNode>>();
		}

		public bool __Gen_Wrap_92(ref Int128 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Int128>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_93(Int128 P0, Int128 P1)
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

		public bool __Gen_Wrap_94(ref Int128 P0, object P1)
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
			P0 = call.GetAsType<Int128>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_95(ref Int128 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Int128>();
			return call.GetInt32(1);
		}

		public Int128 __Gen_Wrap_96(Int128 P0, Int128 P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Int128>();
		}

		public Int128 __Gen_Wrap_97(Int128 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Int128>();
		}

		public double __Gen_Wrap_98(Int128 P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetDouble();
		}

		public Int128 __Gen_Wrap_99(long P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt64(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Int128>();
		}

		public bool __Gen_Wrap_100(IntPoint P0, IntPoint P1)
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

		public bool __Gen_Wrap_101(ref IntPoint P0, object P1)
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
			P0 = call.GetAsType<IntPoint>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_102(ref IntPoint P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<IntPoint>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_103(object P0, object P1, object P2)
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

		public bool __Gen_Wrap_104(double P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushDouble(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_105(object P0, ref long P1, ref long P2)
		{
			Call call = Call.Begin();
			call.PushInt64(P1);
			call.PushInt64(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P1 = call.GetInt64();
			P2 = call.GetInt64(1);
		}

		public bool __Gen_Wrap_106(object P0, IntPoint P1, object P2)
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

		public bool __Gen_Wrap_107(object P0, IntPoint P1, IntPoint P2, IntPoint P3, bool P4)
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
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_108(object P0, IntPoint P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_109(object P0, object P1, bool P2)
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

		public bool __Gen_Wrap_110(IntPoint P0, IntPoint P1, IntPoint P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_111(IntPoint P0, IntPoint P1, IntPoint P2, IntPoint P3, bool P4)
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
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_112(object P0, IntPoint P1, ref bool P2)
		{
			Call call = Call.Begin();
			call.PushBoolean(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetBoolean();
		}

		public void __Gen_Wrap_113(object P0, object P1, object P2, object P3, IntPoint P4)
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
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_114(object P0, object P1, PolyType P2)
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

		public TEdge __Gen_Wrap_115(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<TEdge>();
		}

		public TEdge __Gen_Wrap_116(object P0, object P1, bool P2)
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
			return call.GetAsType<TEdge>();
		}

		public bool __Gen_Wrap_117(object P0, IntPoint P1, IntPoint P2, IntPoint P3)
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
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_118(object P0, object P1, PolyType P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_119(object P0, long P1, out LocalMinima P2)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<LocalMinima>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_120(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public IntRect __Gen_Wrap_121(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IntRect>();
		}

		public bool __Gen_Wrap_122(object P0, out long P1)
		{
			Call call = Call.Begin();
			call.PushInt64(0L);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt64();
			return call.GetBoolean(1);
		}

		public OutRec __Gen_Wrap_123(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<OutRec>();
		}

		public void __Gen_Wrap_124(object P0, ref TEdge P1)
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
			P1 = call.GetAsType<TEdge>();
		}

		public void __Gen_Wrap_125(object P0, object P1, object P2)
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

		public long __Gen_Wrap_126(double P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushDouble(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt64();
		}

		public long __Gen_Wrap_127(object P0, long P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt64();
		}

		public bool __Gen_Wrap_128(object P0, object P1, object P2)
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

		public bool __Gen_Wrap_129(object P0, object P1)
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

		public OutPt __Gen_Wrap_130(object P0, object P1, IntPoint P2)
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
			return call.GetAsType<OutPt>();
		}

		public void __Gen_Wrap_131(object P0, object P1, object P2, IntPoint P3)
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

		public OutPt __Gen_Wrap_132(object P0, object P1, object P2, IntPoint P3)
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
			return call.GetAsType<OutPt>();
		}

		public bool __Gen_Wrap_133(object P0, long P1, long P2, long P3, long P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt64(P2);
			call.PushInt64(P3);
			call.PushInt64(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public double __Gen_Wrap_134(object P0, IntPoint P1, IntPoint P2)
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
			return call.GetDouble();
		}

		public double __Gen_Wrap_135(object P0, object P1)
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

		public OutPt __Gen_Wrap_136(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<OutPt>();
		}

		public OutRec __Gen_Wrap_137(object P0, object P1, object P2)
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
			return call.GetAsType<OutRec>();
		}

		public void __Gen_Wrap_138(object P0, object P1, out Direction P2, out long P3, out long P4)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt64(0L);
			call.PushInt64(0L);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P2 = (Direction)call.GetInt32();
			P3 = call.GetInt64(1);
			P4 = call.GetInt64(2);
		}

		public TEdge __Gen_Wrap_139(object P0, object P1, Direction P2)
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
			return call.GetAsType<TEdge>();
		}

		public void __Gen_Wrap_140(object P0, object P1, IntPoint P2)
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

		public bool __Gen_Wrap_141(object P0, out TEdge P1)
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
			P1 = call.GetAsType<TEdge>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_142(object P0, object P1, object P2, out IntPoint P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<IntPoint>();
		}

		public bool __Gen_Wrap_143(object P0, long P1)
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

		public bool __Gen_Wrap_144(object P0, object P1, double P2)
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

		public OutRec __Gen_Wrap_145(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<OutRec>();
		}

		public OutPt __Gen_Wrap_146(object P0, object P1, bool P2)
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
			return call.GetAsType<OutPt>();
		}

		public bool __Gen_Wrap_147(object P0, long P1, long P2, long P3, long P4, out long P5, out long P6)
		{
			Call call = Call.Begin();
			call.PushInt64(0L);
			call.PushInt64(0L);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt64(P1);
			call.PushInt64(P2);
			call.PushInt64(P3);
			call.PushInt64(P4);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 2);
			P5 = call.GetInt64();
			P6 = call.GetInt64(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_148(object P0, object P1, object P2, object P3, object P4, IntPoint P5, bool P6)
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
			call.PushObject(P4);
			call.PushValueType(P5);
			call.PushBoolean(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_149(object P0, object P1, object P2, object P3)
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
			return call.GetBoolean();
		}

		public int __Gen_Wrap_150(IntPoint P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public int __Gen_Wrap_151(object P0, object P1)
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

		public bool __Gen_Wrap_152(object P0, ClipType P1, object P2, PolyFillType P3, PolyFillType P4)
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
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_153(object P0, ClipType P1, object P2, PolyFillType P3)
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
			return call.GetBoolean();
		}

		public void __Gen_Wrap_154(object P0, ref IntPoint P1, ref IntPoint P2)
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
			P1 = call.GetAsType<IntPoint>();
			P2 = call.GetAsType<IntPoint>(1);
		}

		public double __Gen_Wrap_155(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetDouble();
		}

		public List<List<IntPoint>> __Gen_Wrap_156(object P0, PolyFillType P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<List<IntPoint>>>();
		}

		public double __Gen_Wrap_157(IntPoint P0, IntPoint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetDouble();
		}

		public double __Gen_Wrap_158(IntPoint P0, IntPoint P1, IntPoint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetDouble();
		}

		public bool __Gen_Wrap_159(IntPoint P0, IntPoint P1, IntPoint P2, double P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushDouble(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_160(IntPoint P0, IntPoint P1, double P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushDouble(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public OutPt __Gen_Wrap_161(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<OutPt>();
		}

		public List<IntPoint> __Gen_Wrap_162(object P0, double P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushDouble(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<IntPoint>>();
		}

		public List<List<IntPoint>> __Gen_Wrap_163(object P0, double P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushDouble(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<List<IntPoint>>>();
		}

		public List<List<IntPoint>> __Gen_Wrap_164(object P0, object P1, bool P2, bool P3)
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
			return call.GetAsType<List<List<IntPoint>>>();
		}

		public List<List<IntPoint>> __Gen_Wrap_165(object P0, object P1, bool P2)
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
			return call.GetAsType<List<List<IntPoint>>>();
		}

		public List<IntPoint> __Gen_Wrap_166(object P0, IntPoint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<IntPoint>>();
		}

		public List<List<IntPoint>> __Gen_Wrap_167(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<List<IntPoint>>>();
		}

		public void __Gen_Wrap_168(object P0, Clipper.NodeType P1, object P2)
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

		public List<List<IntPoint>> __Gen_Wrap_169(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<List<IntPoint>>>();
		}

		public void __Gen_Wrap_170(object P0, object P1, JoinType P2, EndType P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public DoublePoint __Gen_Wrap_171(IntPoint P0, IntPoint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DoublePoint>();
		}

		public void __Gen_Wrap_172(object P0, int P1, ref int P2, JoinType P3)
		{
			Call call = Call.Begin();
			call.PushInt32(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetInt32();
		}

		public void __Gen_Wrap_173(object P0, double P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushDouble(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_174(object P0, ref List<List<IntPoint>> P1, double P2, int P3)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushDouble(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P1 = call.GetAsType<List<List<IntPoint>>>();
		}

		public void __Gen_Wrap_175(object P0, ref PolyTree P1, double P2)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushDouble(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<PolyTree>();
		}

		public void __Gen_Wrap_176(object P0, int P1, int P2, double P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushDouble(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public LightUtility.LightMeshVertex[] __Gen_Wrap_177(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LightUtility.LightMeshVertex[]>();
		}

		public ushort[] __Gen_Wrap_178(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ushort[]>();
		}

		public int[] __Gen_Wrap_179(object P0)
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

		public UnityEngine.Mesh __Gen_Wrap_180(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UnityEngine.Mesh>();
		}

		public Light2D.LightType __Gen_Wrap_181(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (Light2D.LightType)call.GetInt32();
		}

		public Vector3[] __Gen_Wrap_182(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector3[]>();
		}

		public bool __Gen_Wrap_183(float P0, ref float P1)
		{
			Call call = Call.Begin();
			call.PushSingle(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetSingle();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_184(int P0, ref int P1)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_185(Light2D.LightType P0, ref Light2D.LightType P1)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = (Light2D.LightType)call.GetInt32();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_186(ref NativeArray<int2> P0, ref int P1, NativeArray<int> P2, int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P0 = call.GetAsType<NativeArray<int2>>();
			P1 = call.GetInt32(1);
		}

		public double __Gen_Wrap_187(double2 P0, double2 P1, double2 P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetDouble();
		}

		public bool __Gen_Wrap_188(double2 P0, double2 P1, double2 P2, double2 P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_189(double2 P0, double2 P1, double2 P2, double2 P3, ref double2 P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<double2>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_190(NativeArray<int2> P0, int P1, NativeArray<double2> P2, int P3, ref NativeArray<int2> P4, ref NativeArray<double2> P5, ref int P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			call.PushValueType(P5);
			call.PushInt32(P6);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 3);
			P4 = call.GetAsType<NativeArray<int2>>();
			P5 = call.GetAsType<NativeArray<double2>>(1);
			P6 = call.GetInt32(2);
			return call.GetBoolean(3);
		}

		public bool __Gen_Wrap_191(NativeArray<int2> P0, int P1, NativeArray<double2> P2, int P3, NativeArray<int2> P4, ref int P5)
		{
			Call call = Call.Begin();
			call.PushInt32(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P4);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P5 = call.GetInt32();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_192(ref NativeArray<double2> P0, ref int P1, ref NativeArray<int2> P2, ref int P3, ref NativeArray<int2> P4, ref int P5, NativeArray<int2> P6, NativeArray<double2> P7, int P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P4);
			call.PushInt32(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushValueType(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 6);
			P0 = call.GetAsType<NativeArray<double2>>();
			P1 = call.GetInt32(1);
			P2 = call.GetAsType<NativeArray<int2>>(2);
			P3 = call.GetInt32(3);
			P4 = call.GetAsType<NativeArray<int2>>(4);
			P5 = call.GetInt32(5);
			return call.GetBoolean(6);
		}

		public TessLink __Gen_Wrap_193(int P0, Allocator P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<TessLink>();
		}

		public int __Gen_Wrap_194(ref TessLink P0, int P1)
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
			P0 = call.GetAsType<TessLink>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_195(ref TessLink P0, int P1, int P2)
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
			P0 = call.GetAsType<TessLink>();
		}

		public void __Gen_Wrap_196(TessLink P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_197(ref NativeArray<double2> P0, ref int P1, ref NativeArray<int> P2, ref int P3, Allocator P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 4);
			P0 = call.GetAsType<NativeArray<double2>>();
			P1 = call.GetInt32(1);
			P2 = call.GetAsType<NativeArray<int>>(2);
			P3 = call.GetInt32(3);
		}

		public bool __Gen_Wrap_198(Allocator P0, NativeArray<float2> P1, int P2, NativeArray<int2> P3, int P4, ref NativeArray<float2> P5, ref int P6, ref NativeArray<int2> P7, ref int P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 4);
			P5 = call.GetAsType<NativeArray<float2>>();
			P6 = call.GetInt32(1);
			P7 = call.GetAsType<NativeArray<int2>>(2);
			P8 = call.GetInt32(3);
			return call.GetBoolean(4);
		}

		public void __Gen_Wrap_199(ref Tessellator P0, Allocator P1)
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
			P0 = call.GetAsType<Tessellator>();
		}

		public float __Gen_Wrap_200(float2 P0, float2 P1, float2 P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetSingle();
		}

		public bool __Gen_Wrap_201(ref Tessellator P0, NativeArray<UHull> P1, int P2, NativeArray<float2> P3, float2 P4, int P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P0 = call.GetAsType<Tessellator>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_202(NativeArray<UHull> P0, int P1, ref int P2, UHull P3)
		{
			Call call = Call.Begin();
			call.PushInt32(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetInt32();
		}

		public bool __Gen_Wrap_203(ref Tessellator P0, NativeArray<UHull> P1, ref int P2, NativeArray<float2> P3, UEvent P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushRef(1);
			call.PushValueType(P3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P0 = call.GetAsType<Tessellator>();
			P2 = call.GetInt32(1);
			return call.GetBoolean(2);
		}

		public void __Gen_Wrap_204(NativeArray<UHull> P0, int P1, ref int P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetInt32();
		}

		public bool __Gen_Wrap_205(ref Tessellator P0, NativeArray<float2> P1, int P2, NativeArray<int2> P3, int P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P0 = call.GetAsType<Tessellator>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_206(ref TessEdgeCompare P0, int2 P1, int2 P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<TessEdgeCompare>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_207(NativeArray<int2> P0, int2 P1, ref int P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetInt32();
		}

		public void __Gen_Wrap_208(ref Tessellator P0, NativeArray<int2> P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<Tessellator>();
		}

		public int __Gen_Wrap_209(ref Tessellator P0, int P1, int P2)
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
			P0 = call.GetAsType<Tessellator>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_210(float2 P0, float2 P1, float2 P2, float2 P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_211(ref Tessellator P0, int P1, int P2, int P3)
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
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P0 = call.GetAsType<Tessellator>();
		}

		public void __Gen_Wrap_212(ref Tessellator P0, int P1, int P2)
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
			P0 = call.GetAsType<Tessellator>();
		}

		public bool __Gen_Wrap_213(ref Tessellator P0, NativeArray<float2> P1, ref NativeArray<int> P2, ref int P3, int P4, int P5, int P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P2);
			call.PushInt32(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushRef(1);
			call.PushRef(2);
			call.PushInt32(P4);
			call.PushInt32(P5);
			call.PushInt32(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 3);
			P0 = call.GetAsType<Tessellator>();
			P2 = call.GetAsType<NativeArray<int>>(1);
			P3 = call.GetInt32(2);
			return call.GetBoolean(3);
		}

		public bool __Gen_Wrap_214(ref Tessellator P0, NativeArray<float2> P1, NativeArray<int2> P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<Tessellator>();
			return call.GetBoolean(1);
		}

		public NativeArray<int3> __Gen_Wrap_215(ref Tessellator P0, ref int P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<Tessellator>();
			P1 = call.GetInt32(1);
			return call.GetAsType<NativeArray<int3>>(2);
		}

		public int __Gen_Wrap_216(ref Tessellator P0, NativeArray<int3> P1, int P2, int P3, int P4, int P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P0 = call.GetAsType<Tessellator>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_217(ref Tessellator P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Tessellator>();
		}

		public bool __Gen_Wrap_218(Allocator P0, NativeArray<float2> P1, int P2, NativeArray<int2> P3, int P4, ref NativeArray<float2> P5, ref int P6, ref NativeArray<int> P7, ref int P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 4);
			P5 = call.GetAsType<NativeArray<float2>>();
			P6 = call.GetInt32(1);
			P7 = call.GetAsType<NativeArray<int>>(2);
			P8 = call.GetInt32(3);
			return call.GetBoolean(4);
		}

		public void __Gen_Wrap_219(NativeArray<int2> P0, int P1, ref NativeArray<int2> P2, ref int P3, NativeArray<int> P4, int P5, ref NativeArray<int> P6, ref int P7, NativeArray<float2> P8, int P9, ref NativeArray<float2> P10, ref int P11)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P6);
			call.PushInt32(P7);
			call.PushValueType(P10);
			call.PushInt32(P11);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushRef(2);
			call.PushRef(3);
			call.PushValueType(P8);
			call.PushInt32(P9);
			call.PushRef(4);
			call.PushRef(5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 13 : 12, 6);
			P2 = call.GetAsType<NativeArray<int2>>();
			P3 = call.GetInt32(1);
			P6 = call.GetAsType<NativeArray<int>>(2);
			P7 = call.GetInt32(3);
			P10 = call.GetAsType<NativeArray<float2>>(4);
			P11 = call.GetInt32(5);
		}

		public float4 __Gen_Wrap_220(Allocator P0, NativeArray<float2> P1, NativeArray<int2> P2, ref NativeArray<float2> P3, ref int P4, ref NativeArray<int> P5, ref int P6, ref NativeArray<int2> P7, ref int P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 6);
			P3 = call.GetAsType<NativeArray<float2>>();
			P4 = call.GetInt32(1);
			P5 = call.GetAsType<NativeArray<int>>(2);
			P6 = call.GetInt32(3);
			P7 = call.GetAsType<NativeArray<int2>>(4);
			P8 = call.GetInt32(5);
			return call.GetAsType<float4>(6);
		}

		public List<IntPoint> __Gen_Wrap_221(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<IntPoint>>();
		}

		public bool __Gen_Wrap_222(object P0, int P1, long P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt64(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetBoolean();
		}

		public List<IntPoint> __Gen_Wrap_223(object P0, object P1, ref int P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetInt32();
			return call.GetAsType<List<IntPoint>>(1);
		}

		public void __Gen_Wrap_224(NativeArray<LightUtility.LightMeshVertex> P0, int P1, NativeArray<ushort> P2, int P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public Bounds __Gen_Wrap_225(object P0, object P1, float P2)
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
			return call.GetAsType<Bounds>();
		}

		public Bounds __Gen_Wrap_226(object P0, float P1, float P2, float P3, int P4)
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
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<Bounds>();
		}

		public Bounds __Gen_Wrap_227(object P0, object P1)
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

		public Bounds __Gen_Wrap_228(object P0)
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

		public bool __Gen_Wrap_229(object P0, int P1)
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

		public bool __Gen_Wrap_230(int P0, int P1)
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

		public void __Gen_Wrap_231(object P0, Light2D.LightType P1)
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

		public void __Gen_Wrap_232(object P0, Color P1)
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

		public Sprite __Gen_Wrap_233(object P0)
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

		public Light2D.OverlapOperation __Gen_Wrap_234(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (Light2D.OverlapOperation)call.GetInt32();
		}

		public void __Gen_Wrap_235(object P0, Light2D.OverlapOperation P1)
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

		public Light2D.NormalMapQuality __Gen_Wrap_236(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (Light2D.NormalMapQuality)call.GetInt32();
		}

		public SortingLayer[] __Gen_Wrap_237()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<SortingLayer[]>();
		}

		public Vector2 __Gen_Wrap_238(ref Light2DBlendStyle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Light2DBlendStyle>();
			return call.GetAsType<Vector2>(1);
		}

		public Light2DBlendStyle.MaskChannelFilter __Gen_Wrap_239(ref Light2DBlendStyle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Light2DBlendStyle>();
			return call.GetAsType<Light2DBlendStyle.MaskChannelFilter>(1);
		}

		public List<Light2D> __Gen_Wrap_240(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<Light2D>>();
		}

		public List<ShadowCasterGroup2D> __Gen_Wrap_241(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<ShadowCasterGroup2D>>();
		}

		public LightStats __Gen_Wrap_242(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<LightStats>();
		}

		public int __Gen_Wrap_243(Light2D P0, Light2D P1)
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

		public List<ShadowCasterGroup2D> __Gen_Wrap_244()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<List<ShadowCasterGroup2D>>();
		}

		public List<ShadowCaster2D> __Gen_Wrap_245(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<ShadowCaster2D>>();
		}

		public void __Gen_Wrap_246(object P0, ref ScriptableCullingParameters P1, object P2)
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
			P1 = call.GetAsType<ScriptableCullingParameters>();
		}

		public bool __Gen_Wrap_247(int P0, int P1, out Color P2)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<Color>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_248(bool P0, ref bool P1)
		{
			Call call = Call.Begin();
			call.PushBoolean(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetBoolean();
			return call.GetBoolean(1);
		}

		public List<Vector2> __Gen_Wrap_249(object P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<List<Vector2>>();
		}

		public TransparencySortMode __Gen_Wrap_250(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (TransparencySortMode)call.GetInt32();
		}

		public Vector3 __Gen_Wrap_251(object P0)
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

		public void __Gen_Wrap_252(object P0, object P1, ref SortingSettings P2)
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
			P2 = call.GetAsType<SortingSettings>();
		}

		public Downsampling __Gen_Wrap_253(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (Downsampling)call.GetInt32();
		}

		public void __Gen_Wrap_254(object P0, RenderingData P1, object P2, Downsampling P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_255(object P0, ScriptableRenderContext P1, RenderingData P2, RenderBufferStoreAction P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public short __Gen_Wrap_256(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt16();
		}

		public void __Gen_Wrap_257(object P0, int P1, int P2, int P3, object P4, out int P5, out bool P6)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 2);
			P5 = call.GetInt32();
			P6 = call.GetBoolean(1);
		}

		public void __Gen_Wrap_258(object P0, ScriptableRenderContext P1, object P2, ref RenderingData P3, ref FilteringSettings P4, DrawingSettings P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P3 = call.GetAsType<RenderingData>();
			P4 = call.GetAsType<FilteringSettings>(1);
		}

		public GraphicsFormat __Gen_Wrap_259()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return (GraphicsFormat)call.GetInt32();
		}

		public void __Gen_Wrap_260(object P0, RenderingData P1, object P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_261(object P0, ScriptableRenderContext P1, RenderingData P2, DrawingSettings P3, FilteringSettings P4, RenderTargetIdentifier P5, LightStats P6)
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
			call.PushValueType(P5);
			call.PushValueType(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_262()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
		}

		public Light2DBlendStyle[] __Gen_Wrap_263(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Light2DBlendStyle[]>();
		}

		public RenderTargetIdentifier __Gen_Wrap_264(ref LayerBatch P0, object P1, RenderTextureDescriptor P2, int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P0 = call.GetAsType<LayerBatch>();
			return call.GetAsType<RenderTargetIdentifier>(1);
		}

		public bool __Gen_Wrap_265(object P0, int P1, int P2)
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
			return call.GetBoolean();
		}

		public void __Gen_Wrap_266(object P0, int P1, RenderingData P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_267(object P0, RenderingData P1, object P2, int P3)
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

		public Shader __Gen_Wrap_268(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Shader>();
		}

		public Material[] __Gen_Wrap_269(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Material[]>();
		}

		public Material __Gen_Wrap_270(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Material>();
		}

		public bool __Gen_Wrap_271(object P0, RenderingData P1, object P2, int P3, object P4, float P5, RenderTargetIdentifier P6, int P7)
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
			call.PushObject(P4);
			call.PushSingle(P5);
			call.PushValueType(P6);
			call.PushInt32(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_272(object P0, RenderingData P1, object P2, int P3, object P4, int P5, float P6)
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
			call.PushObject(P4);
			call.PushInt32(P5);
			call.PushSingle(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetBoolean();
		}

		public uint __Gen_Wrap_273(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetUInt32();
		}

		public void __Gen_Wrap_274(object P0, BlendMode P1, BlendMode P2)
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

		public Material __Gen_Wrap_275(object P0, object P1, bool P2)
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
			return call.GetAsType<Material>();
		}

		public void __Gen_Wrap_276(object P0, object P1, int P2)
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

		public void __Gen_Wrap_277(object P0, out Matrix4x4 P1)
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
			P1 = call.GetAsType<Matrix4x4>();
		}

		public float __Gen_Wrap_278(float P0)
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

		public bool __Gen_Wrap_279(GraphicsFormat P0, FormatUsage P1)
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

		public Texture2D __Gen_Wrap_280()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Texture2D>();
		}

		public Texture __Gen_Wrap_281()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Texture>();
		}

		public void __Gen_Wrap_282(object P0, object P1, object P2, object P3)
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

		public void __Gen_Wrap_283(object P0, RenderingData P1, int P2, object P3, int P4, RenderTargetIdentifier P5, object P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushObject(P3);
			call.PushInt32(P4);
			call.PushValueType(P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_284(object P0, RenderingData P1, object P2, int P3, ref LayerBatch P4, ref RenderTextureDescriptor P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			call.PushValueType(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P4 = call.GetAsType<LayerBatch>();
			P5 = call.GetAsType<RenderTextureDescriptor>(1);
		}

		public void __Gen_Wrap_285(object P0, int P1, bool P2)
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

		public void __Gen_Wrap_286(object P0, RenderingData P1, object P2, int P3, int P4, RenderTargetIdentifier P5, RenderTargetIdentifier P6, RenderBufferStoreAction P7, RenderBufferStoreAction P8, bool P9, object P10)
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
			call.PushInt32(P4);
			call.PushValueType(P5);
			call.PushValueType(P6);
			call.PushInt32((int)P7);
			call.PushInt32((int)P8);
			call.PushBoolean(P9);
			call.PushObject(P10);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 12 : 11);
		}

		public void __Gen_Wrap_287(ref LayerBatch P0, object P1)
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
			P0 = call.GetAsType<LayerBatch>();
		}

		public int __Gen_Wrap_288(object P0, object P1, int P2, int P3, object P4, ScriptableRenderContext P5, ref RenderingData P6, ref FilteringSettings P7, ref DrawingSettings P8, ref DrawingSettings P9, ref RenderTextureDescriptor P10)
		{
			Call call = Call.Begin();
			call.PushValueType(P6);
			call.PushValueType(P7);
			call.PushValueType(P8);
			call.PushValueType(P9);
			call.PushValueType(P10);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			call.PushValueType(P5);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 12 : 11, 5);
			P6 = call.GetAsType<RenderingData>();
			P7 = call.GetAsType<FilteringSettings>(1);
			P8 = call.GetAsType<DrawingSettings>(2);
			P9 = call.GetAsType<DrawingSettings>(3);
			P10 = call.GetAsType<RenderTextureDescriptor>(4);
			return call.GetInt32(5);
		}

		public uint __Gen_Wrap_289(object P0)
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

		public void __Gen_Wrap_290(uint P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public DrawingSettings __Gen_Wrap_291(object P0, ShaderTagId P1, ref RenderingData P2, SortingCriteria P3)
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
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<RenderingData>();
			return call.GetAsType<DrawingSettings>(1);
		}

		public RenderTextureDescriptor __Gen_Wrap_292(object P0, RenderingData P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RenderTextureDescriptor>();
		}

		public void __Gen_Wrap_293(ref LayerBatch P0, int P1)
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
			P0 = call.GetAsType<LayerBatch>();
		}

		public bool __Gen_Wrap_294(int P0, int P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public int __Gen_Wrap_295(int P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public LayerBatch[] __Gen_Wrap_296(object P0, out int P1)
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
			return call.GetAsType<LayerBatch[]>(1);
		}

		public Renderer2DData __Gen_Wrap_297(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Renderer2DData>();
		}

		public void __Gen_Wrap_298(object P0, object P1, int P2, int P3, FilterMode P4, ref RenderingData P5, out RTHandle P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P5);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushInt32((int)P4);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 2);
			P5 = call.GetAsType<RenderingData>();
			P6 = call.GetAsType<RTHandle>(1);
		}

		public void __Gen_Wrap_299(object P0, object P1, object P2, object P3, object P4, int P5)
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
			call.PushObject(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_300(object P0, object P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public ColorGradingLutPass __Gen_Wrap_301(ref PostProcessPasses P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<PostProcessPasses>();
			return call.GetAsType<ColorGradingLutPass>(1);
		}

		public ColorGradingLutPass __Gen_Wrap_302(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ColorGradingLutPass>();
		}

		public PostProcessPass __Gen_Wrap_303(ref PostProcessPasses P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<PostProcessPasses>();
			return call.GetAsType<PostProcessPass>(1);
		}

		public PostProcessPass __Gen_Wrap_304(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PostProcessPass>();
		}

		public RTHandle __Gen_Wrap_305(ref PostProcessPasses P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<PostProcessPasses>();
			return call.GetAsType<RTHandle>(1);
		}

		public void __Gen_Wrap_306(ref PostProcessPasses P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<PostProcessPasses>();
		}

		public List<ScriptableRenderPass> __Gen_Wrap_307(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<ScriptableRenderPass>>();
		}

		public ScriptableRenderPassInput __Gen_Wrap_308(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ScriptableRenderPassInput)call.GetInt32();
		}

		public Renderer2D.RenderPassInputSummary __Gen_Wrap_309(object P0, ref RenderingData P1, ref CameraData P2)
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
			P1 = call.GetAsType<RenderingData>();
			P2 = call.GetAsType<CameraData>(1);
			return call.GetAsType<Renderer2D.RenderPassInputSummary>(2);
		}

		public void __Gen_Wrap_310(object P0, RenderTextureDescriptor P1, FilterMode P2)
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

		public ref RenderTargetBufferSystem.SwapBuffer __Gen_Wrap_311(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return ref call.GetAsType<ref RenderTargetBufferSystem.SwapBuffer>(0);
		}

		public UniversalRenderPipelineAsset __Gen_Wrap_312()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<UniversalRenderPipelineAsset>();
		}

		public Camera __Gen_Wrap_313(object P0)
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

		public List<ScriptableRendererFeature> __Gen_Wrap_314(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<ScriptableRendererFeature>>();
		}

		public void __Gen_Wrap_315(object P0, ref ScriptableRenderer P1)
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
			P1 = call.GetAsType<ScriptableRenderer>();
		}

		public ScriptableRenderer __Gen_Wrap_316(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ScriptableRenderer>();
		}

		public ScriptableRenderer __Gen_Wrap_317(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ScriptableRenderer>();
		}

		public void __Gen_Wrap_318(object P0, ref Renderer2D.RenderPassInputSummary P1, object P2, ref CameraData P3, bool P4, FilterMode P5, out RTHandle P6, out RTHandle P7)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P3);
			call.PushObject(null);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushObject(P2);
			call.PushRef(1);
			call.PushBoolean(P4);
			call.PushInt32((int)P5);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 4);
			P1 = call.GetAsType<Renderer2D.RenderPassInputSummary>();
			P3 = call.GetAsType<CameraData>(1);
			P6 = call.GetAsType<RTHandle>(2);
			P7 = call.GetAsType<RTHandle>(3);
		}

		public bool __Gen_Wrap_319(ref PostProcessPasses P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<PostProcessPasses>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_320(ref RenderTextureDescriptor P0, int P1, int P2)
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
			P0 = call.GetAsType<RenderTextureDescriptor>();
		}

		public ref RTHandle __Gen_Wrap_321(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return ref call.GetAsType<ref RTHandle>(0);
		}

		public void __Gen_Wrap_322(ref RenderTextureDescriptor P0, int P1, int P2, int P3)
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
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P0 = call.GetAsType<RenderTextureDescriptor>();
		}

		public HDRDebugViewPass __Gen_Wrap_323(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<HDRDebugViewPass>();
		}

		public void __Gen_Wrap_324(ref RenderTextureDescriptor P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderTextureDescriptor>();
		}

		public void __Gen_Wrap_325(object P0, ref CameraData P1, HDRDebugMode P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<CameraData>();
		}

		public bool __Gen_Wrap_326(ScriptableRenderPass P0)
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

		public void __Gen_Wrap_327(object P0, [In] ref PostProcessingData P1, out RenderTextureDescriptor P2, out FilterMode P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(null);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P2 = call.GetAsType<RenderTextureDescriptor>(1);
			P3 = (FilterMode)call.GetInt32(2);
		}

		public void __Gen_Wrap_328(object P0, [In] ref RTHandle P1)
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
		}

		public void __Gen_Wrap_329(object P0, ref CameraData P1, int P2)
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
			P1 = call.GetAsType<CameraData>();
		}

		public RenderTextureDescriptor __Gen_Wrap_330(RenderTextureDescriptor P0, int P1, int P2, GraphicsFormat P3, DepthBits P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<RenderTextureDescriptor>();
		}

		public void __Gen_Wrap_331(object P0, [In] ref RenderTextureDescriptor P1, [In] ref RTHandle P2, object P3, [In] ref RTHandle P4, [In] ref RTHandle P5, [In] ref RTHandle P6, bool P7, bool P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P4);
			call.PushObject(P5);
			call.PushObject(P6);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushObject(P3);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushBoolean(P7);
			call.PushBoolean(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 5);
		}

		public void __Gen_Wrap_332(object P0, [In] ref RTHandle P1, bool P2, bool P3, bool P4)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
		}

		public void __Gen_Wrap_333(object P0, RenderTextureDescriptor P1, object P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_334(object P0, ref ScriptableCullingParameters P1, ref CameraData P2)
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
			P1 = call.GetAsType<ScriptableCullingParameters>();
			P2 = call.GetAsType<CameraData>(1);
		}

		public PostProcessData __Gen_Wrap_335(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<PostProcessData>();
		}

		public int[] __Gen_Wrap_336()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<int[]>();
		}

		public float __Gen_Wrap_337(object P0, object P1)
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

		public MeshUtils.EdgePair __Gen_Wrap_338()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<MeshUtils.EdgePair>();
		}

		public void __Gen_Wrap_339(ref MeshUtils.Edge P0)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<MeshUtils.Edge>();
		}

		public MeshUtils.Edge __Gen_Wrap_340(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<MeshUtils.Edge>();
		}

		public MeshUtils.Vertex __Gen_Wrap_341(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<MeshUtils.Vertex>();
		}

		public MeshUtils.Edge __Gen_Wrap_342(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<MeshUtils.Edge>();
		}

		public MeshUtils.Face __Gen_Wrap_343(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<MeshUtils.Face>();
		}

		public void __Gen_Wrap_344(object P0, object P1, ContourOrientation P2)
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

		public object __Gen_Wrap_345(Vec3 P0, object P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetAsType<object>();
		}

		public void __Gen_Wrap_346(ref Vec3 P0, ref Vec3 P1, out Vec3 P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 3);
			P0 = call.GetAsType<Vec3>();
			P1 = call.GetAsType<Vec3>(1);
			P2 = call.GetAsType<Vec3>(2);
		}

		public int __Gen_Wrap_347(ref Vec3 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Vec3>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_348(ref Vec3 P0, int P1, float P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushSingle(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<Vec3>();
		}

		public void __Gen_Wrap_349(object P0, ref Vec3 P1)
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
			P1 = call.GetAsType<Vec3>();
		}

		public float __Gen_Wrap_350(ref Vec3 P0, int P1)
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
			P0 = call.GetAsType<Vec3>();
			return call.GetSingle(1);
		}

		public void __Gen_Wrap_351(ref Vec3 P0, ref Vec3 P1, out float P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 3);
			P0 = call.GetAsType<Vec3>();
			P1 = call.GetAsType<Vec3>(1);
			P2 = call.GetSingle(2);
		}

		public void __Gen_Wrap_352(ref Vec3 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Vec3>();
		}

		public float __Gen_Wrap_353(object P0, object P1, object P2)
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
			return call.GetSingle();
		}

		public void __Gen_Wrap_354(object P0, float P1, float P2, float P3)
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

		public Tess.ActiveRegion __Gen_Wrap_355(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Tess.ActiveRegion>();
		}

		public MeshUtils.Edge __Gen_Wrap_356(object P0, object P1, object P2)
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
			return call.GetAsType<MeshUtils.Edge>();
		}

		public Tess.ActiveRegion __Gen_Wrap_357(object P0, object P1, object P2)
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
			return call.GetAsType<Tess.ActiveRegion>();
		}

		public bool __Gen_Wrap_358(WindingRule P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_359(ref MeshUtils.Vertex P0, ref MeshUtils.Vertex P1)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<MeshUtils.Vertex>();
			P1 = call.GetAsType<MeshUtils.Vertex>(1);
		}

		public float __Gen_Wrap_360(float P0, float P1, float P2, float P3)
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

		public void __Gen_Wrap_361(object P0, object P1, object P2, object P3, object P4)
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
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_362(object P0, object P1, object P2, object P3, out float P4, out float P5)
		{
			Call call = Call.Begin();
			call.PushSingle(0f);
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P4 = call.GetSingle();
			P5 = call.GetSingle(1);
		}

		public void __Gen_Wrap_363(object P0, object P1, object P2, object P3, object P4, object P5)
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
			call.PushObject(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_364(object P0, object P1, object P2, object P3, object P4, bool P5)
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
			call.PushObject(P4);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_365(object P0, ElementType P1, int P2)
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

		public void __Gen_Wrap_366(object P0, WindingRule P1, ElementType P2, int P3, object P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public int __Gen_Wrap_367(int P0)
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

		public ContourVertex[] __Gen_Wrap_368(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ContourVertex[]>();
		}

		public Vector3 __Gen_Wrap_369(ContourVertex P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector3>();
		}

		public Color __Gen_Wrap_370(ContourVertex P0)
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

		public void __Gen_Wrap_371(int P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_372(ref ShadowUtility.Edge P0, int P1, int P2)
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
			P0 = call.GetAsType<ShadowUtility.Edge>();
		}

		public ShadowUtility.Edge __Gen_Wrap_373(int P0, int P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetAsType<ShadowUtility.Edge>();
		}

		public int __Gen_Wrap_374(ref ShadowUtility.Edge P0, ShadowUtility.Edge P1, ShadowUtility.Edge P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<ShadowUtility.Edge>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_375(ref ShadowUtility.Edge P0, ShadowUtility.Edge P1)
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
			P0 = call.GetAsType<ShadowUtility.Edge>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_376(int P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public CompositeShadowCaster2D __Gen_Wrap_377(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<CompositeShadowCaster2D>();
		}

		public bool __Gen_Wrap_378(object P0, ref ShadowCasterGroup2D P1)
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
			P1 = call.GetAsType<ShadowCasterGroup2D>();
			return call.GetBoolean(1);
		}

		public ScriptableRendererData __Gen_Wrap_379(object P0, RendererType P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ScriptableRendererData>();
		}

		public RenderPipeline __Gen_Wrap_380(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderPipeline>();
		}

		public Material __Gen_Wrap_381(object P0, DefaultMaterialType P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Material>();
		}

		public ScriptableRendererData __Gen_Wrap_382(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ScriptableRendererData>();
		}

		public GraphicsFormat __Gen_Wrap_383(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (GraphicsFormat)call.GetInt32();
		}

		public StoreActionsOptimization __Gen_Wrap_384(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (StoreActionsOptimization)call.GetInt32();
		}

		public void __Gen_Wrap_385(object P0, StoreActionsOptimization P1)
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

		public HDRColorBufferPrecision __Gen_Wrap_386(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (HDRColorBufferPrecision)call.GetInt32();
		}

		public void __Gen_Wrap_387(object P0, HDRColorBufferPrecision P1)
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

		public float __Gen_Wrap_388()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetSingle();
		}

		public LODCrossFadeDitheringType __Gen_Wrap_389(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (LODCrossFadeDitheringType)call.GetInt32();
		}

		public UpscalingFilterSelection __Gen_Wrap_390(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (UpscalingFilterSelection)call.GetInt32();
		}

		public void __Gen_Wrap_391(object P0, UpscalingFilterSelection P1)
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

		public ShEvalMode __Gen_Wrap_392(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ShEvalMode)call.GetInt32();
		}

		public void __Gen_Wrap_393(object P0, ShEvalMode P1)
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

		public LightRenderingMode __Gen_Wrap_394(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (LightRenderingMode)call.GetInt32();
		}

		public void __Gen_Wrap_395(object P0, LightRenderingMode P1)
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

		public int __Gen_Wrap_396()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetInt32();
		}

		public int __Gen_Wrap_397(object P0, int P1)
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

		public LightCookieResolution __Gen_Wrap_398(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (LightCookieResolution)call.GetInt32();
		}

		public void __Gen_Wrap_399(object P0, LightCookieResolution P1)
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

		public void __Gen_Wrap_400(object P0, Vector3 P1)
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

		public SoftShadowQuality __Gen_Wrap_401(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (SoftShadowQuality)call.GetInt32();
		}

		public void __Gen_Wrap_402(object P0, SoftShadowQuality P1)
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

		public VolumeFrameworkUpdateMode __Gen_Wrap_403(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (VolumeFrameworkUpdateMode)call.GetInt32();
		}

		public PipelineDebugLevel __Gen_Wrap_404(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (PipelineDebugLevel)call.GetInt32();
		}

		public ColorGradingMode __Gen_Wrap_405(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ColorGradingMode)call.GetInt32();
		}

		public void __Gen_Wrap_406(object P0, ColorGradingMode P1)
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

		public string __Gen_Wrap_407(ShaderPathID P0)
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

		public UniversalRenderPipelineGlobalSettings __Gen_Wrap_408()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<UniversalRenderPipelineGlobalSettings>();
		}

		public string[] __Gen_Wrap_409(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<string[]>();
		}

		public UniversalRenderPipelineAsset.TextureResources __Gen_Wrap_410(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UniversalRenderPipelineAsset.TextureResources>();
		}

		public bool __Gen_Wrap_411(object P0, bool P1)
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

		public UniversalRenderPipelineAsset.CustomSplitProcessingData __Gen_Wrap_412(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UniversalRenderPipelineAsset.CustomSplitProcessingData>();
		}

		public UnityEngine.Rendering.ShaderVariantLogLevel __Gen_Wrap_413(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (UnityEngine.Rendering.ShaderVariantLogLevel)call.GetInt32();
		}

		public UnityEngine.Rendering.Universal.ShaderVariantLogLevel __Gen_Wrap_414(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (UnityEngine.Rendering.Universal.ShaderVariantLogLevel)call.GetInt32();
		}

		public void __Gen_Wrap_415(object P0, UnityEngine.Rendering.ShaderVariantLogLevel P1)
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

		public void __Gen_Wrap_416(object P0, UnityEngine.Rendering.Universal.ShaderVariantLogLevel P1)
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

		public ShadowCascadesOption __Gen_Wrap_417(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ShadowCascadesOption)call.GetInt32();
		}

		public void __Gen_Wrap_418(object P0, ShadowCascadesOption P1)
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

		public bool __Gen_Wrap_419(object P0, ref Color P1)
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

		public IDebugDisplaySettingsPanelDisposable __Gen_Wrap_420(object P0)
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

		public DebugUI.Widget __Gen_Wrap_421()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<DebugUI.Widget>();
		}

		public DebugUI.Flags __Gen_Wrap_422(object P0)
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

		public void __Gen_Wrap_423(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public DebugUI.Widget __Gen_Wrap_424(object P0)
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

		public Enum __Gen_Wrap_425()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Enum>();
		}

		public void __Gen_Wrap_426(Enum P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public DebugDisplaySettingsMaterial.AlbedoDebugValidationPreset __Gen_Wrap_427(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (DebugDisplaySettingsMaterial.AlbedoDebugValidationPreset)call.GetInt32();
		}

		public void __Gen_Wrap_428(object P0, DebugDisplaySettingsMaterial.AlbedoDebugValidationPreset P1)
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

		public void __Gen_Wrap_429(DebugUI.Field<int> P0, int P1)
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

		public Color __Gen_Wrap_430()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<Color>();
		}

		public void __Gen_Wrap_431(Color P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_432(float P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public DebugWireframeMode __Gen_Wrap_433(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (DebugWireframeMode)call.GetInt32();
		}

		public void __Gen_Wrap_434(object P0, DebugWireframeMode P1)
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

		public void __Gen_Wrap_435(object P0, DebugOverdrawMode P1)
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

		public DebugDisplaySettingsLighting __Gen_Wrap_436(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DebugDisplaySettingsLighting>();
		}

		public bool __Gen_Wrap_437(object P0, out DebugFullScreenMode P1, out int P2)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P1 = (DebugFullScreenMode)call.GetInt32();
			P2 = call.GetInt32(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_438(object P0, out DebugFullScreenMode P1)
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
			P1 = (DebugFullScreenMode)call.GetInt32();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_439(object P0, RenderTargetIdentifier P1, Rect P2, bool P3)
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
		}

		public void __Gen_Wrap_440(object P0, object P1, ref CameraData P2, bool P3)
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
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<CameraData>();
		}

		public IEnumerator<DebugRenderSetup> __Gen_Wrap_441(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<IEnumerator<DebugRenderSetup>>();
		}

		public IEnumerator __Gen_Wrap_442(object P0)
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

		public object __Gen_Wrap_443(object P0)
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

		public Type __Gen_Wrap_444(object P0)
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

		public VolumeStack __Gen_Wrap_445(object P0)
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

		public void __Gen_Wrap_446(object P0, [In] ref CameraData P1, object P2)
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

		public void __Gen_Wrap_447(object P0, [In] ref CameraData P1)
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

		public Material __Gen_Wrap_448(object P0, object P1)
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

		public void __Gen_Wrap_449(object P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public DecalScaleMode __Gen_Wrap_450(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (DecalScaleMode)call.GetInt32();
		}

		public void __Gen_Wrap_451(object P0, DecalScaleMode P1)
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

		public Vector4 __Gen_Wrap_452(object P0)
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

		public void __Gen_Wrap_453(object P0, ref TransformAccessArray P1, object P2, int P3)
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
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P1 = call.GetAsType<TransformAccessArray>();
		}

		public void __Gen_Wrap_454(object P0, object P1, object P2, object P3, int P4)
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

		public void __Gen_Wrap_455(object P0, [In] ref CameraData P1, object P2, object P3, object P4)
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
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
		}

		public void __Gen_Wrap_456(object P0, [In] ref CameraData P1, object P2, object P3, object P4, int P5)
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
			call.PushObject(P3);
			call.PushObject(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
		}

		public bool __Gen_Wrap_457(object P0, DecalEntity P1)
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

		public DecalEntity __Gen_Wrap_458(object P0, int P1, int P2)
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
			return call.GetAsType<DecalEntity>();
		}

		public void __Gen_Wrap_459(object P0, DecalEntity P1)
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

		public DecalEntityIndexer.DecalEntityItem __Gen_Wrap_460(object P0, DecalEntity P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DecalEntityIndexer.DecalEntityItem>();
		}

		public void __Gen_Wrap_461(object P0, DecalEntity P1, int P2)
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

		public uint __Gen_Wrap_462(uint P0)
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

		public void __Gen_Wrap_463(object P0, DecalEntity P1, object P2)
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

		public DecalEntity __Gen_Wrap_464(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<DecalEntity>();
		}

		public int __Gen_Wrap_465(DecalEntityManager.CombinedChunks P0, DecalEntityManager.CombinedChunks P1)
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

		public ulong __Gen_Wrap_466(object P0)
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

		public void __Gen_Wrap_467(object P0, object P1, RenderTextureDescriptor P2)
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

		public void __Gen_Wrap_468(object P0, [In] ref RenderingData P1)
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

		public RenderTargetIdentifier[] __Gen_Wrap_469(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderTargetIdentifier[]>();
		}

		public RTHandle[] __Gen_Wrap_470(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RTHandle[]>();
		}

		public RenderBufferStoreAction[] __Gen_Wrap_471(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderBufferStoreAction[]>();
		}

		public RenderBufferStoreAction __Gen_Wrap_472(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (RenderBufferStoreAction)call.GetInt32();
		}

		public bool[] __Gen_Wrap_473(object P0)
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

		public ClearFlag __Gen_Wrap_474(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ClearFlag)call.GetInt32();
		}

		public void __Gen_Wrap_475(object P0, RenderBufferStoreAction P1, uint P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushUInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_476(object P0, RenderBufferStoreAction P1)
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

		public void __Gen_Wrap_477(object P0, object P1, bool P2)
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

		public void __Gen_Wrap_478(object P0, RenderTargetIdentifier P1)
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

		public void __Gen_Wrap_479(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2)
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

		public void __Gen_Wrap_480(object P0, object P1, RenderTargetIdentifier P2)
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

		public void __Gen_Wrap_481(object P0, ClearFlag P1, Color P2)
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

		public void __Gen_Wrap_482(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, RenderTargetIdentifier P4, RenderBufferLoadAction P5, RenderBufferStoreAction P6, ClearFlag P7, Color P8)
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

		public void __Gen_Wrap_483(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, ClearFlag P3, Color P4)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_484(object P0, object P1, RenderTargetIdentifier P2, RenderTargetIdentifier P3, object P4, int P5)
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

		public void __Gen_Wrap_485(object P0, object P1, ref RenderingData P2, object P3, int P4)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_486(object P0, object P1, ref RenderingData P2, object P3, object P4, int P5)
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
			call.PushObject(P4);
			call.PushInt32(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public int __Gen_Wrap_487(RenderPassEvent P0)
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

		public ScriptableRenderer.RenderPassDescriptor __Gen_Wrap_488(object P0, ref CameraData P1, object P2)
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
			P1 = call.GetAsType<CameraData>();
			return call.GetAsType<ScriptableRenderer.RenderPassDescriptor>(1);
		}

		public Hash128 __Gen_Wrap_489(int P0, int P1, int P2, int P3, uint P4)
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
			call.PushUInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<Hash128>();
		}

		public Hash128 __Gen_Wrap_490(ScriptableRenderer.RenderPassDescriptor P0, uint P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushUInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<Hash128>();
		}

		public void __Gen_Wrap_491(object P0, ref CameraData P1, bool P2)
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
			P1 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_492(object P0, object P1, ref CameraData P2)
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
			P2 = call.GetAsType<CameraData>();
		}

		public GraphicsFormat __Gen_Wrap_493(bool P0, HDRColorBufferPrecision P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			call.PushInt32((int)P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return (GraphicsFormat)call.GetInt32();
		}

		public int __Gen_Wrap_494(RenderTargetIdentifier P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetInt32();
		}

		public void __Gen_Wrap_495(object P0, object P1, ref CameraData P2, bool P3, ClearFlag P4)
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
			call.PushBoolean(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<CameraData>();
		}

		public int __Gen_Wrap_496(int P0, AttachmentDescriptor P1, object P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public void __Gen_Wrap_497(object P0, object P1, ref CameraData P2, object P3, object P4, ClearFlag P5, Color P6)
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
			call.PushObject(P4);
			call.PushInt32((int)P5);
			call.PushValueType(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P2 = call.GetAsType<CameraData>();
		}

		public AttachmentDescriptor __Gen_Wrap_498()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<AttachmentDescriptor>();
		}

		public void __Gen_Wrap_499(object P0, ScriptableRenderContext P1, object P2, ref CameraData P3, ref RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P3 = call.GetAsType<CameraData>();
			P4 = call.GetAsType<RenderingData>(1);
		}

		public bool __Gen_Wrap_500(object P0, CameraRenderType P1)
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

		public Matrix4x4 __Gen_Wrap_501(ref CameraData P0, bool P1, int P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushBoolean(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<Matrix4x4>(1);
		}

		public void __Gen_Wrap_502(object P0, ref CameraData P1, bool P2, bool P3)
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
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P1 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_503([In] ref Matrix4x4 P0, out Vector3 P1, out Vector3 P2, out float P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 4);
			P1 = call.GetAsType<Vector3>(1);
			P2 = call.GetAsType<Vector3>(2);
			P3 = call.GetSingle(3);
		}

		public void __Gen_Wrap_504(object P0, object P1, [In] ref CameraData P2, bool P3)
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
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
		}

		public void __Gen_Wrap_505(RenderTargetIdentifier P0, RenderTargetIdentifier P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public void __Gen_Wrap_506(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, RenderTargetIdentifier P3)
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

		public void __Gen_Wrap_507(object P0, object P1, ScriptableRenderContext P2, ref RenderingData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_508(ScriptableRenderer.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_509(ScriptableRenderer.VFXProcessCameraPassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_510(object P0, object P1, ref RenderingData P2, bool P3)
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
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_511(ScriptableRenderer.DrawGizmosPassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_512(object P0, object P1, TextureHandle P2, TextureHandle P3, GizmoSubset P4, ref RenderingData P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushInt32((int)P4);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P5 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_513(object P0, bool P1, RenderingData P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushValueType(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
		}

		public void __Gen_Wrap_514(object P0, object P1, ScriptableRenderContext P2, ref RenderingData P3, RenderPassEvent P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushRef(0);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P3 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_515(object P0, ScriptableRenderContext P1, ref CameraData P2, object P3, object P4)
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
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_516(object P0, object P1, [In] ref RenderingData P2)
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
		}

		public int __Gen_Wrap_517(ref ScriptableRenderer.RenderBlocks P0, int P1)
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
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks>();
			return call.GetInt32(1);
		}

		public ScriptableRenderer.RenderBlocks.BlockRange __Gen_Wrap_518(ref ScriptableRenderer.RenderBlocks P0, int P1)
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
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks>();
			return call.GetAsType<ScriptableRenderer.RenderBlocks.BlockRange>(1);
		}

		public ScriptableRenderer.RenderBlocks.BlockRange __Gen_Wrap_519(ref ScriptableRenderer.RenderBlocks.BlockRange P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks.BlockRange>();
			return call.GetAsType<ScriptableRenderer.RenderBlocks.BlockRange>(1);
		}

		public int __Gen_Wrap_520(ref ScriptableRenderer.RenderBlocks.BlockRange P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks.BlockRange>();
			return call.GetInt32(1);
		}

		public ClearFlag __Gen_Wrap_521(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return (ClearFlag)call.GetInt32(1);
		}

		public int __Gen_Wrap_522(object P0, RenderTargetIdentifier P1)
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

		public uint __Gen_Wrap_523(object P0, RenderTargetIdentifier P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetUInt32();
		}

		public void __Gen_Wrap_524(object P0, object P1, RenderTargetIdentifier P2, ClearFlag P3, Color P4)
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

		public void __Gen_Wrap_525(object P0, object P1, object P2, ClearFlag P3, Color P4)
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

		public bool __Gen_Wrap_526(ref ScriptableRenderer.RTHandleRenderTargetIdentifierCompat P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ScriptableRenderer.RTHandleRenderTargetIdentifierCompat>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_527(object P0, object P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, object P4, RenderBufferLoadAction P5, RenderBufferStoreAction P6, ClearFlag P7, Color P8)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9);
		}

		public void __Gen_Wrap_528(object P0, object P1, object P2, ClearFlag P3, Color P4, RenderBufferStoreAction P5, RenderBufferStoreAction P6)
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
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_529(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, ClearFlag P3, Color P4, RenderBufferStoreAction P5, RenderBufferStoreAction P6)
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
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_530(object P0, object P1, object P2, ref CameraData P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<CameraData>();
		}

		public XRPassUniversal __Gen_Wrap_531(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<XRPassUniversal>(1);
		}

		public void __Gen_Wrap_532(object P0, ScriptableRenderContext P1, object P2, ref RenderingData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<RenderingData>();
		}

		public bool __Gen_Wrap_533(ref ScriptableRenderer.RenderBlocks.BlockRange P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks.BlockRange>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_534(ref ScriptableRenderer.RenderBlocks.BlockRange P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks.BlockRange>();
		}

		public void __Gen_Wrap_535(object P0, int P1, [In] ref ScriptableRenderer.RenderBlocks P2, ScriptableRenderContext P3, ref RenderingData P4, bool P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushValueType(P3);
			call.PushRef(1);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P4 = call.GetAsType<RenderingData>(1);
		}

		public void __Gen_Wrap_536(object P0, object P1, ScriptableRenderContext P2, ref CameraData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_537(object P0, ScriptableRenderContext P1, bool P2, RenderingData P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushBoolean(P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_538(ref ScriptableRenderer.RenderBlocks P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks>();
		}

		public void __Gen_Wrap_539(object P0, object P1, [In] ref CameraData P2)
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
		}

		public void __Gen_Wrap_540(object P0, ref RenderingData P1)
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
			P1 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_541(object P0, CameraRenderType P1)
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

		public void __Gen_Wrap_542(object P0, RenderTargetIdentifier P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, ClearFlag P4, Color P5)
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

		public void __Gen_Wrap_543(object P0, object P1, RenderBufferLoadAction P2, RenderBufferStoreAction P3, ClearFlag P4, Color P5)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_544(object P0, ScriptableRenderContext P1, object P2, GizmoSubset P3, ref RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushInt32((int)P3);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_545(ref ScriptableRenderer.RenderBlocks P0, object P1)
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
			P0 = call.GetAsType<ScriptableRenderer.RenderBlocks>();
		}

		public void __Gen_Wrap_546(object P0, LayerMask P1)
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

		public StencilStateData __Gen_Wrap_547(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<StencilStateData>();
		}

		public RenderingMode __Gen_Wrap_548(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (RenderingMode)call.GetInt32();
		}

		public void __Gen_Wrap_549(object P0, RenderingMode P1)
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

		public bool __Gen_Wrap_550(ref LightCookieManager.Settings.AtlasSettings P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightCookieManager.Settings.AtlasSettings>();
			return call.GetBoolean(1);
		}

		public LightCookieManager.LightCookieShaderFormat __Gen_Wrap_551(object P0, GraphicsFormat P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (LightCookieManager.LightCookieShaderFormat)call.GetInt32();
		}

		public void __Gen_Wrap_552(object P0, ref UniversalAdditionalLightData P1, ref Matrix4x4 P2)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P1 = call.GetAsType<UniversalAdditionalLightData>();
			P2 = call.GetAsType<Matrix4x4>(1);
		}

		public bool __Gen_Wrap_553(object P0, object P1, ref VisibleLight P2)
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
			P2 = call.GetAsType<VisibleLight>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_554(object P0, ref LightData P1, object P2)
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
			P1 = call.GetAsType<LightData>();
			return call.GetInt32(1);
		}

		public uint __Gen_Wrap_555(object P0, ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> P1)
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
			P1 = call.GetAsType<LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping>>();
			return call.GetUInt32(1);
		}

		public int __Gen_Wrap_556(object P0, float P1)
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

		public void __Gen_Wrap_557(object P0, ref Vector4 P1, float P2, ref Vector2 P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushSingle(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P1 = call.GetAsType<Vector4>();
			P3 = call.GetAsType<Vector2>(1);
		}

		public void __Gen_Wrap_558(object P0, ref Vector4 P1, object P2, ref Vector2 P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushObject(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P1 = call.GetAsType<Vector4>();
			P3 = call.GetAsType<Vector2>(1);
		}

		public Vector4 __Gen_Wrap_559(object P0, object P1, object P2, int P3)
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
			return call.GetAsType<Vector4>();
		}

		public int __Gen_Wrap_560(object P0, object P1, ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> P2, object P3, int P4)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping>>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_561(object P0, object P1, ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> P2, object P3)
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
			P2 = call.GetAsType<LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping>>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_562(ref LightCookieManager.ShaderBitArray P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_563(ref LightCookieManager.ShaderBitArray P0, int P1)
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
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
		}

		public Matrix4x4[] __Gen_Wrap_564(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Matrix4x4[]>();
		}

		public LightCookieManager.ShaderBitArray __Gen_Wrap_565(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<LightCookieManager.ShaderBitArray>();
		}

		public Vector4[] __Gen_Wrap_566(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector4[]>();
		}

		public float[] __Gen_Wrap_567(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<float[]>();
		}

		public void __Gen_Wrap_568(ref LightCookieManager.ShaderBitArray P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
		}

		public void __Gen_Wrap_569(ref LightCookieManager.ShaderBitArray P0, int P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
		}

		public float[] __Gen_Wrap_570(ref LightCookieManager.ShaderBitArray P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
			return call.GetAsType<float[]>(1);
		}

		public void __Gen_Wrap_571(object P0, object P1, ref LightData P2, ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> P3, ref LightCookieManager.WorkSlice<Vector4> P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P2 = call.GetAsType<LightData>();
			P3 = call.GetAsType<LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping>>(1);
			P4 = call.GetAsType<LightCookieManager.WorkSlice<Vector4>>(2);
		}

		public bool __Gen_Wrap_572(object P0, object P1, ref LightData P2)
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
			P2 = call.GetAsType<LightData>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_573(object P0, ScriptableRenderContext P1, object P2, ref LightData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<LightData>();
		}

		public LightCookieManager.Settings __Gen_Wrap_574()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<LightCookieManager.Settings>();
		}

		public void __Gen_Wrap_575(ref LightCookieManager.ShaderBitArray P0, int P1, out int P2, out int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
			P2 = call.GetInt32(1);
			P3 = call.GetInt32(2);
		}

		public bool __Gen_Wrap_576(ref LightCookieManager.ShaderBitArray P0, int P1)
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
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
			return call.GetBoolean(1);
		}

		public string __Gen_Wrap_577(ref LightCookieManager.ShaderBitArray P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightCookieManager.ShaderBitArray>();
			return call.GetAsType<string>(1);
		}

		public uint2 __Gen_Wrap_578(uint P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushUInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<uint2>();
		}

		public uint2 __Gen_Wrap_579(ref BuddyAllocation P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BuddyAllocation>();
			return call.GetAsType<uint2>(1);
		}

		public ref BuddyAllocator.Header __Gen_Wrap_580(ref BuddyAllocator P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BuddyAllocator>();
			return ref call.GetAsType<ref BuddyAllocator.Header>(1);
		}

		public NativeArray<int> __Gen_Wrap_581(ref BuddyAllocator P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BuddyAllocator>();
			return call.GetAsType<NativeArray<int>>(1);
		}

		public NativeArray<ulong> __Gen_Wrap_582(ref BuddyAllocator P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BuddyAllocator>();
			return call.GetAsType<NativeArray<ulong>>(1);
		}

		public int __Gen_Wrap_583(int P0, int P1)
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

		public NativeArray<ulong> __Gen_Wrap_584(ref BuddyAllocator P0, int P1)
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
			P0 = call.GetAsType<BuddyAllocator>();
			return call.GetAsType<NativeArray<ulong>>(1);
		}

		public NativeArray<int> __Gen_Wrap_585(ref BuddyAllocator P0, int P1)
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
			P0 = call.GetAsType<BuddyAllocator>();
			return call.GetAsType<NativeArray<int>>(1);
		}

		public int __Gen_Wrap_586(ref BuddyAllocator P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BuddyAllocator>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_587(ref BuddyAllocator P0, int P1, out BuddyAllocation P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P0 = call.GetAsType<BuddyAllocator>();
			P2 = call.GetAsType<BuddyAllocation>(1);
			return call.GetBoolean(2);
		}

		public void __Gen_Wrap_588(ref BuddyAllocator P0, BuddyAllocation P1)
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
			P0 = call.GetAsType<BuddyAllocator>();
		}

		public void __Gen_Wrap_589(ref BuddyAllocator P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<BuddyAllocator>();
		}

		public Matrix4x4 __Gen_Wrap_590(object P0)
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

		public int __Gen_Wrap_591(object P0, ref CameraData P1)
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
			P1 = call.GetAsType<CameraData>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_592(object P0, ref CameraData P1)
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
			P1 = call.GetAsType<CameraData>();
		}

		public IDisposable __Gen_Wrap_593(object P0, object P1, object P2)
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
			return call.GetAsType<IDisposable>();
		}

		public SceneColorCapturePass.CaptureRequest __Gen_Wrap_594([In] ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			return call.GetAsType<SceneColorCapturePass.CaptureRequest>(1);
		}

		public bool __Gen_Wrap_595([In] ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_596(ScriptableRenderContext P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public RenderTargetIdentifier __Gen_Wrap_597(ref RenderingData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderingData>();
			return call.GetAsType<RenderTargetIdentifier>(1);
		}

		public TextureHandle __Gen_Wrap_598(object P0, RenderTextureDescriptor P1, object P2, bool P3, FilterMode P4, TextureWrapMode P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushBoolean(P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<TextureHandle>();
		}

		public void __Gen_Wrap_599(DrawScreenSpaceUIPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_600(object P0, object P1, int P2, out TextureHandle P3, ref RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P3 = call.GetAsType<TextureHandle>();
			P4 = call.GetAsType<RenderingData>(1);
		}

		public void __Gen_Wrap_601(object P0, object P1, [In] ref TextureHandle P2, [In] ref TextureHandle P3, ref RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P4 = call.GetAsType<RenderingData>(2);
		}

		public void __Gen_Wrap_602(DrawSkyboxPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_603(object P0, object P1, TextureHandle P2, TextureHandle P3, ref RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<RenderingData>();
		}

		public HDROutputUtils.HDRDisplayInformation __Gen_Wrap_604(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<HDROutputUtils.HDRDisplayInformation>(1);
		}

		public ColorGamut __Gen_Wrap_605(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return (ColorGamut)call.GetInt32(1);
		}

		public void __Gen_Wrap_606(HDROutputUtils.HDRDisplayInformation P0, ColorGamut P1, object P2, out Vector4 P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32((int)P1);
			call.PushObject(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<Vector4>();
		}

		public Vector4 __Gen_Wrap_607(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<Vector4>(1);
		}

		public void __Gen_Wrap_608(object P0, ref CameraData P1, object P2, object P3, RenderBufferLoadAction P4, RenderBufferStoreAction P5, object P6, int P7)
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
			call.PushObject(P3);
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushObject(P6);
			call.PushInt32(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 1);
			P1 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_609(InvokeOnRenderObjectCallbackPass.PassData P0, RenderGraphContext P1)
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

		public MotionVectorsPersistentData __Gen_Wrap_610(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<MotionVectorsPersistentData>();
		}

		public void __Gen_Wrap_611(ScriptableRenderContext P0, object P1, ref RenderingData P2, object P3, object P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_612(ScriptableRenderContext P0, object P1, ref RenderingData P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public DrawingSettings __Gen_Wrap_613(ref RenderingData P0, object P1)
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
			P0 = call.GetAsType<RenderingData>();
			return call.GetAsType<DrawingSettings>(1);
		}

		public void __Gen_Wrap_614(ScriptableRenderContext P0, ref RenderingData P1, object P2, object P3, object P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<RenderingData>();
		}

		public bool __Gen_Wrap_615(ScriptableRenderContext P0, object P1, ref RenderingData P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<RenderingData>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_616(MotionVectorRenderPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_617(object P0, object P1, ref TextureHandle P2, [In] ref TextureHandle P3, [In] ref TextureHandle P4, ref RenderingData P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			call.PushValueType(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 4);
			P2 = call.GetAsType<TextureHandle>();
			P5 = call.GetAsType<RenderingData>(3);
		}

		public RenderTextureDescriptor __Gen_Wrap_618(object P0, int P1, int P2, GraphicsFormat P3, DepthBits P4)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetAsType<RenderTextureDescriptor>();
		}

		public RenderTextureDescriptor __Gen_Wrap_619(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderTextureDescriptor>();
		}

		public void __Gen_Wrap_620(object P0, [In] ref RenderTextureDescriptor P1, [In] ref RTHandle P2, bool P3, [In] ref RTHandle P4, [In] ref RTHandle P5, [In] ref RTHandle P6, [In] ref RTHandle P7, bool P8, bool P9, bool P10)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P4);
			call.PushObject(P5);
			call.PushObject(P6);
			call.PushObject(P7);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushBoolean(P3);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushBoolean(P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 12 : 11, 6);
		}

		public void __Gen_Wrap_621(object P0, object P1, int P2, int P3, object P4)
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
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_622(object P0, ref CameraData P1, object P2)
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
			P1 = call.GetAsType<CameraData>();
		}

		public int __Gen_Wrap_623(object P0, int P1, int P2, int P3, object P4)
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
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetInt32();
		}

		public void __Gen_Wrap_624(object P0, HDROutputUtils.HDRDisplayInformation P1, ColorGamut P2, object P3, HDROutputUtils.Operation P4)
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
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_625(object P0, object P1, Rect P2, object P3, RenderBufferLoadAction P4, RenderBufferStoreAction P5, object P6, RenderBufferLoadAction P7, RenderBufferStoreAction P8, ClearFlag P9, Color P10, object P11, int P12)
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
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushObject(P6);
			call.PushInt32((int)P7);
			call.PushInt32((int)P8);
			call.PushInt32((int)P9);
			call.PushValueType(P10);
			call.PushObject(P11);
			call.PushInt32(P12);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 14 : 13);
		}

		public void __Gen_Wrap_626(object P0, object P1, Rect P2, object P3, RenderBufferLoadAction P4, RenderBufferStoreAction P5, ClearFlag P6, Color P7, object P8, int P9)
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
			call.PushInt32((int)P4);
			call.PushInt32((int)P5);
			call.PushInt32((int)P6);
			call.PushValueType(P7);
			call.PushObject(P8);
			call.PushInt32(P9);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 11 : 10);
		}

		public void __Gen_Wrap_627(object P0, ref CameraData P1, object P2, object P3, object P4)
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
			call.PushObject(P3);
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_628(object P0, object P1, object P2, object P3, object P4, Rect P5)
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
			call.PushObject(P4);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public float __Gen_Wrap_629(float P0, float P1)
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

		public void __Gen_Wrap_630(object P0, int P1, float P2, float P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public float __Gen_Wrap_631(object P0, object P1, Vector3 P2)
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
			return call.GetSingle();
		}

		public void __Gen_Wrap_632(AsyncGPUReadbackRequest P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
		}

		public void __Gen_Wrap_633(object P0, object P1, object P2, RenderTargetIdentifier P3, bool P4, float P5, float P6)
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
			call.PushBoolean(P4);
			call.PushSingle(P5);
			call.PushSingle(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public float __Gen_Wrap_634(Light P0, Camera P1, Vector3 P2)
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
			return call.GetSingle();
		}

		public void __Gen_Wrap_635(ref Material P0, object P1, object P2)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<Material>();
		}

		public void __Gen_Wrap_636(object P0, object P1, object P2, object P3, ref CameraData P4)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<CameraData>();
		}

		public Vector2 __Gen_Wrap_637(object P0, object P1)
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

		public Vector2 __Gen_Wrap_638(object P0, object P1, float P2)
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
			return call.GetAsType<Vector2>();
		}

		public void __Gen_Wrap_639(object P0, object P1, bool P2, object P3, object P4)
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
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_640(object P0, object P1, ref RenderingData P2, object P3)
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
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_641(object P0, object P1, object P2, Color P3, Vector4 P4)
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
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
		}

		public void __Gen_Wrap_642(object P0, object P1, object P2, object P3, object P4, object P5, out RTHandle P6, bool P7)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			call.PushObject(P5);
			call.PushRef(0);
			call.PushBoolean(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 1);
			P6 = call.GetAsType<RTHandle>();
		}

		public void __Gen_Wrap_643(object P0, object P1, ref RenderingData P2, object P3, object P4)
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
			call.PushObject(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public RenderTextureFormat __Gen_Wrap_644(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (RenderTextureFormat)call.GetInt32();
		}

		public RTHandle[] __Gen_Wrap_645(object P0, int P1, object P2)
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
			return call.GetAsType<RTHandle[]>();
		}

		public void __Gen_Wrap_646(object P0, float P1, float P2, ref int P3, ref float P4)
		{
			Call call = Call.Begin();
			call.PushInt32(P3);
			call.PushSingle(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P3 = call.GetInt32();
			P4 = call.GetSingle(1);
		}

		public void __Gen_Wrap_647(object P0, CameraData P1, RenderTextureFormat P2, int P3, bool P4, RenderDimension P5)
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
			call.PushBoolean(P4);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public int __Gen_Wrap_648(bool P0, int P1, int P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return call.GetInt32();
		}

		public void __Gen_Wrap_649(object P0, CameraData P1, object P2, RenderDimension P3, int P4, RenderTextureFormat P5, int P6, bool P7)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushInt32((int)P5);
			call.PushInt32(P6);
			call.PushBoolean(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8);
		}

		public void __Gen_Wrap_650(object P0, object P1, Vector2 P2, bool P3)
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

		public void __Gen_Wrap_651(object P0, object P1, float P2, bool P3)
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
		}

		public void __Gen_Wrap_652(object P0, object P1, Vector4 P2, bool P3)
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

		public void __Gen_Wrap_653(HighQualityBloom.LensFlareStyle P0, object P1)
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

		public void __Gen_Wrap_654(object P0, object P1, Vector3 P2, bool P3)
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

		public void __Gen_Wrap_655(HighQualityBloom.GlareStyle P0, object P1)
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

		public Vector4 __Gen_Wrap_656(object P0, Vector4 P1)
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

		public Vector2 __Gen_Wrap_657(object P0, float P1)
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

		public void __Gen_Wrap_658(object P0, object P1, object P2, bool P3)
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

		public PostProcessPass.MaterialKeywords __Gen_Wrap_659(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (PostProcessPass.MaterialKeywords)call.GetInt32();
		}

		public void __Gen_Wrap_660(object P0, PostProcessPass.MaterialKeywords P1, bool P2)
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

		public bool __Gen_Wrap_661(object P0, [In] ref RenderTextureDescriptor P1, object P2)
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
			return call.GetBoolean(1);
		}

		public RTHandle __Gen_Wrap_662(object P0, [In] ref RenderTextureDescriptor P1, object P2)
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
			return call.GetAsType<RTHandle>(1);
		}

		public bool __Gen_Wrap_663(object P0, ref RTHandle P1, [In] ref RenderTextureDescriptor P2, FilterMode P3, TextureWrapMode P4, bool P5, int P6, float P7, object P8)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			call.PushSingle(P7);
			call.PushObject(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 2);
			P1 = call.GetAsType<RTHandle>();
			return call.GetBoolean(2);
		}

		public RenderDimension __Gen_Wrap_664(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderDimension>();
		}

		public void __Gen_Wrap_665(object P0, object P1, object P2, object P3, bool P4, int P5, Rect P6)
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
			call.PushInt32(P5);
			call.PushValueType(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public void __Gen_Wrap_666(object P0, object P1, RenderDimension P2, bool P3)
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

		public void __Gen_Wrap_667(object P0, object P1, object P2, object P3, ref CameraData P4, object P5, PostProcessPass.HighQualityBloomName P6, int P7, int P8, bool P9, bool P10)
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
			call.PushObject(P5);
			call.PushInt32((int)P6);
			call.PushInt32(P7);
			call.PushInt32(P8);
			call.PushBoolean(P9);
			call.PushBoolean(P10);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 12 : 11, 1);
			P4 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_668(object P0, int P1, RenderDimension P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_669(object P0, int P1, bool P2, bool P3, bool P4, RenderDimension P5)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
		}

		public void __Gen_Wrap_670(object P0, RenderDimension P1, bool P2)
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
		}

		public string __Gen_Wrap_671(object P0)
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

		public bool __Gen_Wrap_672(object P0, ref RenderingData P1)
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
			P1 = call.GetAsType<RenderingData>();
			return call.GetBoolean(1);
		}

		public ref TemporalAA.Settings __Gen_Wrap_673(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return ref call.GetAsType<ref TemporalAA.Settings>(0);
		}

		public bool __Gen_Wrap_674(object P0, [In] ref TaaSettingsBridge P1)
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

		public bool __Gen_Wrap_675(object P0, out int P1)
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

		public void __Gen_Wrap_676(object P0, VariableRateShadingMode P1)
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

		public PostProcessParams __Gen_Wrap_677()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<PostProcessParams>();
		}

		public void __Gen_Wrap_678(ref PostProcessPasses P0, object P1, ref PostProcessParams P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P0 = call.GetAsType<PostProcessPasses>();
			P2 = call.GetAsType<PostProcessParams>(1);
		}

		public int __Gen_Wrap_679(object P0, int P1, object P2, object P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetInt32();
		}

		public RenderTexture __Gen_Wrap_680(ref ReflectionProbeManager P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ReflectionProbeManager>();
			return call.GetAsType<RenderTexture>(1);
		}

		public void __Gen_Wrap_681(ref ReflectionProbeManager P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ReflectionProbeManager>();
		}

		public ReflectionProbeManager __Gen_Wrap_682()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ReflectionProbeManager>();
		}

		public void __Gen_Wrap_683(ref ReflectionProbeManager P0, object P1, ref RenderingData P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P0 = call.GetAsType<ReflectionProbeManager>();
			P2 = call.GetAsType<RenderingData>(1);
		}

		public float4 __Gen_Wrap_684(ref ReflectionProbeManager P0, int P1, int P2, bool P3)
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
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P0 = call.GetAsType<ReflectionProbeManager>();
			return call.GetAsType<float4>(1);
		}

		public DecalEntityManager __Gen_Wrap_685(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DecalEntityManager>();
		}

		public ref DecalSettings __Gen_Wrap_686(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return ref call.GetAsType<ref DecalSettings>(0);
		}

		public DecalTechnique __Gen_Wrap_687(object P0, bool P1, bool P2, bool P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return (DecalTechnique)call.GetInt32();
		}

		public DBufferSettings __Gen_Wrap_688(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DBufferSettings>();
		}

		public DecalScreenSpaceSettings __Gen_Wrap_689(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DecalScreenSpaceSettings>();
		}

		public DecalTechnique __Gen_Wrap_690(object P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (DecalTechnique)call.GetInt32();
		}

		public DeferredLights __Gen_Wrap_691(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<DeferredLights>();
		}

		public bool __Gen_Wrap_692(object P0, object P1, [In] ref CameraData P2)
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
			return call.GetBoolean(1);
		}

		public ref ScreenSpaceAmbientOcclusionSettings __Gen_Wrap_693(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return ref call.GetAsType<ref ScreenSpaceAmbientOcclusionSettings>(0);
		}

		public bool __Gen_Wrap_694(object P0, ref ScreenSpaceAmbientOcclusionSettings P1, ref ScriptableRenderer P2, ref Material P3, ref Texture2D[] P4)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 4);
			P1 = call.GetAsType<ScreenSpaceAmbientOcclusionSettings>();
			P2 = call.GetAsType<ScriptableRenderer>(1);
			P3 = call.GetAsType<Material>(2);
			P4 = call.GetAsType<Texture2D[]>(3);
			return call.GetBoolean(4);
		}

		public void __Gen_Wrap_695(ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.BlurTypes P0, bool P1, out int[] P2, out ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.ShaderPasses[] P3)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushBoolean(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<int[]>();
			P3 = call.GetAsType<ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.ShaderPasses[]>(1);
		}

		public bool __Gen_Wrap_696(ref ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.ShaderPasses P0)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = (ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.ShaderPasses)call.GetInt32();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_697(ref CommandBuffer P0, ref RenderingData P1, ref ScriptableRenderer P2, ref Material P3, ref RTHandle P4, ref RTHandle P5, ScreenSpaceAmbientOcclusion.ScreenSpaceAmbientOcclusionPass.ShaderPasses P6)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushObject(P4);
			call.PushObject(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushInt32((int)P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 6);
			P0 = call.GetAsType<CommandBuffer>();
			P1 = call.GetAsType<RenderingData>(1);
			P2 = call.GetAsType<ScriptableRenderer>(2);
			P3 = call.GetAsType<Material>(3);
			P4 = call.GetAsType<RTHandle>(4);
			P5 = call.GetAsType<RTHandle>(5);
		}

		public RenderingLayerUtils.Event __Gen_Wrap_698(RenderingLayerUtils.Event P0, RenderingLayerUtils.Event P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (RenderingLayerUtils.Event)call.GetInt32();
		}

		public void __Gen_Wrap_699(bool P0, int P1, RenderingLayerUtils.Event P2, ref RenderingLayerUtils.Event P3)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			call.PushInt32(P1);
			call.PushInt32((int)P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = (RenderingLayerUtils.Event)call.GetInt32();
		}

		public RenderingLayerUtils.MaskSize __Gen_Wrap_700(RenderingLayerUtils.MaskSize P0, RenderingLayerUtils.MaskSize P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushInt32((int)P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (RenderingLayerUtils.MaskSize)call.GetInt32();
		}

		public RenderingLayerUtils.MaskSize __Gen_Wrap_701(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (RenderingLayerUtils.MaskSize)call.GetInt32();
		}

		public bool __Gen_Wrap_702(object P0, int P1, out RenderingLayerUtils.Event P2, out RenderingLayerUtils.MaskSize P3)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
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
			P2 = (RenderingLayerUtils.Event)call.GetInt32();
			P3 = (RenderingLayerUtils.MaskSize)call.GetInt32(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_703(object P0, object P1, int P2, out RenderingLayerUtils.Event P3, out RenderingLayerUtils.MaskSize P4)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushInt32(P2);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P3 = (RenderingLayerUtils.Event)call.GetInt32();
			P4 = (RenderingLayerUtils.MaskSize)call.GetInt32(1);
			return call.GetBoolean(2);
		}

		public int __Gen_Wrap_704(RenderingLayerUtils.MaskSize P0)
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

		public void __Gen_Wrap_705(object P0, RenderingLayerUtils.MaskSize P1)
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

		public GraphicsFormat __Gen_Wrap_706(RenderingLayerUtils.MaskSize P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (GraphicsFormat)call.GetInt32();
		}

		public bool __Gen_Wrap_707(GraphicsDeviceType P0)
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

		public void __Gen_Wrap_708(ScriptableRenderContext P0, ref CullingResults P1, object P2, FilteringSettings P3, SortingCriteria P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			call.PushObject(P2);
			call.PushValueType(P3);
			call.PushInt32((int)P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P1 = call.GetAsType<CullingResults>();
		}

		public bool __Gen_Wrap_709(RenderTextureFormat P0)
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

		public bool __Gen_Wrap_710(object P0, RenderTargetIdentifier P1)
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

		public bool __Gen_Wrap_711(ClearFlag P0, ClearFlag P1)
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

		public bool __Gen_Wrap_712(ref RTHandle P0, Vector2 P1, [In] ref RenderTextureDescriptor P2, FilterMode P3, TextureWrapMode P4, bool P5, int P6, float P7, object P8)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushRef(1);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			call.PushSingle(P7);
			call.PushObject(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 2);
			P0 = call.GetAsType<RTHandle>();
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_713(ref RTHandle P0, object P1, [In] ref RenderTextureDescriptor P2, FilterMode P3, TextureWrapMode P4, bool P5, int P6, float P7, object P8)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushRef(1);
			call.PushInt32((int)P3);
			call.PushInt32((int)P4);
			call.PushBoolean(P5);
			call.PushInt32(P6);
			call.PushSingle(P7);
			call.PushObject(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 2);
			P0 = call.GetAsType<RTHandle>();
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_714(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetBoolean();
		}

		public RenderTargetHandle __Gen_Wrap_715(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<RenderTargetHandle>(1);
		}

		public void __Gen_Wrap_716(ref RenderTargetHandle P0, object P1)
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
			P0 = call.GetAsType<RenderTargetHandle>();
		}

		public void __Gen_Wrap_717(ref RenderTargetHandle P0, RenderTargetIdentifier P1)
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
			P0 = call.GetAsType<RenderTargetHandle>();
		}

		public RenderTargetIdentifier __Gen_Wrap_718(ref RenderTargetHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderTargetHandle>();
			return call.GetAsType<RenderTargetIdentifier>(1);
		}

		public bool __Gen_Wrap_719(ref RenderTargetHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderTargetHandle>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_720(ref RenderTargetHandle P0, RenderTargetHandle P1)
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
			P0 = call.GetAsType<RenderTargetHandle>();
			return call.GetBoolean(1);
		}

		public bool __Gen_Wrap_721(ref RenderTargetHandle P0, object P1)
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
			P0 = call.GetAsType<RenderTargetHandle>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_722(ref RenderTargetHandle P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderTargetHandle>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_723(RenderTargetHandle P0, RenderTargetHandle P1)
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

		public ShaderData __Gen_Wrap_724()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ShaderData>();
		}

		public void __Gen_Wrap_725(object P0, ref ComputeBuffer P1)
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
			P1 = call.GetAsType<ComputeBuffer>();
		}

		public ComputeBuffer __Gen_Wrap_726(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<ComputeBuffer>();
		}

		public bool __Gen_Wrap_727(string P0)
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

		public ShaderPathID __Gen_Wrap_728(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (ShaderPathID)call.GetInt32();
		}

		public void __Gen_Wrap_729(ref ShadowSliceData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ShadowSliceData>();
		}

		public Matrix4x4 __Gen_Wrap_730(Matrix4x4 P0, Matrix4x4 P1)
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

		public void __Gen_Wrap_731(ref ShadowSliceData P0, int P1, int P2)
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
			P0 = call.GetAsType<ShadowSliceData>();
		}

		public bool __Gen_Wrap_732(ref CullingResults P0, ref ShadowData P1, int P2, int P3, int P4, int P5, int P6, float P7, out Vector4 P8, out ShadowSliceData P9)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			call.PushInt32(P6);
			call.PushSingle(P7);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 11 : 10, 4);
			P0 = call.GetAsType<CullingResults>();
			P1 = call.GetAsType<ShadowData>(1);
			P8 = call.GetAsType<Vector4>(2);
			P9 = call.GetAsType<ShadowSliceData>(3);
			return call.GetBoolean(4);
		}

		public bool __Gen_Wrap_733(ref CullingResults P0, ref ShadowData P1, int P2, int P3, int P4, int P5, int P6, float P7, out Vector4 P8, out ShadowSliceData P9, out Matrix4x4 P10, out Matrix4x4 P11)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			call.PushInt32(P5);
			call.PushInt32(P6);
			call.PushSingle(P7);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 13 : 12, 6);
			P0 = call.GetAsType<CullingResults>();
			P1 = call.GetAsType<ShadowData>(1);
			P8 = call.GetAsType<Vector4>(2);
			P9 = call.GetAsType<ShadowSliceData>(3);
			P10 = call.GetAsType<Matrix4x4>(4);
			P11 = call.GetAsType<Matrix4x4>(5);
			return call.GetBoolean(6);
		}

		public bool __Gen_Wrap_734(ref CullingResults P0, ref ShadowData P1, int P2, out Matrix4x4 P3, out Matrix4x4 P4, out Matrix4x4 P5, out ShadowSplitData P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P2);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 6);
			P0 = call.GetAsType<CullingResults>();
			P1 = call.GetAsType<ShadowData>(1);
			P3 = call.GetAsType<Matrix4x4>(2);
			P4 = call.GetAsType<Matrix4x4>(3);
			P5 = call.GetAsType<Matrix4x4>(4);
			P6 = call.GetAsType<ShadowSplitData>(5);
			return call.GetBoolean(6);
		}

		public bool __Gen_Wrap_735(ref CullingResults P0, ref ShadowData P1, int P2, CubemapFace P3, float P4, out Matrix4x4 P5, out Matrix4x4 P6, out Matrix4x4 P7, out ShadowSplitData P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32(P2);
			call.PushInt32((int)P3);
			call.PushSingle(P4);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 6);
			P0 = call.GetAsType<CullingResults>();
			P1 = call.GetAsType<ShadowData>(1);
			P5 = call.GetAsType<Matrix4x4>(2);
			P6 = call.GetAsType<Matrix4x4>(3);
			P7 = call.GetAsType<Matrix4x4>(4);
			P8 = call.GetAsType<ShadowSplitData>(5);
			return call.GetBoolean(6);
		}

		public void __Gen_Wrap_736(object P0, ref ScriptableRenderContext P1, ref ShadowSliceData P2, ref ShadowDrawingSettings P3, Matrix4x4 P4, Matrix4x4 P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushValueType(P4);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 3);
			P1 = call.GetAsType<ScriptableRenderContext>();
			P2 = call.GetAsType<ShadowSliceData>(1);
			P3 = call.GetAsType<ShadowDrawingSettings>(2);
		}

		public void __Gen_Wrap_737(object P0, ref ScriptableRenderContext P1, ref ShadowSliceData P2, ref ShadowDrawingSettings P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P1 = call.GetAsType<ScriptableRenderContext>();
			P2 = call.GetAsType<ShadowSliceData>(1);
			P3 = call.GetAsType<ShadowDrawingSettings>(2);
		}

		public int __Gen_Wrap_738(int P0, int P1, int P2)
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

		public float __Gen_Wrap_739(int P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public Vector4 __Gen_Wrap_740(ref VisibleLight P0, int P1, ref ShadowData P2, Matrix4x4 P3, float P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushRef(1);
			call.PushValueType(P3);
			call.PushSingle(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P0 = call.GetAsType<VisibleLight>();
			P2 = call.GetAsType<ShadowData>(1);
			return call.GetAsType<Vector4>(2);
		}

		public void __Gen_Wrap_741(float P0, float P1, out float P2, out float P3)
		{
			Call call = Call.Begin();
			call.PushSingle(0f);
			call.PushSingle(0f);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushSingle(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetSingle();
			P3 = call.GetSingle(1);
		}

		public void __Gen_Wrap_742(object P0, ref VisibleLight P1, Vector4 P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P1 = call.GetAsType<VisibleLight>();
		}

		public RenderTextureDescriptor __Gen_Wrap_743(int P0, int P1, int P2)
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
			return call.GetAsType<RenderTextureDescriptor>();
		}

		public RenderTexture __Gen_Wrap_744(int P0, int P1, int P2)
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
			return call.GetAsType<RenderTexture>();
		}

		public bool __Gen_Wrap_745(object P0, int P1, int P2, int P3, int P4, float P5, object P6)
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
			call.PushInt32(P4);
			call.PushSingle(P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetBoolean();
		}

		public RTHandle __Gen_Wrap_746(int P0, int P1, int P2, int P3, float P4, object P5)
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
			call.PushSingle(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6);
			return call.GetAsType<RTHandle>();
		}

		public bool __Gen_Wrap_747(ref RTHandle P0, int P1, int P2, int P3, int P4, float P5, object P6)
		{
			Call call = Call.Begin();
			call.PushObject(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushInt32(P3);
			call.PushInt32(P4);
			call.PushSingle(P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P0 = call.GetAsType<RTHandle>();
			return call.GetBoolean(1);
		}

		public float __Gen_Wrap_748(object P0, bool P1)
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

		public void __Gen_Wrap_749(object P0, ref ShadowData P1)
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
			P1 = call.GetAsType<ShadowData>();
		}

		public bool __Gen_Wrap_750(ref LightData P0, int P1)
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
			P0 = call.GetAsType<LightData>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_751([In] ref UnityEngine.LightType P0)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_752(bool P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushBoolean(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetInt32();
		}

		public uint __Gen_Wrap_753(uint2 P0)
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

		public RTHandle __Gen_Wrap_754(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<RTHandle>();
		}

		public void __Gen_Wrap_755(object P0, int P1, int P2, int P3, GraphicsFormat P4, VRTextureUsage P5, TextureDimension P6)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
		}

		public Vector2 __Gen_Wrap_756(int P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vector2>();
		}

		public Matrix4x4 __Gen_Wrap_757(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<Matrix4x4>(1);
		}

		public float[] __Gen_Wrap_758(float P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<float[]>();
		}

		public CameraRenderType __Gen_Wrap_759(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (CameraRenderType)call.GetInt32();
		}

		public List<Camera> __Gen_Wrap_760(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<List<Camera>>();
		}

		public string __Gen_Wrap_761(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<string>(1);
		}

		public void __Gen_Wrap_762(object P0, object P1, ref CameraData P2, object P3, object P4, object P5)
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
			call.PushObject(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P2 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_763(TemporalAA.TaaPassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_764(object P0, object P1, ref CameraData P2, ref TextureHandle P3, ref TextureHandle P4, ref TextureHandle P5, ref TextureHandle P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			call.PushValueType(P5);
			call.PushValueType(P6);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 5);
			P2 = call.GetAsType<CameraData>();
			P3 = call.GetAsType<TextureHandle>(1);
			P4 = call.GetAsType<TextureHandle>(2);
			P5 = call.GetAsType<TextureHandle>(3);
			P6 = call.GetAsType<TextureHandle>(4);
		}

		public TemporalAA.Settings __Gen_Wrap_765()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<TemporalAA.Settings>();
		}

		public void __Gen_Wrap_766(float P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
		}

		public bool __Gen_Wrap_767(object P0, CameraType P1, bool P2, bool P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetBoolean();
		}

		public AdditionalLightBudgetPriority __Gen_Wrap_768(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (AdditionalLightBudgetPriority)call.GetInt32();
		}

		public NativeArray<float4> __Gen_Wrap_769()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<NativeArray<float4>>();
		}

		public void __Gen_Wrap_770(float P0, float? P1, ref Vector4 P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<Vector4>();
		}

		public JobHandle __Gen_Wrap_771(object P0, ref RenderingData P1, int P2, int P3, int P4, NativeArray<InclusiveRange> P5, int P6, int2 P7, int P8, int2 P9, float4x4 P10, float2 P11, JobHandle P12)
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
			call.PushInt32(P4);
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			call.PushValueType(P9);
			call.PushValueType(P10);
			call.PushValueType(P11);
			call.PushValueType(P12);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 14 : 13, 1);
			P1 = call.GetAsType<RenderingData>();
			return call.GetAsType<JobHandle>(1);
		}

		public bool __Gen_Wrap_772(TileSize P0)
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

		public UniversalAdditionalCameraData __Gen_Wrap_773(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UniversalAdditionalCameraData>();
		}

		public void __Gen_Wrap_774(object P0, VolumeFrameworkUpdateMode P1)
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

		public Transform __Gen_Wrap_775(object P0)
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

		public void __Gen_Wrap_776(object P0, object P1, out LayerMask P2, out Transform P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<LayerMask>();
			P3 = call.GetAsType<Transform>(1);
		}

		public string __Gen_Wrap_777(CameraRenderType P0)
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

		public UniversalAdditionalCameraData __Gen_Wrap_778()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<UniversalAdditionalCameraData>();
		}

		public CameraOverrideOption __Gen_Wrap_779(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (CameraOverrideOption)call.GetInt32();
		}

		public void __Gen_Wrap_780(object P0, CameraOverrideOption P1)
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

		public bool __Gen_Wrap_781(Camera P0)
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

		public AntialiasingMode __Gen_Wrap_782(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (AntialiasingMode)call.GetInt32();
		}

		public void __Gen_Wrap_783(object P0, AntialiasingMode P1)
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

		public AntialiasingQuality __Gen_Wrap_784(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (AntialiasingQuality)call.GetInt32();
		}

		public void __Gen_Wrap_785(object P0, AntialiasingQuality P1)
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

		public TaaPersistentData __Gen_Wrap_786(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<TaaPersistentData>();
		}

		public void __Gen_Wrap_787(object P0, Vector4 P1)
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

		public UniversalAdditionalLightData __Gen_Wrap_788(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UniversalAdditionalLightData>();
		}

		public void __Gen_Wrap_789(object P0, AdditionalLightBudgetPriority P1)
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

		public void __Gen_Wrap_790(ref LightScatteringData P0, float P1)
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
			P0 = call.GetAsType<LightScatteringData>();
		}

		public void __Gen_Wrap_791(ref LightScatteringData P0, Color P1)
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
			P0 = call.GetAsType<LightScatteringData>();
		}

		public Color __Gen_Wrap_792(ref LightScatteringData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightScatteringData>();
			return call.GetAsType<Color>(1);
		}

		public void __Gen_Wrap_793(ref LightScatteringData P0, Vector4 P1)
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
			P0 = call.GetAsType<LightScatteringData>();
		}

		public void __Gen_Wrap_794(ref LightScatteringData P0, Vector3 P1)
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
			P0 = call.GetAsType<LightScatteringData>();
		}

		public float __Gen_Wrap_795(ref LightScatteringData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightScatteringData>();
			return call.GetSingle(1);
		}

		public void __Gen_Wrap_796(ref LightScatteringData P0, Vector2 P1)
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
			P0 = call.GetAsType<LightScatteringData>();
		}

		public void __Gen_Wrap_797(object P0, object P1, out LightScatteringData P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<LightScatteringData>();
		}

		public EffectTypeEnum __Gen_Wrap_798(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EffectTypeEnum)call.GetInt32();
		}

		public void __Gen_Wrap_799(object P0, EffectTypeEnum P1)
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

		public EnvLightTypeEnum __Gen_Wrap_800(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (EnvLightTypeEnum)call.GetInt32();
		}

		public void __Gen_Wrap_801(object P0, EnvLightTypeEnum P1)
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

		public CullingLayerEnum __Gen_Wrap_802(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (CullingLayerEnum)call.GetInt32();
		}

		public void __Gen_Wrap_803(object P0, CullingLayerEnum P1)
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

		public AddLightBlendMode __Gen_Wrap_804(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (AddLightBlendMode)call.GetInt32();
		}

		public void __Gen_Wrap_805(object P0, AddLightBlendMode P1)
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

		public LightLayerEnum __Gen_Wrap_806(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (LightLayerEnum)call.GetInt32();
		}

		public void __Gen_Wrap_807(object P0, LightLayerEnum P1)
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

		public DepthPrimingMode __Gen_Wrap_808(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (DepthPrimingMode)call.GetInt32();
		}

		public void __Gen_Wrap_809(object P0, DepthPrimingMode P1)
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

		public ReflectionProbeManager __Gen_Wrap_810(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ReflectionProbeManager>();
		}

		public UniversalRenderer.RenderPassInputSummary __Gen_Wrap_811(object P0, ref RenderingData P1)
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
			P1 = call.GetAsType<RenderingData>();
			return call.GetAsType<UniversalRenderer.RenderPassInputSummary>(1);
		}

		public GraphicsFormat __Gen_Wrap_812(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return (GraphicsFormat)call.GetInt32();
		}

		public void __Gen_Wrap_813(object P0, ScriptableRenderContext P1, ref RenderTextureDescriptor P2, bool P3, object P4, ref CameraData P5, ref RenderTargetBufferSystem P6, ref RTHandle P7, bool P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushValueType(P5);
			call.PushObject(P6);
			call.PushObject(P7);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			call.PushBoolean(P3);
			call.PushObject(P4);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushBoolean(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 4);
			P2 = call.GetAsType<RenderTextureDescriptor>();
			P5 = call.GetAsType<CameraData>(1);
			P6 = call.GetAsType<RenderTargetBufferSystem>(2);
			P7 = call.GetAsType<RTHandle>(3);
		}

		public bool __Gen_Wrap_814(object P0, ref LightData P1, int P2)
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
			P1 = call.GetAsType<LightData>();
			return call.GetBoolean(1);
		}

		public int __Gen_Wrap_815(object P0, [In] ref UnityEngine.LightType P1)
		{
			Call call = Call.Begin();
			call.PushInt32((int)P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_816(object P0, object P1, int P2, int P3)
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

		public int __Gen_Wrap_817(object P0, [In] ref AdditionalLightsShadowCasterPass.ShadowResolutionRequest[] P1, int P2, int P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_818(object P0, bool P1)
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

		public void __Gen_Wrap_819(object P0, int P1, int P2, int P3)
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
		}

		public void __Gen_Wrap_820(object P0, RenderTextureDescriptor P1, int P2)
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

		public void __Gen_Wrap_821(object P0, RenderTextureDescriptor P1, object P2)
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

		public void __Gen_Wrap_822(object P0, [In] ref RTHandle P1, [In] ref RTHandle P2)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			call.PushObject(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
		}

		public void __Gen_Wrap_823(object P0, ref RenderingData P1, object P2, bool P3, bool P4, bool P5, object P6, object P7, object P8)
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
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			call.PushBoolean(P5);
			call.PushObject(P6);
			call.PushObject(P7);
			call.PushObject(P8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 1);
			P1 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_824(object P0, ref RenderingData P1, bool P2, bool P3, bool P4, bool P5, bool P6)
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
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			call.PushBoolean(P5);
			call.PushBoolean(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P1 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_825(Downsampling P0, ref RenderTextureDescriptor P1, out FilterMode P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P1 = call.GetAsType<RenderTextureDescriptor>();
			P2 = (FilterMode)call.GetInt32(1);
		}

		public void __Gen_Wrap_826(object P0, object P1, object P2, Downsampling P3)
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

		public void __Gen_Wrap_827(float P0, ref Vector4 P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushSingle(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<Vector4>();
		}

		public void __Gen_Wrap_828(ref Matrix4x4 P0, out Vector4 P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<Matrix4x4>();
			P1 = call.GetAsType<Vector4>(1);
		}

		public void __Gen_Wrap_829(NativeArray<VisibleLight> P0, int P1, out Vector4 P2, out Vector4 P3, out Vector4 P4, out Vector4 P5, out Vector4 P6)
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
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 5);
			P2 = call.GetAsType<Vector4>();
			P3 = call.GetAsType<Vector4>(1);
			P4 = call.GetAsType<Vector4>(2);
			P5 = call.GetAsType<Vector4>(3);
			P6 = call.GetAsType<Vector4>(4);
		}

		public void __Gen_Wrap_830(object P0, NativeArray<VisibleLight> P1, int P2, out Vector4 P3, out Vector4 P4, out Vector4 P5, out Vector4 P6, out Vector4 P7, out uint P8, out float P9, out float P10, out float P11, out bool P12, out Vector4 P13, out float P14, out bool P15, out float P16, out float P17, out float P18, out Vector4 P19)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushInt32(0);
			call.PushSingle(0f);
			call.PushSingle(0f);
			call.PushSingle(0f);
			call.PushInt32(0);
			call.PushValueType(null);
			call.PushSingle(0f);
			call.PushInt32(0);
			call.PushSingle(0f);
			call.PushSingle(0f);
			call.PushSingle(0f);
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
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushRef(6);
			call.PushRef(7);
			call.PushRef(8);
			call.PushRef(9);
			call.PushRef(10);
			call.PushRef(11);
			call.PushRef(12);
			call.PushRef(13);
			call.PushRef(14);
			call.PushRef(15);
			call.PushRef(16);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 21 : 20, 17);
			P3 = call.GetAsType<Vector4>();
			P4 = call.GetAsType<Vector4>(1);
			P5 = call.GetAsType<Vector4>(2);
			P6 = call.GetAsType<Vector4>(3);
			P7 = call.GetAsType<Vector4>(4);
			P8 = call.GetUInt32(5);
			P9 = call.GetSingle(6);
			P10 = call.GetSingle(7);
			P11 = call.GetSingle(8);
			P12 = call.GetBoolean(9);
			P13 = call.GetAsType<Vector4>(10);
			P14 = call.GetSingle(11);
			P15 = call.GetBoolean(12);
			P16 = call.GetSingle(13);
			P17 = call.GetSingle(14);
			P18 = call.GetSingle(15);
			P19 = call.GetAsType<Vector4>(16);
		}

		public void __Gen_Wrap_831(object P0, object P1, ref LightData P2)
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
			P2 = call.GetAsType<LightData>();
		}

		public int __Gen_Wrap_832(object P0, CullingResults P1, ref LightData P2)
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
			P2 = call.GetAsType<LightData>();
			return call.GetInt32(1);
		}

		public void __Gen_Wrap_833(object P0, out NativeArray<ushort> P1, out NativeArray<ushort> P2, ref NativeArray<VisibleLight> P3, bool P4, Matrix4x4 P5, bool P6, float P7)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushBoolean(P4);
			call.PushValueType(P5);
			call.PushBoolean(P6);
			call.PushSingle(P7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 3);
			P1 = call.GetAsType<NativeArray<ushort>>();
			P2 = call.GetAsType<NativeArray<ushort>>(1);
			P3 = call.GetAsType<NativeArray<VisibleLight>>(2);
		}

		public bool __Gen_Wrap_834(object P0, out bool P1, out bool P2, ref RenderingData P3, UniversalRenderer.RenderPassInputSummary P4)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P1 = call.GetBoolean();
			P2 = call.GetBoolean(1);
			P3 = call.GetAsType<RenderingData>(2);
			return call.GetBoolean(3);
		}

		public void __Gen_Wrap_835(object P0, ref MainLightShadowCasterPass.PassData P1, ref RenderingData P2, ref RenderGraph P3)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P1 = call.GetAsType<MainLightShadowCasterPass.PassData>();
			P2 = call.GetAsType<RenderingData>(1);
			P3 = call.GetAsType<RenderGraph>(2);
		}

		public void __Gen_Wrap_836(object P0, object P1, ref VisibleLight P2, ref ShadowData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<VisibleLight>();
			P3 = call.GetAsType<ShadowData>(1);
		}

		public void __Gen_Wrap_837(object P0, ref ScriptableRenderContext P1, ref RenderingData P2)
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
			P1 = call.GetAsType<ScriptableRenderContext>();
			P2 = call.GetAsType<RenderingData>(1);
		}

		public void __Gen_Wrap_838(MainLightShadowCasterPass.PassData P0, RenderGraphContext P1)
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

		public TextureHandle __Gen_Wrap_839(object P0, object P1, ref RenderingData P2)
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
			P2 = call.GetAsType<RenderingData>();
			return call.GetAsType<TextureHandle>(1);
		}

		public void __Gen_Wrap_840(object P0, ref AdditionalLightsShadowCasterPass.PassData P1, ref RenderingData P2, ref RenderGraph P3)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushObject(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P1 = call.GetAsType<AdditionalLightsShadowCasterPass.PassData>();
			P2 = call.GetAsType<RenderingData>(1);
			P3 = call.GetAsType<RenderGraph>(2);
		}

		public void __Gen_Wrap_841(AdditionalLightsShadowCasterPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_842(ClearTargetsPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_843(object P0, object P1, RTClearFlags P2, Color P3)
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

		public void __Gen_Wrap_844(DepthNormalOnlyPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_845(object P0, object P1, out TextureHandle P2, out TextureHandle P3, ref RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P2 = call.GetAsType<TextureHandle>();
			P3 = call.GetAsType<TextureHandle>(1);
			P4 = call.GetAsType<RenderingData>(2);
		}

		public void __Gen_Wrap_846(DepthOnlyPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_847(object P0, object P1, out TextureHandle P2, ref RenderingData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P2 = call.GetAsType<TextureHandle>();
			P3 = call.GetAsType<RenderingData>(1);
		}

		public void __Gen_Wrap_848(object P0, out Vector4 P1)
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
		}

		public void __Gen_Wrap_849(ScriptableRenderContext P0, object P1, ref RenderingData P2, object P3, bool P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushObject(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_850(ColorGradingLutPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_851(ScriptableRenderContext P0, object P1, ref RenderingData P2, bool P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_852(GBufferPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_853(object P0, object P1, TextureHandle P2, TextureHandle P3, ref RenderingData P4, ref UniversalRenderer.RenderGraphFrameResources P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			call.PushObject(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P4 = call.GetAsType<RenderingData>();
			P5 = call.GetAsType<UniversalRenderer.RenderGraphFrameResources>(1);
		}

		public void __Gen_Wrap_854(ScriptableRenderContext P0, object P1, ref CommandBuffer P2, ref CameraData P3, object P4, object P5)
		{
			Call call = Call.Begin();
			call.PushObject(P2);
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushObject(P4);
			call.PushObject(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 2);
			P2 = call.GetAsType<CommandBuffer>();
			P3 = call.GetAsType<CameraData>(1);
		}

		public void __Gen_Wrap_855(CopyDepthPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_856(object P0, object P1, out TextureHandle P2, [In] ref TextureHandle P3, ref RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(P3);
			call.PushValueType(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P2 = call.GetAsType<TextureHandle>();
			P4 = call.GetAsType<RenderingData>(2);
		}

		public bool __Gen_Wrap_857(object P0, UnityEngine.LightType P1)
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

		public void __Gen_Wrap_858(object P0, ref CommandBuffer P1, ref RenderingData P2, bool P3)
		{
			Call call = Call.Begin();
			call.PushObject(P1);
			call.PushValueType(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushBoolean(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P1 = call.GetAsType<CommandBuffer>();
			P2 = call.GetAsType<RenderingData>(1);
		}

		public void __Gen_Wrap_859(object P0, object P1, ref RenderingData P2, NativeArray<VisibleLight> P3, int P4)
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
			call.PushValueType(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_860(object P0, object P1, ref RenderingData P2, NativeArray<VisibleLight> P3)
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
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_861(DeferredPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_862(object P0, object P1, TextureHandle P2, TextureHandle P3, object P4, ref RenderingData P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushObject(P4);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P5 = call.GetAsType<RenderingData>();
		}

		public bool __Gen_Wrap_863(ref CameraData P0, object P1, object P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushObject(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetBoolean(1);
		}

		public void __Gen_Wrap_864(DrawObjectsPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_865(object P0, object P1, TextureHandle P2, TextureHandle P3, TextureHandle P4, TextureHandle P5, ref RenderingData P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P6);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushValueType(P2);
			call.PushValueType(P3);
			call.PushValueType(P4);
			call.PushValueType(P5);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P6 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_866(object P0, object P1, object P2, ref CommandBuffer P3, bool P4, bool P5)
		{
			Call call = Call.Begin();
			call.PushObject(P3);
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
			P3 = call.GetAsType<CommandBuffer>();
		}

		public void __Gen_Wrap_867(CopyColorPass.PassData P0, RenderGraphContext P1)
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

		public TextureHandle __Gen_Wrap_868(object P0, object P1, out TextureHandle P2, [In] ref TextureHandle P3, Downsampling P4, ref RenderingData P5)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(P3);
			call.PushValueType(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushInt32((int)P4);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 3);
			P2 = call.GetAsType<TextureHandle>();
			P5 = call.GetAsType<RenderingData>(2);
			return call.GetAsType<TextureHandle>(3);
		}

		public void __Gen_Wrap_869(ColorGamut P0, object P1, HDROutputUtils.Operation P2, Vector4 P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushObject(P1);
			call.PushInt32((int)P2);
			call.PushValueType(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_870(ref RenderingData P0, object P1, object P2, object P3, bool P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushObject(P2);
			call.PushObject(P3);
			call.PushBoolean(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P0 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_871(FinalBlitPass.PassData P0, RenderGraphContext P1)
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

		public void __Gen_Wrap_872(object P0, object P1, ref RenderingData P2, TextureHandle P3, TextureHandle P4, TextureHandle P5)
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
			call.PushValueType(P3);
			call.PushValueType(P4);
			call.PushValueType(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P2 = call.GetAsType<RenderingData>();
		}

		public CopyDepthMode __Gen_Wrap_873(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (CopyDepthMode)call.GetInt32();
		}

		public void __Gen_Wrap_874(object P0, CopyDepthMode P1)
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

		public IntermediateTextureMode __Gen_Wrap_875(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (IntermediateTextureMode)call.GetInt32();
		}

		public void __Gen_Wrap_876(object P0, IntermediateTextureMode P1)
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

		public void __Gen_Wrap_877(object P0, CameraData P1)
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

		public RenderPipelineGlobalSettings __Gen_Wrap_878(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<RenderPipelineGlobalSettings>();
		}

		public ImageUpscalingFilter __Gen_Wrap_879(Vector2 P0, float P1, UpscalingFilterSelection P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			call.PushInt32((int)P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return (ImageUpscalingFilter)call.GetInt32();
		}

		public IExternalUpscaler __Gen_Wrap_880(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
			return call.GetAsType<IExternalUpscaler>(1);
		}

		public RenderTextureDescriptor __Gen_Wrap_881(object P0, float P1, bool P2, HDRColorBufferPrecision P3, int P4, bool P5, bool P6)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushSingle(P1);
			call.PushBoolean(P2);
			call.PushInt32((int)P3);
			call.PushInt32(P4);
			call.PushBoolean(P5);
			call.PushBoolean(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7);
			return call.GetAsType<RenderTextureDescriptor>();
		}

		public void __Gen_Wrap_882(object P0, object P1, bool P2, out CameraData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_883(ref CameraData P0, object P1)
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
			P0 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_884(ref TemporalAA.Settings P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<TemporalAA.Settings>();
		}

		public void __Gen_Wrap_885(ref CameraData P0, Matrix4x4 P1, Matrix4x4 P2, Matrix4x4 P3)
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
			P0 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_886(object P0, object P1, bool P2, ref CameraData P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P3 = call.GetAsType<CameraData>();
		}

		public bool __Gen_Wrap_887(CameraData P0, out ScriptableCullingParameters P1)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<ScriptableCullingParameters>();
			return call.GetBoolean(1);
		}

		public ProfilingSampler __Gen_Wrap_888(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<ProfilingSampler>();
		}

		public void __Gen_Wrap_889(ref CameraData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<CameraData>();
		}

		public int __Gen_Wrap_890(object P0, NativeArray<VisibleLight> P1)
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

		public void __Gen_Wrap_891(object P0, NativeArray<VisibleLight> P1, int P2, bool P3, out LightData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushBoolean(P3);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 1);
			P4 = call.GetAsType<LightData>();
		}

		public void __Gen_Wrap_892(object P0, NativeArray<VisibleLight> P1, bool P2, bool P3, bool P4, out ShadowData P5)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushValueType(P1);
			call.PushBoolean(P2);
			call.PushBoolean(P3);
			call.PushBoolean(P4);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 1);
			P5 = call.GetAsType<ShadowData>();
		}

		public void __Gen_Wrap_893(object P0, bool P1, out PostProcessingData P2)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P2 = call.GetAsType<PostProcessingData>();
		}

		public PerObjectData __Gen_Wrap_894(int P0, bool P1, bool P2)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushBoolean(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3);
			return (PerObjectData)call.GetInt32();
		}

		public void __Gen_Wrap_895(ref RenderingData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<RenderingData>();
		}

		public void __Gen_Wrap_896(object P0, ref CameraData P1, ref CullingResults P2, object P3, out RenderingData P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushObject(P3);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P1 = call.GetAsType<CameraData>();
			P2 = call.GetAsType<CullingResults>(1);
			P4 = call.GetAsType<RenderingData>(2);
		}

		public void __Gen_Wrap_897(ScriptableRenderContext P0, ref CameraData P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 1);
			P1 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_898(ref CameraData P0, [In] ref XRPass P1)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushObject(P1);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_899(UnityEngine.LightType P0, float P1, Matrix4x4 P2, float P3, float? P4, out Vector4 P5, out Vector4 P6)
		{
			Call call = Call.Begin();
			call.PushValueType(null);
			call.PushValueType(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushSingle(P1);
			call.PushValueType(P2);
			call.PushSingle(P3);
			call.PushValueType(P4);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 2);
			P5 = call.GetAsType<Vector4>();
			P6 = call.GetAsType<Vector4>(1);
		}

		public Vector3 __Gen_Wrap_900(ref LightScatteringData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightScatteringData>();
			return call.GetAsType<Vector3>(1);
		}

		public Vector2 __Gen_Wrap_901(ref LightScatteringData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightScatteringData>();
			return call.GetAsType<Vector2>(1);
		}

		public Vector4 __Gen_Wrap_902(ref LightScatteringData P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<LightScatteringData>();
			return call.GetAsType<Vector4>(1);
		}

		public void __Gen_Wrap_903(ref CameraData P0, Matrix4x4 P1, Matrix4x4 P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<CameraData>();
		}

		public void __Gen_Wrap_904(ref CameraData P0, object P1, bool P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushObject(P1);
			call.PushBoolean(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<CameraData>();
		}

		public UpscalerInputSource __Gen_Wrap_905(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return (UpscalerInputSource)call.GetInt32();
		}

		public void __Gen_Wrap_906(object P0, ref int P1, ref float P2)
		{
			Call call = Call.Begin();
			call.PushInt32(P1);
			call.PushSingle(P2);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 2);
			P1 = call.GetInt32();
			P2 = call.GetSingle(1);
		}

		public void __Gen_Wrap_907(object P0, ref CameraData P1, out int P2, out int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P1 = call.GetAsType<CameraData>();
			P2 = call.GetInt32(1);
			P3 = call.GetInt32(2);
		}

		public UniversalRendererData.ShaderResources __Gen_Wrap_908(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UniversalRendererData.ShaderResources>();
		}

		public SGSR2RuntimeResources __Gen_Wrap_909(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<SGSR2RuntimeResources>();
		}

		public void __Gen_Wrap_910(object P0, int P1, int P2, out int P3, out int P4)
		{
			Call call = Call.Begin();
			call.PushInt32(0);
			call.PushInt32(0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			call.PushInt32(P2);
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 2);
			P3 = call.GetInt32();
			P4 = call.GetInt32(1);
		}

		public int __Gen_Wrap_911(Vector2Int P0, Vector2Int P1, bool P2)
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

		public bool __Gen_Wrap_912(object P0, object P1, ref CameraData P2, object P3, object P4, object P5, object P6)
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
			call.PushObject(P4);
			call.PushObject(P5);
			call.PushObject(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 1);
			P2 = call.GetAsType<CameraData>();
			return call.GetBoolean(1);
		}

		public XRPass __Gen_Wrap_913(XRPassCreateInfo P0)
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

		public string __Gen_Wrap_914(ref Vec3 P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<Vec3>();
			return call.GetAsType<string>(1);
		}

		public void __Gen_Wrap_915(ref MeshUtils.EdgePair P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<MeshUtils.EdgePair>();
		}

		public Vec3 __Gen_Wrap_916(object P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<Vec3>();
		}

		public void __Gen_Wrap_917(object P0, Vec3 P1)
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

		public void __Gen_Wrap_918(object P0, WindingRule P1, ElementType P2, int P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32((int)P1);
			call.PushInt32((int)P2);
			call.PushInt32(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public string __Gen_Wrap_919(ref ContourVertex P0)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2, 1);
			P0 = call.GetAsType<ContourVertex>();
			return call.GetAsType<string>(1);
		}

		public StencilState __Gen_Wrap_920(StencilState P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<StencilState>();
		}

		public RenderStateBlock __Gen_Wrap_921(RenderStateBlock P0, int P1, int P2)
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
			return call.GetAsType<RenderStateBlock>();
		}

		public float __Gen_Wrap_922(float P0, float P1, float P2)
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

		public ulong __Gen_Wrap_923(object P0, int P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushInt32(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetUInt64();
		}

		public ulong __Gen_Wrap_924(object P0, ref RenderingData P1)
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
			P1 = call.GetAsType<RenderingData>();
			return call.GetUInt64(1);
		}

		public ForwardLights.InitParams __Gen_Wrap_925()
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 1 : 0);
			return call.GetAsType<ForwardLights.InitParams>();
		}

		public void __Gen_Wrap_926(object P0, RenderTargetIdentifier P1, RenderTargetHandle P2, Downsampling P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_927(object P0, RenderTextureDescriptor P1, RenderTargetHandle P2, bool P3)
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
		}

		public bool __Gen_Wrap_928(UTriangle P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetBoolean();
		}

		public void __Gen_Wrap_929(NativeArray<float2> P0, int P1, NativeArray<int2> P2, int P3, ref NativeArray<UEncroachingSegment> P4, ref int P5, UCircle P6)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			call.PushInt32(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 8 : 7, 2);
			P4 = call.GetAsType<NativeArray<UEncroachingSegment>>();
			P5 = call.GetInt32(1);
		}

		public void __Gen_Wrap_930(ref NativeArray<float2> P0, ref int P1, float2 P2, ref int P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushInt32(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P2);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 3);
			P0 = call.GetAsType<NativeArray<float2>>();
			P1 = call.GetInt32(1);
			P3 = call.GetInt32(2);
		}

		public int __Gen_Wrap_931(NativeArray<float2> P0, int P1, NativeArray<int2> P2, int P3, UEncroachingSegment P4)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetInt32();
		}

		public void __Gen_Wrap_932(ref NativeArray<float2> P0, ref int P1, ref NativeArray<int2> P2, ref int P3, UEncroachingSegment P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushValueType(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 4);
			P0 = call.GetAsType<NativeArray<float2>>();
			P1 = call.GetInt32(1);
			P2 = call.GetAsType<NativeArray<int2>>(2);
			P3 = call.GetInt32(3);
		}

		public UCircle __Gen_Wrap_933(UTriangle P0)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			virtualMachine.Execute(methodId, ref call, (anonObj == null) ? 1 : 2);
			return call.GetAsType<UCircle>();
		}

		public void __Gen_Wrap_934(NativeArray<float2> P0, int P1, NativeArray<int> P2, int P3, ref NativeArray<UTriangle> P4, ref int P5, ref float P6, ref float P7, ref float P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushSingle(P6);
			call.PushSingle(P7);
			call.PushSingle(P8);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 5);
			P4 = call.GetAsType<NativeArray<UTriangle>>();
			P5 = call.GetInt32(1);
			P6 = call.GetSingle(2);
			P7 = call.GetSingle(3);
			P8 = call.GetSingle(4);
		}

		public bool __Gen_Wrap_935(Allocator P0, float P1, float P2, ref NativeArray<float2> P3, ref int P4, ref NativeArray<int2> P5, ref int P6, ref NativeArray<float2> P7, ref int P8, ref NativeArray<int> P9, ref int P10, ref float P11)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			call.PushValueType(P9);
			call.PushInt32(P10);
			call.PushSingle(P11);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushSingle(P1);
			call.PushSingle(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushRef(6);
			call.PushRef(7);
			call.PushRef(8);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 13 : 12, 9);
			P3 = call.GetAsType<NativeArray<float2>>();
			P4 = call.GetInt32(1);
			P5 = call.GetAsType<NativeArray<int2>>(2);
			P6 = call.GetInt32(3);
			P7 = call.GetAsType<NativeArray<float2>>(4);
			P8 = call.GetInt32(5);
			P9 = call.GetAsType<NativeArray<int>>(6);
			P10 = call.GetInt32(7);
			P11 = call.GetSingle(8);
			return call.GetBoolean(9);
		}

		public void __Gen_Wrap_936(ref NativeArray<int4> P0, ref NativeArray<int4> P1, ref int P2, ref NativeArray<int4> P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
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
			P0 = call.GetAsType<NativeArray<int4>>();
			P1 = call.GetAsType<NativeArray<int4>>(1);
			P2 = call.GetInt32(2);
			P3 = call.GetAsType<NativeArray<int4>>(3);
		}

		public void __Gen_Wrap_937(int P0, NativeArray<int4> P1, int P2, ref NativeArray<int> P3, ref NativeArray<int> P4, ref int P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			call.PushValueType(P4);
			call.PushInt32(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 3);
			P3 = call.GetAsType<NativeArray<int>>();
			P4 = call.GetAsType<NativeArray<int>>(1);
			P5 = call.GetInt32(2);
		}

		public void __Gen_Wrap_938(int P0, NativeArray<UTriangle> P1, ref NativeArray<int> P2, ref int P3, ref float2 P4, ref float2 P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P4);
			call.PushValueType(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 4);
			P2 = call.GetAsType<NativeArray<int>>();
			P3 = call.GetInt32(1);
			P4 = call.GetAsType<float2>(2);
			P5 = call.GetAsType<float2>(3);
		}

		public void __Gen_Wrap_939(int4 P0, NativeArray<UTriangle> P1, ref float2 P2, ref float P3, ref float P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushSingle(P3);
			call.PushSingle(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P2 = call.GetAsType<float2>();
			P3 = call.GetSingle(1);
			P4 = call.GetSingle(2);
		}

		public bool __Gen_Wrap_940(ref NativeArray<int4> P0, ref NativeArray<int> P1, ref NativeArray<int> P2, NativeArray<int4> P3, int P4)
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
			call.PushValueType(P3);
			call.PushInt32(P4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 3);
			P0 = call.GetAsType<NativeArray<int4>>();
			P1 = call.GetAsType<NativeArray<int>>(1);
			P2 = call.GetAsType<NativeArray<int>>(2);
			return call.GetBoolean(3);
		}

		public void __Gen_Wrap_941(NativeArray<float2> P0, int P1, NativeArray<int> P2, int P3, ref NativeArray<UTriangle> P4, ref int P5, ref NativeArray<int4> P6, ref int P7, ref float P8, ref float P9, ref float P10)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushValueType(P6);
			call.PushInt32(P7);
			call.PushSingle(P8);
			call.PushSingle(P9);
			call.PushSingle(P10);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushRef(6);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 12 : 11, 7);
			P4 = call.GetAsType<NativeArray<UTriangle>>();
			P5 = call.GetInt32(1);
			P6 = call.GetAsType<NativeArray<int4>>(2);
			P7 = call.GetInt32(3);
			P8 = call.GetSingle(4);
			P9 = call.GetSingle(5);
			P10 = call.GetSingle(6);
		}

		public void __Gen_Wrap_942(NativeArray<float2> P0, int P1, NativeArray<int> P2, int P3, ref NativeArray<UTriangle> P4, ref int P5, ref float P6, ref float P7, ref float P8, ref float P9, ref float P10, ref float P11)
		{
			Call call = Call.Begin();
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushSingle(P6);
			call.PushSingle(P7);
			call.PushSingle(P8);
			call.PushSingle(P9);
			call.PushSingle(P10);
			call.PushSingle(P11);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushRef(6);
			call.PushRef(7);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 13 : 12, 8);
			P4 = call.GetAsType<NativeArray<UTriangle>>();
			P5 = call.GetInt32(1);
			P6 = call.GetSingle(2);
			P7 = call.GetSingle(3);
			P8 = call.GetSingle(4);
			P9 = call.GetSingle(5);
			P10 = call.GetSingle(6);
			P11 = call.GetSingle(7);
		}

		public bool __Gen_Wrap_943(Allocator P0, ref NativeArray<float2> P1, int P2, NativeArray<int2> P3, int P4, ref NativeArray<float2> P5, ref int P6, ref NativeArray<int> P7, ref int P8)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushRef(0);
			call.PushInt32(P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 10 : 9, 5);
			P1 = call.GetAsType<NativeArray<float2>>();
			P5 = call.GetAsType<NativeArray<float2>>(1);
			P6 = call.GetInt32(2);
			P7 = call.GetAsType<NativeArray<int>>(3);
			P8 = call.GetInt32(4);
			return call.GetBoolean(5);
		}

		public float __Gen_Wrap_944(UHull P0, UEvent P1)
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

		public NativeArray<int3> __Gen_Wrap_945(ref Tessellator P0, int P1)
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
			P0 = call.GetAsType<Tessellator>();
			return call.GetAsType<NativeArray<int3>>(1);
		}

		public bool __Gen_Wrap_946(ref Tessellator.TestHullPointL P0, UHull P1, float2 P2, ref float P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushSingle(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P0 = call.GetAsType<Tessellator.TestHullPointL>();
			P3 = call.GetSingle(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_947(ref Tessellator.TestHullPointU P0, UHull P1, float2 P2, ref float P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushSingle(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P0 = call.GetAsType<Tessellator.TestHullPointU>();
			P3 = call.GetSingle(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_948(ref Tessellator.TestHullEventLe P0, UHull P1, UEvent P2, ref float P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushSingle(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P0 = call.GetAsType<Tessellator.TestHullEventLe>();
			P3 = call.GetSingle(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_949(ref Tessellator.TestHullEventE P0, UHull P1, UEvent P2, ref float P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushSingle(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P0 = call.GetAsType<Tessellator.TestHullEventE>();
			P3 = call.GetSingle(1);
			return call.GetBoolean(2);
		}

		public bool __Gen_Wrap_950(ref Tessellator.TestEdgePointE P0, int2 P1, int2 P2, ref float P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushSingle(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P0 = call.GetAsType<Tessellator.TestEdgePointE>();
			P3 = call.GetSingle(1);
			return call.GetBoolean(2);
		}

		public int __Gen_Wrap_951(ref TessCellCompare P0, int3 P1, int3 P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<TessCellCompare>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_952(ref Tessellator.TestCellE P0, int3 P1, int3 P2, ref float P3)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			call.PushSingle(P3);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 2);
			P0 = call.GetAsType<Tessellator.TestCellE>();
			P3 = call.GetSingle(1);
			return call.GetBoolean(2);
		}

		public int __Gen_Wrap_953(ref XCompare P0, double P1, double P2)
		{
			Call call = Call.Begin();
			call.PushValueType(P0);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushDouble(P1);
			call.PushDouble(P2);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<XCompare>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_954(ref IntersectionCompare P0, int2 P1, int2 P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<IntersectionCompare>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_955(ref TessEventCompare P0, UEvent P1, UEvent P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<TessEventCompare>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_956(ref TessJunctionCompare P0, int2 P1, int2 P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<TessJunctionCompare>();
			return call.GetInt32(1);
		}

		public int __Gen_Wrap_957(ref DelaEdgeCompare P0, int4 P1, int4 P2)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 4 : 3, 1);
			P0 = call.GetAsType<DelaEdgeCompare>();
			return call.GetInt32(1);
		}

		public bool __Gen_Wrap_958(UCircle P0, float2 P1)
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

		public void __Gen_Wrap_959(NativeArray<float2> P0, int P1, ref NativeArray<float2> P2, ref int P3, NativeArray<int2> P4, int P5, ref NativeArray<int2> P6, ref int P7)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P6);
			call.PushInt32(P7);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 4);
			P2 = call.GetAsType<NativeArray<float2>>();
			P3 = call.GetInt32(1);
			P6 = call.GetAsType<NativeArray<int2>>(2);
			P7 = call.GetInt32(3);
		}

		public void __Gen_Wrap_960(NativeArray<int> P0, int P1, ref NativeArray<int> P2, ref int P3, NativeArray<float2> P4, int P5, ref NativeArray<float2> P6, ref int P7)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P6);
			call.PushInt32(P7);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushValueType(P4);
			call.PushInt32(P5);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 9 : 8, 4);
			P2 = call.GetAsType<NativeArray<int>>();
			P3 = call.GetInt32(1);
			P6 = call.GetAsType<NativeArray<float2>>(2);
			P7 = call.GetInt32(3);
		}

		public void __Gen_Wrap_961(NativeArray<float2> P0, ref NativeArray<float2> P1, ref int P2, ref NativeArray<int2> P3, ref int P4, bool P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushBoolean(P5);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 4);
			P1 = call.GetAsType<NativeArray<float2>>();
			P2 = call.GetInt32(1);
			P3 = call.GetAsType<NativeArray<int2>>(2);
			P4 = call.GetInt32(3);
		}

		public void __Gen_Wrap_962(int P0, int P1, ref NativeArray<int> P2, ref int P3, ref NativeArray<float2> P4, ref int P5)
		{
			Call call = Call.Begin();
			call.PushValueType(P2);
			call.PushInt32(P3);
			call.PushValueType(P4);
			call.PushInt32(P5);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushInt32(P1);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 7 : 6, 4);
			P2 = call.GetAsType<NativeArray<int>>();
			P3 = call.GetInt32(1);
			P4 = call.GetAsType<NativeArray<float2>>(2);
			P5 = call.GetInt32(3);
		}

		public void __Gen_Wrap_963(int P0, ref NativeArray<int> P1, ref int P2, ref NativeArray<float2> P3, ref int P4)
		{
			Call call = Call.Begin();
			call.PushValueType(P1);
			call.PushInt32(P2);
			call.PushValueType(P3);
			call.PushInt32(P4);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32(P0);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5, 4);
			P1 = call.GetAsType<NativeArray<int>>();
			P2 = call.GetInt32(1);
			P3 = call.GetAsType<NativeArray<float2>>(2);
			P4 = call.GetInt32(3);
		}

		public float4 __Gen_Wrap_964(Allocator P0, NativeArray<float2> P1, NativeArray<int2> P2, ref NativeArray<float2> P3, ref int P4, ref NativeArray<int> P5, ref int P6, ref NativeArray<int2> P7, ref int P8, float P9, float P10, int P11, int P12)
		{
			Call call = Call.Begin();
			call.PushValueType(P3);
			call.PushInt32(P4);
			call.PushValueType(P5);
			call.PushInt32(P6);
			call.PushValueType(P7);
			call.PushInt32(P8);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushInt32((int)P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushRef(0);
			call.PushRef(1);
			call.PushRef(2);
			call.PushRef(3);
			call.PushRef(4);
			call.PushRef(5);
			call.PushSingle(P9);
			call.PushSingle(P10);
			call.PushInt32(P11);
			call.PushInt32(P12);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 14 : 13, 6);
			P3 = call.GetAsType<NativeArray<float2>>();
			P4 = call.GetInt32(1);
			P5 = call.GetAsType<NativeArray<int>>(2);
			P6 = call.GetInt32(3);
			P7 = call.GetAsType<NativeArray<int2>>(4);
			P8 = call.GetInt32(5);
			return call.GetAsType<float4>(6);
		}

		public UnityEngine.Object[] __Gen_Wrap_965(object P0, bool P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushObject(P0);
			call.PushBoolean(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetAsType<UnityEngine.Object[]>();
		}

		public bool __Gen_Wrap_966(object P0, object P1, object P2, bool P3)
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

		public bool __Gen_Wrap_967(object P0, object P1, object P2, object P3, bool P4)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 6 : 5);
			return call.GetBoolean();
		}

		public bool __Gen_Wrap_968(object P0, object P1, RenderPassEvent P2, object P3)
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
			return call.GetBoolean();
		}

		public void __Gen_Wrap_969(object P0, int P1, ref RenderTextureDescriptor P2, FilterMode P3)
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
			call.PushInt32((int)P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4, 1);
			P2 = call.GetAsType<RenderTextureDescriptor>();
		}

		public void __Gen_Wrap_970(object P0, RenderTargetIdentifier P1, RadiantRenderFeature.Pass P2)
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

		public int __Gen_Wrap_971(RadiantVirtualEmitter P0, RadiantVirtualEmitter P1)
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

		public float __Gen_Wrap_972(Bounds P0, float P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushSingle(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public float __Gen_Wrap_973(Vector3 P0, object P1)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushObject(P1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2);
			return call.GetSingle();
		}

		public int __Gen_Wrap_974(out ReflectionProbe P0, out ReflectionProbe P1)
		{
			Call call = Call.Begin();
			call.PushObject(null);
			call.PushObject(null);
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushRef(0);
			call.PushRef(1);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 3 : 2, 2);
			P0 = call.GetAsType<ReflectionProbe>();
			P1 = call.GetAsType<ReflectionProbe>(1);
			return call.GetInt32(2);
		}

		public float __Gen_Wrap_975(Vector3 P0, Vector3 P1, Vector3 P2, float P3)
		{
			Call call = Call.Begin();
			if (anonObj != null)
			{
				call.PushObject(anonObj);
			}
			call.PushValueType(P0);
			call.PushValueType(P1);
			call.PushValueType(P2);
			call.PushSingle(P3);
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
			return call.GetSingle();
		}

		public void __Gen_Wrap_976(object P0, RenderTargetIdentifier P1, RenderTargetIdentifier P2, RadiantRenderFeature.Pass P3)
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
			virtualMachine.Execute(methodId, ref call, (anonObj != null) ? 5 : 4);
		}

		public void __Gen_Wrap_977(object P0, Bounds P1)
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

		static ILFixDynamicMethodWrapper()
		{
			wrapperArray = new ILFixDynamicMethodWrapper[0];
		}
	}
}
