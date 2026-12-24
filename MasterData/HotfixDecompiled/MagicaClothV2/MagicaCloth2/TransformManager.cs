namespace MagicaCloth2
{
	public class TransformManager : IManager, IDisposable, IValid
	{
		[BurstCompile]
		private struct EnableTransformJob : IJob
		{
			public DataChunk chunk;

			public bool sw;

			public NativeArray<ExBitFlag8> flagList;

			public void Execute()
			{
				for (int i = 0; i < chunk.dataLength; i++)
				{
					int index = chunk.startIndex + i;
					ExBitFlag8 value = flagList[index];
					if (value.Value != 0)
					{
						value.SetFlag(16, sw);
						flagList[index] = value;
					}
				}
			}
		}

		[BurstCompile]
		private struct RestoreTransformJob : IJobParallelForTransform
		{
			[NativeDisableParallelForRestriction]
			public NativeReference<bool> existFixedTeam;

			[Unity.Collections.ReadOnly]
			public NativeArray<ExBitFlag8> flagList;

			[Unity.Collections.ReadOnly]
			public NativeArray<float3> localPositionArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<quaternion> localRotationArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<short> teamIdArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<TeamManager.TeamData> teamDataArray;

			public void Execute(int index, TransformAccess transform)
			{
				if (!transform.isValid)
				{
					return;
				}
				ExBitFlag8 exBitFlag = flagList[index];
				if (!exBitFlag.IsSet(8))
				{
					return;
				}
				int index2 = teamIdArray[index];
				TeamManager.TeamData teamData = teamDataArray[index2];
				if ((exBitFlag.IsSet(16) || teamData.flag.IsSet(20)) && (!teamData.IsCameraCullingInvisible || !teamData.IsCameraCullingKeep) && !teamData.IsDistanceCullingInvisible)
				{
					transform.localPosition = localPositionArray[index];
					transform.localRotation = localRotationArray[index];
					if (teamData.IsFixedUpdate)
					{
						existFixedTeam.Value = true;
					}
				}
			}
		}

		[BurstCompile]
		private struct RestoreBaseTransformJob : IJobParallelForTransform
		{
			[Unity.Collections.ReadOnly]
			public NativeArray<ExBitFlag8> flagList;

			[Unity.Collections.ReadOnly]
			public NativeArray<float3> baseLocalPositionArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<quaternion> baseLocalRotationArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<short> teamIdArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<TeamManager.TeamData> teamDataArray;

			public void Execute(int index, TransformAccess transform)
			{
				if (!transform.isValid)
				{
					return;
				}
				ExBitFlag8 exBitFlag = flagList[index];
				if (exBitFlag.IsSet(8))
				{
					int index2 = teamIdArray[index];
					TeamManager.TeamData teamData = teamDataArray[index2];
					if (teamData.IsFixedUpdate && (exBitFlag.IsSet(16) || teamData.flag.IsSet(20)) && (!teamData.IsCameraCullingInvisible || !teamData.IsCameraCullingKeep) && !teamData.IsDistanceCullingInvisible)
					{
						transform.localPosition = baseLocalPositionArray[index];
						transform.localRotation = baseLocalRotationArray[index];
					}
				}
			}
		}

		[BurstCompile]
		private struct ReadTransformJob : IJobParallelForTransform
		{
			public int fixedUpdateCount;

			[Unity.Collections.ReadOnly]
			public NativeArray<ExBitFlag8> flagList;

			[WriteOnly]
			public NativeArray<float3> positionArray;

			[WriteOnly]
			public NativeArray<quaternion> rotationArray;

			[WriteOnly]
			public NativeArray<float3> scaleList;

			[WriteOnly]
			public NativeArray<float3> localPositionArray;

			[WriteOnly]
			public NativeArray<quaternion> localRotationArray;

			[WriteOnly]
			public NativeArray<float3> localScaleArray;

			[WriteOnly]
			public NativeArray<float4x4> localToWorldMatrixArray;

			[WriteOnly]
			public NativeArray<float3> baseLocalPositionArray;

			[WriteOnly]
			public NativeArray<quaternion> baseLocalRotationArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<short> teamIdArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<TeamManager.TeamData> teamDataArray;

			public void Execute(int index, TransformAccess transform)
			{
				if (!transform.isValid)
				{
					return;
				}
				ExBitFlag8 exBitFlag = flagList[index];
				if (!exBitFlag.IsSet(16) || !exBitFlag.IsSet(1))
				{
					return;
				}
				int index2 = teamIdArray[index];
				TeamManager.TeamData teamData = teamDataArray[index2];
				if (!teamData.IsCullingInvisible)
				{
					Vector3 position = transform.position;
					Quaternion rotation = transform.rotation;
					float4x4 float4x5 = transform.localToWorldMatrix;
					positionArray[index] = position;
					rotationArray[index] = rotation;
					localPositionArray[index] = transform.localPosition;
					localRotationArray[index] = transform.localRotation;
					localScaleArray[index] = transform.localScale;
					float4x4 float4x6 = math.mul(new float4x4(math.inverse(rotation), float3.zero), float4x5);
					float3 value = new float3(float4x6.c0.x, float4x6.c1.y, float4x6.c2.z);
					scaleList[index] = value;
					localToWorldMatrixArray[index] = float4x5;
					if ((teamData.IsFixedUpdate && fixedUpdateCount > 0) || !teamData.IsFixedUpdate)
					{
						baseLocalPositionArray[index] = transform.localPosition;
						baseLocalRotationArray[index] = transform.localRotation;
					}
				}
			}
		}

		[BurstCompile]
		private struct WriteTransformJob : IJobParallelForTransform
		{
			[Unity.Collections.ReadOnly]
			public NativeArray<ExBitFlag8> flagList;

			[Unity.Collections.ReadOnly]
			public NativeArray<float3> worldPositions;

			[Unity.Collections.ReadOnly]
			public NativeArray<quaternion> worldRotations;

			[Unity.Collections.ReadOnly]
			public NativeArray<float3> localPositions;

			[Unity.Collections.ReadOnly]
			public NativeArray<quaternion> localRotations;

			[Unity.Collections.ReadOnly]
			public NativeArray<short> teamIdArray;

			[Unity.Collections.ReadOnly]
			public NativeArray<TeamManager.TeamData> teamDataArray;

			public void Execute(int index, TransformAccess transform)
			{
				if (!transform.isValid)
				{
					return;
				}
				ExBitFlag8 exBitFlag = flagList[index];
				if (!exBitFlag.IsSet(16))
				{
					return;
				}
				int index2 = teamIdArray[index];
				TeamManager.TeamData teamData = teamDataArray[index2];
				if (teamData.IsCullingInvisible || teamData.flag.IsSet(14))
				{
					return;
				}
				if (exBitFlag.IsSet(2))
				{
					transform.rotation = worldRotations[index];
					if (teamData.IsSpring)
					{
						transform.position = worldPositions[index];
					}
				}
				else if (exBitFlag.IsSet(4))
				{
					transform.localPosition = localPositions[index];
					transform.localRotation = localRotations[index];
				}
			}
		}

		[BurstCompile]
		private struct ReadComponentTransformJob : IJobParallelForTransform
		{
			[WriteOnly]
			public NativeArray<float3> positionArray;

			public void Execute(int index, TransformAccess transform)
			{
				if (transform.isValid)
				{
					positionArray[index] = transform.position;
				}
			}
		}

		internal const byte Flag_Read = 1;

		internal const byte Flag_WorldRotWrite = 2;

		internal const byte Flag_LocalPosRotWrite = 4;

		internal const byte Flag_Restore = 8;

		internal const byte Flag_Enable = 16;

		internal ExNativeArray<ExBitFlag8> flagArray;

		internal ExNativeArray<float3> initLocalPositionArray;

		internal ExNativeArray<quaternion> initLocalRotationArray;

		internal ExNativeArray<float3> baseLocalPositionArray;

		internal ExNativeArray<quaternion> baseLocalRotationArray;

		internal ExNativeArray<float3> positionArray;

		internal ExNativeArray<quaternion> rotationArray;

		internal ExNativeArray<float3> scaleArray;

		internal ExNativeArray<float3> localPositionArray;

		internal ExNativeArray<quaternion> localRotationArray;

		internal ExNativeArray<float3> localScaleArray;

		internal ExNativeArray<float4x4> localToWorldMatrixArray;

		internal ExNativeArray<short> teamIdArray;

		internal TransformAccessArray transformAccessArray;

		internal ExNativeArray<float3> componentPositionArray;

		internal TransformAccessArray componentTransformAccessArray;

		internal NativeReference<bool> existFixedTeam;

		private bool isValid;

		internal int Count => flagArray?.Count ?? 0;

		public void Dispose()
		{
			isValid = false;
			flagArray?.Dispose();
			initLocalPositionArray?.Dispose();
			initLocalRotationArray?.Dispose();
			baseLocalPositionArray?.Dispose();
			baseLocalRotationArray?.Dispose();
			positionArray?.Dispose();
			rotationArray?.Dispose();
			scaleArray?.Dispose();
			localPositionArray?.Dispose();
			localRotationArray?.Dispose();
			localScaleArray?.Dispose();
			localToWorldMatrixArray?.Dispose();
			teamIdArray?.Dispose();
			flagArray = null;
			initLocalPositionArray = null;
			initLocalRotationArray = null;
			baseLocalPositionArray = null;
			baseLocalRotationArray = null;
			positionArray = null;
			rotationArray = null;
			scaleArray = null;
			localPositionArray = null;
			localRotationArray = null;
			localScaleArray = null;
			localToWorldMatrixArray = null;
			teamIdArray = null;
			if (transformAccessArray.isCreated)
			{
				transformAccessArray.Dispose();
			}
			componentPositionArray?.Dispose();
			if (componentTransformAccessArray.isCreated)
			{
				componentTransformAccessArray.Dispose();
			}
			if (existFixedTeam.IsCreated)
			{
				existFixedTeam.Dispose();
			}
		}

		public void EnterdEditMode()
		{
			Dispose();
		}

		public void Initialize()
		{
			Dispose();
			flagArray = new ExNativeArray<ExBitFlag8>(256);
			initLocalPositionArray = new ExNativeArray<float3>(256);
			initLocalRotationArray = new ExNativeArray<quaternion>(256);
			baseLocalPositionArray = new ExNativeArray<float3>(256);
			baseLocalRotationArray = new ExNativeArray<quaternion>(256);
			positionArray = new ExNativeArray<float3>(256);
			rotationArray = new ExNativeArray<quaternion>(256);
			scaleArray = new ExNativeArray<float3>(256);
			localPositionArray = new ExNativeArray<float3>(256);
			localRotationArray = new ExNativeArray<quaternion>(256);
			localScaleArray = new ExNativeArray<float3>(256);
			localToWorldMatrixArray = new ExNativeArray<float4x4>(256);
			teamIdArray = new ExNativeArray<short>(256);
			transformAccessArray = new TransformAccessArray(256);
			componentPositionArray = new ExNativeArray<float3>(256);
			componentTransformAccessArray = new TransformAccessArray(256);
			existFixedTeam = new NativeReference<bool>(Allocator.Persistent);
			isValid = true;
		}

		public bool IsValid()
		{
			return isValid;
		}

		internal DataChunk AddTransform(VirtualMeshContainer cmesh, int teamId)
		{
			if (!isValid)
			{
				return default;
			}
			int transformCount = cmesh.GetTransformCount();
			DataChunk c = flagArray.AddRange(transformCount);
			initLocalPositionArray.AddRange(transformCount);
			initLocalRotationArray.AddRange(transformCount);
			baseLocalPositionArray.AddRange(transformCount);
			baseLocalRotationArray.AddRange(transformCount);
			positionArray.AddRange(transformCount);
			rotationArray.AddRange(transformCount);
			scaleArray.AddRange(transformCount);
			localPositionArray.AddRange(transformCount);
			localRotationArray.AddRange(transformCount);
			localScaleArray.AddRange(transformCount);
			localToWorldMatrixArray.AddRange(transformCount);
			teamIdArray.AddRange(transformCount, (short)teamId);
			CopySourceTransformData(cmesh.shareVirtualMesh.transformData, in c, teamId);
			int i = transformAccessArray.length;
			for (int startIndex = c.startIndex; i < startIndex; i++)
			{
				transformAccessArray.Add(null);
			}
			for (int j = 0; j < transformCount; j++)
			{
				Transform transformFromIndex = cmesh.GetTransformFromIndex(j);
				int num = c.startIndex + j;
				if (num < i)
				{
					transformAccessArray[num] = transformFromIndex;
				}
				else
				{
					transformAccessArray.Add(transformFromIndex);
				}
			}
			return c;
		}

		private static bool IsSameChunk(in DataChunk a, in DataChunk b)
		{
			if (a.startIndex == b.startIndex)
			{
				return a.dataLength == b.dataLength;
			}
			return false;
		}

		private void CopySourceTransformData(TransformData src, in DataChunk c, int teamId)
		{
			if (c.IsValid)
			{
				int dataLength = c.dataLength;
				int valueOrDefault = (src?.flagArray?.Count).GetValueOrDefault();
				int valueOrDefault2 = (src?.initLocalPositionArray?.Count).GetValueOrDefault();
				int valueOrDefault3 = (src?.initLocalRotationArray?.Count).GetValueOrDefault();
				int num = math.min(dataLength, math.min(valueOrDefault, math.min(valueOrDefault2, valueOrDefault3)));
				if (num > 0)
				{
					NativeArray<ExBitFlag8>.Copy(src.flagArray.GetNativeArray(), 0, flagArray.GetNativeArray(), c.startIndex, num);
					NativeArray<float3>.Copy(src.initLocalPositionArray.GetNativeArray(), 0, initLocalPositionArray.GetNativeArray(), c.startIndex, num);
					NativeArray<quaternion>.Copy(src.initLocalRotationArray.GetNativeArray(), 0, initLocalRotationArray.GetNativeArray(), c.startIndex, num);
					NativeArray<float3>.Copy(src.initLocalPositionArray.GetNativeArray(), 0, baseLocalPositionArray.GetNativeArray(), c.startIndex, num);
					NativeArray<quaternion>.Copy(src.initLocalRotationArray.GetNativeArray(), 0, baseLocalRotationArray.GetNativeArray(), c.startIndex, num);
				}
				if (num < dataLength)
				{
					UnityEngine.Debug.LogError($"[MagicaCloth2] TransformData count mismatch! teamId={teamId}, transformCount={dataLength}, " + $"flagCount={valueOrDefault}, initLocalPositionCount={valueOrDefault2}, initLocalRotationCount={valueOrDefault3}");
					DataChunk chunk = new DataChunk(c.startIndex + num, dataLength - num);
					flagArray.Fill(chunk);
					initLocalPositionArray.Fill(chunk, float3.zero);
					initLocalRotationArray.Fill(chunk, quaternion.identity);
					baseLocalPositionArray.Fill(chunk, float3.zero);
					baseLocalRotationArray.Fill(chunk, quaternion.identity);
				}
			}
		}

		internal DataChunk AddTransform(int count, int teamId, Transform defaultTransform = null)
		{
			if (!isValid)
			{
				return default;
			}
			DataChunk result = flagArray.AddRange(count);
			initLocalPositionArray.AddRange(count);
			initLocalRotationArray.AddRange(count);
			baseLocalPositionArray.AddRange(count);
			baseLocalRotationArray.AddRange(count);
			positionArray.AddRange(count);
			rotationArray.AddRange(count);
			scaleArray.AddRange(count);
			localPositionArray.AddRange(count);
			localRotationArray.AddRange(count);
			localScaleArray.AddRange(count);
			localToWorldMatrixArray.AddRange(count);
			teamIdArray.AddRange(count, (short)teamId);
			int i = transformAccessArray.length;
			for (int startIndex = result.startIndex; i < startIndex; i++)
			{
				transformAccessArray.Add(null);
			}
			for (int j = 0; j < count; j++)
			{
				int num = result.startIndex + j;
				if (num < i)
				{
					transformAccessArray[num] = defaultTransform;
				}
				else
				{
					transformAccessArray.Add(defaultTransform);
				}
			}
			return result;
		}

		internal DataChunk AddTransform(Transform t, ExBitFlag8 flag, int teamId)
		{
			if (!isValid)
			{
				return default;
			}
			DataChunk result = flagArray.Add(flag);
			initLocalPositionArray.Add(t.localPosition);
			initLocalRotationArray.Add(t.localRotation);
			baseLocalPositionArray.Add(t.localPosition);
			baseLocalRotationArray.Add(t.localRotation);
			positionArray.Add(t.position);
			rotationArray.Add(t.rotation);
			scaleArray.Add(t.lossyScale);
			localPositionArray.Add(t.localPosition);
			localRotationArray.Add(t.localRotation);
			localScaleArray.Add(t.localScale);
			localToWorldMatrixArray.Add(float4x4.identity);
			teamIdArray.Add((short)teamId);
			int length = transformAccessArray.length;
			int startIndex = result.startIndex;
			if (startIndex < length)
			{
				transformAccessArray[startIndex] = t;
				return result;
			}
			transformAccessArray.Add(t);
			return result;
		}

		internal void SetTransform(Transform t, ExBitFlag8 flag, int index, int teamId)
		{
			if (isValid)
			{
				if (t != null)
				{
					flagArray[index] = flag;
					initLocalPositionArray[index] = t.localPosition;
					initLocalRotationArray[index] = t.localRotation;
					baseLocalPositionArray[index] = t.localPosition;
					baseLocalRotationArray[index] = t.localRotation;
					positionArray[index] = t.position;
					rotationArray[index] = t.rotation;
					scaleArray[index] = t.lossyScale;
					localPositionArray[index] = t.localPosition;
					localRotationArray[index] = t.localRotation;
					localScaleArray[index] = t.localScale;
					teamIdArray[index] = (short)teamId;
					transformAccessArray[index] = t;
				}
				else
				{
					flagArray[index] = default;
					transformAccessArray[index] = null;
					teamIdArray[index] = 0;
				}
			}
		}

		internal void CopyTransform(int fromIndex, int toIndex)
		{
			if (isValid)
			{
				flagArray[toIndex] = flagArray[fromIndex];
				initLocalPositionArray[toIndex] = initLocalPositionArray[fromIndex];
				initLocalRotationArray[toIndex] = initLocalRotationArray[fromIndex];
				baseLocalPositionArray[toIndex] = baseLocalPositionArray[fromIndex];
				baseLocalRotationArray[toIndex] = baseLocalRotationArray[fromIndex];
				positionArray[toIndex] = positionArray[fromIndex];
				rotationArray[toIndex] = rotationArray[fromIndex];
				scaleArray[toIndex] = scaleArray[fromIndex];
				localPositionArray[toIndex] = localPositionArray[fromIndex];
				localRotationArray[toIndex] = localRotationArray[fromIndex];
				localScaleArray[toIndex] = localScaleArray[fromIndex];
				transformAccessArray[toIndex] = transformAccessArray[fromIndex];
				teamIdArray[toIndex] = teamIdArray[fromIndex];
			}
		}

		internal void RemoveTransform(DataChunk c)
		{
			if (isValid && c.IsValid)
			{
				flagArray.RemoveAndFill(c);
				initLocalPositionArray.Remove(c);
				initLocalRotationArray.Remove(c);
				baseLocalPositionArray.Remove(c);
				baseLocalRotationArray.Remove(c);
				positionArray.Remove(c);
				rotationArray.Remove(c);
				scaleArray.Remove(c);
				localPositionArray.Remove(c);
				localRotationArray.Remove(c);
				localScaleArray.Remove(c);
				localToWorldMatrixArray.Remove(c);
				teamIdArray.RemoveAndFill(c, 0);
				for (int i = 0; i < c.dataLength; i++)
				{
					int index = c.startIndex + i;
					transformAccessArray[index] = null;
				}
			}
		}

		internal void EnableTransform(DataChunk c, bool sw)
		{
			if (!isValid || !c.IsValid)
			{
				return;
			}
			int startIndex = c.startIndex;
			int dataLength = c.dataLength;
			for (int i = 0; i < dataLength; i++)
			{
				int index = startIndex + i;
				ExBitFlag8 value = flagArray[index];
				if (value.Value != 0)
				{
					value.SetFlag(16, sw);
					flagArray[index] = value;
				}
			}
		}

		internal void EnableTransform(int index, bool sw)
		{
			if (isValid && index >= 0)
			{
				ExBitFlag8 value = flagArray[index];
				if (value.Value != 0)
				{
					value.SetFlag(16, sw);
					flagArray[index] = value;
				}
			}
		}

		internal DataChunk Expand(DataChunk c, int newLength)
		{
			if (!isValid)
			{
				return default;
			}
			DataChunk result = flagArray.Expand(c, newLength);
			initLocalPositionArray.Expand(c, newLength);
			initLocalRotationArray.Expand(c, newLength);
			baseLocalPositionArray.Expand(c, newLength);
			baseLocalRotationArray.Expand(c, newLength);
			positionArray.Expand(c, newLength);
			rotationArray.Expand(c, newLength);
			scaleArray.Expand(c, newLength);
			localPositionArray.Expand(c, newLength);
			localRotationArray.Expand(c, newLength);
			localScaleArray.Expand(c, newLength);
			localToWorldMatrixArray.Expand(c, newLength);
			teamIdArray.Expand(c, newLength);
			if (c.startIndex != result.startIndex)
			{
				while (transformAccessArray.length < result.startIndex + result.dataLength)
				{
					transformAccessArray.Add(null);
				}
				for (int i = 0; i < c.dataLength; i++)
				{
					Transform value = transformAccessArray[c.startIndex + i];
					transformAccessArray[result.startIndex + i] = value;
					transformAccessArray[c.startIndex + i] = null;
				}
			}
			return result;
		}

		public JobHandle RestoreTransform(JobHandle jobHandle)
		{
			existFixedTeam.Value = false;
			if (Count > 0)
			{
				jobHandle = new RestoreTransformJob
				{
					existFixedTeam = existFixedTeam,
					flagList = flagArray.GetNativeArray(),
					localPositionArray = initLocalPositionArray.GetNativeArray(),
					localRotationArray = initLocalRotationArray.GetNativeArray(),
					teamIdArray = teamIdArray.GetNativeArray(),
					teamDataArray = MagicaManager.Team.teamDataArray.GetNativeArray()
				}.Schedule(transformAccessArray, jobHandle);
			}
			return jobHandle;
		}

		public JobHandle RestoreBaseTransform(JobHandle jobHandle)
		{
			if (Count > 0)
			{
				jobHandle = new RestoreBaseTransformJob
				{
					flagList = flagArray.GetNativeArray(),
					baseLocalPositionArray = baseLocalPositionArray.GetNativeArray(),
					baseLocalRotationArray = baseLocalRotationArray.GetNativeArray(),
					teamIdArray = teamIdArray.GetNativeArray(),
					teamDataArray = MagicaManager.Team.teamDataArray.GetNativeArray()
				}.Schedule(transformAccessArray, jobHandle);
			}
			return jobHandle;
		}

		public JobHandle ReadTransformSchedule(JobHandle jobHandle)
		{
			if (Count > 0)
			{
				jobHandle = new ReadTransformJob
				{
					fixedUpdateCount = MagicaManager.Time.FixedUpdateCount,
					flagList = flagArray.GetNativeArray(),
					positionArray = positionArray.GetNativeArray(),
					rotationArray = rotationArray.GetNativeArray(),
					scaleList = scaleArray.GetNativeArray(),
					localPositionArray = localPositionArray.GetNativeArray(),
					localRotationArray = localRotationArray.GetNativeArray(),
					localScaleArray = localScaleArray.GetNativeArray(),
					localToWorldMatrixArray = localToWorldMatrixArray.GetNativeArray(),
					baseLocalPositionArray = baseLocalPositionArray.GetNativeArray(),
					baseLocalRotationArray = baseLocalRotationArray.GetNativeArray(),
					teamIdArray = teamIdArray.GetNativeArray(),
					teamDataArray = MagicaManager.Team.teamDataArray.GetNativeArray()
				}.ScheduleReadOnly(transformAccessArray, 8, jobHandle);
			}
			return jobHandle;
		}

		public JobHandle WriteTransformSchedule(JobHandle jobHandle)
		{
			jobHandle = new WriteTransformJob
			{
				flagList = flagArray.GetNativeArray(),
				worldPositions = positionArray.GetNativeArray(),
				worldRotations = rotationArray.GetNativeArray(),
				localPositions = localPositionArray.GetNativeArray(),
				localRotations = localRotationArray.GetNativeArray(),
				teamIdArray = teamIdArray.GetNativeArray(),
				teamDataArray = MagicaManager.Team.teamDataArray.GetNativeArray()
			}.Schedule(transformAccessArray, jobHandle);
			return jobHandle;
		}

		internal int AddComponentTransform(Transform t)
		{
			if (!isValid)
			{
				return -1;
			}
			int startIndex = componentPositionArray.Add(float3.zero).startIndex;
			int length = componentTransformAccessArray.length;
			if (startIndex < length)
			{
				componentTransformAccessArray[startIndex] = t;
			}
			else
			{
				componentTransformAccessArray.Add(t);
			}
			return startIndex;
		}

		internal void RemoveComponentTransform(int index)
		{
			if (isValid && index >= 0)
			{
				componentPositionArray.Remove(index);
				componentTransformAccessArray[index] = null;
			}
		}

		internal JobHandle ReadComponentTransform(JobHandle jobHandle)
		{
			if (componentPositionArray.Count > 0)
			{
				jobHandle = new ReadComponentTransformJob
				{
					positionArray = componentPositionArray.GetNativeArray()
				}.ScheduleReadOnly(componentTransformAccessArray, 16, jobHandle);
			}
			return jobHandle;
		}

		public void InformationLog(StringBuilder allsb)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("========== Transform Manager ==========");
			if (!IsValid())
			{
				stringBuilder.AppendLine("Transform Manager. Invalid.");
			}
			else
			{
				int num = (transformAccessArray.isCreated ? transformAccessArray.length : 0);
				stringBuilder.AppendLine($"Transform Manager. Length:{num}");
				stringBuilder.AppendLine("  -flagArray:" + flagArray.ToSummary());
				stringBuilder.AppendLine("  -initLocalPositionArray:" + initLocalPositionArray.ToSummary());
				stringBuilder.AppendLine("  -initLocalRotationArray:" + initLocalRotationArray.ToSummary());
				stringBuilder.AppendLine("  -baseLocalPositionArray:" + baseLocalPositionArray.ToSummary());
				stringBuilder.AppendLine("  -baseLocalRotationArray:" + baseLocalRotationArray.ToSummary());
				stringBuilder.AppendLine("  -positionArray:" + positionArray.ToSummary());
				stringBuilder.AppendLine("  -rotationArray:" + rotationArray.ToSummary());
				stringBuilder.AppendLine("  -scaleArray:" + scaleArray.ToSummary());
				stringBuilder.AppendLine("  -localPositionArray:" + localPositionArray.ToSummary());
				stringBuilder.AppendLine("  -localRotationArray:" + localRotationArray.ToSummary());
				stringBuilder.AppendLine("  -localScaleArray:" + localScaleArray.ToSummary());
				stringBuilder.AppendLine("  -localToWorldMatirxArray:" + localToWorldMatrixArray.ToSummary());
				stringBuilder.AppendLine("  -teamIdArray:" + teamIdArray.ToSummary());
				if (transformAccessArray.isCreated)
				{
					for (int i = 0; i < num; i++)
					{
						Transform transform = transformAccessArray[i];
						ExBitFlag8 exBitFlag = flagArray[i];
						short num2 = teamIdArray[i];
						stringBuilder.Append($"  [{i}] team:{num2} (");
						stringBuilder.Append(exBitFlag.IsSet(16) ? "E" : "");
						stringBuilder.Append(exBitFlag.IsSet(8) ? "R" : "");
						stringBuilder.Append(exBitFlag.IsSet(1) ? "r" : "");
						stringBuilder.Append(exBitFlag.IsSet(2) ? "W" : "");
						stringBuilder.Append(exBitFlag.IsSet(4) ? "w" : "");
						stringBuilder.AppendLine(") " + (transform?.name ?? "(null)"));
					}
				}
			}
			stringBuilder.AppendLine();
			UnityEngine.Debug.Log(stringBuilder.ToString());
			allsb.Append(stringBuilder);
		}
	}
}
