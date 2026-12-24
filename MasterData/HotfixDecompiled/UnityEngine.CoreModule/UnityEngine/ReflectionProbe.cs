namespace UnityEngine
{
	[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
	public sealed class ReflectionProbe : Behaviour
	{
		public enum ReflectionProbeEvent
		{
			ReflectionProbeAdded,
			ReflectionProbeRemoved
		}

		private static Dictionary<int, Action<Texture>> registeredDefaultReflectionSetActions = new Dictionary<int, Action<Texture>>();

		private static List<Action<Texture>> registeredDefaultReflectionTextureActions = new List<Action<Texture>>();

		[NativeName("ProbeType")]
		[Obsolete("type property has been deprecated. Starting with Unity 5.4, the only supported reflection probe type is Cube.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public extern ReflectionProbeType type
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("BoxSize")]
		public Vector3 size
		{
			get
			{
				get_size_Injected(out var ret);
				return ret;
			}
			set
			{
				set_size_Injected(ref value);
			}
		}

		[NativeName("BoxOffset")]
		public Vector3 center
		{
			get
			{
				get_center_Injected(out var ret);
				return ret;
			}
			set
			{
				set_center_Injected(ref value);
			}
		}

		[NativeName("Near")]
		public extern float nearClipPlane
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("Far")]
		public extern float farClipPlane
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("IntensityMultiplier")]
		public extern float intensity
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("GlobalAABB")]
		public Bounds bounds
		{
			get
			{
				get_bounds_Injected(out var ret);
				return ret;
			}
		}

		[NativeName("HDR")]
		public extern bool hdr
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("RenderDynamicObjects")]
		public extern bool renderDynamicObjects
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float shadowDistance
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int resolution
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int cullingMask
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern ReflectionProbeClearFlags clearFlags
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public Color backgroundColor
		{
			get
			{
				get_backgroundColor_Injected(out var ret);
				return ret;
			}
			set
			{
				set_backgroundColor_Injected(ref value);
			}
		}

		public extern float blendDistance
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool boxProjection
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern ReflectionProbeMode mode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int importance
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern ReflectionProbeRefreshMode refreshMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern ReflectionProbeTimeSlicingMode timeSlicingMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern Texture bakedTexture
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern Texture customBakedTexture
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern RenderTexture realtimeTexture
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern Texture texture
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public Vector4 textureHDRDecodeValues
		{
			[NativeName("CalculateHDRDecodeValues")]
			get
			{
				get_textureHDRDecodeValues_Injected(out var ret);
				return ret;
			}
		}

		[StaticAccessor("GetReflectionProbes()")]
		public static extern int minBakedCubemapResolution
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[StaticAccessor("GetReflectionProbes()")]
		public static extern int maxBakedCubemapResolution
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[StaticAccessor("GetReflectionProbes()")]
		public static Vector4 defaultTextureHDRDecodeValues
		{
			get
			{
				get_defaultTextureHDRDecodeValues_Injected(out var ret);
				return ret;
			}
		}

		[StaticAccessor("GetReflectionProbes()")]
		public static extern Texture defaultTexture
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public static event Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged;

		[Obsolete("ReflectionProbe.defaultReflectionSet has been deprecated. Use ReflectionProbe.defaultReflectionTexture. (UnityUpgradable) -> UnityEngine.ReflectionProbe.defaultReflectionTexture", false)]
		public static event Action<Cubemap> defaultReflectionSet
		{
			add
			{
				if (registeredDefaultReflectionTextureActions.Any((Action<Texture> h) => h.Method == value.Method))
				{
					return;
				}
				Action<Texture> value2 = (Texture b) =>
				{
					if (b is Cubemap obj)
					{
						value(obj);
					}
				};
				defaultReflectionTexture += value2;
				registeredDefaultReflectionSetActions[value.Method.GetHashCode()] = value2;
			}
			remove
			{
				if (registeredDefaultReflectionSetActions.TryGetValue(value.Method.GetHashCode(), out var value2))
				{
					defaultReflectionTexture -= value2;
					registeredDefaultReflectionSetActions.Remove(value.Method.GetHashCode());
				}
			}
		}

		public static event Action<Texture> defaultReflectionTexture
		{
			add
			{
				if (!registeredDefaultReflectionTextureActions.Any((Action<Texture> h) => h.Method == value.Method) && !registeredDefaultReflectionSetActions.ContainsKey(value.Method.GetHashCode()))
				{
					registeredDefaultReflectionTextureActions.Add(value);
				}
			}
			remove
			{
				registeredDefaultReflectionTextureActions.Remove(value);
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Reset();

		public int RenderProbe()
		{
			return RenderProbe(null);
		}

		public int RenderProbe([UnityEngine.Internal.DefaultValue("null")] RenderTexture targetTexture)
		{
			return ScheduleRender(timeSlicingMode, targetTexture);
		}

		[MethodImpl((MethodImplOptions)4096)]
		public extern bool IsFinishedRendering(int renderId);

		[MethodImpl((MethodImplOptions)4096)]
		private extern int ScheduleRender(ReflectionProbeTimeSlicingMode timeSlicingMode, RenderTexture targetTexture);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeHeader("Runtime/Camera/CubemapGPUUtility.h")]
		[FreeFunction("CubemapGPUBlend")]
		public static extern bool BlendCubemap(Texture src, Texture dst, float blend, RenderTexture target);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("UpdateSampleData")]
		[StaticAccessor("GetReflectionProbes()")]
		public static extern void UpdateCachedState();

		[RequiredByNativeCode]
		private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbeEvent probeEvent)
		{
			reflectionProbeChanged?.Invoke(probe, probeEvent);
		}

		[RequiredByNativeCode]
		private static void CallSetDefaultReflection(Texture defaultReflectionCubemap)
		{
			foreach (Action<Texture> registeredDefaultReflectionTextureAction in registeredDefaultReflectionTextureActions)
			{
				registeredDefaultReflectionTextureAction(defaultReflectionCubemap);
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_size_Injected(out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_size_Injected(ref Vector3 value);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_center_Injected(out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_center_Injected(ref Vector3 value);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_bounds_Injected(out Bounds ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_backgroundColor_Injected(out Color ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_backgroundColor_Injected(ref Color value);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_textureHDRDecodeValues_Injected(out Vector4 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private static extern void get_defaultTextureHDRDecodeValues_Injected(out Vector4 ret);
	}
}
