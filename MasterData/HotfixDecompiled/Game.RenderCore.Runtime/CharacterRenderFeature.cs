[DisallowMultipleRendererFeature(null)]
public class CharacterRenderFeature : ScriptableRendererFeature
{
	public static class EyeDecal
	{
		public sealed class Settings
		{
			public DecalProjector Left;

			public DecalProjector Right;

			public readonly List<Renderer> Receivers = new List<Renderer>(4);

			private Material m_LeftMaterial;

			private Material m_RightMaterial;

			private int m_LeftPass = -1;

			private int m_RightPass = -1;

			internal int GetPass(Material material, bool isRight)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 6:
						if ((UnityEngine.Object)(m_LeftMaterial) != (UnityEngine.Object)(material))
						{
							num = 4;
							break;
						}
						goto IL_0079;
					default:
						if (!(UnityEngine.Object)(material))
						{
							return -1;
						}
						num = (isRight ? 5 : 6);
						break;
					case 5:
						if ((UnityEngine.Object)(m_RightMaterial) != (UnityEngine.Object)(material))
						{
							num = 2;
							break;
						}
						goto IL_00ec;
					case 0:
						return m_RightPass;
					case 2:
						m_RightMaterial = material;
						m_RightPass = ((Material)(material)).FindPass((string)("CharacterEyeDecal"));
						goto IL_00ec;
					case 4:
						m_LeftMaterial = material;
						m_LeftPass = ((Material)(material)).FindPass((string)("CharacterEyeDecal"));
						goto IL_0079;
					case 1:
						{
							return m_LeftPass;
						}
						IL_0079:
						num = 1;
						break;
						IL_00ec:
						num = 0;
						break;
					}
				}
			}
		}

		private static readonly List<Settings> Active = new List<Settings>(1);

		private static readonly ProfilingSampler Sampler = new ProfilingSampler("Character Eye Decal");

		private static readonly int WorldToBox0Id = Shader.PropertyToID((string)("_EyeDecalWorldToBox0"));

		private static readonly int WorldToBox1Id = Shader.PropertyToID((string)("_EyeDecalWorldToBox1"));

		private static readonly int UV0Id = Shader.PropertyToID((string)("_EyeDecalUV0"));

		private static readonly int UV1Id = Shader.PropertyToID((string)("_EyeDecalUV1"));

		private static readonly int FadeId = Shader.PropertyToID((string)("_EyeDecalFade"));

		public static void Add(Settings settings)
		{
			if (settings == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Active.Add(settings);
					return;
				}
				if (!Active.Contains(settings))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void Remove(Settings settings)
		{
			Active.Remove(settings);
		}

		internal unsafe static void Draw(CommandBuffer cmd, ref CameraData cameraData, int layerMask)
		{
			int num = 0;
			bool flag2 = default;
			bool flag = default;
			Settings settings = default;
			Material material3 = default;
			int num10 = default;
			int num11 = default;
			Material material2 = default;
			int num4 = default;
			float x = default;
			Matrix4x4 matrix4x = default;
			Vector4 vector2 = default;
			int num8 = default;
			object obj3 = default;
			float num5 = default;
			Matrix4x4 matrix4x2 = default;
			Vector4 vector3 = default;
			int num9 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->isPreviewCamera)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (Active.Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					int num2 = ((Camera)(cameraData.camera)).cullingMask;
					ProfilingScope profilingScope = new ProfilingScope(cmd, Sampler);
					try
					{
						num = 11;
						while (true)
						{
							int num6;
							object obj4;
							Matrix4x4 matrix4x3;
							Vector4 vector;
							Vector4 vector4;
							int num12;
							object obj;
							switch (num)
							{
							case 4:
								if (flag2 & flag)
								{
									num = 14;
									continue;
								}
								goto IL_040c;
							case 17:
								num6 = ((CharacterRenderFeature.EyeDecal.Settings)(settings)).GetPass((Material)(material3), (((byte)(1))) != 0);
								break;
							case 16:
								obj4 = ((DecalProjector)(settings.Left)).material;
								goto IL_048a;
							case 19:
								num10 = num11;
								if (num10 < 0)
								{
									num = 13;
									continue;
								}
								goto IL_0278;
							case 14:
								if ((UnityEngine.Object)(material2) == (UnityEngine.Object)(material3))
								{
									num = 7;
									continue;
								}
								goto IL_040c;
							case 3:
							{
								List<Renderer> receivers2 = settings.Receivers;
								Material material4 = material2;
								int num7 = num4;
								matrix4x3 = Matrix4x4.identity;
								vector = Vector4.zero;
								vector4 = new Vector4(x, 1913848805, 1913848805, 1913848805);
								CharacterRenderFeature.EyeDecal.DrawReceivers((CommandBuffer)(cmd), (List<Renderer>)(receivers2), (layerMask), (num2), (Material)(material4), (num7), in *(Matrix4x4*)((UIntPtr)(&matrix4x)), in *(Matrix4x4*)((UIntPtr)(&matrix4x3)), in *(Vector4*)((UIntPtr)(&vector2)), in *(Vector4*)((UIntPtr)(&vector)), in *(Vector4*)((UIntPtr)(&vector4)));
								goto IL_03dd;
							}
							default:
								num8 = 0;
								goto IL_039a;
							case 13:
								flag = (byte)(0) != 0;
								goto IL_0278;
							case 21:
								flag2 = CharacterRenderFeature.EyeDecal.TryBuildBox((DecalProjector)(settings.Left), out *(Matrix4x4*)((UIntPtr)(&matrix4x)), out *(Vector4*)((UIntPtr)(&vector2)), out *(float*)((UIntPtr)(&x)));
								if (!flag2)
								{
									obj4 = null;
									goto IL_048a;
								}
								num = 16;
								continue;
							case 10:
								material2 = (Material)obj3;
								if (flag2)
								{
									num = 18;
									continue;
								}
								num12 = -1;
								goto IL_0498;
							case 8:
								flag2 = (byte)(0) != 0;
								goto IL_0421;
							case 1:
								if (num8 >= Active.Count)
								{
									return;
								}
								num = 6;
								continue;
							case 20:
							{
								List<Renderer> receivers3 = settings.Receivers;
								Material material5 = material3;
								int num13 = num10;
								matrix4x3 = Matrix4x4.identity;
								vector = Vector4.zero;
								vector4 = new Vector4(num5, 1913848805, 1913848805, 1913848805);
								CharacterRenderFeature.EyeDecal.DrawReceivers((CommandBuffer)(cmd), (List<Renderer>)(receivers3), (layerMask), (num2), (Material)(material5), (num13), in *(Matrix4x4*)((UIntPtr)(&matrix4x2)), in *(Matrix4x4*)((UIntPtr)(&matrix4x3)), in *(Vector4*)((UIntPtr)(&vector3)), in *(Vector4*)((UIntPtr)(&vector)), in *(Vector4*)((UIntPtr)(&vector4)));
								goto IL_03bb;
							}
							case 9:
								flag = CharacterRenderFeature.EyeDecal.TryBuildBox((DecalProjector)(settings.Right), out *(Matrix4x4*)((UIntPtr)(&matrix4x2)), out *(Vector4*)((UIntPtr)(&vector3)), out *(float*)((UIntPtr)(&num5)));
								if (!flag)
								{
									obj = null;
									goto IL_04a6;
								}
								num = 2;
								continue;
							case 0:
								num8 = ExprUtility.Add((num8), (1));
								goto IL_039a;
							case 18:
								num12 = ((CharacterRenderFeature.EyeDecal.Settings)(settings)).GetPass((Material)(material2), (((byte)(0))) != 0);
								goto IL_0498;
							case 12:
								num4 = num9;
								if (num4 < 0)
								{
									num = 8;
									continue;
								}
								goto IL_0421;
							case 15:
								if (settings.Receivers.Count != 0)
								{
									num = 21;
									continue;
								}
								goto IL_03bb;
							case 6:
								settings = Active[num8];
								if (settings != null)
								{
									num = 15;
									continue;
								}
								goto IL_03bb;
							case 5:
								material3 = (Material)obj2;
								if (!flag)
								{
									num6 = -1;
									break;
								}
								num = 17;
								continue;
							case 2:
								obj = ((DecalProjector)(settings.Right)).material;
								goto IL_04a6;
							case 7:
								{
									List<Renderer> receivers = settings.Receivers;
									Material material = material2;
									int num3 = num4;
									vector = new Vector4(x, num5, 1913848805, 1913848805);
									CharacterRenderFeature.EyeDecal.DrawReceivers((CommandBuffer)(cmd), (List<Renderer>)(receivers), (layerMask), (num2), (Material)(material), (num3), in *(Matrix4x4*)((UIntPtr)(&matrix4x)), in *(Matrix4x4*)((UIntPtr)(&matrix4x2)), in *(Vector4*)((UIntPtr)(&vector2)), in *(Vector4*)((UIntPtr)(&vector3)), in *(Vector4*)((UIntPtr)(&vector)));
									goto IL_03bb;
								}
								IL_039a:
								num = 1;
								continue;
								IL_03dd:
								if (flag)
								{
									num = 20;
									continue;
								}
								goto IL_03bb;
								IL_04a6:
								obj2 = obj;
								num = 5;
								continue;
								IL_0278:
								if (flag2 || flag)
								{
									num = 4;
									continue;
								}
								goto IL_03bb;
								IL_03bb:
								num = 0;
								continue;
								IL_0421:
								num = 9;
								continue;
								IL_040c:
								if (flag2)
								{
									num = 3;
									continue;
								}
								goto IL_03dd;
								IL_0498:
								num9 = num12;
								num = 12;
								continue;
								IL_048a:
								obj3 = obj4;
								num = 10;
								continue;
							}
							num11 = num6;
							num = 19;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private unsafe static bool TryBuildBox(DecalProjector projector, out Matrix4x4 worldToBox, out Vector4 uvScaleBias, out float fade)
		{
			int num = 5;
			Transform transform = default;
			Vector3 vector2 = default;
			Matrix4x4 matrix4x2 = default;
			while (true)
			{
				Matrix4x4 matrix4x3;
				switch (num)
				{
				case 0:
					transform = ((UnityEngine.Component)(projector)).transform;
					num = ((((DecalProjector)(projector)).scaleMode != (DecalScaleMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 8);
					break;
				default:
					worldToBox = Matrix4x4.identity;
					uvScaleBias = Vector4.zero;
					fade = 1913848805;
					if ((UnityEngine.Object)(projector))
					{
						num = 2;
						break;
					}
					goto IL_01ec;
				case 11:
					fade = ((DecalProjector)(projector)).fadeFactor;
					num = ((!(fade <= 240918158)) ? 4 : 12);
					break;
				case 6:
				{
					Matrix4x4 matrix4x4 = Matrix4x4.TRS((((Transform)(transform)).position), (((Transform)(transform)).rotation), (Vector3.one));
					matrix4x3 = ((Matrix4x4*)((nint)(&matrix4x4)))->inverse;
					goto IL_0244;
				}
				case 2:
					if (((GameObject)(((UnityEngine.Component)(projector)).gameObject)).activeInHierarchy)
					{
						num = 11;
						break;
					}
					goto IL_01ec;
				case 9:
					if (Mathf.Abs((vector2.z)) < 270990087)
					{
						goto IL_00cd;
					}
					num = 0;
					break;
				case 4:
					vector2 = ((DecalProjector)(projector)).size;
					if (!(Mathf.Abs((vector2.x)) < 270990087))
					{
						num = 1;
						break;
					}
					goto IL_00cd;
				case 8:
					matrix4x3 = ((Transform)(transform)).worldToLocalMatrix;
					goto IL_0244;
				case 12:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					if (!(Mathf.Abs((vector2.y)) < 270990087))
					{
						num = 9;
						break;
					}
					goto IL_00cd;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					{
						Matrix4x4 matrix4x = matrix4x2;
						Vector3 vector = new Vector3(1908845755 / vector2.x, 1908845755 / vector2.y, 1908845755 / vector2.z);
						worldToBox = ((Matrix4x4.Scale((vector))) * (Matrix4x4.Translate((-(((DecalProjector)(projector)).pivot))))) * (matrix4x);
						Vector2 vector3 = ((DecalProjector)(projector)).uvScale;
						Vector2 vector4 = ((DecalProjector)(projector)).uvBias;
						uvScaleBias = new Vector4(vector3.x, vector3.y, vector4.x, vector4.y);
						return (byte)(1) != 0;
					}
					IL_00cd:
					num = 3;
					break;
					IL_01ec:
					num = 10;
					break;
					IL_0244:
					matrix4x2 = matrix4x3;
					num = 7;
					break;
				}
			}
		}

		private unsafe static void DrawReceivers(CommandBuffer cmd, List<Renderer> receivers, int layerMask, int cullingMask, Material material, int pass, in Matrix4x4 box0, in Matrix4x4 box1, in Vector4 uv0, in Vector4 uv1, in Vector4 fade)
		{
			int num = 13;
			GameObject gameObject = default;
			Renderer renderer = default;
			int num3 = default;
			Mesh mesh = default;
			object obj2 = default;
			bool flag = default;
			int num2 = default;
			MeshFilter meshFilter = default;
			int num4 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 16:
					gameObject = ((UnityEngine.Component)(renderer)).gameObject;
					if (((GameObject)(gameObject)).activeInHierarchy)
					{
						num = 5;
						continue;
					}
					goto IL_0158;
				case 0:
					if (num3 >= receivers.Count)
					{
						return;
					}
					num = 10;
					continue;
				case 12:
					mesh = (Mesh)obj2;
					if (!(UnityEngine.Object)(mesh))
					{
						goto IL_0158;
					}
					if (!flag)
					{
						num = 4;
						continue;
					}
					goto IL_021b;
				case 3:
					if (num2 >= ((Mesh)(mesh)).subMeshCount)
					{
						goto IL_0158;
					}
					num = 1;
					continue;
				case 1:
					((CommandBuffer)(cmd)).DrawRenderer((Renderer)(renderer), (Material)(material), (num2), (pass));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010f;
				case 11:
					if (((Renderer)(renderer)).enabled)
					{
						num = 16;
						continue;
					}
					goto IL_0158;
				case 14:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_01b0;
				case 6:
					obj = ((MeshFilter)(meshFilter)).sharedMesh;
					break;
				default:
					flag = (byte)(0) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b0;
				case 5:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525)) << (((GameObject)(gameObject)).layer & ExprUtility.Add((-883016648), (883016679)));
					if ((layerMask & num4) != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0158;
				case 10:
					renderer = receivers[num3];
					if ((UnityEngine.Object)(renderer))
					{
						num = 11;
						continue;
					}
					goto IL_0158;
				case 2:
					if ((cullingMask & num4) != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0158;
				case 8:
					skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
					num = (((object)skinnedMeshRenderer == null) ? 15 : 9);
					continue;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010f;
				case 9:
					obj = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh;
					break;
				case 4:
					((CommandBuffer)(cmd)).SetGlobalMatrix((WorldToBox0Id), (box0));
					((CommandBuffer)(cmd)).SetGlobalMatrix((WorldToBox1Id), (box1));
					((CommandBuffer)(cmd)).SetGlobalVector((UV0Id), (uv0));
					((CommandBuffer)(cmd)).SetGlobalVector((UV1Id), (uv1));
					((CommandBuffer)(cmd)).SetGlobalVector((FadeId), (fade));
					flag = (byte)(1) != 0;
					goto IL_021b;
				case 15:
					{
						if (((UnityEngine.Component)(renderer)).TryGetComponent(out *(MeshFilter*)((UIntPtr)(&meshFilter))))
						{
							num = 6;
							continue;
						}
						obj = null;
						break;
					}
					IL_010f:
					num = 3;
					continue;
					IL_0158:
					num = 14;
					continue;
					IL_01b0:
					num = 0;
					continue;
					IL_021b:
					num = 7;
					continue;
				}
				obj2 = obj;
				num = 12;
			}
		}
	}

	private sealed class CharacterOpaquePass : ScriptableRenderPass
	{
		private const byte k_IdentityMask = 3;

		private const byte k_BrowStencil = 3;

		private const byte k_FringeShadowBit = 4;

		private static readonly ProfilingSampler s_BrowFringeMaskSampler = new ProfilingSampler("Character Brow Fringe Mask");

		private static readonly ProfilingSampler s_CasterSampler = new ProfilingSampler("FringeShadowCaster");

		private static readonly ProfilingSampler s_ReceiverSampler = new ProfilingSampler("FringeShadowReceiver");

		private static readonly RenderStateBlock s_BrowFringeMaskState;

		private static readonly List<ShaderTagId> s_FringeShadowMaskTags;

		private static readonly List<ShaderTagId> s_CasterTags;

		private static readonly List<ShaderTagId> s_ReceiverTags;

		private readonly FilteringSettings m_CasterFilter;

		private readonly FilteringSettings m_ReceiverFilter;

		private static readonly ProfilingSampler s_Sampler;

		private static readonly ProfilingSampler s_BodySampler;

		private static readonly ProfilingSampler s_OverlaySampler;

		private static readonly List<ShaderTagId> s_BodyTags;

		private static readonly List<ShaderTagId> s_OverlayTags;

		private static readonly List<ShaderTagId> s_TransparentMaskTags;

		private static readonly List<ShaderTagId> s_DeferredHairTags;

		private static readonly List<ShaderTagId> s_DeferredOutlineTags;

		private readonly FilteringSettings m_Filter;

		private ScriptableRenderer m_Renderer;

		private bool m_IsDeferred;

		private bool m_DrawSilhouetteMask;

		private bool m_DrawTransparentMask;

		private unsafe void DrawFringeShadow(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData, FilteringSettings hairFilter)
		{
			int num = 1;
			SortingCriteria defaultOpaqueSortFlags = default;
			while (true)
			{
				FilteringSettings filteringSettings;
				switch (num)
				{
				default:
					filteringSettings = m_ReceiverFilter;
					if (((FilteringSettings*)((nint)(&filteringSettings)))->layerMask == 0)
					{
						return;
					}
					break;
				case 0:
				{
					ProfilingScope profilingScope = new ProfilingScope(cmd, s_BrowFringeMaskSampler);
					try
					{
						switch (0)
						{
						default:
							CharacterRenderFeature.Draw((context), (CommandBuffer)(cmd), ref renderingData, (List<ShaderTagId>)(s_FringeShadowMaskTags), (SortingCriteria)(23), (hairFilter), (s_BrowFringeMaskState));
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							defaultOpaqueSortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
							filteringSettings = m_CasterFilter;
							if (((FilteringSettings*)((nint)(&filteringSettings)))->layerMask != 0)
							{
								goto IL_00cf;
							}
							break;
						case 1:
							profilingScope = new ProfilingScope(cmd, s_CasterSampler);
							try
							{
								switch (0)
								{
								default:
									CharacterRenderFeature.Draw((context), (CommandBuffer)(cmd), ref renderingData, (List<ShaderTagId>)(s_CasterTags), (SortingCriteria)((int)defaultOpaqueSortFlags), (m_CasterFilter), (default));
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						break;
						IL_00cf:
						num = 1;
					}
					switch (0)
					{
					}
					profilingScope = new ProfilingScope(cmd, s_ReceiverSampler);
					try
					{
						switch (0)
						{
						}
						CharacterRenderFeature.Draw((context), (CommandBuffer)(cmd), ref renderingData, (List<ShaderTagId>)(s_ReceiverTags), (SortingCriteria)((int)defaultOpaqueSortFlags), (m_ReceiverFilter), (default));
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public CharacterOpaquePass(LayerMask layerMask, LayerMask casterLayers, LayerMask receiverLayers)
		{
			((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(300);
			m_Filter = new FilteringSettings(RenderQueueRange.opaque, (int)(layerMask), (uint)-1, 0);
			m_CasterFilter = new FilteringSettings(RenderQueueRange.opaque, (int)(casterLayers), (uint)-1, 0);
			m_ReceiverFilter = new FilteringSettings(RenderQueueRange.opaque, (int)(receiverLayers), (uint)-1, 0);
		}

		public void Setup(ScriptableRenderer renderer, bool isDeferred, bool drawSilhouetteMask, bool drawTransparentMask)
		{
			m_Renderer = renderer;
			m_IsDeferred = isDeferred;
			m_DrawSilhouetteMask = drawSilhouetteMask;
			m_DrawTransparentMask = ((isDeferred ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & drawTransparentMask;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			CharacterRenderFeature.Targets.SetupCharMask((CommandBuffer)(cmd), (cameraTextureDescriptor), ((m_IsDeferred ? ((byte)1) : ((byte)0))) != 0);
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			switch (0)
			{
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			FilteringSettings filteringSettings = CharacterRenderFeature.FilterForCamera((m_Filter), ref renderingData.cameraData);
			ProfilingScope profilingScope = new ProfilingScope(commandBuffer, s_Sampler);
			try
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = (m_IsDeferred ? 2 : 0);
						continue;
					case 2:
						CharacterRenderFeature.Targets.BindCamera((CommandBuffer)(commandBuffer), (ScriptableRenderer)(m_Renderer));
						break;
					case 0:
					{
						CharacterRenderFeature.Targets.BindForwardMrt((CommandBuffer)(commandBuffer), (ScriptableRenderer)(m_Renderer));
						ProfilingScope profilingScope2 = new ProfilingScope(commandBuffer, s_BodySampler);
						try
						{
							switch (0)
							{
							default:
								CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_BodyTags), (SortingCriteria)(23), (filteringSettings), (default));
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)profilingScope2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					}
					break;
				}
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						CharacterRenderFeature.Silhouette.DrawMask((CommandBuffer)(commandBuffer), ref renderingData.cameraData);
						goto IL_015e;
					default:
						((CharacterRenderFeature.CharacterOpaquePass)(this)).DrawFringeShadow((context), (CommandBuffer)(commandBuffer), ref renderingData, (filteringSettings));
						CharacterRenderFeature.EyeDecal.Draw((CommandBuffer)(commandBuffer), ref renderingData.cameraData, (((FilteringSettings*)((nint)(&filteringSettings)))->layerMask));
						if (m_DrawSilhouetteMask)
						{
							num = 2;
							continue;
						}
						goto IL_015e;
					case 1:
						{
							ProfilingScope profilingScope2 = new ProfilingScope(commandBuffer, s_OverlaySampler);
							try
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										num = (m_IsDeferred ? 1 : 0);
										continue;
									case 2:
										CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_DeferredHairTags), (SortingCriteria)(23), (filteringSettings), (default));
										CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_DeferredOutlineTags), (SortingCriteria)((int)renderingData.cameraData.defaultOpaqueSortFlags), (filteringSettings), (default));
										break;
									case 1:
										if (CharacterRenderFeature.Targets.TryBindDeferredOverlay((CommandBuffer)(commandBuffer), (UniversalRenderer)((UniversalRenderer)m_Renderer)))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_OverlayTags), (SortingCriteria)(23), (filteringSettings), (default));
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)profilingScope2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									if (m_DrawTransparentMask)
									{
										num = 0;
										continue;
									}
									goto IL_02ee;
								case 0:
								{
									FilteringSettings filteringSettings2 = filteringSettings;
									((FilteringSettings*)((nint)(&filteringSettings2)))->renderQueueRange = (RenderQueueRange.transparent);
									CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_TransparentMaskTags), (SortingCriteria)(23), (filteringSettings2), (default));
									goto IL_02ee;
								}
								case 1:
									{
										CharacterRenderFeature.Targets.BindCamera((CommandBuffer)(commandBuffer), (ScriptableRenderer)(m_Renderer));
										break;
									}
									IL_02ee:
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
						IL_015e:
						num = 1;
						continue;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			CharacterRenderFeature.Targets.ReleaseCharMask((CommandBuffer)(cmd), ((m_IsDeferred ? ((byte)1) : ((byte)0))) != 0);
		}

		unsafe static CharacterOpaquePass()
		{
			RenderStateBlock renderStateBlock = new RenderStateBlock((RenderStateMask)13);
			((RenderStateBlock*)((nint)(&renderStateBlock)))->depthState = (new DepthState((byte)(0) != 0, (CompareFunction)ExprUtility.Add((2018297415), (-2018297411))));
			((RenderStateBlock*)((nint)(&renderStateBlock)))->stencilReference = (7);
			((RenderStateBlock*)((nint)(&renderStateBlock)))->stencilState = (new StencilState((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, (byte)3, (byte)(4), (CompareFunction)3, (StencilOp)2, (StencilOp)(0), (StencilOp)(0)));
			BlendState blendState = default;
			((BlendState*)((nint)(&blendState)))->blendState0 = (new RenderTargetBlendState((ColorWriteMask)(0), (BlendMode)(1), (BlendMode)(0), (BlendMode)ExprUtility.Xor((-2097817526), (-2097817525)), (BlendMode)ExprUtility.Multiply((-1691519837), (0)), (BlendOp)(0), (BlendOp)ExprUtility.Multiply((-1691519837), (0))));
			((RenderStateBlock*)((nint)(&renderStateBlock)))->blendState = (blendState);
			s_BrowFringeMaskState = renderStateBlock;
			s_FringeShadowMaskTags = new List<ShaderTagId>
			{
				new ShaderTagId("FringeShadowMask")
			};
			s_CasterTags = new List<ShaderTagId>
			{
				new ShaderTagId("FringeShadowCaster")
			};
			s_ReceiverTags = new List<ShaderTagId>
			{
				new ShaderTagId("FringeShadowReceiver")
			};
			s_Sampler = new ProfilingSampler("CharacterOpaque");
			s_BodySampler = new ProfilingSampler("Character Body");
			s_OverlaySampler = new ProfilingSampler("Outline + HairTrans");
			s_BodyTags = new List<ShaderTagId>
			{
				new ShaderTagId("Character"),
				new ShaderTagId("CharacterEye"),
				new ShaderTagId("PreStencil")
			};
			s_OverlayTags = new List<ShaderTagId>
			{
				new ShaderTagId("HairTrans"),
				new ShaderTagId("Outline")
			};
			s_TransparentMaskTags = new List<ShaderTagId>
			{
				new ShaderTagId("CharacterTransparentMask")
			};
			s_DeferredHairTags = new List<ShaderTagId>
			{
				new ShaderTagId("CharacterHairTransGBuffer")
			};
			s_DeferredOutlineTags = new List<ShaderTagId>
			{
				new ShaderTagId("CharacterOutlineGBuffer")
			};
		}
	}

	private sealed class CharacterPrePass : ScriptableRenderPass
	{
		private static readonly int s_Shadow = Shader.PropertyToID((string)("_CharShadowTex"));

		private static readonly int s_Depth = Shader.PropertyToID((string)("_CharPrepassDepth"));

		private static readonly ProfilingSampler s_Sampler = new ProfilingSampler("CharacterPrePass");

		private static readonly List<ShaderTagId> s_Tags = new List<ShaderTagId>
		{
			new ShaderTagId("CharacterPrePass")
		};

		private static readonly List<ShaderTagId> s_TransparentTags = new List<ShaderTagId>
		{
			new ShaderTagId("CharacterTransparentPrePass")
		};

		private readonly FilteringSettings m_Filter;

		public CharacterPrePass(LayerMask layerMask)
		{
			m_Filter = new FilteringSettings(RenderQueueRange.all, (int)(layerMask), (uint)-1, 0);
		}

		public void Setup(bool isDeferred)
		{
			int num = 3;
			CharacterPrePass characterPrePass3 = default;
			CharacterPrePass characterPrePass = default;
			int num2 = default;
			while (true)
			{
				CharacterPrePass characterPrePass2;
				int num3;
				switch (num)
				{
				case 0:
					characterPrePass2 = characterPrePass3;
					num3 = 209;
					goto IL_0054;
				case 1:
					characterPrePass2 = characterPrePass3;
					num3 = 249;
					goto IL_0054;
				case 2:
					{
						((ScriptableRenderPass)(characterPrePass)).renderPassEvent = (RenderPassEvent)(num2);
						return;
					}
					IL_0054:
					num2 = num3;
					characterPrePass = characterPrePass2;
					num = 2;
					continue;
				}
				if (!isDeferred)
				{
					characterPrePass3 = this;
					num = 1;
				}
				else
				{
					characterPrePass3 = this;
					num = 0;
				}
			}
		}

		public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			RenderTextureDescriptor renderTextureDescriptor = CharacterRenderFeature.Targets.ColorDescriptor((cameraTextureDescriptor));
			((CommandBuffer)(cmd)).GetTemporaryRT((s_Shadow), (renderTextureDescriptor));
			((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->graphicsFormat = (GraphicsFormat)(0);
			((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->depthStencilFormat = (GraphicsFormat)(91);
			((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->memoryless = (RenderTextureMemoryless)(2);
			((CommandBuffer)(cmd)).GetTemporaryRT((s_Depth), (renderTextureDescriptor));
			((ScriptableRenderPass)(this)).ConfigureTarget(((RenderTargetIdentifier)(s_Shadow)), ((RenderTargetIdentifier)(s_Depth)));
			((ScriptableRenderPass)(this)).ConfigureClear((ClearFlag)(7), (Color.clear));
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			switch (0)
			{
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			ProfilingScope profilingScope = new ProfilingScope(commandBuffer, s_Sampler);
			try
			{
				switch (0)
				{
				default:
				{
					FilteringSettings filteringSettings = CharacterRenderFeature.FilterForCamera((m_Filter), ref renderingData.cameraData);
					CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_Tags), (SortingCriteria)((int)renderingData.cameraData.defaultOpaqueSortFlags), (filteringSettings), (default));
					CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_TransparentTags), (SortingCriteria)(23), (filteringSettings), (default));
					break;
				}
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((s_Shadow));
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((s_Depth));
		}
	}

	public static class Silhouette
	{
		public sealed class Settings
		{
			public Material Material;

			public Vector3 Offset;

			public float Scale = 1908845755;

			public bool WriteCharacterMask;

			public Vector3 Pivot;

			public Renderer[] Renderers;

			private Material cachedMaterial;

			private int colorPass = -1;

			private int maskPass = -1;

			internal int GetPass(bool mask)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						cachedMaterial = Material;
						colorPass = ((Material)(Material)).FindPass((string)("EffectDefault"));
						maskPass = ((Material)(Material)).FindPass((string)("CharacterSilhouetteMask"));
						goto IL_008a;
					case 4:
						if (!WriteCharacterMask)
						{
							goto IL_002d;
						}
						goto IL_008f;
					default:
						if ((UnityEngine.Object)(Material))
						{
							num = 1;
							break;
						}
						goto IL_002d;
					case 5:
						if ((UnityEngine.Object)(cachedMaterial) != (UnityEngine.Object)(Material))
						{
							num = 2;
							break;
						}
						goto IL_008a;
					case 1:
						if (Scale <= 1913848805)
						{
							goto IL_002d;
						}
						if (mask)
						{
							num = 4;
							break;
						}
						goto IL_008f;
					case 6:
						return colorPass;
					case 0:
						{
							return maskPass;
						}
						IL_002d:
						return -1;
						IL_008f:
						num = 5;
						break;
						IL_008a:
						num = (mask ? 0 : 6);
						break;
					}
				}
			}

			internal unsafe Matrix4x4 GetProjection(Matrix4x4 view, Matrix4x4 projection)
			{
				Vector2 vector = default;
				Vector4 vector2 = default;
								goto __obf_state_15_default;
				__obf_state_15_0:
					vector = (vector) + ((new Vector2(vector2.x, vector2.y)) * (ExprUtility.Subtract((1908845755), (Scale)) / vector2.w));
					goto IL_006b;
				__obf_state_15_default:
					projection = (projection) * (Matrix4x4.Translate((new Vector3(1913848805, 1913848805, Offset.z))));
					vector = (new Vector2(Offset.x, Offset.y)) * (-1492999995);
					if (!Mathf.Approximately((Scale), (1908845755)))
					{
						goto __obf_state_15_2;
					}
					goto IL_006b;
				__obf_state_15_2:
					vector2 = ((projection) * (view)) * (new Vector4(Pivot.x, Pivot.y, Pivot.z, 1908845755));
					if (vector2.w > 240918158)
					{
						goto __obf_state_15_0;
					}
					goto IL_006b;
				__obf_state_15_3:
					{
						((Matrix4x4*)((nint)(&projection)))->SetRow((0), (((((Matrix4x4*)((nint)(&projection)))->GetRow((0))) * (Scale)) + ((((Matrix4x4*)((nint)(&projection)))->GetRow((3))) * (vector.x))));
						((Matrix4x4*)((nint)(&projection)))->SetRow((1), (((((Matrix4x4*)((nint)(&projection)))->GetRow((ExprUtility.Xor((-2097817526), (-2097817525))))) * (Scale)) + ((((Matrix4x4*)((nint)(&projection)))->GetRow((3))) * (vector.y))));
						return projection;
					}
				IL_006b:
					goto __obf_state_15_3;


			}
		}

		private static readonly List<Settings> Active = new List<Settings>(1);

		private static readonly int CharMaskCharacterOnly = Shader.PropertyToID((string)("_CharMaskCharacterOnly"));

		private static readonly ProfilingSampler MaskSampler = new ProfilingSampler("Character Silhouette Mask");

		private static readonly ProfilingSampler ColorSampler = new ProfilingSampler("Character Silhouette Color");

		public static void Add(Settings settings)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Active.Add(settings);
					return;
				}
				if (!Active.Contains(settings))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void Remove(Settings settings)
		{
			Active.Remove(settings);
		}

		internal unsafe static void DrawMask(CommandBuffer cmd, ref CameraData cameraData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (Active.Count == 0)
					{
						return;
					}
					break;
				case 1:
				{
					ProfilingScope profilingScope = new ProfilingScope(cmd, MaskSampler);
					try
					{
						switch (0)
						{
						}
						CharacterRenderFeature.Silhouette.Draw((CommandBuffer)(cmd), ref cameraData, (((byte)(1))) != 0);
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		public unsafe static void DrawColor(CommandBuffer cmd, ref CameraData cameraData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Active.Count == 0)
					{
						return;
					}
					break;
				case 0:
				{
					ProfilingScope profilingScope = new ProfilingScope(cmd, ColorSampler);
					try
					{
						switch (0)
						{
						}
						((CommandBuffer)(cmd)).SetGlobalFloat((CharMaskCharacterOnly), (1908845755));
						CharacterRenderFeature.Silhouette.Draw((CommandBuffer)(cmd), ref cameraData, (((byte)(0))) != 0);
						((CommandBuffer)(cmd)).SetGlobalFloat((CharMaskCharacterOnly), (1913848805));
						return;
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private unsafe static void Draw(CommandBuffer cmd, ref CameraData cameraData, bool mask)
		{
			int num = 1;
			Settings current = default;
			Renderer[] array = default;
			Renderer[] renderers = default;
			int num5 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			Renderer renderer = default;
			Mesh mesh = default;
			object obj2 = default;
			GameObject gameObject = default;
			int num3 = default;
			int num4 = default;
			MeshFilter meshFilter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->isPreviewCamera)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (cameraData.renderType == CameraRenderType.Base)
					{
						num = 0;
						break;
					}
					return;
				case 2:
				{
					int num2 = ((Camera)(cameraData.camera)).cullingMask;
					Matrix4x4 matrix4x = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->GetViewMatrix((0));
					Matrix4x4 matrix4x2 = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->GetProjectionMatrix((0));
					bool flag = (byte)(0) != 0;
					List<Settings>.Enumerator enumerator = Active.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0167:
							num = 3;
							while (true)
							{
								object obj;
								switch (num)
								{
								case 5:
									((CommandBuffer)(cmd)).SetViewProjectionMatrices((matrix4x), (((CharacterRenderFeature.Silhouette.Settings)(current)).GetProjection((matrix4x), (matrix4x2))));
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									array = renderers;
									num5 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0383;
								case 7:
									skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
									num = (((object)skinnedMeshRenderer == null) ? 9 : 4);
									continue;
								case 8:
									if (((Renderer)(renderer)).enabled)
									{
										num = 15;
										continue;
									}
									goto IL_03cf;
								case 0:
									mesh = (Mesh)obj2;
									if ((UnityEngine.Object)(mesh))
									{
										num = 1;
										continue;
									}
									goto IL_03cf;
								case 13:
									if (ExprUtility.And((num2), (ExprUtility.ShiftLeft((1), (((GameObject)(gameObject)).layer & (31))))) != 0)
									{
										num = 7;
										continue;
									}
									goto IL_03cf;
								case 16:
									((CommandBuffer)(cmd)).DrawRenderer((Renderer)(renderer), (Material)(current.Material), (num3), (num4));
									num3 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_032a;
								case 12:
									if (num5 >= array.Length)
									{
										break;
									}
									num = 6;
									continue;
								default:
									current = enumerator.Current;
									num4 = ((CharacterRenderFeature.Silhouette.Settings)(current)).GetPass(((mask ? ((byte)1) : ((byte)0))) != 0);
									renderers = current.Renderers;
									if (num4 >= 0 && renderers != null)
									{
										num = 5;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00b4;
									}
									num = 14;
									continue;
								case 15:
									gameObject = ((UnityEngine.Component)(renderer)).gameObject;
									if (((GameObject)(gameObject)).activeInHierarchy)
									{
										num = 13;
										continue;
									}
									goto IL_03cf;
								case 10:
									obj = ((MeshFilter)(meshFilter)).sharedMesh;
									goto IL_03db;
								case 1:
									num3 = 0;
									goto IL_032a;
								case 6:
									renderer = array[num5];
									if ((UnityEngine.Object)(renderer))
									{
										num = 8;
										continue;
									}
									goto IL_03cf;
								case 11:
									num5 += 1;
									goto IL_0383;
								case 2:
									if (num3 < ((Mesh)(mesh)).subMeshCount)
									{
										num = 16;
										continue;
									}
									goto IL_03cf;
								case 4:
									obj = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh;
									goto IL_03db;
								case 9:
									{
										if (!((UnityEngine.Component)(renderer)).TryGetComponent(out *(MeshFilter*)((UIntPtr)(&meshFilter))))
										{
											obj = null;
											goto IL_03db;
										}
										num = 10;
										continue;
									}
									IL_032a:
									num = 2;
									continue;
									IL_03db:
									obj2 = obj;
									num = 0;
									continue;
									IL_0383:
									num = 12;
									continue;
									IL_03cf:
									num = 11;
									continue;
								}
								goto IL_0167;
								continue;
								end_IL_00b4:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					if (flag)
					{
						switch (0)
						{
						}
						((CommandBuffer)(cmd)).SetViewProjectionMatrices((matrix4x), (matrix4x2));
					}
					return;
				}
				}
			}
		}
	}

	private static class Targets
	{
		public static readonly int CharMask = Shader.PropertyToID((string)("_CharMaskBlitTex"));

		private static readonly int s_CharMaskSourceGBuffer = Shader.PropertyToID((string)("_CharMaskSourceGBuffer"));

		private static readonly RenderTargetIdentifier[] s_ForwardMrt = new RenderTargetIdentifier[2];

		private static readonly RenderTargetIdentifier[] s_DeferredOverlay = new RenderTargetIdentifier[4];

		private static readonly RenderTargetIdentifier[] s_DeferredTransparent = new RenderTargetIdentifier[3];

		public unsafe static RenderTextureDescriptor ColorDescriptor(RenderTextureDescriptor descriptor)
		{
			((RenderTextureDescriptor*)((nint)(&descriptor)))->graphicsFormat = (GraphicsFormat)(8);
			((RenderTextureDescriptor*)((nint)(&descriptor)))->depthStencilFormat = (GraphicsFormat)(ExprUtility.Multiply((-1691519837), (0)));
			((RenderTextureDescriptor*)((nint)(&descriptor)))->memoryless = (RenderTextureMemoryless)(0);
			((RenderTextureDescriptor*)((nint)(&descriptor)))->useMipMap = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((RenderTextureDescriptor*)((nint)(&descriptor)))->autoGenerateMips = (((byte)(0))) != 0;
			return descriptor;
		}

		public static void SetupCharMask(CommandBuffer cmd, RenderTextureDescriptor descriptor, bool isDeferred)
		{
			int num = 2;
			CommandBuffer commandBuffer2 = default;
			int num3 = default;
			CommandBuffer commandBuffer3 = default;
			int num5 = default;
			float num6 = default;
			while (true)
			{
				CommandBuffer commandBuffer;
				int num2;
				float num4;
				switch (num)
				{
				case 1:
					commandBuffer = commandBuffer2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_0078;
				case 0:
					commandBuffer = commandBuffer2;
					num2 = num3;
					num4 = 1908845755;
					goto IL_0078;
				case 4:
					((CommandBuffer)(commandBuffer3)).SetGlobalFloat((num5), (num6));
					if (!isDeferred)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					{
						((CommandBuffer)(cmd)).GetTemporaryRT((CharMask), (CharacterRenderFeature.Targets.ColorDescriptor((descriptor))));
						((CommandBuffer)(cmd)).SetRenderTarget(((RenderTargetIdentifier)(CharMask)));
						((CommandBuffer)(cmd)).ClearRenderTarget((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Color.clear));
						return;
					}
					IL_0078:
					num6 = num4;
					num5 = num2;
					commandBuffer3 = commandBuffer;
					num = 4;
					continue;
				}
				int num7 = s_CharMaskSourceGBuffer;
				if (!isDeferred)
				{
					num3 = num7;
					commandBuffer2 = cmd;
					num = 1;
				}
				else
				{
					num3 = num7;
					commandBuffer2 = cmd;
					num = 0;
				}
			}
		}

		public static void BindEmptyCharMask()
		{
			Shader.SetGlobalFloat((s_CharMaskSourceGBuffer), (1913848805));
			Shader.SetGlobalTexture((CharMask), (Texture)(Texture2D.blackTexture));
		}

		public static void ReleaseCharMask(CommandBuffer cmd, bool isDeferred)
		{
			if (!isDeferred)
			{
				switch (0)
				{
				}
				((CommandBuffer)(cmd)).ReleaseTemporaryRT((CharMask));
			}
		}

		public static void BindCamera(CommandBuffer cmd, ScriptableRenderer renderer)
		{
			((CommandBuffer)(cmd)).SetRenderTarget((((RTHandle)(((ScriptableRenderer)(renderer)).cameraColorTargetHandle)).nameID), (((RTHandle)(((ScriptableRenderer)(renderer)).cameraDepthTargetHandle)).nameID));
		}

		public static void BindForwardMrt(CommandBuffer cmd, ScriptableRenderer renderer)
		{
			s_ForwardMrt[0] = ((RTHandle)(((ScriptableRenderer)(renderer)).cameraColorTargetHandle)).nameID;
			s_ForwardMrt[ExprUtility.Xor((-2097817526), (-2097817525))] = (RenderTargetIdentifier)(CharMask);
			((CommandBuffer)(cmd)).SetRenderTarget((s_ForwardMrt), (((RTHandle)(((ScriptableRenderer)(renderer)).cameraDepthTargetHandle)).nameID));
		}

		public static bool TryBindDeferredOverlay(CommandBuffer cmd, UniversalRenderer renderer)
		{
			int num = 4;
			int num2 = default;
			RTHandle rTHandle = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					s_DeferredOverlay[num2] = ((RTHandle)(rTHandle)).nameID;
					num2 += 1;
					goto IL_008c;
				case 0:
					rTHandle = ((UniversalRenderer)(renderer)).GetGBufferRTHandle((num2));
					num = ((rTHandle == null) ? 3 : 1);
					break;
				case 5:
					num = ((num2 < 3) ? 0 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num2 = 0;
					goto IL_008c;
				case 2:
					{
						s_DeferredOverlay[3] = ((RTHandle)(((ScriptableRenderer)(renderer)).cameraColorTargetHandle)).nameID;
						((CommandBuffer)(cmd)).SetRenderTarget((s_DeferredOverlay), (((RTHandle)(((ScriptableRenderer)(renderer)).cameraDepthTargetHandle)).nameID));
						return (byte)(1) != 0;
					}
					IL_008c:
					num = 5;
					break;
				}
			}
		}

		public static bool TryBindDeferredTransparent(CommandBuffer cmd, UniversalRenderer renderer)
		{
			int num = 1;
			RTHandle rTHandle = default;
			RTHandle rTHandle2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					rTHandle = ((UniversalRenderer)(renderer)).GetGBufferRTHandle((1));
					rTHandle2 = ((UniversalRenderer)(renderer)).GetGBufferRTHandle((2));
					num = ((rTHandle != null && rTHandle2 != null) ? 0 : 2);
					break;
				case 0:
					s_DeferredTransparent[0] = ((RTHandle)(((ScriptableRenderer)(renderer)).cameraColorTargetHandle)).nameID;
					s_DeferredTransparent[1] = ((RTHandle)(rTHandle)).nameID;
					s_DeferredTransparent[2] = ((RTHandle)(rTHandle2)).nameID;
					((CommandBuffer)(cmd)).SetRenderTarget((s_DeferredTransparent), (((RTHandle)(((ScriptableRenderer)(renderer)).cameraDepthTargetHandle)).nameID));
					return (byte)(1) != 0;
				}
			}
		}
	}

	private sealed class CharacterTransparentPass : ScriptableRenderPass
	{
		private const string k_DeferredCharMaskKeyword = "_CHARMASK_DEFERRED";

		private static readonly ProfilingSampler s_Sampler = new ProfilingSampler("CharacterTransparent");

		private static readonly List<ShaderTagId> s_Tags = new List<ShaderTagId>
		{
			new ShaderTagId("CharacterTransparent"),
			new ShaderTagId("Malfunction"),
			new ShaderTagId("TransparentOutline")
		};

		private readonly FilteringSettings m_Filter;

		private ScriptableRenderer m_Renderer;

		private bool m_IsDeferred;

		public CharacterTransparentPass(LayerMask layerMask)
		{
			((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(510);
			m_Filter = new FilteringSettings(RenderQueueRange.transparent, (int)(layerMask), (uint)-1, 0);
		}

		public void Setup(ScriptableRenderer renderer, bool isDeferred)
		{
			m_Renderer = renderer;
			m_IsDeferred = isDeferred;
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			switch (0)
			{
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			FilteringSettings filteringSettings = CharacterRenderFeature.FilterForCamera((m_Filter), ref renderingData.cameraData);
			ProfilingScope profilingScope = new ProfilingScope(commandBuffer, s_Sampler);
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (CharacterRenderFeature.Targets.TryBindDeferredTransparent((CommandBuffer)(commandBuffer), (UniversalRenderer)((UniversalRenderer)m_Renderer)))
						{
							num = 3;
							continue;
						}
						break;
					default:
						num = ((!m_IsDeferred) ? 1 : 2);
						continue;
					case 1:
						CharacterRenderFeature.Targets.BindForwardMrt((CommandBuffer)(commandBuffer), (ScriptableRenderer)(m_Renderer));
						CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_Tags), (SortingCriteria)(23), (filteringSettings), (default));
						CharacterRenderFeature.Targets.BindCamera((CommandBuffer)(commandBuffer), (ScriptableRenderer)(m_Renderer));
						break;
					case 3:
						CoreUtils.SetKeyword((CommandBuffer)(commandBuffer), (string)("_CHARMASK_DEFERRED"), (((byte)(1))) != 0);
						CharacterRenderFeature.Draw((context), (CommandBuffer)(commandBuffer), ref renderingData, (List<ShaderTagId>)(s_Tags), (SortingCriteria)(23), (filteringSettings), (default));
						CoreUtils.SetKeyword((CommandBuffer)(commandBuffer), (string)("_CHARMASK_DEFERRED"), (((byte)(0))) != 0);
						CharacterRenderFeature.Targets.BindCamera((CommandBuffer)(commandBuffer), (ScriptableRenderer)(m_Renderer));
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
			CommandBufferPool.Release((CommandBuffer)(commandBuffer));
		}
	}

	public LayerMask layerMask;

	[Tooltip("没有已启用的 UI 层角色时不入队。UIRenderer 勾选。")]
	public bool onlyWithUICharacter;

	[Header("刘海投影（Receiver 为 Nothing 表示本 Renderer 不画）")]
	public LayerMask fringeShadowCasterLayers;

	public LayerMask fringeShadowReceiverLayers;

	public static int uiCharacterCount;

	private CharacterPrePass m_PrePass;

	private CharacterOpaquePass m_OpaquePass;

	private CharacterTransparentPass m_TransparentPass;

	public override void Create()
	{
		m_PrePass = new CharacterPrePass(layerMask);
		m_OpaquePass = new CharacterOpaquePass(layerMask, fringeShadowCasterLayers, fringeShadowReceiverLayers);
		m_TransparentPass = new CharacterTransparentPass(layerMask);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 6;
		UniversalRenderer universalRenderer = default;
		bool flag2 = default;
		int num5 = default;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
		int num3 = default;
		while (true)
		{
			int num4;
			int num2;
			switch (num)
			{
			case 8:
				universalRenderer = renderer as UniversalRenderer;
				num = ((universalRenderer == null) ? 0 : 3);
				break;
			case 0:
				num4 = 0;
				goto IL_0256;
			case 2:
				num2 = 0;
				goto IL_0264;
			case 7:
				CharacterRenderFeature.Targets.BindEmptyCharMask();
				return;
			case 12:
				flag2 = (byte)num5 != 0;
				universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
				if ((object)universalRenderPipelineAsset != null)
				{
					num = 4;
					break;
				}
				goto IL_0108;
			case 3:
				num4 = ((((UniversalRenderer)(universalRenderer)).actualRenderingMode == (RenderingMode)(1)) ? 1 : 0);
				goto IL_0256;
			case 1:
				((CharacterRenderFeature.CharacterTransparentPass)(m_TransparentPass)).Setup((ScriptableRenderer)(renderer), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_TransparentPass));
				return;
			case 9:
				if (((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer == renderer)
				{
					num = 10;
					break;
				}
				goto IL_0108;
			case 11:
			{
				bool flag = (byte)num3 != 0;
				((CharacterRenderFeature.CharacterPrePass)(m_PrePass)).Setup(((flag2 ? ((byte)1) : ((byte)0))) != 0);
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_PrePass));
				((CharacterRenderFeature.CharacterOpaquePass)(m_OpaquePass)).Setup((ScriptableRenderer)(renderer), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.And((((flag2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0), (flag ? 1 : 0)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_OpaquePass));
				if (!flag)
				{
					num = 1;
					break;
				}
				return;
			}
			case 5:
				if ((((Camera)(renderingData.cameraData.camera)).cullingMask & (int)(layerMask)) == 0)
				{
					goto IL_006c;
				}
				goto IL_024a;
			case 4:
				if (universalRenderPipelineAsset.effectOffTheScreenFeatureState)
				{
					num = 9;
					break;
				}
				goto IL_0108;
			default:
				if (onlyWithUICharacter)
				{
					if (uiCharacterCount != 0)
					{
						num = 5;
						break;
					}
					goto IL_006c;
				}
				goto IL_024a;
			case 10:
				{
					num2 = ((((renderingData.cameraData.cameraType == (CameraType)16) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0264;
				}
				IL_0264:
				num3 = num2;
				num = 11;
				break;
				IL_006c:
				num = 7;
				break;
				IL_024a:
				num = 8;
				break;
				IL_0256:
				num5 = num4;
				num = 12;
				break;
				IL_0108:
				num = 2;
				break;
			}
		}
	}

	private unsafe static void Draw(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData, List<ShaderTagId> tags, SortingCriteria sorting, FilteringSettings filter, RenderStateBlock state = default(RenderStateBlock))
	{
		((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(cmd));
		((CommandBuffer)(cmd)).Clear();
		DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings((List<ShaderTagId>)(tags), ref renderingData, (SortingCriteria)((int)sorting));
		((ScriptableRenderContext*)((nint)(&context)))->DrawRenderers((renderingData.cullResults), ref *(DrawingSettings*)((UIntPtr)(&drawingSettings)), ref *(FilteringSettings*)((UIntPtr)(&filter)), ref *(RenderStateBlock*)((UIntPtr)(&state)));
	}

	private static FilteringSettings FilterForCamera(FilteringSettings filter, ref CameraData cameraData)
	{
		return filter;
	}
}
