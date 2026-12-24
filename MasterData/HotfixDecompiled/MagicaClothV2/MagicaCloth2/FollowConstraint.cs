namespace MagicaCloth2
{
	public class FollowConstraint : IDisposable
	{
		[Serializable]
		public class SerializeData : IDataValidate, ITransform
		{
			public bool enable;

			public bool autoDetectBones;

			public Transform pelvisBone;

			public Transform leftUpperLimbBone;

			public Transform rightUpperLimbBone;

			public Transform leftLowerLimbBone;

			public Transform rightLowerLimbBone;

			[Range(0f, 1f)]
			public float weight;

			[Range(0f, 45f)]
			public float deadzoneAngle;

			[Range(0.01f, 0.25f)]
			public float upperLimbOffset;

			[Range(0.01f, 0.25f)]
			public float sideLimbOffset;

			[Range(0.02f, 0.3f)]
			public float rearArcRadius;

			[Range(0.01f, 0.25f)]
			public float lowerLimbOffset;

			[Range(0f, 0.5f)]
			public float microFollowWeight;

			[Range(15f, 85f)]
			public float sitStartAngle;

			[Range(30f, 120f)]
			public float sitFullAngle;

			[Range(0f, 0.1f)]
			public float kneeBendClearance;

			public SerializeData()
			{
				enable = false;
				autoDetectBones = true;
				weight = 1f;
				deadzoneAngle = 18f;
				upperLimbOffset = 0.068f;
				sideLimbOffset = 0.072f;
				rearArcRadius = 0.095f;
				lowerLimbOffset = 0.055f;
				microFollowWeight = 0.12f;
				sitStartAngle = 42f;
				sitFullAngle = 75f;
				kneeBendClearance = 0.02f;
			}

			public void DataValidate()
			{
				weight = Mathf.Clamp01(weight);
				deadzoneAngle = Mathf.Clamp(deadzoneAngle, 0f, 45f);
				microFollowWeight = Mathf.Clamp(microFollowWeight, 0f, 0.5f);
				sitStartAngle = Mathf.Clamp(sitStartAngle, Mathf.Max(deadzoneAngle + 1f, 15f), 85f);
				sitFullAngle = Mathf.Clamp(sitFullAngle, Mathf.Max(sitStartAngle + 5f, 30f), 120f);
				upperLimbOffset = Mathf.Clamp(upperLimbOffset, 0.01f, 0.25f);
				sideLimbOffset = Mathf.Clamp(sideLimbOffset, 0.01f, 0.25f);
				rearArcRadius = Mathf.Clamp(rearArcRadius, 0.02f, 0.3f);
				lowerLimbOffset = Mathf.Clamp(lowerLimbOffset, 0.01f, 0.25f);
				kneeBendClearance = Mathf.Clamp(kneeBendClearance, 0f, 0.1f);
			}

			public SerializeData Clone()
			{
				return new SerializeData
				{
					enable = enable,
					autoDetectBones = autoDetectBones,
					pelvisBone = pelvisBone,
					leftUpperLimbBone = leftUpperLimbBone,
					rightUpperLimbBone = rightUpperLimbBone,
					leftLowerLimbBone = leftLowerLimbBone,
					rightLowerLimbBone = rightLowerLimbBone,
					weight = weight,
					deadzoneAngle = deadzoneAngle,
					upperLimbOffset = upperLimbOffset,
					sideLimbOffset = sideLimbOffset,
					rearArcRadius = rearArcRadius,
					lowerLimbOffset = lowerLimbOffset,
					microFollowWeight = microFollowWeight,
					sitStartAngle = sitStartAngle,
					sitFullAngle = sitFullAngle,
					kneeBendClearance = kneeBendClearance
				};
			}

			public void GetUsedTransform(HashSet<Transform> transformSet)
			{
				if (transformSet != null)
				{
					if ((bool)pelvisBone)
					{
						transformSet.Add(pelvisBone);
					}
					if ((bool)leftUpperLimbBone)
					{
						transformSet.Add(leftUpperLimbBone);
					}
					if ((bool)rightUpperLimbBone)
					{
						transformSet.Add(rightUpperLimbBone);
					}
					if ((bool)leftLowerLimbBone)
					{
						transformSet.Add(leftLowerLimbBone);
					}
					if ((bool)rightLowerLimbBone)
					{
						transformSet.Add(rightLowerLimbBone);
					}
				}
			}

			public void ReplaceTransform(Dictionary<int, Transform> replaceDict)
			{
				if (replaceDict != null && replaceDict.Count != 0)
				{
					pelvisBone = ReplaceOne(pelvisBone, replaceDict);
					leftUpperLimbBone = ReplaceOne(leftUpperLimbBone, replaceDict);
					rightUpperLimbBone = ReplaceOne(rightUpperLimbBone, replaceDict);
					leftLowerLimbBone = ReplaceOne(leftLowerLimbBone, replaceDict);
					rightLowerLimbBone = ReplaceOne(rightLowerLimbBone, replaceDict);
				}
			}

			private static Transform ReplaceOne(Transform t, Dictionary<int, Transform> replaceDict)
			{
				if (!t || !replaceDict.TryGetValue(t.GetInstanceID(), out var value))
				{
					return t;
				}
				return value;
			}
		}

		public struct FollowConstraintParams
		{
			public bool enable;

			public float weight;

			public float deadzoneAngle;

			public float microFollowWeight;

			public float sitStartAngle;

			public float sitFullAngle;

			public float upperLimbOffset;

			public float sideLimbOffset;

			public float rearArcRadius;

			public float lowerLimbOffset;

			public float kneeBendClearance;

			public float baseAnimationPoseRatio;

			public void Convert(SerializeData sdata, ClothProcess.ClothType clothType, float animPoseRatio)
			{
				baseAnimationPoseRatio = math.saturate(animPoseRatio);
				if (sdata == null)
				{
					enable = false;
					weight = 0f;
					return;
				}
				enable = clothType == ClothProcess.ClothType.BoneCloth && sdata.enable;
				weight = math.saturate(sdata.weight);
				deadzoneAngle = math.clamp(sdata.deadzoneAngle, 0f, 45f);
				microFollowWeight = math.clamp(sdata.microFollowWeight, 0f, 0.5f);
				sitStartAngle = math.clamp(sdata.sitStartAngle, math.max(deadzoneAngle + 1f, 15f), 85f);
				sitFullAngle = math.clamp(sdata.sitFullAngle, math.max(sitStartAngle + 5f, 30f), 120f);
				upperLimbOffset = math.clamp(sdata.upperLimbOffset, 0.01f, 0.25f);
				sideLimbOffset = math.clamp(sdata.sideLimbOffset, 0.01f, 0.25f);
				rearArcRadius = math.clamp(sdata.rearArcRadius, 0.02f, 0.3f);
				lowerLimbOffset = math.clamp(sdata.lowerLimbOffset, 0.01f, 0.25f);
				kneeBendClearance = math.clamp(sdata.kneeBendClearance, 0f, 0.1f);
			}
		}

		public struct TeamFollowData
		{
			public quaternion pelvisCanonicalLocalRot;

			public float3 leftThighAxisLocal;

			public float3 rightThighAxisLocal;

			public float3 leftCalfAxisLocal;

			public float3 rightCalfAxisLocal;

			public float restThighLengthL;

			public float restThighLengthR;

			public float restCalfLengthL;

			public float restCalfLengthR;

			public float restHipHalfWidth;

			public byte hasLeftLower;

			public byte hasRightLower;
		}

		public struct ParticleFollowData
		{
			public float arcLength;

			public float segLength;

			public float cosAzimuth;

			public float sinAzimuth;

			public float restFlare;

			public ushort rootLocalIndex;

			public ushort sortedLocalIndex;
		}

		private struct BoneBindingRecord
		{
			public bool autoDetect;

			public Transform pelvis;

			public Transform leftUpper;

			public Transform rightUpper;

			public Transform leftLower;

			public Transform rightLower;

			public bool hasLeftLower;

			public bool hasRightLower;

			public int pelvisId;

			public int leftUpperId;

			public int rightUpperId;

			public int leftLowerId;

			public int rightLowerId;

			public int manualPelvisId;

			public int manualLeftUpperId;

			public int manualRightUpperId;

			public int manualLeftLowerId;

			public int manualRightLowerId;

			public bool CanReuseFast(SerializeData fdata)
			{
				if (fdata == null || autoDetect != fdata.autoDetectBones)
				{
					return false;
				}
				if (pelvis == null || leftUpper == null || rightUpper == null)
				{
					return false;
				}
				if (hasLeftLower && leftLower == null)
				{
					return false;
				}
				if (hasRightLower && rightLower == null)
				{
					return false;
				}
				if (manualPelvisId == GetId(fdata.pelvisBone) && manualLeftUpperId == GetId(fdata.leftUpperLimbBone) && manualRightUpperId == GetId(fdata.rightUpperLimbBone) && manualLeftLowerId == GetId(fdata.leftLowerLimbBone))
				{
					return manualRightLowerId == GetId(fdata.rightLowerLimbBone);
				}
				return false;
			}

			public bool EqualsResolvedIds(Transform p, Transform lu, Transform ru, Transform ll, Transform rl)
			{
				if (pelvisId == GetId(p) && leftUpperId == GetId(lu) && rightUpperId == GetId(ru) && leftLowerId == GetId(ll))
				{
					return rightLowerId == GetId(rl);
				}
				return false;
			}

			public static BoneBindingRecord From(SerializeData fdata, Transform p, Transform lu, Transform ru, Transform ll, Transform rl)
			{
				return new BoneBindingRecord
				{
					autoDetect = (fdata?.autoDetectBones ?? false),
					pelvis = p,
					leftUpper = lu,
					rightUpper = ru,
					leftLower = ll,
					rightLower = rl,
					hasLeftLower = (ll != null),
					hasRightLower = (rl != null),
					pelvisId = GetId(p),
					leftUpperId = GetId(lu),
					rightUpperId = GetId(ru),
					leftLowerId = GetId(ll),
					rightLowerId = GetId(rl),
					manualPelvisId = GetId(fdata?.pelvisBone),
					manualLeftUpperId = GetId(fdata?.leftUpperLimbBone),
					manualRightUpperId = GetId(fdata?.rightUpperLimbBone),
					manualLeftLowerId = GetId(fdata?.leftLowerLimbBone),
					manualRightLowerId = GetId(fdata?.rightLowerLimbBone)
				};
			}

			private static int GetId(Transform t)
			{
				if (!(t != null))
				{
					return 0;
				}
				return t.GetInstanceID();
			}
		}

		private struct CurveData
		{
			public float3 w0;

			public float3 w1;

			public float3 w2;

			public float3 w3;

			public float3 u01;

			public float3 u12;

			public float3 u23;

			public float3 tailDir;

			public float a1;

			public float a2;

			public float a3;

			public float r1;

			public float r2;

			public float r3;

			public float inv2r1;

			public float inv2r2;

			public float inv2r3;

			public float sBend;

			public bool use4Points;
		}

		internal const int LimbTransformCount = 5;

		internal ExNativeArray<TeamFollowData> teamFollowDataArray;

		internal ExNativeArray<ParticleFollowData> particleDataArray;

		internal NativeArray<float3> supportNormalBuffer;

		internal NativeArray<float> supportRatioBuffer;

		internal NativeArray<float3> origAnimPosBuffer;

		internal NativeArray<quaternion> origAnimRotBuffer;

		private int activeTeamCount;

		private readonly Dictionary<int, BoneBindingRecord> teamBindings = new Dictionary<int, BoneBindingRecord>(32);

		private static readonly List<(Transform t, int depth)> s_BoneSearchScratch = new List<(Transform, int)>(128);

		private static readonly string[] PelvisNames = new string[4] { "bip01_pelvis", "pelvis", "hips", "hip" };

		private static readonly string[] UpperLimbNames = new string[3] { "thigh", "upleg", "upperleg" };

		private static readonly string[] LowerLimbNames = new string[5] { "calf", "shin", "lowerleg", "knee", "leg" };

		private static readonly string[] FootNames = new string[2] { "foot", "ankle" };

		private const float SingleLegPoseRatioCap = 0.58f;

		private const float DualSitPoseRatioCap = 0.82f;

		private const float ThighKernelCos = 0.819152f;

		private const float ThighKernelSin = 0.573576f;

		private const float FilletRadiusBase = 0.08f;

		private const float BendFadeLenBase = 0.08f;

		private const float ClearanceRadiusScale = 0.96f;

		private const float RestFlarePastKneeRatio = 0.45f;

		private const float RearTuckCurveThreshold = 0.05f;

		private const float RearTuckClearanceThreshold = 0.25f;

		internal bool HasActiveTeams
		{
			get
			{
				if (activeTeamCount > 0 && teamFollowDataArray != null)
				{
					return teamFollowDataArray.Count > 0;
				}
				return false;
			}
		}

		public FollowConstraint()
		{
			teamFollowDataArray = new ExNativeArray<TeamFollowData>(0, create: true);
			particleDataArray = new ExNativeArray<ParticleFollowData>(0, create: true);
			activeTeamCount = 0;
		}

		public void Dispose()
		{
			teamFollowDataArray?.Dispose();
			particleDataArray?.Dispose();
			teamFollowDataArray = null;
			particleDataArray = null;
			if (supportNormalBuffer.IsCreated)
			{
				supportNormalBuffer.Dispose();
			}
			if (supportRatioBuffer.IsCreated)
			{
				supportRatioBuffer.Dispose();
			}
			if (origAnimPosBuffer.IsCreated)
			{
				origAnimPosBuffer.Dispose();
			}
			if (origAnimRotBuffer.IsCreated)
			{
				origAnimRotBuffer.Dispose();
			}
			activeTeamCount = 0;
			teamBindings.Clear();
			s_BoneSearchScratch.Clear();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("[FollowConstraint]");
			stringBuilder.AppendLine($"  -activeTeamCount:{activeTeamCount}");
			stringBuilder.AppendLine("  -teamFollowDataArray:" + (teamFollowDataArray?.ToSummary() ?? "null"));
			stringBuilder.AppendLine("  -particleDataArray:" + (particleDataArray?.ToSummary() ?? "null"));
			stringBuilder.AppendLine($"  -supportNormalBuffer:{(supportNormalBuffer.IsCreated ? supportNormalBuffer.Length : 0)}");
			stringBuilder.AppendLine($"  -supportRatioBuffer:{(supportRatioBuffer.IsCreated ? supportRatioBuffer.Length : 0)}");
			stringBuilder.AppendLine($"  -origAnimPosBuffer:{(origAnimPosBuffer.IsCreated ? origAnimPosBuffer.Length : 0)}");
			stringBuilder.AppendLine($"  -origAnimRotBuffer:{(origAnimRotBuffer.IsCreated ? origAnimRotBuffer.Length : 0)}");
			return stringBuilder.ToString();
		}

		internal void WorkBufferUpdate(int particleCount)
		{
			int size = (HasActiveTeams ? math.max(particleCount, 0) : 0);
			NativeArrayExtensions.MC2Resize(ref supportNormalBuffer, size);
			NativeArrayExtensions.MC2Resize(ref supportRatioBuffer, size);
			NativeArrayExtensions.MC2Resize(ref origAnimPosBuffer, size);
			NativeArrayExtensions.MC2Resize(ref origAnimRotBuffer, size);
		}

		private static bool IsTeamReady(int teamId)
		{
			if (teamId > 0 && MagicaManager.Team != null && MagicaManager.Team.IsValid() && MagicaManager.Team.ContainsTeamData(teamId) && MagicaManager.Bone != null)
			{
				return MagicaManager.Bone.IsValid();
			}
			return false;
		}

		internal void Register(ClothProcess cprocess)
		{
			if (cprocess != null && !(cprocess.cloth == null) && IsTeamReady(cprocess.TeamId) && teamFollowDataArray != null && particleDataArray != null)
			{
				int teamId = cprocess.TeamId;
				ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
				teamDataRef.followTeamIndex = -1;
				teamDataRef.followTransformChunk.Clear();
				teamDataRef.followParticleChunk.Clear();
				teamDataRef.flag.SetBits(22, value: false);
				ClothSerializeData serializeData = cprocess.cloth.SerializeData;
				if (cprocess.clothType == ClothProcess.ClothType.BoneCloth && serializeData?.followConstraint != null && serializeData.followConstraint.enable)
				{
					BuildTeamData(cprocess, ref teamDataRef, serializeData.followConstraint);
				}
			}
		}

		internal void UpdateTeam(ClothProcess cprocess)
		{
			if (cprocess == null || cprocess.cloth == null || !IsTeamReady(cprocess.TeamId) || teamFollowDataArray == null || particleDataArray == null)
			{
				return;
			}
			int teamId = cprocess.TeamId;
			ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
			SerializeData serializeData = cprocess.cloth.SerializeData?.followConstraint;
			bool num = cprocess.clothType == ClothProcess.ClothType.BoneCloth && serializeData != null && serializeData.enable;
			bool flag = teamDataRef.flag.IsSet(22);
			if (!num)
			{
				if (flag)
				{
					teamDataRef.flag.SetBits(22, value: false);
					activeTeamCount = math.max(0, activeTeamCount - 1);
					if (teamDataRef.followTransformChunk.IsValid)
					{
						MagicaManager.Bone.EnableTransform(teamDataRef.followTransformChunk, sw: false);
					}
					ClearSupportRange(in teamDataRef.particleChunk);
				}
				return;
			}
			if (teamDataRef.followTeamIndex >= 0 && teamDataRef.followTransformChunk.IsValid && teamDataRef.followParticleChunk.IsValid)
			{
				if (teamBindings.TryGetValue(teamId, out var value))
				{
					if (value.CanReuseFast(serializeData))
					{
						if (!flag)
						{
							teamDataRef.flag.SetBits(22, value: true);
							activeTeamCount++;
							MagicaManager.Bone.EnableTransform(teamDataRef.followTransformChunk, teamDataRef.IsEnable);
						}
						return;
					}
					if (ResolveBones(cprocess, serializeData, out var pelvis, out var leftUpper, out var rightUpper, out var leftLower, out var rightLower) && value.EqualsResolvedIds(pelvis, leftUpper, rightUpper, leftLower, rightLower))
					{
						teamBindings[teamId] = BoneBindingRecord.From(serializeData, pelvis, leftUpper, rightUpper, leftLower, rightLower);
						if (!flag)
						{
							teamDataRef.flag.SetBits(22, value: true);
							activeTeamCount++;
							MagicaManager.Bone.EnableTransform(teamDataRef.followTransformChunk, teamDataRef.IsEnable);
						}
						return;
					}
				}
				ReleaseTeamResources(teamId, ref teamDataRef, in teamDataRef.particleChunk);
			}
			BuildTeamData(cprocess, ref teamDataRef, serializeData);
		}

		internal void Exit(ClothProcess cprocess, in DataChunk particleChunk)
		{
			if (cprocess != null && IsTeamReady(cprocess.TeamId))
			{
				int teamId = cprocess.TeamId;
				ReleaseTeamResources(teamId, ref MagicaManager.Team.GetTeamDataRef(teamId), in particleChunk);
			}
		}

		private void ReleaseTeamResources(int teamId, ref TeamManager.TeamData tdata, in DataChunk particleChunk)
		{
			if (tdata.flag.IsSet(22))
			{
				tdata.flag.SetBits(22, value: false);
				activeTeamCount = math.max(0, activeTeamCount - 1);
			}
			if (tdata.followTransformChunk.IsValid)
			{
				if (MagicaManager.Bone != null && MagicaManager.Bone.IsValid())
				{
					MagicaManager.Bone.RemoveTransform(tdata.followTransformChunk);
				}
				tdata.followTransformChunk.Clear();
			}
			if (tdata.followParticleChunk.IsValid)
			{
				particleDataArray?.Remove(tdata.followParticleChunk);
				tdata.followParticleChunk.Clear();
			}
			if (tdata.followTeamIndex >= 0)
			{
				teamFollowDataArray?.Remove(new DataChunk(tdata.followTeamIndex, 1));
				tdata.followTeamIndex = -1;
			}
			ClearSupportRange(in particleChunk);
			teamBindings.Remove(teamId);
		}

		private void ClearSupportRange(in DataChunk particleChunk)
		{
			if (!particleChunk.IsValid || particleChunk.startIndex < 0 || particleChunk.dataLength <= 0)
			{
				return;
			}
			int startIndex = particleChunk.startIndex;
			int num = startIndex + particleChunk.dataLength;
			if (supportRatioBuffer.IsCreated && num <= supportRatioBuffer.Length)
			{
				for (int i = startIndex; i < num; i++)
				{
					supportRatioBuffer[i] = 0f;
				}
			}
			if (supportNormalBuffer.IsCreated && num <= supportNormalBuffer.Length)
			{
				for (int j = startIndex; j < num; j++)
				{
					supportNormalBuffer[j] = new float3(0f, 1f, 0f);
				}
			}
		}

		private void BuildTeamData(ClothProcess cprocess, ref TeamManager.TeamData tdata, SerializeData fdata)
		{
			int teamId = cprocess.TeamId;
			MagicaCloth cloth = cprocess.cloth;
			VirtualMesh virtualMesh = cprocess.ProxyMeshContainer?.shareVirtualMesh;
			if (cloth == null || virtualMesh == null || virtualMesh.VertexCount <= 0 || virtualMesh.VertexCount > 65535)
			{
				return;
			}
			if (!ResolveBones(cprocess, fdata, out var pelvis, out var leftUpper, out var rightUpper, out var leftLower, out var rightLower))
			{
				Develop.LogWarning((object)("Follow Constraint skipped: failed to resolve pelvis and upper limb bones. [" + cloth.name + "]"));
				return;
			}
			TransformManager bone = MagicaManager.Bone;
			DataChunk followTransformChunk = bone.AddTransform(5, teamId, pelvis);
			if (followTransformChunk.IsValid && followTransformChunk.startIndex >= 0 && followTransformChunk.startIndex + 5 <= bone.flagArray.Count)
			{
				ExBitFlag8 exBitFlag = new ExBitFlag8((byte)(1 | (tdata.IsEnable ? 16 : 0)));
				bone.SetTransform(pelvis, exBitFlag, followTransformChunk.startIndex, teamId);
				bone.SetTransform(leftUpper, exBitFlag, followTransformChunk.startIndex + 1, teamId);
				bone.SetTransform(rightUpper, exBitFlag, followTransformChunk.startIndex + 2, teamId);
				bone.SetTransform((leftLower != null) ? leftLower : pelvis, (leftLower != null) ? exBitFlag : default(ExBitFlag8), followTransformChunk.startIndex + 3, teamId);
				bone.SetTransform((rightLower != null) ? rightLower : pelvis, (rightLower != null) ? exBitFlag : default(ExBitFlag8), followTransformChunk.startIndex + 4, teamId);
				TeamFollowData data = CalibrateTeamData(cprocess, pelvis, leftUpper, rightUpper, leftLower, rightLower, out var pelvisCanonWorldRot);
				ParticleFollowData[] array = new ParticleFollowData[virtualMesh.VertexCount];
				BuildParticleData(cprocess, ref tdata, virtualMesh, leftUpper, rightUpper, pelvisCanonWorldRot, array);
				DataChunk dataChunk = teamFollowDataArray.Add(data);
				DataChunk followParticleChunk = particleDataArray.AddRange(array);
				tdata.followTransformChunk = followTransformChunk;
				tdata.followParticleChunk = followParticleChunk;
				tdata.followTeamIndex = dataChunk.startIndex;
				if (!tdata.flag.IsSet(22))
				{
					tdata.flag.SetBits(22, value: true);
					activeTeamCount++;
				}
				teamBindings[teamId] = BoneBindingRecord.From(fdata, pelvis, leftUpper, rightUpper, leftLower, rightLower);
			}
		}

		private static TeamFollowData CalibrateTeamData(ClothProcess cprocess, Transform pelvis, Transform leftUpper, Transform rightUpper, Transform leftLower, Transform rightLower, out quaternion pelvisCanonWorldRot)
		{
			quaternion quaternion2 = math.normalizesafe(pelvis.rotation, quaternion.identity);
			quaternion q = math.inverse(quaternion2);
			float3 float5 = leftUpper.position;
			float3 float6 = rightUpper.position;
			Transform transform = FindCharacterRoot(cprocess.cloth.transform, pelvis);
			float3 x = ((transform != null) ? ((float3)transform.right) : new float3(1f, 0f, 0f));
			float3 v = ((transform != null) ? ((float3)transform.up) : new float3(0f, 1f, 0f));
			float3 v2 = ((transform != null) ? ((float3)transform.forward) : new float3(0f, 0f, 1f));
			float3 float7 = float6 - float5;
			float num = math.length(float7);
			float3 v3 = ((num > 0.0001f) ? (float7 / num) : math.normalizesafe(x, new float3(1f, 0f, 0f)));
			float3 float8 = math.normalizesafe(math.mul(q, v3), new float3(1f, 0f, 0f));
			float3 float9 = math.mul(q, v);
			float3 x2 = float9 - math.dot(float9, float8) * float8;
			if (math.lengthsq(x2) < 1E-06f)
			{
				x2 = math.cross(math.mul(q, v2), float8);
			}
			x2 = math.normalizesafe(x2, new float3(0f, 1f, 0f));
			float3 float10 = math.normalizesafe(math.cross(float8, x2), new float3(0f, 0f, 1f));
			x2 = math.normalizesafe(math.cross(float10, float8), x2);
			quaternion quaternion3 = math.normalizesafe(new quaternion(new float3x3(float8, x2, float10)), quaternion.identity);
			pelvisCanonWorldRot = math.normalizesafe(math.mul(quaternion2, quaternion3), quaternion.identity);
			float3 float11 = math.mul(pelvisCanonWorldRot, new float3(0f, -1f, 0f));
			float3 leftThighAxisLocal = CalibrateUpperLimbAxis(leftUpper, leftLower, float11, out var restLen);
			float3 rightThighAxisLocal = CalibrateUpperLimbAxis(rightUpper, rightLower, float11, out var restLen2);
			float3 leftCalfAxisLocal = CalibrateLowerLimbAxis(leftLower, leftUpper, float11, restLen, out var restCalfLen);
			float3 rightCalfAxisLocal = CalibrateLowerLimbAxis(rightLower, rightUpper, float11, restLen2, out var restCalfLen2);
			float x3 = ((num > 0.0001f) ? (num * 0.5f) : 0.072f);
			return new TeamFollowData
			{
				pelvisCanonicalLocalRot = quaternion3,
				leftThighAxisLocal = leftThighAxisLocal,
				rightThighAxisLocal = rightThighAxisLocal,
				leftCalfAxisLocal = leftCalfAxisLocal,
				rightCalfAxisLocal = rightCalfAxisLocal,
				restThighLengthL = math.clamp(restLen, 0.1f, 1.2f),
				restThighLengthR = math.clamp(restLen2, 0.1f, 1.2f),
				restCalfLengthL = math.clamp(restCalfLen, 0.1f, 1.2f),
				restCalfLengthR = math.clamp(restCalfLen2, 0.1f, 1.2f),
				restHipHalfWidth = math.clamp(x3, 0.02f, 0.25f),
				hasLeftLower = (byte)((leftLower != null) ? 1u : 0u),
				hasRightLower = (byte)((rightLower != null) ? 1u : 0u)
			};
		}

		private static float3 CalibrateUpperLimbAxis(Transform upper, Transform lower, float3 worldDown, out float restLen)
		{
			quaternion q = math.inverse(math.normalizesafe(upper.rotation, quaternion.identity));
			if (lower != null && math.distancesq(upper.position, lower.position) > 1E-06f)
			{
				float3 float5 = (float3)lower.position - (float3)upper.position;
				restLen = math.length(float5);
				return math.normalizesafe(math.mul(q, float5 / restLen), new float3(0f, -1f, 0f));
			}
			restLen = 0.38f;
			return math.normalizesafe(math.mul(q, worldDown), new float3(0f, -1f, 0f));
		}

		private static float3 CalibrateLowerLimbAxis(Transform lower, Transform upper, float3 fallbackWorldDir, float fallbackLen, out float restCalfLen)
		{
			restCalfLen = fallbackLen;
			if (lower == null)
			{
				return new float3(0f, -1f, 0f);
			}
			quaternion q = math.inverse(math.normalizesafe(lower.rotation, quaternion.identity));
			Transform transform = FindChildLimbBone(lower, isFootSearch: true);
			if (transform != null && math.distancesq(transform.position, lower.position) > 1E-06f)
			{
				float3 float5 = (float3)transform.position - (float3)lower.position;
				restCalfLen = math.length(float5);
				return math.normalizesafe(math.mul(q, float5 / restCalfLen), new float3(0f, -1f, 0f));
			}
			if (upper != null && math.distancesq(lower.position, upper.position) > 1E-06f)
			{
				float3 v = math.normalize((float3)lower.position - (float3)upper.position);
				return math.normalizesafe(math.mul(q, v), new float3(0f, -1f, 0f));
			}
			return math.normalizesafe(math.mul(q, fallbackWorldDir), new float3(0f, -1f, 0f));
		}

		private static void BuildParticleData(ClothProcess cprocess, ref TeamManager.TeamData tdata, VirtualMesh vmesh, Transform leftUpper, Transform rightUpper, quaternion pelvisCanonWorldRot, ParticleFollowData[] output)
		{
			int vertexCount = vmesh.VertexCount;
			NativeArray<int> vertexParentIndices = vmesh.vertexParentIndices;
			ExSimpleNativeArray<VertexAttribute> attributes = vmesh.attributes;
			NativeArray<float3> vertexLocalPositions = vmesh.vertexLocalPositions;
			ExSimpleNativeArray<float3> localPositions = vmesh.localPositions;
			VirtualMeshContainer proxyMeshContainer = cprocess.ProxyMeshContainer;
			int num = proxyMeshContainer?.GetTransformCount() ?? 0;
			float3 float5 = ((math.lengthsq(tdata.initScale) >= 1E-08f) ? tdata.initScale : new float3(1f, 1f, 1f));
			float4x4 a = ((cprocess.clothTransformRecord != null) ? ((float4x4)cprocess.clothTransformRecord.localToWorldMatrix) : ((float4x4)cprocess.cloth.ClothTransform.localToWorldMatrix));
			int[] array = new int[vertexCount];
			int[] array2 = new int[vertexCount];
			float[] array3 = new float[vertexCount];
			float[] array4 = new float[vertexCount];
			bool flag = vertexParentIndices.IsCreated && vertexParentIndices.Length >= vertexCount;
			bool flag2 = vertexLocalPositions.IsCreated && vertexLocalPositions.Length >= vertexCount;
			bool flag3 = localPositions != null && localPositions.IsValid && localPositions.Count >= vertexCount;
			bool flag4 = attributes != null && attributes.IsValid && attributes.Count >= vertexCount;
			for (int i = 0; i < vertexCount; i++)
			{
				int num2 = (flag ? vertexParentIndices[i] : (-1));
				if (num2 >= 0 && num2 < vertexCount)
				{
					float num3 = (flag2 ? math.length(vertexLocalPositions[i] * float5) : 0f);
					if ((num3 < 1E-05f) & flag3)
					{
						num3 = math.distance(math.transform(a, localPositions[i]), math.transform(a, localPositions[num2]));
					}
					array3[i] = (math.isfinite(num3) ? num3 : 0f);
				}
			}
			bool[] array5 = new bool[vertexCount];
			for (int j = 0; j < vertexCount; j++)
			{
				float num4 = 0f;
				int num5 = j;
				int num6 = 0;
				while (num5 >= 0 && num5 < vertexCount && num6 < vertexCount)
				{
					int num7 = (flag ? vertexParentIndices[num5] : (-1));
					bool flag5 = flag4 && attributes[num5].IsMove();
					if (num7 < 0 || num7 >= vertexCount || !flag5)
					{
						break;
					}
					num4 += array3[num5];
					num5 = num7;
					num6++;
				}
				int num8 = (array[j] = ((num5 >= 0 && num5 < vertexCount) ? num5 : j));
				array2[j] = num6;
				array4[j] = num4;
				if (flag4 && attributes[j].IsMove())
				{
					array5[num8] = true;
				}
			}
			int[] array6 = new int[vertexCount];
			for (int k = 0; k < vertexCount; k++)
			{
				array6[k] = k;
			}
			for (int l = 1; l < vertexCount; l++)
			{
				int num9 = array6[l];
				int num10 = array[num9];
				int num11 = array2[num9];
				int num12;
				for (num12 = l - 1; num12 >= 0; num12--)
				{
					int num13 = array6[num12];
					int num14 = array[num13];
					if (num14 < num10 || (num14 == num10 && array2[num13] <= num11))
					{
						break;
					}
					array6[num12 + 1] = num13;
				}
				array6[num12 + 1] = num9;
			}
			quaternion q = math.inverse(pelvisCanonWorldRot);
			float3 float6 = ((float3)leftUpper.position + (float3)rightUpper.position) * 0.5f;
			float3[] array7 = new float3[vertexCount];
			bool[] array8 = new bool[vertexCount];
			float2 float7 = new float2(float.MaxValue, float.MaxValue);
			float2 float8 = new float2(float.MinValue, float.MinValue);
			int num15 = 0;
			for (int m = 0; m < vertexCount; m++)
			{
				int num16 = array[m];
				if (array8[num16])
				{
					continue;
				}
				array8[num16] = true;
				float3 float9 = float6;
				if (proxyMeshContainer != null && num16 < num)
				{
					Transform transformFromIndex = proxyMeshContainer.GetTransformFromIndex(num16);
					if (transformFromIndex != null)
					{
						float9 = transformFromIndex.position;
					}
				}
				float3 float10 = (array7[num16] = math.mul(q, float9 - float6));
				if (array5[num16])
				{
					float2 y = new float2(float10.x, float10.z);
					float7 = math.min(float7, y);
					float8 = math.max(float8, y);
					num15++;
				}
			}
			bool flag6 = cprocess.cloth.SerializeData.connectionMode == RenderSetupData.BoneConnectionMode.SequentialLoopMesh;
			float2 float11 = ((num15 >= 4 && float8.x - float7.x > 0.06f && float8.y - float7.y > 0.06f && (flag6 || (float7.y < -0.01f && float8.y > 0.01f))) ? ((float7 + float8) * 0.5f) : float2.zero);
			for (int n = 0; n < vertexCount; n++)
			{
				int num17 = array[n];
				float3 float12 = array7[num17];
				float2 x = new float2(float12.x - float11.x, float12.z - float11.y);
				float num18 = math.length(x);
				float num19 = ((num18 > 0.0001f) ? (x.x / num18) : 0f);
				float num20 = ((num18 > 0.0001f) ? (x.y / num18) : 1f);
				float restFlare = 0f;
				if (flag3)
				{
					float3 float13 = math.mul(q, math.transform(a, localPositions[n]) - math.transform(a, localPositions[num17]));
					restFlare = math.max(0f, float13.x * num19 + float13.z * num20);
				}
				output[n] = new ParticleFollowData
				{
					arcLength = array4[n],
					segLength = array3[n],
					cosAzimuth = num20,
					sinAzimuth = num19,
					restFlare = restFlare,
					rootLocalIndex = (ushort)num17,
					sortedLocalIndex = (ushort)array6[n]
				};
			}
		}

		private static bool ResolveBones(ClothProcess cprocess, SerializeData fdata, out Transform pelvis, out Transform leftUpper, out Transform rightUpper, out Transform leftLower, out Transform rightLower)
		{
			if (fdata.autoDetectBones)
			{
				pelvis = (leftUpper = (rightUpper = (leftLower = (rightLower = null))));
				Transform transform = FindSkeletonSearchRoot(cprocess);
				if (transform != null)
				{
					pelvis = FindBestBone(transform, PelvisNames, 0);
					Transform root = ((pelvis != null) ? pelvis : transform);
					leftUpper = FindBestBone(root, UpperLimbNames, -1);
					rightUpper = FindBestBone(root, UpperLimbNames, 1);
					if (leftUpper != null)
					{
						leftLower = FindBestBone(leftUpper, LowerLimbNames, -1) ?? FindChildLimbBone(leftUpper, isFootSearch: false);
					}
					if (rightUpper != null)
					{
						rightLower = FindBestBone(rightUpper, LowerLimbNames, 1) ?? FindChildLimbBone(rightUpper, isFootSearch: false);
					}
				}
				if (pelvis == null)
				{
					pelvis = fdata.pelvisBone;
				}
				if (leftUpper == null)
				{
					leftUpper = fdata.leftUpperLimbBone;
				}
				if (rightUpper == null)
				{
					rightUpper = fdata.rightUpperLimbBone;
				}
				if (leftLower == null)
				{
					leftLower = fdata.leftLowerLimbBone;
				}
				if (rightLower == null)
				{
					rightLower = fdata.rightLowerLimbBone;
				}
			}
			else
			{
				pelvis = fdata.pelvisBone;
				leftUpper = fdata.leftUpperLimbBone;
				rightUpper = fdata.rightUpperLimbBone;
				leftLower = fdata.leftLowerLimbBone;
				rightLower = fdata.rightLowerLimbBone;
			}
			if (pelvis != null && leftUpper != null && rightUpper != null && leftUpper != pelvis && rightUpper != pelvis)
			{
				return leftUpper != rightUpper;
			}
			return false;
		}

		private static Transform FindCharacterRoot(Transform clothTransform, Transform pelvis)
		{
			Transform transform = ((pelvis != null) ? pelvis : clothTransform);
			Transform result = transform;
			while (transform != null)
			{
				if (transform.GetComponent<Animator>() != null)
				{
					return transform;
				}
				result = transform;
				transform = transform.parent;
			}
			return result;
		}

		private static Transform FindSkeletonSearchRoot(ClothProcess cprocess)
		{
			List<Transform> list = cprocess?.cloth?.SerializeData?.rootBones;
			Transform transform = null;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i] != null)
					{
						transform = list[i];
						break;
					}
				}
			}
			Transform transform2 = ((transform != null) ? transform.parent : cprocess?.cloth?.transform?.parent);
			Transform transform3 = transform2;
			while (transform2 != null)
			{
				if (transform2.GetComponent<Animator>() != null)
				{
					return transform2;
				}
				if (MatchesAnyKeyword(transform2.name, PelvisNames) && IsSkeletonBone(transform2))
				{
					if (!(transform2.parent != null))
					{
						return transform2;
					}
					return transform2.parent;
				}
				transform3 = transform2;
				transform2 = transform2.parent;
			}
			if (!(transform3 != null))
			{
				return cprocess?.cloth?.transform?.root;
			}
			return transform3;
		}

		private static bool IsSkeletonBone(Transform t)
		{
			if (t == null || t.GetComponent<ColliderComponent>() != null)
			{
				return false;
			}
			string name = t.name;
			if (name.IndexOf("Collider", StringComparison.OrdinalIgnoreCase) < 0 && !name.StartsWith("Cloth_", StringComparison.OrdinalIgnoreCase))
			{
				return !name.StartsWith("MC_", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		private static bool MatchesAnyKeyword(string name, string[] keywords)
		{
			for (int i = 0; i < keywords.Length; i++)
			{
				if (name.IndexOf(keywords[i], StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		private static int DetectBoneSide(string name)
		{
			if (name.IndexOf("_L_", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Left", StringComparison.OrdinalIgnoreCase) >= 0 || name.EndsWith("_L", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".L", StringComparison.OrdinalIgnoreCase))
			{
				return -1;
			}
			if (name.IndexOf("_R_", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Right", StringComparison.OrdinalIgnoreCase) >= 0 || name.EndsWith("_R", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".R", StringComparison.OrdinalIgnoreCase))
			{
				return 1;
			}
			return 0;
		}

		private static Transform FindBestBone(Transform root, string[] keywords, int requireSide)
		{
			if (root == null)
			{
				return null;
			}
			Transform result = null;
			int num = int.MaxValue;
			s_BoneSearchScratch.Clear();
			s_BoneSearchScratch.Add((root, 0));
			while (s_BoneSearchScratch.Count > 0)
			{
				int index = s_BoneSearchScratch.Count - 1;
				var (transform, num2) = s_BoneSearchScratch[index];
				s_BoneSearchScratch.RemoveAt(index);
				if (transform == null)
				{
					continue;
				}
				if (IsSkeletonBone(transform))
				{
					string name = transform.name;
					if (requireSide == 0 || DetectBoneSide(name) == requireSide)
					{
						for (int i = 0; i < keywords.Length; i++)
						{
							if (name.IndexOf(keywords[i], StringComparison.OrdinalIgnoreCase) >= 0 && (keywords != LowerLimbNames || i != keywords.Length - 1 || name.IndexOf("upleg", StringComparison.OrdinalIgnoreCase) < 0))
							{
								int num3 = ((name.IndexOf("twist", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("roll", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("helper", StringComparison.OrdinalIgnoreCase) >= 0) ? 1000 : 0) + i * 100 + num2 * 10 + name.Length;
								if (num3 < num)
								{
									num = num3;
									result = transform;
								}
								break;
							}
						}
					}
				}
				for (int j = 0; j < transform.childCount; j++)
				{
					s_BoneSearchScratch.Add((transform.GetChild(j), num2 + 1));
				}
			}
			s_BoneSearchScratch.Clear();
			return result;
		}

		private static Transform FindChildLimbBone(Transform parent, bool isFootSearch)
		{
			if (parent == null)
			{
				return null;
			}
			string[] keywords = (isFootSearch ? FootNames : LowerLimbNames);
			Transform result = null;
			float num = 0f;
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (IsSkeletonBone(child))
				{
					if (MatchesAnyKeyword(child.name, keywords))
					{
						return child;
					}
					float num2 = math.distancesq(child.position, parent.position);
					if (num2 > num && child.name.IndexOf("twist", StringComparison.OrdinalIgnoreCase) < 0)
					{
						num = num2;
						result = child;
					}
				}
			}
			return result;
		}

		internal static void SolverPreUpdate(ref TeamManager.TeamData tdata, in ClothParameters param, in NativeArray<float3> transformPositionArray, in NativeArray<quaternion> transformRotationArray, in NativeArray<VertexAttribute> attributes, in NativeArray<int> vertexParentIndices, ref NativeArray<float3> positions, ref NativeArray<quaternion> rotations, in NativeArray<TeamFollowData> teamFollowDataArray, in NativeArray<ParticleFollowData> particleDataArray, ref NativeArray<float3> supportNormalBuffer, ref NativeArray<float> supportRatioBuffer, ref NativeArray<float3> origAnimPosBuffer, ref NativeArray<quaternion> origAnimRotBuffer)
		{
			FollowConstraintParams fparam = param.followConstraint;
			if (!fparam.enable || !tdata.flag.IsSet(22))
			{
				return;
			}
			int dataLength = tdata.particleChunk.dataLength;
			int startIndex = tdata.proxyCommonChunk.startIndex;
			int startIndex2 = tdata.particleChunk.startIndex;
			if (dataLength <= 0 || startIndex < 0 || startIndex + dataLength > positions.Length || startIndex + dataLength > rotations.Length || startIndex2 < 0 || !origAnimPosBuffer.IsCreated || startIndex2 + dataLength > origAnimPosBuffer.Length || !origAnimRotBuffer.IsCreated || startIndex2 + dataLength > origAnimRotBuffer.Length)
			{
				return;
			}
			bool flag = supportNormalBuffer.IsCreated && supportRatioBuffer.IsCreated && startIndex2 + dataLength <= supportNormalBuffer.Length && startIndex2 + dataLength <= supportRatioBuffer.Length;
			for (int i = 0; i < dataLength; i++)
			{
				origAnimPosBuffer[startIndex2 + i] = positions[startIndex + i];
				origAnimRotBuffer[startIndex2 + i] = rotations[startIndex + i];
				if (flag)
				{
					supportNormalBuffer[startIndex2 + i] = new float3(0f, 1f, 0f);
					supportRatioBuffer[startIndex2 + i] = 0f;
				}
			}
			tdata.animationPoseRatio = fparam.baseAnimationPoseRatio;
			float num = math.saturate(fparam.weight);
			if (num <= 0.0001f)
			{
				return;
			}
			int startIndex3 = tdata.followParticleChunk.startIndex;
			int startIndex4 = tdata.followTransformChunk.startIndex;
			if (tdata.followTeamIndex < 0 || tdata.followTeamIndex >= teamFollowDataArray.Length || !tdata.followTransformChunk.IsValid || startIndex4 < 0 || startIndex4 + 5 > transformPositionArray.Length || startIndex4 + 5 > transformRotationArray.Length || !tdata.followParticleChunk.IsValid || startIndex3 < 0 || startIndex3 + dataLength > particleDataArray.Length || startIndex + dataLength > attributes.Length || startIndex + dataLength > vertexParentIndices.Length)
			{
				return;
			}
			TeamFollowData teamFollowData = teamFollowDataArray[tdata.followTeamIndex];
			float num2 = math.max(tdata.scaleRatio, 0.0001f);
			quaternion q = transformRotationArray[startIndex4];
			float3 float5 = transformPositionArray[startIndex4 + 1];
			quaternion q2 = transformRotationArray[startIndex4 + 1];
			float3 float6 = transformPositionArray[startIndex4 + 2];
			quaternion q3 = transformRotationArray[startIndex4 + 2];
			if (!math.all(math.isfinite(q.value)) || !math.all(math.isfinite(float5)) || !math.all(math.isfinite(q2.value)) || !math.all(math.isfinite(float6)) || !math.all(math.isfinite(q3.value)))
			{
				return;
			}
			q = math.normalizesafe(q, quaternion.identity);
			q2 = math.normalizesafe(q2, quaternion.identity);
			q3 = math.normalizesafe(q3, quaternion.identity);
			bool flag2 = teamFollowData.hasLeftLower != 0;
			bool flag3 = teamFollowData.hasRightLower != 0;
			float3 knee = (flag2 ? transformPositionArray[startIndex4 + 3] : (float5 + math.mul(q2, teamFollowData.leftThighAxisLocal) * (teamFollowData.restThighLengthL * num2)));
			float3 knee2 = (flag3 ? transformPositionArray[startIndex4 + 4] : (float6 + math.mul(q3, teamFollowData.rightThighAxisLocal) * (teamFollowData.restThighLengthR * num2)));
			quaternion q4 = (flag2 ? math.normalizesafe(transformRotationArray[startIndex4 + 3], q2) : q2);
			quaternion q5 = (flag3 ? math.normalizesafe(transformRotationArray[startIndex4 + 4], q3) : q3);
			if (!math.all(math.isfinite(knee)) || !math.all(math.isfinite(knee2)) || !math.all(math.isfinite(q4.value)) || !math.all(math.isfinite(q5.value)))
			{
				return;
			}
			quaternion q6 = math.normalizesafe(math.mul(q, teamFollowData.pelvisCanonicalLocalRot), quaternion.identity);
			quaternion q7 = math.inverse(q6);
			float3 refRight = math.mul(q6, new float3(1f, 0f, 0f));
			float3 float7 = math.mul(q6, new float3(0f, 1f, 0f));
			float3 float8 = math.mul(q6, new float3(0f, 0f, 1f));
			float3 float9 = ResolveShaft(float5, ref knee, q2, teamFollowData.leftThighAxisLocal, teamFollowData.restThighLengthL * num2, -float7, out var shaftLen);
			float3 float10 = ResolveShaft(float6, ref knee2, q3, teamFollowData.rightThighAxisLocal, teamFollowData.restThighLengthR * num2, -float7, out var shaftLen2);
			float3 float11 = (flag2 ? math.normalizesafe(math.mul(q4, teamFollowData.leftCalfAxisLocal), float9) : float9);
			float3 float12 = (flag3 ? math.normalizesafe(math.mul(q5, teamFollowData.rightCalfAxisLocal), float10) : float10);
			float num3 = math.max(teamFollowData.restCalfLengthL * num2, 0.05f);
			float num4 = math.max(teamFollowData.restCalfLengthR * num2, 0.05f);
			BuildLimbFrame(float9, refRight, float8, out var eRight, out var nAnterior);
			BuildLimbFrame(float10, refRight, float8, out var eRight2, out var nAnterior2);
			BuildLimbFrame(float11, eRight, nAnterior, out var eRight3, out var nAnterior3);
			BuildLimbFrame(float12, eRight2, nAnterior2, out var eRight4, out var nAnterior4);
			float kneeBend = SmoothStep(10f, 70f, math.degrees(math.acos(math.clamp(math.dot(float9, float11), -1f, 1f))));
			float kneeBend2 = SmoothStep(10f, 70f, math.degrees(math.acos(math.clamp(math.dot(float10, float12), -1f, 1f))));
			StereographicDecompose(math.mul(q7, float9), out var pitchDeg, out var rollDeg);
			StereographicDecompose(math.mul(q7, float10), out var pitchDeg2, out var rollDeg2);
			float num5 = math.max(0f, pitchDeg);
			float num6 = math.max(0f, pitchDeg2);
			float angleDeg = math.max(0f, 0f - rollDeg);
			float angleDeg2 = math.max(0f, rollDeg2);
			float num7 = EvalLiftWeight(num5, in fparam);
			float num8 = EvalLiftWeight(num6, in fparam);
			float num9 = EvalLiftWeight(angleDeg, in fparam);
			float num10 = EvalLiftWeight(angleDeg2, in fparam);
			float x = SmoothStep(fparam.sitStartAngle, fparam.sitFullAngle, num5);
			float y = SmoothStep(fparam.sitStartAngle, fparam.sitFullAngle, num6);
			float num11 = math.min(x, y);
			float num12 = math.max(math.max(num7, num8), math.max(num9, num10) * 0.5f) * num;
			float y2 = math.lerp(0.58f, 0.82f, num11);
			float y3 = math.lerp(fparam.baseAnimationPoseRatio, math.max(fparam.baseAnimationPoseRatio, y2), math.saturate(num12));
			tdata.animationPoseRatio = math.max(fparam.baseAnimationPoseRatio, y3);
			if (num12 <= 0.0001f)
			{
				return;
			}
			float num13 = fparam.upperLimbOffset * num2;
			float num14 = fparam.sideLimbOffset * num2;
			float num15 = fparam.rearArcRadius * num2;
			float num16 = fparam.lowerLimbOffset * num2;
			float kneeClear = fparam.kneeBendClearance * num2;
			float num17 = math.min(num13, num15 * 0.72f);
			float hipHalfW = math.max(math.distance(float5, float6) * 0.5f, teamFollowData.restHipHalfWidth * num2);
			float filletRadius = 0.08f * num2;
			float num18 = 0.08f * num2;
			float x2 = SmoothStep(fparam.deadzoneAngle, fparam.sitFullAngle, num5);
			float y4 = SmoothStep(fparam.deadzoneAngle, fparam.sitFullAngle, num6);
			float num19 = math.clamp((num6 - num5) * 0.04f, -1f, 1f);
			float y5 = math.saturate(0.5f + num19 * 0.5f);
			float3 segB = knee + float11 * num3;
			float3 segB2 = knee2 + float12 * num4;
			int num20 = -1;
			float num21 = 0f;
			float num22 = 0f;
			float num23 = 0f;
			float num24 = 0f;
			float num25 = 0.5f;
			float num26 = 0f;
			float num27 = 0f;
			float num28 = 0f;
			float num29 = 0f;
			float radius = 0f;
			float num30 = 0f;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			float3 float13 = float3.zero;
			float3 float14 = float8;
			float3 value = float7;
			CurveData cd = default;
			CurveData cd2 = default;
			for (int j = 0; j < dataLength; j++)
			{
				int sortedLocalIndex = particleDataArray[startIndex3 + j].sortedLocalIndex;
				if ((uint)sortedLocalIndex >= (uint)dataLength)
				{
					continue;
				}
				int index = startIndex + sortedLocalIndex;
				if (!attributes[index].IsMove())
				{
					continue;
				}
				int num31 = vertexParentIndices[index];
				if ((uint)num31 >= (uint)dataLength)
				{
					continue;
				}
				ParticleFollowData particleFollowData = particleDataArray[startIndex3 + sortedLocalIndex];
				int rootLocalIndex = particleFollowData.rootLocalIndex;
				if ((uint)rootLocalIndex >= (uint)dataLength)
				{
					continue;
				}
				if (rootLocalIndex != num20)
				{
					num20 = rootLocalIndex;
					num21 = particleFollowData.cosAzimuth;
					float sinAzimuth = particleFollowData.sinAzimuth;
					num22 = math.max(0f, num21);
					num23 = math.max(0f, 0f - num21);
					num24 = math.abs(sinAzimuth);
					float num32 = SmoothStep(-0.35f, 0.75f, num21 * 0.819152f - sinAzimuth * 0.573576f);
					float num33 = SmoothStep(-0.35f, 0.75f, num21 * 0.819152f + sinAzimuth * 0.573576f);
					float num34 = math.max(num7 * num32, num9 * SmoothStep(0f, 0.9f, math.max(0f, 0f - sinAzimuth)) * 0.85f);
					float num35 = math.max(num8 * num33, num10 * SmoothStep(0f, 0.9f, math.max(0f, sinAzimuth)) * 0.85f);
					float num36 = math.saturate(0.5f + sinAzimuth * 1.15f);
					float num37 = num34 + num35;
					float x3 = ((num37 > 0.0001f) ? (num35 / num37) : num36);
					float num38 = SmoothStep(0.45f, 0f, num24) * num22;
					num25 = math.lerp(math.lerp(x3, num36, num11), y5, num38 * num11);
					num26 = math.max(y: num11 * math.saturate(((num21 >= 0f) ? num22 : num23) + num24), x: math.saturate(math.max(num34, num35))) * num;
					if (num26 > 0.0001f)
					{
						float num39 = num11 * num23;
						flag6 = num39 > 0.25f;
						float crossSideWeight = (1f - num11) * math.saturate(math.abs(num25 - num36) * 1.5f);
						flag4 = num25 < 0.999f;
						flag5 = num25 > 0.001f;
						float3 rootPos = origAnimPosBuffer[startIndex2 + rootLocalIndex];
						if (flag4)
						{
							BuildLegCurveData(rootPos, float5, knee, float9, eRight, nAnterior, shaftLen, float11, eRight3, nAnterior3, num3, kneeBend, -1f, num22, num39, num24, hipHalfW, crossSideWeight, num13, num14, num17, num15, num16, kneeClear, filletRadius, num2, out cd);
						}
						if (flag5)
						{
							BuildLegCurveData(rootPos, float6, knee2, float10, eRight2, nAnterior2, shaftLen2, float12, eRight4, nAnterior4, num4, kneeBend2, 1f, num22, num39, num24, hipHalfW, crossSideWeight, num13, num14, num17, num15, num16, kneeClear, filletRadius, num2, out cd2);
						}
						if (flag4 & flag5)
						{
							num28 = math.lerp(cd.sBend, cd2.sBend, num25);
						}
						else
						{
							num28 = (flag4 ? cd.sBend : cd2.sBend);
						}
						float3 float15 = math.normalizesafe(math.lerp(nAnterior, nAnterior2, num25), float7);
						float14 = math.normalizesafe(math.lerp(nAnterior3, nAnterior4, num25), float8);
						if (sinAzimuth < 0f)
						{
							float13 = -eRight;
						}
						else
						{
							float13 = ((sinAzimuth > 0f) ? eRight2 : float3.zero);
						}
						value = math.normalizesafe(float15 + float13 * (num24 * 0.55f), float7);
						num29 = math.lerp(num13, num14, num24) * 0.96f * num26;
						radius = num16 * 0.96f * num26;
						num30 = math.lerp(num17, num14, num24) * 0.96f * num26;
						num27 = math.saturate(math.max(math.max(math.lerp(x2, y4, num25), math.max(x2, y4) * num38), num11 * math.saturate(num23 + num24)) * num);
					}
				}
				if (num26 <= 0.0001f)
				{
					continue;
				}
				int index2 = startIndex2 + sortedLocalIndex;
				float3 float16 = origAnimPosBuffer[index2];
				float3 float17 = origAnimPosBuffer[startIndex2 + num31];
				float3 float18 = positions[startIndex + num31];
				float3 float19 = float16 - float17;
				float num40 = math.length(float19);
				if (num40 < 1E-06f)
				{
					num40 = particleFollowData.segLength * num2;
					float19 = -float7 * num40;
				}
				if (num40 < 1E-06f)
				{
					continue;
				}
				float num41 = particleFollowData.arcLength * num2;
				float s = math.max(0f, num41 - num40);
				float num42 = num28;
				float3 float20;
				float3 float21;
				if (flag4 & flag5)
				{
					float20 = math.lerp(EvalCurveData(in cd, num41), EvalCurveData(in cd2, num41), num25);
					float21 = math.lerp(EvalCurveData(in cd, s), EvalCurveData(in cd2, s), num25);
				}
				else if (flag4)
				{
					float20 = EvalCurveData(in cd, num41);
					float21 = EvalCurveData(in cd, s);
				}
				else
				{
					float20 = EvalCurveData(in cd2, num41);
					float21 = EvalCurveData(in cd2, s);
				}
				if (num41 > num42 && particleFollowData.restFlare > 0.0001f)
				{
					float num43 = SmoothStep(num42, num42 + num18, num41);
					float3 float22 = math.normalizesafe(float13 * num24 + float14 * num21, float14);
					float20 += float22 * (particleFollowData.restFlare * num2 * 0.45f * num43);
				}
				float3 float23 = math.normalizesafe(float19, -float7);
				float3 float24 = math.normalizesafe(float20 - float21, float23);
				float3 x4 = float20 - float18;
				float3 toDir = ((math.dot(x4, float24) > num40 * 0.35f) ? math.normalizesafe(x4, float24) : float24);
				float3 float25 = SlerpDirection(float23, toDir, num26);
				float3 pos = float18 + float25 * num40;
				if (num26 > 0.05f)
				{
					float s2 = SmoothStep(num42 - 0.04f * num2, num42 + 0.04f * num2, num41);
					float3 float26 = math.normalizesafe(math.lerp(nAnterior, nAnterior3, s2), nAnterior);
					float3 float27 = math.normalizesafe(math.lerp(nAnterior2, nAnterior4, s2), nAnterior2);
					float3 preferredOutDir = (flag6 ? math.normalizesafe(-float26 * num23 + float13 * (num24 * 0.85f), -float26) : math.normalizesafe(float26 * (num22 + 0.35f) + float13 * (num24 * 0.85f), float26));
					float3 preferredOutDir2 = (flag6 ? math.normalizesafe(-float27 * num23 + float13 * (num24 * 0.85f), -float27) : math.normalizesafe(float27 * (num22 + 0.35f) + float13 * (num24 * 0.85f), float27));
					float3 preferredOutDir3 = (flag6 ? math.normalizesafe(-nAnterior3 * num23 + float13 * (num24 * 0.85f), -nAnterior3) : math.normalizesafe(nAnterior3 * (num22 + 0.35f) + float13 * (num24 * 0.85f), nAnterior3));
					float3 preferredOutDir4 = (flag6 ? math.normalizesafe(-nAnterior4 * num23 + float13 * (num24 * 0.85f), -nAnterior4) : math.normalizesafe(nAnterior4 * (num22 + 0.35f) + float13 * (num24 * 0.85f), nAnterior4));
					float radius2 = (flag6 ? num30 : num29);
					for (int k = 0; k < 4; k++)
					{
						bool flag7 = false;
						flag7 |= PushOutsideLimbCapsule(ref pos, float5, knee, float9, preferredOutDir, radius2, flag6, nAnterior, num23, num24, float13);
						flag7 |= PushOutsideLimbCapsule(ref pos, float6, knee2, float10, preferredOutDir2, radius2, flag6, nAnterior2, num23, num24, float13);
						if (flag2)
						{
							flag7 |= PushOutsideLimbCapsule(ref pos, knee, segB, float11, preferredOutDir3, radius, hipWrapBack: false, nAnterior3, num23, num24, float13);
						}
						if (flag3)
						{
							flag7 |= PushOutsideLimbCapsule(ref pos, knee2, segB2, float12, preferredOutDir4, radius, hipWrapBack: false, nAnterior4, num23, num24, float13);
						}
						if (!flag7)
						{
							break;
						}
						float25 = math.normalizesafe(pos - float18, float25);
						pos = float18 + float25 * num40;
					}
				}
				if (!math.all(math.isfinite(pos)))
				{
					pos = float18 + float23 * num40;
				}
				positions[index] = pos;
				float3 float28 = pos - float18;
				if (math.lengthsq(float19) > 1E-10f && math.lengthsq(float28) > 1E-10f)
				{
					quaternion a = SafeFromToRotation(float19, float28);
					rotations[index] = math.normalizesafe(math.mul(a, rotations[index]), rotations[index]);
				}
				if (flag)
				{
					float num44 = 1f - SmoothStep(num42, num42 + num18, num41);
					supportNormalBuffer[index2] = value;
					supportRatioBuffer[index2] = num27 * num44;
				}
			}
		}

		private static float3 ResolveShaft(float3 hip, ref float3 knee, quaternion rot, float3 localAxis, float fallbackLen, float3 fallbackDir, out float shaftLen)
		{
			float3 float5 = knee - hip;
			shaftLen = math.length(float5);
			if (shaftLen > 0.0001f)
			{
				return float5 / shaftLen;
			}
			float3 float6 = math.normalizesafe(math.mul(rot, localAxis), fallbackDir);
			shaftLen = math.max(fallbackLen, 0.05f);
			knee = hip + float6 * shaftLen;
			return float6;
		}

		private static void BuildLimbFrame(float3 shaft, float3 refRight, float3 refAnterior, out float3 eRight, out float3 nAnterior)
		{
			float3 x = refRight - math.dot(refRight, shaft) * shaft;
			if (math.lengthsq(x) < 1E-06f)
			{
				x = math.cross(refAnterior, shaft);
			}
			eRight = math.normalizesafe(x, refRight);
			nAnterior = math.normalizesafe(math.cross(shaft, eRight), refAnterior);
			eRight = math.normalizesafe(math.cross(nAnterior, shaft), eRight);
		}

		private static void StereographicDecompose(float3 dirInPelvis, out float pitchDeg, out float rollDeg)
		{
			float num = math.max(1f - dirInPelvis.y, 0.0001f);
			pitchDeg = math.degrees(2f * math.atan(dirInPelvis.z / num));
			rollDeg = math.degrees(2f * math.atan(dirInPelvis.x / num));
		}

		private static float SmoothStep(float edge0, float edge1, float x)
		{
			float num = edge1 - edge0;
			if (math.abs(num) <= 1E-06f)
			{
				if (!(x >= edge1))
				{
					return 0f;
				}
				return 1f;
			}
			float num2 = math.saturate((x - edge0) / num);
			return num2 * num2 * (3f - 2f * num2);
		}

		private static float EvalLiftWeight(float angleDeg, in FollowConstraintParams fparam)
		{
			if (angleDeg <= 0f)
			{
				return 0f;
			}
			float num = math.max(fparam.deadzoneAngle, 0.001f);
			float edge = math.max(fparam.sitFullAngle, num + 1f);
			if (!(angleDeg <= num))
			{
				return math.lerp(fparam.microFollowWeight, 1f, SmoothStep(num, edge, angleDeg));
			}
			return fparam.microFollowWeight * SmoothStep(0f, num, angleDeg);
		}

		private static void BuildLegCurveData(float3 rootPos, float3 hipPos, float3 kneePos, float3 thighAxis, float3 eRight, float3 nAnt, float lenThigh, float3 calfAxis, float3 eRightCalf, float3 nAntCalf, float lenCalf, float kneeBend, float legSign, float wFront, float rearTuckWeight, float wSide, float hipHalfW, float crossSideWeight, float offUpper, float offSide, float offUnder, float rRear, float offLower, float kneeClear, float filletRadius, float scale, out CurveData cd)
		{
			bool flag = rearTuckWeight > 0.05f;
			float num = (flag ? (-1f) : 1f);
			float num2 = (flag ? offUnder : offUpper);
			float num3 = math.max(offLower, offSide * 0.85f);
			float num4;
			float num5;
			float num6;
			float num7;
			if (wSide <= 0.5f)
			{
				float s = wSide * 2f;
				num4 = legSign * math.lerp(0f - hipHalfW, 0f, s);
				num5 = num * num2;
				num6 = num4;
				num7 = num * offLower;
			}
			else
			{
				math.sincos((wSide - 0.5f) * MathF.PI, out var s2, out var c);
				num4 = legSign * (offSide * s2);
				num5 = num * (num2 * c);
				num6 = legSign * (num3 * s2);
				num7 = num * (offLower * c);
			}
			if (crossSideWeight > 0.0001f)
			{
				float y = math.dot(rootPos - hipPos, eRight);
				num4 = math.lerp(num4, y, crossSideWeight);
				num6 = math.lerp(num6, y, crossSideWeight);
			}
			float num8 = math.dot(rootPos - hipPos, thighAxis);
			float num9 = (wFront * (offLower + kneeClear) - rearTuckWeight * offLower) * kneeBend;
			float num10 = 1f - (1f - kneeBend) * wFront * 0.08f;
			float3 float5 = kneePos + thighAxis * num9 + eRight * num4 + nAnt * (num5 * num10 + wFront * (kneeClear * 0.5f) * kneeBend);
			float3 float6 = math.normalizesafe(kneePos + calfAxis * lenCalf + eRightCalf * num6 + nAntCalf * num7 - float5, calfAxis);
			float3 float7;
			float3 float8;
			float3 float9;
			if (flag)
			{
				float7 = hipPos + thighAxis * ((0f - rRear) * rearTuckWeight) + eRight * num4 + nAnt * math.lerp(num5, 0f, rearTuckWeight);
				float8 = hipPos + thighAxis * math.clamp(0.06f * scale, 0f, lenThigh * 0.7f) + eRight * num4 + nAnt * num5;
				float9 = float5;
			}
			else
			{
				float num11 = math.clamp(math.max(num8 + 0.04f * scale, 0.08f * scale), 0f, lenThigh * 0.8f);
				float7 = hipPos + thighAxis * num11 + eRight * num4 + nAnt * num5;
				float8 = float5;
				float9 = float5;
			}
			float3 float10 = float7 - rootPos;
			float num12 = math.length(float10);
			float3 float11 = ((num12 > 1E-05f) ? (float10 / num12) : float6);
			float3 float12 = float8 - float7;
			float num13 = math.length(float12);
			float3 float13 = ((num13 > 1E-05f) ? (float12 / num13) : float11);
			cd = default;
			cd.w0 = rootPos;
			cd.w1 = float7;
			cd.w2 = float8;
			cd.w3 = float9;
			cd.u01 = float11;
			cd.u12 = float13;
			cd.tailDir = float6;
			cd.use4Points = flag;
			if (!flag)
			{
				float rA = math.min(filletRadius, 0.45f * math.min(num12, num13));
				float rB = math.min(filletRadius, 0.45f * num13);
				ClampFilletPair(ref rA, ref rB, num13);
				cd.a1 = num12;
				cd.a2 = num12 + num13;
				cd.sBend = cd.a2;
				cd.r1 = rA;
				cd.r2 = rB;
				cd.inv2r1 = ((rA > 1E-05f) ? (0.5f / rA) : 0f);
				cd.inv2r2 = ((rB > 1E-05f) ? (0.5f / rB) : 0f);
			}
			else
			{
				float3 float14 = float9 - float8;
				float num14 = math.length(float14);
				float3 u = ((num14 > 1E-05f) ? (float14 / num14) : float13);
				float rA2 = math.min(filletRadius, 0.45f * math.min(num12, num13));
				float rB2 = math.min(filletRadius, 0.45f * math.min(num13, num14));
				float rB3 = math.min(filletRadius, 0.45f * num14);
				ClampFilletPair(ref rA2, ref rB2, num13);
				ClampFilletPair(ref rB2, ref rB3, num14);
				cd.u23 = u;
				cd.a1 = num12;
				cd.a2 = num12 + num13;
				cd.a3 = cd.a2 + num14;
				cd.sBend = cd.a3;
				cd.r1 = rA2;
				cd.r2 = rB2;
				cd.r3 = rB3;
				cd.inv2r1 = ((rA2 > 1E-05f) ? (0.5f / rA2) : 0f);
				cd.inv2r2 = ((rB2 > 1E-05f) ? (0.5f / rB2) : 0f);
				cd.inv2r3 = ((rB3 > 1E-05f) ? (0.5f / rB3) : 0f);
			}
		}

		private static float3 EvalCurveData(in CurveData c, float s)
		{
			s = math.max(0f, s);
			if (!c.use4Points)
			{
				if (s <= c.a1 - c.r1)
				{
					return c.w0 + c.u01 * s;
				}
				if (c.r1 > 1E-05f && s < c.a1 + c.r1)
				{
					return EvalQuadBezier(c.w1 - c.u01 * c.r1, c.w1, c.w1 + c.u12 * c.r1, (s - (c.a1 - c.r1)) * c.inv2r1);
				}
				if (s <= c.a2 - c.r2)
				{
					return c.w1 + c.u12 * (s - c.a1);
				}
				if (c.r2 > 1E-05f && s < c.a2 + c.r2)
				{
					return EvalQuadBezier(c.w2 - c.u12 * c.r2, c.w2, c.w2 + c.tailDir * c.r2, (s - (c.a2 - c.r2)) * c.inv2r2);
				}
				return c.w2 + c.tailDir * (s - c.a2);
			}
			if (s <= c.a1 - c.r1)
			{
				return c.w0 + c.u01 * s;
			}
			if (c.r1 > 1E-05f && s < c.a1 + c.r1)
			{
				return EvalQuadBezier(c.w1 - c.u01 * c.r1, c.w1, c.w1 + c.u12 * c.r1, (s - (c.a1 - c.r1)) * c.inv2r1);
			}
			if (s <= c.a2 - c.r2)
			{
				return c.w1 + c.u12 * (s - c.a1);
			}
			if (c.r2 > 1E-05f && s < c.a2 + c.r2)
			{
				return EvalQuadBezier(c.w2 - c.u12 * c.r2, c.w2, c.w2 + c.u23 * c.r2, (s - (c.a2 - c.r2)) * c.inv2r2);
			}
			if (s <= c.a3 - c.r3)
			{
				return c.w2 + c.u23 * (s - c.a2);
			}
			if (c.r3 > 1E-05f && s < c.a3 + c.r3)
			{
				return EvalQuadBezier(c.w3 - c.u23 * c.r3, c.w3, c.w3 + c.tailDir * c.r3, (s - (c.a3 - c.r3)) * c.inv2r3);
			}
			return c.w3 + c.tailDir * (s - c.a3);
		}

		private static void ClampFilletPair(ref float rA, ref float rB, float segLen)
		{
			float num = rA + rB;
			float num2 = segLen * 0.95f;
			if (num > num2 && num > 1E-06f)
			{
				float num3 = num2 / num;
				rA *= num3;
				rB *= num3;
			}
		}

		private static float3 EvalQuadBezier(float3 a, float3 b, float3 c, float t)
		{
			t = math.saturate(t);
			float num = 1f - t;
			return num * num * a + 2f * num * t * b + t * t * c;
		}

		private static bool PushOutsideLimbCapsule(ref float3 pos, float3 segA, float3 segB, float3 axis, float3 preferredOutDir, float radius, bool hipWrapBack, float3 nAnt, float wRear, float wSide, float3 eLatOut)
		{
			if (radius <= 1E-05f)
			{
				return false;
			}
			float3 float5 = segB - segA;
			float num = math.lengthsq(float5);
			float num2 = ((num > 1E-08f) ? math.saturate(math.dot(pos - segA, float5) / num) : 0f);
			float3 float6 = segA + float5 * num2;
			float3 float7 = pos - float6;
			float num3 = math.lengthsq(float7);
			if (num3 >= radius * radius)
			{
				return false;
			}
			float3 float8 = ((hipWrapBack && num2 < 0.25f && math.dot(pos - segA, nAnt) > 0f) ? math.normalizesafe(eLatOut * wSide - axis * wRear, preferredOutDir) : preferredOutDir);
			float num4 = math.dot(float7, float8);
			float3 float9;
			if (!(num4 < 0f))
			{
				float9 = ((!(num3 > 1E-10f)) ? float8 : (float7 * math.rsqrt(num3)));
			}
			else
			{
				float3 float10 = float7 - math.dot(float7, axis) * axis;
				float9 = math.normalizesafe(float10 - math.dot(float10, float8) * float8 + float8 * (radius * 0.65f - num4), float8);
			}
			pos = float6 + float9 * radius;
			return true;
		}

		private static float3 SlerpDirection(float3 fromDir, float3 toDir, float t)
		{
			t = math.saturate(t);
			if (t <= 1E-05f)
			{
				return fromDir;
			}
			if (t >= 0.99999f)
			{
				return toDir;
			}
			if (math.dot(fromDir, toDir) > 0.9999f)
			{
				return math.normalizesafe(math.lerp(fromDir, toDir, t), toDir);
			}
			return math.normalizesafe(math.mul(math.slerp(quaternion.identity, SafeFromToRotation(fromDir, toDir), t), fromDir), toDir);
		}

		private static quaternion SafeFromToRotation(float3 from, float3 to)
		{
			float3 float5 = math.normalizesafe(from, new float3(0f, -1f, 0f));
			float3 y = math.normalizesafe(to, float5);
			float num = math.clamp(math.dot(float5, y), -1f, 1f);
			if (num > 0.999999f)
			{
				return quaternion.identity;
			}
			if (num < -0.999999f)
			{
				float3 y2 = ((math.abs(float5.x) < 0.9f) ? new float3(1f, 0f, 0f) : new float3(0f, 1f, 0f));
				return quaternion.AxisAngle(math.normalizesafe(math.cross(float5, y2), new float3(1f, 0f, 0f)), MathF.PI);
			}
			float3 float6 = math.cross(float5, y);
			float num2 = math.sqrt((1f + num) * 2f);
			float num3 = 1f / num2;
			return math.normalizesafe(new quaternion(float6.x * num3, float6.y * num3, float6.z * num3, num2 * 0.5f), quaternion.identity);
		}
	}
}
