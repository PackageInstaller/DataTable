namespace MagicaCloth2
{
	public class ColliderManager : IManager, IDisposable, IValid
	{
		public enum ColliderType : byte
		{
			None,
			Sphere,
			CapsuleX_Center,
			CapsuleY_Center,
			CapsuleZ_Center,
			CapsuleX_Start,
			CapsuleY_Start,
			CapsuleZ_Start,
			Plane,
			Box
		}

		public enum SymmetryType : byte
		{
			None,
			X_Symmetry,
			Y_Symmetry,
			Z_Symmetry,
			XYZ_Symmetry
		}

		internal struct WorkData
		{
			public AABB aabb;

			public float2 radius;

			public float3x2 oldPos;

			public float3x2 nextPos;

			public quaternion inverseOldRot;

			public quaternion rot;
		}

		public ExNativeArray<short> teamIdArray;

		public const ushort Flag_Valid = 256;

		public const ushort Flag_Enable = 512;

		public const ushort Flag_Reset = 1024;

		public const ushort Flag_Reverse = 2048;

		public const ushort Flag_Symmetry = 4096;

		public const ushort Flag_SymmetryReverse = 8192;

		public ExNativeArray<ExBitFlag16> flagArray;

		public ExNativeArray<float3> centerArray;

		public ExNativeArray<float3> sizeArray;

		public ExNativeArray<float3> framePositions;

		public ExNativeArray<quaternion> frameRotations;

		public ExNativeArray<float3> frameScales;

		public ExNativeArray<float3> oldFramePositions;

		public ExNativeArray<quaternion> oldFrameRotations;

		public ExNativeArray<float3> nowPositions;

		public ExNativeArray<quaternion> nowRotations;

		public ExNativeArray<float3> oldPositions;

		public ExNativeArray<quaternion> oldRotations;

		public ExNativeArray<int> mainColliderIndices;

		private HashSet<ColliderComponent> colliderSet = new HashSet<ColliderComponent>();

		private bool isValid;

		internal ExNativeArray<WorkData> workDataArray;

		public void Dispose()
		{
			isValid = false;
			teamIdArray?.Dispose();
			flagArray?.Dispose();
			centerArray?.Dispose();
			sizeArray?.Dispose();
			framePositions?.Dispose();
			frameRotations?.Dispose();
			frameScales?.Dispose();
			nowPositions?.Dispose();
			nowRotations?.Dispose();
			oldFramePositions?.Dispose();
			oldFrameRotations?.Dispose();
			oldPositions?.Dispose();
			oldRotations?.Dispose();
			workDataArray?.Dispose();
			mainColliderIndices?.Dispose();
			teamIdArray = null;
			flagArray = null;
			sizeArray = null;
			framePositions = null;
			frameRotations = null;
			frameScales = null;
			nowPositions = null;
			nowRotations = null;
			oldFramePositions = null;
			oldFrameRotations = null;
			oldPositions = null;
			oldRotations = null;
			workDataArray = null;
			mainColliderIndices = null;
			colliderSet.Clear();
		}

		public void EnterdEditMode()
		{
			Dispose();
		}

		public void Initialize()
		{
			Dispose();
			teamIdArray = new ExNativeArray<short>(256);
			flagArray = new ExNativeArray<ExBitFlag16>(256);
			centerArray = new ExNativeArray<float3>(256);
			sizeArray = new ExNativeArray<float3>(256);
			framePositions = new ExNativeArray<float3>(256);
			frameRotations = new ExNativeArray<quaternion>(256);
			frameScales = new ExNativeArray<float3>(256);
			nowPositions = new ExNativeArray<float3>(256);
			nowRotations = new ExNativeArray<quaternion>(256);
			oldFramePositions = new ExNativeArray<float3>(256);
			oldFrameRotations = new ExNativeArray<quaternion>(256);
			oldPositions = new ExNativeArray<float3>(256);
			oldRotations = new ExNativeArray<quaternion>(256);
			workDataArray = new ExNativeArray<WorkData>(256);
			mainColliderIndices = new ExNativeArray<int>(256);
			isValid = true;
		}

		public bool IsValid()
		{
			return isValid;
		}

		public void Register(ClothProcess cprocess)
		{
			if (!isValid || cprocess.cloth.SerializeData.colliderCollisionConstraint.ColliderLength <= 0)
			{
				return;
			}
			List<ColliderComponent> colliderList = cprocess.cloth.SerializeData.colliderCollisionConstraint.colliderList;
			int activeCount = 0;
			colliderList.ForEach((ColliderComponent x) =>
			{
				if ((bool)x)
				{
					activeCount += ((x.symmetryMode == ColliderSymmetryMode.None) ? 1 : 2);
				}
			});
			int teamId = cprocess.TeamId;
			ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
			teamDataRef.colliderChunk = teamIdArray.AddRange(activeCount, (short)teamId);
			flagArray.AddRange(activeCount, default);
			centerArray.AddRange(activeCount);
			sizeArray.AddRange(activeCount);
			framePositions.AddRange(activeCount);
			frameRotations.AddRange(activeCount);
			frameScales.AddRange(activeCount);
			nowPositions.AddRange(activeCount);
			nowRotations.AddRange(activeCount);
			oldFramePositions.AddRange(activeCount);
			oldFrameRotations.AddRange(activeCount);
			oldPositions.AddRange(activeCount);
			oldRotations.AddRange(activeCount);
			workDataArray.AddRange(activeCount);
			mainColliderIndices.AddRange(activeCount);
			teamDataRef.colliderTransformChunk = MagicaManager.Bone.AddTransform(activeCount, teamId);
			teamDataRef.colliderCount = 0;
			for (int num = 0; num < colliderList.Count; num++)
			{
				ColliderComponent colliderComponent = colliderList[num];
				if ((bool)colliderComponent && !cprocess.colliderDict.ContainsKey(colliderComponent))
				{
					AddCollider(cprocess, colliderComponent);
				}
			}
		}

		public void Exit(ClothProcess cprocess)
		{
			if (!isValid)
			{
				return;
			}
			int teamId = cprocess.TeamId;
			foreach (ColliderComponent key in cprocess.colliderDict.Keys)
			{
				if ((bool)key && key.Exit(teamId))
				{
					colliderSet.Remove(key);
				}
			}
			cprocess.colliderDict.Clear();
			ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
			DataChunk colliderChunk = teamDataRef.colliderChunk;
			teamIdArray.RemoveAndFill(colliderChunk, 0);
			flagArray.RemoveAndFill(colliderChunk);
			centerArray.Remove(colliderChunk);
			sizeArray.Remove(colliderChunk);
			framePositions.Remove(colliderChunk);
			frameRotations.Remove(colliderChunk);
			frameScales.Remove(colliderChunk);
			nowPositions.Remove(colliderChunk);
			nowRotations.Remove(colliderChunk);
			oldFramePositions.Remove(colliderChunk);
			oldFrameRotations.Remove(colliderChunk);
			oldPositions.Remove(colliderChunk);
			oldRotations.Remove(colliderChunk);
			workDataArray.Remove(colliderChunk);
			mainColliderIndices.Remove(colliderChunk);
			teamDataRef.colliderChunk.Clear();
			teamDataRef.colliderCount = 0;
			MagicaManager.Bone.RemoveTransform(teamDataRef.colliderTransformChunk);
			teamDataRef.colliderTransformChunk.Clear();
		}

		internal void UpdateColliders(ClothProcess cprocess)
		{
			if (!isValid)
			{
				return;
			}
			List<ColliderComponent> colliderList = cprocess.cloth.SerializeData.colliderCollisionConstraint.colliderList;
			foreach (ColliderComponent item in cprocess.colliderDict.Keys.ToList())
			{
				if ((bool)item && !colliderList.Contains(item))
				{
					RemoveCollider(item, cprocess.TeamId);
				}
			}
			foreach (ColliderComponent item2 in colliderList)
			{
				if ((bool)item2 && !cprocess.colliderDict.ContainsKey(item2))
				{
					AddCollider(cprocess, item2);
				}
			}
		}

		private void AddCollider(ClothProcess cprocess, ColliderComponent col)
		{
			if (isValid && !(col == null) && !cprocess.colliderDict.ContainsKey(col))
			{
				ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(cprocess.TeamId);
				AddColliderInternal(ref teamDataRef, cprocess, col, isSymmetry: false);
				colliderSet.Add(col);
				col.SetActiveSymmetryMode(firstOnly: true);
				AddColliderInternal(ref teamDataRef, cprocess, col, isSymmetry: true);
				col.Register(cprocess.TeamId);
			}
		}

		private void AddColliderInternal(ref TeamManager.TeamData tdata, ClothProcess cprocess, ColliderComponent col, bool isSymmetry)
		{
			if (isSymmetry && (col.ActiveSymmetryMode == ColliderSymmetryMode.None || col.ActiveSymmetryTarget == null))
			{
				return;
			}
			int teamId = cprocess.TeamId;
			if (!tdata.colliderChunk.IsValid)
			{
				int num = 8;
				tdata.colliderChunk = teamIdArray.AddRange(num, (short)cprocess.TeamId);
				flagArray.AddRange(num, default);
				centerArray.AddRange(num);
				sizeArray.AddRange(num);
				framePositions.AddRange(num);
				frameRotations.AddRange(num);
				frameScales.AddRange(num);
				nowPositions.AddRange(num);
				nowRotations.AddRange(num);
				oldFramePositions.AddRange(num);
				oldFrameRotations.AddRange(num);
				oldPositions.AddRange(num);
				oldRotations.AddRange(num);
				workDataArray.AddRange(num);
				mainColliderIndices.AddRange(num);
				tdata.colliderTransformChunk = MagicaManager.Bone.AddTransform(num, cprocess.TeamId);
				tdata.colliderCount = 0;
			}
			else if (tdata.UseColliderCount == tdata.colliderChunk.dataLength)
			{
				int num2 = tdata.colliderChunk.dataLength + 8;
				DataChunk colliderChunk = tdata.colliderChunk;
				tdata.colliderChunk = teamIdArray.Expand(colliderChunk, num2);
				flagArray.ExpandAndFill(colliderChunk, num2);
				centerArray.Expand(colliderChunk, num2);
				sizeArray.Expand(colliderChunk, num2);
				framePositions.Expand(colliderChunk, num2);
				frameRotations.Expand(colliderChunk, num2);
				frameScales.Expand(colliderChunk, num2);
				nowPositions.Expand(colliderChunk, num2);
				nowRotations.Expand(colliderChunk, num2);
				oldFramePositions.Expand(colliderChunk, num2);
				oldFrameRotations.Expand(colliderChunk, num2);
				oldPositions.Expand(colliderChunk, num2);
				oldRotations.Expand(colliderChunk, num2);
				workDataArray.Expand(colliderChunk, num2);
				mainColliderIndices.Expand(colliderChunk, num2);
				DataChunk colliderTransformChunk = tdata.colliderTransformChunk;
				tdata.colliderTransformChunk = MagicaManager.Bone.Expand(colliderTransformChunk, num2);
			}
			int useColliderCount = tdata.UseColliderCount;
			int index = tdata.colliderChunk.startIndex + useColliderCount;
			int index2 = tdata.colliderTransformChunk.startIndex + useColliderCount;
			ExBitFlag16 exBitFlag = DataUtility.SetColliderType(default, col.GetColliderType());
			exBitFlag.SetFlag(256, sw: true);
			exBitFlag.SetFlag(512, col.isActiveAndEnabled);
			exBitFlag.SetFlag(1024, sw: true);
			exBitFlag.SetFlag(2048, col.IsReverseDirection());
			Transform transform = col.transform;
			float3 zero = float3.zero;
			quaternion identity = quaternion.identity;
			float3 value = 1;
			float3 value2 = col.center;
			Transform t = transform;
			if (isSymmetry)
			{
				SymmetryType stype;
				switch (col.ActiveSymmetryMode)
				{
				case ColliderSymmetryMode.X_Symmetry:
					stype = SymmetryType.X_Symmetry;
					break;
				case ColliderSymmetryMode.Y_Symmetry:
					stype = SymmetryType.Y_Symmetry;
					break;
				case ColliderSymmetryMode.Z_Symmetry:
					stype = SymmetryType.Z_Symmetry;
					break;
				case ColliderSymmetryMode.XYZ_Symmetry:
					stype = SymmetryType.XYZ_Symmetry;
					break;
				default:
					Develop.LogError((object)"Unknown active symmetry mode.");
					return;
				}
				exBitFlag = DataUtility.SetSymmetryType(exBitFlag, stype);
				float num3 = 1f;
				if (col is MagicaCapsuleCollider)
				{
					MagicaCapsuleCollider magicaCapsuleCollider = col as MagicaCapsuleCollider;
					if (col.ActiveSymmetryMode == ColliderSymmetryMode.X_Symmetry && magicaCapsuleCollider.direction == MagicaCapsuleCollider.Direction.X)
					{
						num3 = -1f;
					}
					else if (col.ActiveSymmetryMode == ColliderSymmetryMode.Y_Symmetry && magicaCapsuleCollider.direction == MagicaCapsuleCollider.Direction.Y)
					{
						num3 = -1f;
					}
					else if (col.ActiveSymmetryMode == ColliderSymmetryMode.Z_Symmetry && magicaCapsuleCollider.direction == MagicaCapsuleCollider.Direction.Z)
					{
						num3 = -1f;
					}
					else if (col.ActiveSymmetryMode == ColliderSymmetryMode.XYZ_Symmetry)
					{
						num3 = -1f;
					}
				}
				else if (col is MagicaPlaneCollider)
				{
					switch (col.ActiveSymmetryMode)
					{
					case ColliderSymmetryMode.Y_Symmetry:
					case ColliderSymmetryMode.XYZ_Symmetry:
						num3 = -1f;
						break;
					}
				}
				exBitFlag.SetFlag(4096, sw: true);
				exBitFlag.SetFlag(8192, num3 < 0f);
				t = col.ActiveSymmetryTarget;
			}
			teamIdArray[index] = (short)teamId;
			flagArray[index] = exBitFlag;
			centerArray[index] = value2;
			sizeArray[index] = math.max(col.GetSize(), 0.0001f);
			framePositions[index] = zero;
			frameRotations[index] = identity;
			frameScales[index] = value;
			nowPositions[index] = zero;
			nowRotations[index] = identity;
			oldFramePositions[index] = zero;
			oldFrameRotations[index] = identity;
			oldPositions[index] = zero;
			oldRotations[index] = identity;
			mainColliderIndices[index] = 0;
			if (cprocess.colliderDict.ContainsKey(col))
			{
				int2 value3 = cprocess.colliderDict[col];
				if (isSymmetry)
				{
					value3.y = useColliderCount;
					mainColliderIndices[index] = value3.x;
				}
				else
				{
					value3.x = useColliderCount;
				}
				cprocess.colliderDict[col] = value3;
			}
			else
			{
				cprocess.colliderDict.Add(col, new int2(useColliderCount, 0));
			}
			bool sw = cprocess.IsEnable && exBitFlag.IsSet(512);
			ExBitFlag8 flag = new ExBitFlag8(1);
			flag.SetFlag(16, sw);
			MagicaManager.Bone.SetTransform(t, flag, index2, teamId);
			tdata.colliderCount++;
		}

		internal void RemoveCollider(ColliderComponent col, int teamId)
		{
			if (isValid && !(col == null) && teamId != 0)
			{
				RemoveColliderInternal(col, teamId, isSymmetry: true);
				RemoveColliderInternal(col, teamId, isSymmetry: false);
				if (col.Exit(teamId))
				{
					colliderSet.Remove(col);
				}
			}
		}

		private void RemoveColliderInternal(ColliderComponent col, int teamId, bool isSymmetry)
		{
			if (!isValid || col == null || teamId == 0)
			{
				return;
			}
			ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
			int colliderCount = teamDataRef.colliderCount;
			if (colliderCount == 0)
			{
				return;
			}
			ClothProcess clothProcess = MagicaManager.Team.GetClothProcess(teamId);
			if (clothProcess == null || !clothProcess.colliderDict.ContainsKey(col))
			{
				return;
			}
			int2 value = clothProcess.colliderDict[col];
			int num = value.x;
			if (isSymmetry)
			{
				if (value.y == 0)
				{
					return;
				}
				num = value.y;
			}
			int num2 = teamDataRef.colliderChunk.startIndex + num;
			int num3 = teamDataRef.colliderTransformChunk.startIndex + num;
			int num4 = colliderCount - 1;
			int num5 = teamDataRef.colliderChunk.startIndex + num4;
			int num6 = teamDataRef.colliderTransformChunk.startIndex + num4;
			if (num2 < num5)
			{
				flagArray[num2] = flagArray[num5];
				teamIdArray[num2] = teamIdArray[num5];
				centerArray[num2] = centerArray[num5];
				sizeArray[num2] = sizeArray[num5];
				framePositions[num2] = framePositions[num5];
				frameRotations[num2] = frameRotations[num5];
				frameScales[num2] = frameScales[num5];
				nowPositions[num2] = nowPositions[num5];
				nowRotations[num2] = nowRotations[num5];
				oldFramePositions[num2] = oldFramePositions[num5];
				oldFrameRotations[num2] = oldFrameRotations[num5];
				oldPositions[num2] = oldPositions[num5];
				oldRotations[num2] = oldRotations[num5];
				mainColliderIndices[num2] = mainColliderIndices[num5];
				flagArray[num5] = default;
				teamIdArray[num5] = 0;
				MagicaManager.Bone.CopyTransform(num6, num3);
				MagicaManager.Bone.SetTransform(null, default, num6, 0);
				foreach (ColliderComponent item in clothProcess.colliderDict.Keys.ToList())
				{
					int2 value2 = clothProcess.colliderDict[item];
					if (value2.x == num4)
					{
						value2.x = num;
						clothProcess.colliderDict[item] = value2;
						break;
					}
					if (value2.y == num4)
					{
						value2.y = num;
						clothProcess.colliderDict[item] = value2;
						break;
					}
				}
			}
			else
			{
				flagArray[num2] = default;
				teamIdArray[num2] = 0;
				MagicaManager.Bone.SetTransform(null, default, num3, 0);
			}
			if (isSymmetry)
			{
				value.y = 0;
			}
			else
			{
				value.x = 0;
			}
			clothProcess.colliderDict[col] = value;
			if (value.x == 0 && value.y == 0 && !isSymmetry)
			{
				clothProcess.colliderDict.Remove(col);
			}
			teamDataRef.colliderCount--;
		}

		internal void EnableCollider(ColliderComponent col, int teamId, bool sw)
		{
			if (!IsValid())
			{
				return;
			}
			ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
			if (!teamDataRef.IsValid)
			{
				return;
			}
			ClothProcess clothProcess = MagicaManager.Team.GetClothProcess(teamId);
			if (!clothProcess.colliderDict.ContainsKey(col))
			{
				return;
			}
			int2 int5 = clothProcess.colliderDict[col];
			for (int i = 0; i < 2; i++)
			{
				int num = int5[i];
				if (i != 1 || num != 0)
				{
					int index = teamDataRef.colliderChunk.startIndex + num;
					ExBitFlag16 value = flagArray[index];
					value.SetFlag(512, sw);
					value.SetFlag(1024, sw: true);
					flagArray[index] = value;
					int index2 = teamDataRef.colliderTransformChunk.startIndex + num;
					bool sw2 = clothProcess.IsEnable && value.IsSet(512);
					MagicaManager.Bone.EnableTransform(index2, sw2);
				}
			}
		}

		internal void EnableTeamCollider(int teamId)
		{
			if (!IsValid())
			{
				return;
			}
			ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
			if (teamDataRef.IsValid && teamDataRef.UseColliderCount != 0)
			{
				bool isEnable = teamDataRef.IsEnable;
				DataChunk colliderTransformChunk = teamDataRef.colliderTransformChunk;
				for (int i = 0; i < colliderTransformChunk.dataLength; i++)
				{
					int index = teamDataRef.colliderChunk.startIndex + i;
					int index2 = colliderTransformChunk.startIndex + i;
					ExBitFlag16 value = flagArray[index];
					value.SetFlag(1024, sw: true);
					flagArray[index] = value;
					bool sw = isEnable && value.IsSet(512);
					MagicaManager.Bone.EnableTransform(index2, sw);
				}
			}
		}

		internal void UpdateParameters(ColliderComponent col, int teamId, bool changeSymmetry)
		{
			if (!IsValid())
			{
				return;
			}
			ref TeamManager.TeamData teamDataRef = ref MagicaManager.Team.GetTeamDataRef(teamId);
			if (!teamDataRef.IsValid)
			{
				return;
			}
			ClothProcess clothProcess = MagicaManager.Team.GetClothProcess(teamId);
			if (!clothProcess.colliderDict.ContainsKey(col))
			{
				return;
			}
			int2 int5 = clothProcess.colliderDict[col];
			int x = int5.x;
			int index = teamDataRef.colliderChunk.startIndex + x;
			ExBitFlag16 flag = flagArray[index];
			flag = DataUtility.SetColliderType(flag, col.GetColliderType());
			flag.SetFlag(2048, col.IsReverseDirection());
			flagArray[index] = flag;
			centerArray[index] = col.center;
			sizeArray[index] = math.max(col.GetSize(), 0.0001f);
			if (col.ActiveSymmetryMode != ColliderSymmetryMode.None && col.ActiveSymmetryTarget != null)
			{
				if (changeSymmetry)
				{
					RemoveColliderInternal(col, teamId, isSymmetry: true);
					AddColliderInternal(ref teamDataRef, clothProcess, col, isSymmetry: true);
				}
				else if (int5.y > 0)
				{
					x = int5.y;
					index = teamDataRef.colliderChunk.startIndex + x;
					flag = flagArray[index];
					flag = DataUtility.SetColliderType(flag, col.GetColliderType());
					flag.SetFlag(2048, col.IsReverseDirection());
					flagArray[index] = flag;
					centerArray[index] = col.center;
					sizeArray[index] = math.max(col.GetSize(), 0.0001f);
				}
			}
			else
			{
				RemoveColliderInternal(col, teamId, isSymmetry: true);
			}
		}

		internal static void SimulationPreUpdate(DataChunk chunk, ref TeamManager.TeamData tdata, ref InertiaConstraint.CenterData cdata, ref NativeArray<ExBitFlag16> flagArray, ref NativeArray<float3> centerArray, ref NativeArray<float3> framePositions, ref NativeArray<quaternion> frameRotations, ref NativeArray<float3> frameScales, ref NativeArray<float3> oldFramePositions, ref NativeArray<quaternion> oldFrameRotations, ref NativeArray<float3> nowPositions, ref NativeArray<quaternion> nowRotations, ref NativeArray<float3> oldPositions, ref NativeArray<quaternion> oldRotations, ref NativeArray<int> mainColliderIndices, ref NativeArray<float3> transformPositionArray, ref NativeArray<quaternion> transformRotationArray, ref NativeArray<float3> transformScaleArray, ref NativeArray<float3> transformLocalPositionArray, ref NativeArray<quaternion> transformLocalRotationArray, ref NativeArray<float3> transformLocalScaleArray)
		{
			int num = tdata.colliderChunk.startIndex + chunk.startIndex;
			int num2 = 0;
			while (num2 < chunk.dataLength)
			{
				ExBitFlag16 flag = flagArray[num];
				if (flag.IsSet(256) && flag.IsSet(512))
				{
					float3 float5 = centerArray[num];
					int num3 = num - tdata.colliderChunk.startIndex;
					int index = tdata.colliderTransformChunk.startIndex + num3;
					float3 value;
					quaternion quaternion2;
					float3 float10;
					if (flag.IsSet(4096))
					{
						int num4 = mainColliderIndices[num];
						int index2 = tdata.colliderTransformChunk.startIndex + num4;
						float3 pos = transformLocalPositionArray[index2];
						float3 float6 = MathUtility.ToEuler(transformLocalRotationArray[index2]);
						float3 float7 = transformLocalScaleArray[index2];
						switch (DataUtility.GetSymmetryType(in flag))
						{
						case SymmetryType.X_Symmetry:
							pos.x = 0f - pos.x;
							float5.x = 0f - float5.x;
							float6.y = 0f - float6.y;
							float6.z = 0f - float6.z;
							break;
						case SymmetryType.Y_Symmetry:
							pos.y = 0f - pos.y;
							float5.y = 0f - float5.y;
							float6.x = 0f - float6.x;
							float6.z = 0f - float6.z;
							break;
						case SymmetryType.Z_Symmetry:
							pos.z = 0f - pos.z;
							float5.z = 0f - float5.z;
							float6.x = 0f - float6.x;
							float6.y = 0f - float6.y;
							break;
						case SymmetryType.XYZ_Symmetry:
							pos = -pos;
							float5 = -float5;
							break;
						}
						float3 wpos = transformPositionArray[index];
						quaternion wrot = transformRotationArray[index];
						float3 wscl = transformScaleArray[index];
						float3 float8 = math.sign(wscl);
						float3 float9 = 1;
						if (wscl.x < 0f || wscl.y < 0f || wscl.z < 0f)
						{
							float9 = float8 * -1f;
						}
						value = MathUtility.TransformPoint(in pos, in wpos, in wrot, in wscl);
						quaternion2 = math.mul(wrot, quaternion.Euler(math.radians(float6 * float9)));
						float10 = wscl * float7;
						value += math.mul(quaternion2, float5 * float8) * float10 * float8;
					}
					else
					{
						value = transformPositionArray[index];
						quaternion2 = transformRotationArray[index];
						float10 = transformScaleArray[index];
						float3 float11 = math.sign(float10);
						value += math.mul(quaternion2, float5 * float11) * float10 * float11;
					}
					framePositions[num] = value;
					frameRotations[num] = quaternion2;
					frameScales[num] = float10;
					if (tdata.IsReset || flag.IsSet(1024))
					{
						oldFramePositions[num] = value;
						oldFrameRotations[num] = quaternion2;
						nowPositions[num] = value;
						nowRotations[num] = quaternion2;
						oldPositions[num] = value;
						oldRotations[num] = quaternion2;
						flag.SetFlag(1024, sw: false);
						flagArray[num] = flag;
					}
					else if (tdata.IsInertiaShift || tdata.IsNegativeScaleTeleport)
					{
						float3 pos2 = oldFramePositions[num];
						quaternion rot = oldFrameRotations[num];
						float3 pos3 = nowPositions[num];
						quaternion rot2 = nowRotations[num];
						float3 pos4 = oldPositions[num];
						quaternion rot3 = oldRotations[num];
						if (tdata.IsNegativeScaleTeleport)
						{
							float4x4 m = cdata.negativeScaleMatrix;
							pos2 = MathUtility.TransformPoint(in pos2, in m);
							rot = MathUtility.TransformRotation(in rot, in m, in tdata.negativeScaleChange);
							pos3 = MathUtility.TransformPoint(in pos3, in m);
							rot2 = MathUtility.TransformRotation(in rot2, in m, in tdata.negativeScaleChange);
							pos4 = MathUtility.TransformPoint(in pos4, in m);
							rot3 = MathUtility.TransformRotation(in rot3, in m, in tdata.negativeScaleChange);
						}
						if (tdata.IsInertiaShift)
						{
							float3 oldPivotPosition = cdata.oldComponentWorldPosition;
							pos2 = MathUtility.ShiftPosition(in pos2, in oldPivotPosition, in cdata.frameComponentShiftVector, in cdata.frameComponentShiftRotation);
							rot = math.mul(cdata.frameComponentShiftRotation, rot);
							pos3 = MathUtility.ShiftPosition(in pos3, in oldPivotPosition, in cdata.frameComponentShiftVector, in cdata.frameComponentShiftRotation);
							rot2 = math.mul(cdata.frameComponentShiftRotation, rot2);
							pos4 = MathUtility.ShiftPosition(in pos4, in oldPivotPosition, in cdata.frameComponentShiftVector, in cdata.frameComponentShiftRotation);
							rot3 = math.mul(cdata.frameComponentShiftRotation, rot3);
						}
						oldFramePositions[num] = pos2;
						oldFrameRotations[num] = rot;
						nowPositions[num] = pos3;
						nowRotations[num] = rot2;
						oldPositions[num] = pos4;
						oldRotations[num] = rot3;
					}
				}
				num2++;
				num++;
			}
		}

		internal static void SimulationStartStep(ref TeamManager.TeamData tdata, ref InertiaConstraint.CenterData cdata, ref NativeArray<ExBitFlag16> flagArray, ref NativeArray<float3> sizeArray, ref NativeArray<float3> framePositions, ref NativeArray<quaternion> frameRotations, ref NativeArray<float3> frameScales, ref NativeArray<float3> oldFramePositions, ref NativeArray<quaternion> oldFrameRotations, ref NativeArray<float3> nowPositions, ref NativeArray<quaternion> nowRotations, ref NativeArray<float3> oldPositions, ref NativeArray<quaternion> oldRotations, ref NativeArray<WorkData> workDataArray)
		{
			int num = tdata.colliderChunk.startIndex;
			int num2 = 0;
			while (num2 < tdata.colliderChunk.dataLength)
			{
				ExBitFlag16 flag = flagArray[num];
				if (flag.IsSet(256) && flag.IsSet(512))
				{
					float3 pos = math.lerp(oldFramePositions[num], framePositions[num], tdata.frameInterpolation);
					quaternion q = math.slerp(oldFrameRotations[num], frameRotations[num], tdata.frameInterpolation);
					q = math.normalize(q);
					nowPositions[num] = pos;
					nowRotations[num] = q;
					float3 x = oldPositions[num];
					quaternion q2 = oldRotations[num];
					x = math.lerp(x, pos, cdata.stepMoveInertiaRatio);
					q2 = math.slerp(q2, q, cdata.stepRotationInertiaRatio);
					oldPositions[num] = x;
					oldRotations[num] = math.normalize(q2);
					ColliderType colliderType = DataUtility.GetColliderType(in flag);
					WorkData work = default;
					float3 size = sizeArray[num];
					float3 scale = frameScales[num];
					work.inverseOldRot = math.inverse(q2);
					work.rot = q;
					switch (colliderType)
					{
					case ColliderType.Sphere:
					{
						float num7 = size.x * math.abs(scale.x);
						work.radius = num7;
						AABB aabb2 = new AABB(math.min(x, pos), math.max(x, pos));
						aabb2.Expand(num7);
						work.aabb = aabb2;
						work.oldPos.c0 = x;
						work.nextPos.c0 = pos;
						break;
					}
					case ColliderType.CapsuleX_Center:
					case ColliderType.CapsuleY_Center:
					case ColliderType.CapsuleZ_Center:
					case ColliderType.CapsuleX_Start:
					case ColliderType.CapsuleY_Start:
					case ColliderType.CapsuleZ_Start:
					{
						bool num3 = (int)colliderType >= 2 && (int)colliderType <= 4;
						float3 float6;
						switch (colliderType)
						{
						default:
							float6 = math.forward();
							break;
						case ColliderType.CapsuleY_Center:
						case ColliderType.CapsuleY_Start:
							float6 = math.up();
							break;
						case ColliderType.CapsuleX_Center:
						case ColliderType.CapsuleX_Start:
							float6 = math.right();
							break;
						}
						float3 float7 = float6;
						float x2 = math.dot(scale, float7);
						float7 *= math.sign(x2);
						float num4 = math.abs(x2);
						if (flag.IsSet(2048))
						{
							float7 = -float7;
						}
						if (flag.IsSet(4096) && flag.IsSet(8192))
						{
							float7 = -float7;
						}
						size *= num4;
						float x3 = size.x;
						float y = size.y;
						float z = size.z;
						float num5 = (num3 ? (z * 0.5f) : 0f);
						float num6 = (num3 ? (z * 0.5f) : (z - x3));
						num5 = math.max(num5 - x3, 0f);
						num6 = math.max(num6 - y, 0f);
						float3 float8 = x + math.mul(q2, float7 * num5);
						float3 float9 = x - math.mul(q2, float7 * num6);
						float3 float10 = pos + math.mul(q, float7 * num5);
						float3 float11 = pos - math.mul(q, float7 * num6);
						AABB aabb = new AABB(math.min(float8, float10) - x3, math.max(float8, float10) + x3);
						aabb.Encapsulate(new AABB(math.min(float9, float11) - y, math.max(float9, float11) + y));
						work.aabb = aabb;
						work.radius = new float2(x3, y);
						work.oldPos = new float3x2(float8, float9);
						work.nextPos = new float3x2(float10, float11);
						break;
					}
					default:
						switch (colliderType)
						{
						case ColliderType.Plane:
						{
							float3 float5 = math.up();
							float5 *= math.sign(scale.y);
							if (flag.IsSet(4096) && flag.IsSet(8192))
							{
								float5 = -float5;
							}
							float3 c = math.mul(q, float5);
							work.oldPos.c0 = c;
							work.nextPos.c0 = pos;
							break;
						}
						case ColliderType.Box:
							BoxColliderCollision.SetupWorkData(ref work, in size, in scale, in x, in q2, in pos, in q);
							break;
						}
						break;
					}
					workDataArray[num] = work;
				}
				num2++;
				num++;
			}
		}

		internal static void SimulationEndStep(DataChunk chunk, ref TeamManager.TeamData tdata, ref NativeArray<float3> nowPositions, ref NativeArray<quaternion> nowRotations, ref NativeArray<float3> oldPositions, ref NativeArray<quaternion> oldRotations)
		{
			int num = tdata.colliderChunk.startIndex + chunk.startIndex;
			int num2 = 0;
			while (num2 < chunk.dataLength)
			{
				oldPositions[num] = nowPositions[num];
				oldRotations[num] = nowRotations[num];
				num2++;
				num++;
			}
		}

		internal static void SimulationPostUpdate(ref TeamManager.TeamData tdata, ref NativeArray<float3> framePositions, ref NativeArray<quaternion> frameRotations, ref NativeArray<float3> oldFramePositions, ref NativeArray<quaternion> oldFrameRotations)
		{
			if (tdata.colliderCount != 0 && tdata.IsRunning)
			{
				int num = tdata.colliderChunk.startIndex;
				int num2 = 0;
				while (num2 < tdata.colliderChunk.dataLength)
				{
					oldFramePositions[num] = framePositions[num];
					oldFrameRotations[num] = frameRotations[num];
					num2++;
					num++;
				}
			}
		}

		public void InformationLog(StringBuilder allsb)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("========== Collider Manager ==========");
			if (!IsValid())
			{
				stringBuilder.AppendLine("Collider Manager. Invalid.");
			}
			else
			{
				int num = teamIdArray?.Count ?? 0;
				stringBuilder.AppendLine($"Use:{num}");
				stringBuilder.AppendLine("  -flagArray:" + flagArray.ToSummary());
				stringBuilder.AppendLine("  -centerArray:" + centerArray.ToSummary());
				stringBuilder.AppendLine("  -sizeArray:" + sizeArray.ToSummary());
				stringBuilder.AppendLine("  -framePositions:" + framePositions.ToSummary());
				stringBuilder.AppendLine("  -frameRotations:" + frameRotations.ToSummary());
				stringBuilder.AppendLine("  -frameScales:" + frameScales.ToSummary());
				stringBuilder.AppendLine("  -oldFramePositions:" + oldFramePositions.ToSummary());
				stringBuilder.AppendLine("  -oldFrameRotations:" + oldFrameRotations.ToSummary());
				stringBuilder.AppendLine("  -nowPositions:" + nowPositions.ToSummary());
				stringBuilder.AppendLine("  -nowRotations:" + nowRotations.ToSummary());
				stringBuilder.AppendLine("  -oldPositions:" + oldPositions.ToSummary());
				stringBuilder.AppendLine("  -oldRotations:" + oldRotations.ToSummary());
				stringBuilder.AppendLine("  -mainColliderIndices:" + mainColliderIndices.ToSummary());
				stringBuilder.AppendLine("[Colliders]");
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					ExBitFlag16 flag = flagArray[i];
					if (flag.IsSet(256))
					{
						num2++;
						ColliderType colliderType = DataUtility.GetColliderType(in flag);
						string text = (flag.IsSet(4096) ? "Symmetry" : "");
						stringBuilder.AppendLine($"  [{i}] tid:{teamIdArray[i]}, flag:0x{flag.Value:X}, type:{colliderType}, size:{sizeArray[i]}, cen:{centerArray[i]}, {text}");
					}
				}
				stringBuilder.AppendLine($"  ActiveCount:{num2}");
				stringBuilder.AppendLine($"[Collider Components:{colliderSet.Count}]");
				foreach (ColliderComponent item in colliderSet)
				{
					if ((bool)item)
					{
						stringBuilder.Append($"({item.UseTeamCount})  {item.name}");
						if (item.ActiveSymmetryMode != ColliderSymmetryMode.None)
						{
							stringBuilder.Append($"  Symmetry:{item.ActiveSymmetryMode}");
						}
						stringBuilder.AppendLine();
					}
					else
					{
						stringBuilder.AppendLine("  (null!)");
					}
				}
			}
			stringBuilder.AppendLine();
			UnityEngine.Debug.Log(stringBuilder.ToString());
			allsb.Append(stringBuilder);
		}
	}
}
