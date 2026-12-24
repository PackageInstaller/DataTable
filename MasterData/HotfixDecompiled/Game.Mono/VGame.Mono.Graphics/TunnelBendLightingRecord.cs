namespace VGame.Mono.Graphics
{
	[Serializable]
	public class TunnelBendLightingRecord
	{
		public float bakedCurvature;

		public List<TunnelBendLightmapInfo> lightmaps = new List<TunnelBendLightmapInfo>();

		public List<TunnelBendNodePose> lights = new List<TunnelBendNodePose>();

		public List<TunnelBendNodePose> reflectionProbes = new List<TunnelBendNodePose>();

		public List<TunnelBendProbeGroupPose> probeGroups = new List<TunnelBendProbeGroupPose>();

		public void RefreshPoses(GameObject module)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(module) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					TunnelBendLightingRecord.ReplaceNodes<UnityEngine.Component>((GameObject)(module), (IReadOnlyList<UnityEngine.Component>)(TunnelBendLightingRecord.CollectLightNodes((GameObject)(module))), (List<TunnelBendNodePose>)(lights));
					TunnelBendLightingRecord.ReplaceNodes<ReflectionProbe>((GameObject)(module), (IReadOnlyList<ReflectionProbe>)(((GameObject)(module)).GetComponentsInChildren<ReflectionProbe>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)), (List<TunnelBendNodePose>)(reflectionProbes));
					((TunnelBendLightingRecord)(this)).RefreshProbeGroups((GameObject)(module));
					return;
				}
				num = 1;
			}
		}

		public void ApplyToSegment(GameObject segment, TunnelBendLayout layout, bool updateProbes)
		{
			int num = 3;
			int num3 = default;
			Transform transform = default;
			int num4 = default;
			Transform transform2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(segment) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if ((UnityEngine.Object)(layout) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 12;
					break;
				case 10:
					num = ((num3 < reflectionProbes.Count) ? 7 : 13);
					break;
				case 7:
					TunnelBendLightingRecord.PlaceNode((Transform)(TunnelBendLighting.Find((Transform)(transform), (string)(reflectionProbes[num3].path))), (Transform)(transform), (TunnelBendLayout)(layout), (TunnelBendNodePose)(reflectionProbes[num3]), ((updateProbes ? ((byte)1) : ((byte)0))) != 0);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0083;
				case 2:
					num = ((num4 >= lights.Count) ? 6 : 8);
					break;
				case 8:
					TunnelBendLightingRecord.PlaceNode((Transform)(TunnelBendLighting.Find((Transform)(transform), (string)(lights[num4].path))), (Transform)(transform), (TunnelBendLayout)(layout), (TunnelBendNodePose)(lights[num4]), ((updateProbes ? ((byte)1) : ((byte)0))) != 0);
					num4 += 1;
					goto IL_026c;
				case 9:
					TunnelBendLightingRecord.ApplyLightmap((Renderer)(((UnityEngine.Component)(transform2)).GetComponent<Renderer>()), (TunnelBendLightmapInfo)(lightmaps[num2]));
					goto IL_0183;
				case 5:
					transform2 = TunnelBendLighting.Find((Transform)(transform), (string)(lightmaps[num2].path));
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0183;
				case 11:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_026c;
				case 6:
					num3 = 0;
					goto IL_0083;
				case 1:
					num2 += 1;
					goto IL_0071;
				case 12:
					transform = ((GameObject)(segment)).transform;
					num2 = 0;
					goto IL_0071;
				case 0:
					num = ((num2 >= lightmaps.Count) ? 11 : 5);
					break;
				case 13:
					{
						((TunnelBendLightingRecord)(this)).PlaceProbeGroups((GameObject)(segment), (TunnelBendLayout)(layout));
						return;
					}
					IL_0083:
					num = 10;
					break;
					IL_0071:
					num = 0;
					break;
					IL_0183:
					num = 1;
					break;
					IL_026c:
					num = 2;
					break;
				}
			}
		}

		internal static void ApplyLightmap(Renderer renderer, TunnelBendLightmapInfo info)
		{
						goto __obf_state_326_default;
			__obf_state_326_4:
				((Renderer)(renderer)).lightmapIndex = (info.lightmapIndex);
				((Renderer)(renderer)).lightmapScaleOffset = (info.lightmapScaleOffset);
				((Renderer)(renderer)).realtimeLightmapIndex = (info.realtimeLightmapIndex);
				((Renderer)(renderer)).realtimeLightmapScaleOffset = (info.realtimeLightmapScaleOffset);
				return;
			__obf_state_326_1:
				if (((Renderer)(renderer)).realtimeLightmapIndex == info.realtimeLightmapIndex)
				{
					goto __obf_state_326_0;
				}
				goto IL_00e8;
			__obf_state_326_0:
				if ((((Renderer)(renderer)).realtimeLightmapScaleOffset) != (info.realtimeLightmapScaleOffset))
				{
					goto IL_00e8;
				}
				return;
			__obf_state_326_2:
				if (((Renderer)(renderer)).lightmapIndex == info.lightmapIndex)
				{
					goto __obf_state_326_5;
				}
				goto IL_00e8;
			__obf_state_326_default:
				if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_326_2;
			__obf_state_326_5:
				{
					if (!(((Renderer)(renderer)).lightmapScaleOffset) != (info.lightmapScaleOffset))
					{
						goto __obf_state_326_1;
					}
					goto IL_00e8;
				}
			IL_00e8:
				goto __obf_state_326_4;


		}

		internal unsafe static void PlaceNode(Transform target, Transform segment, TunnelBendLayout layout, TunnelBendNodePose node, bool renderProbe)
		{
			ReflectionProbe reflectionProbe = default;
						goto __obf_state_327_default;
			__obf_state_327_1:
				{
					Vector3 vector = TunnelBendLightingRecord.UnbentLayoutPosition((Transform)(segment), (node.modulePosition));
					Vector3 vector2 = TunnelBendLayout.BendLayoutPoint((vector), (((TunnelBendLayout)(layout)).AppliedCurvature));
					Transform transform = ((TunnelBendLayout)(layout)).BendSpaceTransform;
					((Transform)(target)).SetPositionAndRotation((((Transform)(transform)).TransformPoint((vector2))), (((((Transform)(transform)).rotation) * (TunnelBendLayout.RotationOnArc((vector.x), (((TunnelBendLayout)(layout)).AppliedCurvature)))) * (node.moduleRotation)));
					if (!renderProbe)
					{
						return;
					}
					goto __obf_state_327_0;
				}
			__obf_state_327_default:
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					goto __obf_state_327_1;
				}
				return;
			__obf_state_327_2:
				((ReflectionProbe)(reflectionProbe)).RenderProbe();
				return;
			__obf_state_327_0:
				if (((UnityEngine.Component)(target)).TryGetComponent(out *(ReflectionProbe*)((UIntPtr)(&reflectionProbe))))
				{
					goto __obf_state_327_2;
				}
				return;


		}

		private void PlaceProbeGroups(GameObject segment, TunnelBendLayout layout)
		{
			int num = 10;
			int num2 = default;
			Vector3[] array = default;
			TunnelBendProbeGroupPose tunnelBendProbeGroupPose = default;
			int num4 = default;
			int num3 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0221;
				case 1:
					array = (tunnelBendProbeGroupPose.bentPositions = new Vector3[num4]);
					goto IL_0040;
				case 2:
					num4 = tunnelBendProbeGroupPose.modulePositions.Length;
					array = tunnelBendProbeGroupPose.bentPositions;
					if (array != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a9;
				case 7:
					if (tunnelBendProbeGroupPose.modulePositions != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					num3 = 0;
					goto IL_00ce;
				case 11:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0221;
				case 4:
					if (array.Length == num4)
					{
						goto IL_0040;
					}
					goto IL_00a9;
				case 6:
					if (!(UnityEngine.Object)(((UnityEngine.Component)(transform)).GetComponent<LightProbeGroup>()) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					tunnelBendProbeGroupPose = probeGroups[num2];
					transform = TunnelBendLighting.Find((Transform)(((GameObject)(segment)).transform), (string)(tunnelBendProbeGroupPose.path));
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					break;
				case 0:
				{
					Vector3 vector = TunnelBendLightingRecord.UnbentLayoutPosition((Transform)(((GameObject)(segment)).transform), (tunnelBendProbeGroupPose.modulePositions[num3]));
					Vector3 vector2 = ((Transform)(((TunnelBendLayout)(layout)).BendSpaceTransform)).TransformPoint((TunnelBendLayout.BendLayoutPoint((vector), (((TunnelBendLayout)(layout)).AppliedCurvature))));
					array[num3] = ((Transform)(transform)).InverseTransformPoint((vector2));
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ce;
				}
				case 3:
					if (num3 < num4)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					{
						if (num2 < probeGroups.Count)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_0221:
					num = 9;
					continue;
					IL_00a9:
					num = 1;
					continue;
					IL_0040:
					num = 8;
					continue;
					IL_00ce:
					num = 3;
					continue;
				}
				num = 11;
			}
		}

		private static Vector3 UnbentLayoutPosition(Transform segment, Vector3 modulePosition)
		{
			return (((Transform)(segment)).localPosition) + (Vector3.Scale((((Transform)(segment)).localScale), (modulePosition)));
		}

		private unsafe static List<UnityEngine.Component> CollectLightNodes(GameObject module)
		{
			int num2 = default;
			VGameLtcAreaLight[] array = default;
			List<UnityEngine.Component> list = default;
			VGameLtcAreaLight vGameLtcAreaLight = default;
			Light light = default;
						goto __obf_state_328_default;
			__obf_state_328_4:
				if (num2 < array.Length)
				{
					goto __obf_state_328_2;
				}
				return list;
			__obf_state_328_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0024;
			__obf_state_328_0:
				list.Add(vGameLtcAreaLight);
				goto IL_0038;
			__obf_state_328_2:
				vGameLtcAreaLight = array[num2];
				if (!((UnityEngine.Component)(vGameLtcAreaLight)).TryGetComponent(out *(Light*)((UIntPtr)(&light))))
				{
					goto __obf_state_328_0;
				}
				goto IL_0038;
			__obf_state_328_default:
				{
					list = new List<UnityEngine.Component>(((GameObject)(module)).GetComponentsInChildren<Light>((((byte)(1))) != 0));
					array = ((GameObject)(module)).GetComponentsInChildren<VGameLtcAreaLight>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0024;
				}
			IL_0038:
				goto __obf_state_328_1;
			IL_0024:
				goto __obf_state_328_4;


		}

		private static void ReplaceNodes<T>(GameObject module, IReadOnlyList<T> components, List<TunnelBendNodePose> target) where T : UnityEngine.Component
		{
			target.Clear();
			for (int i = 0; i < components.Count; i += 1)
			{
				T val = components[i];
				string text = TunnelBendLighting.RelativePath((Transform)(((GameObject)(module)).transform), (Transform)(((UnityEngine.Component)(val)).transform));
				if (text != null)
				{
					target.Add(new TunnelBendNodePose
					{
						path = text,
						modulePosition = ((Transform)(((GameObject)(module)).transform)).InverseTransformPoint((((Transform)(((UnityEngine.Component)(val)).transform)).position)),
						moduleRotation = (Quaternion.Inverse((((Transform)(((GameObject)(module)).transform)).rotation))) * (((Transform)(((UnityEngine.Component)(val)).transform)).rotation)
					});
				}
			}
		}

		private void RefreshProbeGroups(GameObject module)
		{
			int num = 1;
			LightProbeGroup[] array = default;
			int num2 = default;
			string text = default;
			Vector3[] array2 = default;
			LightProbeGroup lightProbeGroup = default;
			Vector3[] array3 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					probeGroups.Clear();
					array = ((GameObject)(module)).GetComponentsInChildren<LightProbeGroup>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = 0;
					goto IL_0093;
				case 5:
					probeGroups.Add(new TunnelBendProbeGroupPose
					{
						path = text,
						modulePositions = array2
					});
					goto IL_0069;
				case 6:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 2;
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0093;
				case 0:
				{
					Vector3 vector = ((Transform)(((UnityEngine.Component)(lightProbeGroup)).transform)).TransformPoint((array3[num3]));
					array2[num3] = ((Transform)(((GameObject)(module)).transform)).InverseTransformPoint((vector));
					num3 += 1;
					goto IL_00ea;
				}
				case 3:
					array3 = ((LightProbeGroup)(lightProbeGroup)).probePositions;
					array2 = new Vector3[array3.Length];
					num3 = 0;
					goto IL_00ea;
				case 4:
					num = ((num3 >= array3.Length) ? 5 : 0);
					break;
				case 2:
					{
						lightProbeGroup = array[num2];
						text = TunnelBendLighting.RelativePath((Transform)(((GameObject)(module)).transform), (Transform)(((UnityEngine.Component)(lightProbeGroup)).transform));
						if (text != null)
						{
							num = 3;
							break;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 7;
					break;
					IL_00ea:
					num = 4;
					break;
					IL_0093:
					num = 6;
					break;
				}
			}
		}
	}
}
