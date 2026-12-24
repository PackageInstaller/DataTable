namespace VGame.RenderCore
{
	internal sealed class SoftwareOcclusionCameraContext : IDisposable
	{
		private struct OccluderCandidate
		{
			public int Index;

			public int TriangleCount;

			public float Weight;
		}

		private struct Snapshot
		{
			public int Frame;

			public int Revision;

			public int OcclusionDataId;

			public int OccluderDataAssetId;

			public int OccluderDataVersion;

			public int OccluderDataContentRevision;

			public int BakedContentRevision;

			public int OccluderCount;

			public int RendererOccludeeCount;

			public ulong OccluderStateHash;

			public int CameraCullingMask;

			public Vector3 CameraPosition;

			public float NearClip;

			public Matrix4x4 CullingMatrix;

			public Matrix4x4 RootMatrix;

			public Matrix4x4 ViewMatrix;

			public Matrix4x4 ProjectionMatrix;

			public int MaxOccluders;

			public int MaxOccluderTriangles;

			public float MaxOccluderDistance;

			public float MinOccluderScreenRadius;

			public int OccludeeBoundsExpandPixels;

			public SoftwareOcclusionOccludeeQueryMode OccludeeQueryMode;

			public int InstanceManagerId;

			public int InstanceRevision;

			public int InstanceOccludeeCount;
		}

		private sealed class FrameBuffer : IDisposable
		{
			public NativeArray<SoftwareOcclusionOccludeeBounds> Occludees;

			public NativeArray<byte> FrustumVisibility;

			public NativeArray<int> FrustumCandidateIndices;

			public NativeArray<int> FrustumCandidateCount;

			public NativeArray<SoftwareOcclusionOccludeeQueryShape> OccludeeQueryShapes;

			public NativeArray<byte> SelectedOccluders;

			public NativeArray<SoftwareOcclusionEvent> Events;

			public NativeArray<int> BinEventCounts;

			public NativeArray<ulong> Coverage;

			public NativeArray<byte> Visibility;

			public JobHandle Handle;

			public bool Running;

			public Snapshot Snapshot;

			public int RendererOccludeeCount;

			public int InstanceOccludeeCount;

			public int InstanceManagerId;

			public int InstanceRevision;

			public unsafe int EventsPerBin => ((NativeArray<SoftwareOcclusionEvent>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Events)))->Length / 6;

			public FrameBuffer(int occludeeCount, int occluderCount, int triangleCount, bool useConvexHull)
			{
				int num = 1;
				FrameBuffer frameBuffer3 = default;
				FrameBuffer frameBuffer = default;
				int length = default;
				int num2 = default;
				while (true)
				{
					FrameBuffer frameBuffer2;
					int num3;
					switch (num)
					{
					case 0:
						frameBuffer2 = frameBuffer3;
						num3 = Math.Max(ExprUtility.Xor((-2097817526), (-2097817525)), occludeeCount);
						goto IL_0136;
					case 3:
						frameBuffer2 = frameBuffer3;
						num3 = 1;
						goto IL_0136;
					case 2:
						{
							frameBuffer.OccludeeQueryShapes = new NativeArray<SoftwareOcclusionOccludeeQueryShape>(length, (Allocator)(4), (NativeArrayOptions)(0));
							SelectedOccluders = new NativeArray<byte>(occluderCount, (Allocator)(4), (NativeArrayOptions)(1));
							Events = new NativeArray<SoftwareOcclusionEvent>(num2 * 6, (Allocator)ExprUtility.Add((2018297415), (-2018297411)), (NativeArrayOptions)(0));
							BinEventCounts = new NativeArray<int>(6, (Allocator)ExprUtility.Add((2018297415), (-2018297411)), (NativeArrayOptions)ExprUtility.Xor((-2097817526), (-2097817525)));
							Coverage = new NativeArray<ulong>(1536, (Allocator)(4), (NativeArrayOptions)(1));
							Visibility = new NativeArray<byte>(occludeeCount, (Allocator)ExprUtility.Add((2018297415), (-2018297411)), (NativeArrayOptions)(1));
							return;
						}
						IL_0136:
						length = num3;
						frameBuffer = frameBuffer2;
						num = 2;
						continue;
					}
					base..ctor();
					num2 = SoftwareOcclusionCameraContext.FrameBuffer.CalculateEventsPerBin((occludeeCount), (triangleCount));
					Occludees = new NativeArray<SoftwareOcclusionOccludeeBounds>(occludeeCount, (Allocator)(4), (NativeArrayOptions)(0));
					FrustumVisibility = new NativeArray<byte>(occludeeCount, (Allocator)ExprUtility.Add((2018297415), (-2018297411)), (NativeArrayOptions)ExprUtility.Multiply((-1691519837), (0)));
					FrustumCandidateIndices = new NativeArray<int>(occludeeCount, (Allocator)(4), (NativeArrayOptions)(0));
					FrustumCandidateCount = new NativeArray<int>(ExprUtility.Xor((-2097817526), (-2097817525)), (Allocator)(4), (NativeArrayOptions)(1));
					if (!useConvexHull)
					{
						frameBuffer3 = this;
						num = 3;
					}
					else
					{
						frameBuffer3 = this;
						num = 0;
					}
				}
			}

			public static int CalculateEventsPerBin(int occludeeCount, int triangleCount)
			{
				return Math.Max(1, triangleCount * 2 + occludeeCount);
			}

			public unsafe void Dispose()
			{
				switch (0)
				{
				}
				if (Running)
				{
					try
					{
						switch (0)
						{
						default:
							((JobHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Handle)))->Complete();
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							Running = (byte)(0) != 0;
							break;
						}
					}
				}
				switch (0)
				{
				}
				SoftwareOcclusionCameraContext.DisposeNativeArray<SoftwareOcclusionOccludeeBounds>(ref Occludees);
				SoftwareOcclusionCameraContext.DisposeNativeArray<byte>(ref FrustumVisibility);
				SoftwareOcclusionCameraContext.DisposeNativeArray<int>(ref FrustumCandidateIndices);
				SoftwareOcclusionCameraContext.DisposeNativeArray<int>(ref FrustumCandidateCount);
				SoftwareOcclusionCameraContext.DisposeNativeArray<SoftwareOcclusionOccludeeQueryShape>(ref OccludeeQueryShapes);
				SoftwareOcclusionCameraContext.DisposeNativeArray<byte>(ref SelectedOccluders);
				SoftwareOcclusionCameraContext.DisposeNativeArray<SoftwareOcclusionEvent>(ref Events);
				SoftwareOcclusionCameraContext.DisposeNativeArray<int>(ref BinEventCounts);
				SoftwareOcclusionCameraContext.DisposeNativeArray<ulong>(ref Coverage);
				SoftwareOcclusionCameraContext.DisposeNativeArray<byte>(ref Visibility);
			}
		}

		public SoftwareOcclusionStatistics Statistics;

		private static readonly Comparison<OccluderCandidate> s_occluderCandidateComparison = CompareOccluderCandidates;

		private readonly Camera _camera;

		private readonly Plane[] _frustumPlanes = new Plane[6];

		private readonly List<OccluderCandidate> _occluderCandidates = new List<OccluderCandidate>(ExprUtility.Multiply((-1546547293), (589040384)));

		private readonly List<Renderer> _modifiedRenderers = new List<Renderer>(1024);

		private SoftwareOcclusionData _occlusionData;

		private NativeArray<float3> _vertices;

		private NativeArray<int> _indices;

		private NativeArray<SoftwareOcclusionJobOccluder> _occluders;

		private FrameBuffer[] _frames;

		private int _pendingFrameIndex = -1;

		private int _readFrameIndex = -1;

		private int _resultFrame = -1;

		private int _revision;

		private int _occluderDataAssetId;

		private int _occluderDataContentRevision;

		private int _bakedContentRevision;

		public bool IsCameraAlive => (UnityEngine.Object)(_camera) != (UnityEngine.Object)(null);

		public SoftwareOcclusionCameraContext(Camera camera)
		{
			_camera = camera;
		}

		public bool IsForOcclusionData(SoftwareOcclusionData occlusionData)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (UnityEngine.Object)(_occlusionData) == (UnityEngine.Object)(occlusionData);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((UnityEngine.Object)(occlusionData) != (UnityEngine.Object)(null) ? 1 : 0);
			}
		}

		public void Dispose()
		{
			try
			{
				switch (0)
				{
				}
				((SoftwareOcclusionCameraContext)(this)).RestoreRenderers();
			}
			finally
			{
				switch (0)
				{
				default:
					((SoftwareOcclusionCameraContext)(this)).DisposeResources();
					break;
				}
			}
		}

		public unsafe void BeforeCull(SoftwareOcclusionData occlusionData, in CameraData cameraData, int revision)
		{
			int num = 17;
			int pendingFrameIndex = default;
			FrameBuffer frameBuffer2 = default;
			Snapshot snapshot = default;
			bool flag2 = default;
			SoftwareOcclusionInstanceOccludeeSource softwareOcclusionInstanceOccludeeSource3 = default;
			SoftwareOcclusionInstanceOccludeeSource softwareOcclusionInstanceOccludeeSource4 = default;
			StaticInstanceManager staticInstanceManager = default;
			bool flag = default;
			int num5 = default;
			int num4 = default;
			FrameBuffer frameBuffer = default;
			while (true)
			{
				int num2;
				SoftwareOcclusionInstanceOccludeeSource softwareOcclusionInstanceOccludeeSource;
				switch (num)
				{
				case 21:
					pendingFrameIndex = _pendingFrameIndex;
					((JobHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frameBuffer2.Handle)))->Complete();
					frameBuffer2.Running = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_pendingFrameIndex = -1;
					((SoftwareOcclusionCameraContext)(this)).RecordPendingJobCompletion();
					num = ((!SoftwareOcclusionCameraContext.IsSnapshotValid((frameBuffer2.Snapshot), (snapshot))) ? 6 : 18);
					break;
				case 19:
					((SoftwareOcclusionCameraContext)(this)).RecordNoValidResult();
					return;
				case 2:
					frameBuffer2 = _frames[_pendingFrameIndex];
					num = ((!((JobHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frameBuffer2.Handle)))->IsCompleted) ? 10 : 21);
					break;
				case 14:
					num2 = 1;
					goto IL_04c7;
				case 10:
					((SoftwareOcclusionCameraContext)(this)).RecordIncompleteJob();
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0332;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04c7;
				case 16:
				{
					softwareOcclusionInstanceOccludeeSource3 = softwareOcclusionInstanceOccludeeSource4;
					int num6 = ((SoftwareOcclusionData)(occlusionData)).RendererOccludees.Length;
					((SoftwareOcclusionCameraContext)(this)).EnsureResources((SoftwareOcclusionData)(occlusionData), (num6), (softwareOcclusionInstanceOccludeeSource3.OccludeeCount), (revision));
					if (_frames != null)
					{
						num = 13;
						break;
					}
					return;
				}
				default:
					((SoftwareOcclusionCameraContext)(this)).InvalidateCurrentResult();
					staticInstanceManager = ((SoftwareOcclusionData)(occlusionData)).GetStaticInstanceManager();
					num = ((UnityEngine.Object)(staticInstanceManager) != (UnityEngine.Object)(null) ? 7 : 12);
					break;
				case 20:
					((SoftwareOcclusionCameraContext)(this)).RecordHistoryInvalidation();
					goto IL_03d8;
				case 5:
					((SoftwareOcclusionCameraContext)(this)).ApplyReadFrame((SoftwareOcclusionCameraContext.FrameBuffer)(_frames[_readFrameIndex]), (((byte)(0))) != 0);
					return;
				case 18:
					_readFrameIndex = pendingFrameIndex;
					flag = (byte)(1) != 0;
					goto IL_0332;
				case 9:
					num5 = num4;
					frameBuffer = _frames[num5];
					num = (((SoftwareOcclusionCameraContext)(this)).Submit((SoftwareOcclusionCameraContext.FrameBuffer)(frameBuffer), (SoftwareOcclusionData)(occlusionData), (StaticInstanceManager)(staticInstanceManager), (softwareOcclusionInstanceOccludeeSource3), (snapshot)) ? 4 : 11);
					break;
				case 0:
					((JobHandle*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frameBuffer.Handle)))->Complete();
					frameBuffer.Running = (byte)(0) != 0;
					_readFrameIndex = num5;
					_pendingFrameIndex = -1;
					((SoftwareOcclusionCameraContext)(this)).ApplyReadFrame((SoftwareOcclusionCameraContext.FrameBuffer)(frameBuffer), (((byte)(1))) != 0);
					((SoftwareOcclusionCameraContext)(this)).RecordSynchronousFallback();
					return;
				case 7:
					softwareOcclusionInstanceOccludeeSource = ((StaticInstanceManager)(staticInstanceManager)).GetSoftwareOcclusionOccludeeSource();
					goto IL_04b9;
				case 15:
					((SoftwareOcclusionCameraContext)(this)).SetResultAge((-1));
					if (_readFrameIndex >= 0)
					{
						num = 20;
						break;
					}
					goto IL_03d8;
				case 6:
					((SoftwareOcclusionCameraContext)(this)).RecordDiscardedPendingResult();
					goto IL_0332;
				case 4:
					_pendingFrameIndex = num5;
					((SoftwareOcclusionCameraContext)(this)).RecordJobSubmission();
					num = (((SoftwareOcclusionData)(occlusionData)).SynchronousFallbackWhenHistoryInvalid ? 0 : 8);
					break;
				case 11:
					_readFrameIndex = num5;
					_pendingFrameIndex = -1;
					((SoftwareOcclusionCameraContext)(this)).ApplyReadFrame((SoftwareOcclusionCameraContext.FrameBuffer)(frameBuffer), (((byte)(0))) != 0);
					return;
				case 13:
				{
					ulong num3 = ((SoftwareOcclusionCameraContext)(this)).ComputeOccluderStateHash((SoftwareOcclusionData)(occlusionData));
					SoftwareOcclusionInstanceOccludeeSource softwareOcclusionInstanceOccludeeSource2 = softwareOcclusionInstanceOccludeeSource3;
					CameraData cameraData2 = cameraData;
					snapshot = ((SoftwareOcclusionCameraContext)(this)).CreateSnapshot((SoftwareOcclusionData)(occlusionData), (softwareOcclusionInstanceOccludeeSource2), (num3), (revision), (((CameraData*)((nint)(&cameraData2)))->GetViewMatrix((0))), (((Camera)(_camera)).projectionMatrix));
					flag = ((SoftwareOcclusionCameraContext)(this)).IsReadFrameValid(in *(SoftwareOcclusionCameraContext.Snapshot*)((UIntPtr)(&snapshot)));
					flag2 = (byte)(1) != 0;
					if (_pendingFrameIndex >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0332;
				}
				case 3:
					num = ((_readFrameIndex != 0) ? 1 : 14);
					break;
				case 12:
					softwareOcclusionInstanceOccludeeSource = default;
					goto IL_04b9;
				case 8:
					{
						((SoftwareOcclusionCameraContext)(this)).RecordNoValidResult();
						return;
					}
					IL_04c7:
					num4 = num2;
					num = 9;
					break;
					IL_04b9:
					softwareOcclusionInstanceOccludeeSource4 = softwareOcclusionInstanceOccludeeSource;
					num = 16;
					break;
					IL_0332:
					num = (flag ? 5 : 15);
					break;
					IL_03d8:
					num = ((!flag2) ? 19 : 3);
					break;
				}
			}
		}

		private bool IsReadFrameValid(in Snapshot currentSnapshot)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return SoftwareOcclusionCameraContext.IsSnapshotValid((_frames[_readFrameIndex].Snapshot), (currentSnapshot));
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((_readFrameIndex >= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
			}
		}

		private void ApplyReadFrame(FrameBuffer frame, bool synchronousFallback)
		{
			_resultFrame = Time.frameCount;
			((SoftwareOcclusionCameraContext)(this)).ApplyRendererVisibility((SoftwareOcclusionCameraContext.FrameBuffer)(frame), ((synchronousFallback ? ((byte)1) : ((byte)0))) != 0);
			((SoftwareOcclusionCameraContext)(this)).SetResultAge((Math.Max(0, Time.frameCount - frame.Snapshot.Frame)));
		}

		public void InvalidateCurrentResult()
		{
			_resultFrame = -1;
		}

		public void RestoreRenderers()
		{
			try
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00ff;
					case 1:
						{
							Renderer renderer = _modifiedRenderers[num2];
							if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
							{
								try
								{
									switch (0)
									{
									default:
										((Renderer)(renderer)).forceRenderingOff = (((byte)(0))) != 0;
										break;
									}
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
										UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(renderer));
										break;
									}
								}
							}
							num = 1;
							goto IL_00c4;
						}
						IL_00c4:
						switch (num)
						{
						case 0:
							if (num2 >= _modifiedRenderers.Count)
							{
								return;
							}
							goto end_IL_0007;
						}
						num2 += 1;
						goto IL_00ff;
						IL_00ff:
						num = 0;
						goto IL_00c4;
						end_IL_0007:
						break;
					}
					num = 1;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					_modifiedRenderers.Clear();
					break;
				}
			}
		}

		public bool TryGetInstanceVisibility(SoftwareOcclusionData occlusionData, StaticInstanceManager instanceManager, out NativeArray<byte> visibility, out int occludeeOffset)
		{
			FrameBuffer frameBuffer = default;
			SoftwareOcclusionInstanceOccludeeSource softwareOcclusionInstanceOccludeeSource = default;
						goto __obf_state_65_default;
			__obf_state_65_4:
				if ((UnityEngine.Object)(instanceManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_65_8;
				}
				goto IL_00ab;
			__obf_state_65_default:
				if (((SoftwareOcclusionCameraContext)(this)).IsForOcclusionData((SoftwareOcclusionData)(occlusionData)))
				{
					goto __obf_state_65_6;
				}
				goto IL_00ab;
			__obf_state_65_8:
				frameBuffer = _frames[_readFrameIndex];
				softwareOcclusionInstanceOccludeeSource = ((StaticInstanceManager)(instanceManager)).GetSoftwareOcclusionOccludeeSource();
				if (frameBuffer.InstanceManagerId == softwareOcclusionInstanceOccludeeSource.ManagerId)
				{
					goto __obf_state_65_0;
				}
				goto IL_00ab;
			__obf_state_65_1:
				if (frameBuffer.InstanceOccludeeCount == softwareOcclusionInstanceOccludeeSource.OccludeeCount)
				{
					goto __obf_state_65_2;
				}
				goto IL_00ab;
			__obf_state_65_6:
				if (_resultFrame == Time.frameCount)
				{
					goto __obf_state_65_5;
				}
				goto IL_00ab;
			__obf_state_65_7:
				if (_frames != null)
				{
					goto __obf_state_65_4;
				}
				goto IL_00ab;
			__obf_state_65_0:
				if (frameBuffer.InstanceRevision == softwareOcclusionInstanceOccludeeSource.Revision)
				{
					goto __obf_state_65_1;
				}
				goto IL_00ab;
			__obf_state_65_5:
				if (_readFrameIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_65_7;
				}
				goto IL_00ab;
			__obf_state_65_2:
				visibility = frameBuffer.Visibility;
				occludeeOffset = frameBuffer.RendererOccludeeCount;
				return (byte)(1) != 0;
			__obf_state_65_3:
				{
					visibility = default;
					occludeeOffset = ExprUtility.Multiply((-1691519837), (0));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00ab:
				goto __obf_state_65_3;


		}

		private unsafe void EnsureResources(SoftwareOcclusionData occlusionData, int rendererOccludeeCount, int instanceOccludeeCount, int revision)
		{
			int num = 20;
			int[] array3 = default;
			SoftwareOcclusionOccluderRecord[] array2 = default;
			int num5 = default;
			SoftwareOcclusionOccluderDataAsset softwareOcclusionOccluderDataAsset = default;
			int num13 = default;
			int num18 = default;
			int num11 = default;
			int num2 = default;
			int num15 = default;
			int num4 = default;
			int num10 = default;
			Vector3[] array4 = default;
			int num3 = default;
			int num19 = default;
			int num12 = default;
			int num17 = default;
			bool flag = default;
			int num14 = default;
			int num6 = default;
			while (true)
			{
				int num16;
				int num9;
				int num7;
				int num8;
				switch (num)
				{
				case 35:
					if (_frames != null)
					{
						num = 34;
						break;
					}
					goto IL_0262;
				case 16:
					num16 = 1;
					goto IL_07e0;
				case 39:
					_indices = new NativeArray<int>(array3, (Allocator)(4));
					_occluders = new NativeArray<SoftwareOcclusionJobOccluder>(array2.Length, (Allocator)(4), (NativeArrayOptions)(0));
					num5 = 0;
					goto IL_068d;
				case 6:
					num9 = Math.Min(((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).TriangleCount, ((SoftwareOcclusionData)(occlusionData)).MaxOccluderTriangles);
					goto IL_07fc;
				case 11:
					if (((NativeArray<SoftwareOcclusionOccludeeQueryShape>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _frames[0].OccludeeQueryShapes)))->Length == num13)
					{
						num = 28;
						break;
					}
					goto IL_00f4;
				case 10:
					if (((SoftwareOcclusionCameraContext.FrameBuffer)(_frames[0])).EventsPerBin == num18)
					{
						num = 30;
						break;
					}
					goto IL_00f4;
				case 18:
					if (_occluderDataContentRevision == num11)
					{
						num = 8;
						break;
					}
					goto IL_0262;
				case 7:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07ee;
				case 23:
					num16 = Math.Max(ExprUtility.Xor((-2097817526), (-2097817525)), num2);
					goto IL_07e0;
				case 25:
					(*(NativeArray<SoftwareOcclusionJobOccluder>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _occluders)))[(num5)] = (new SoftwareOcclusionJobOccluder
					{
						IndexOffset = array2[num5].IndexOffset,
						IndexCount = array2[num5].IndexCount
					});
					num5 = ExprUtility.Add((num5), (1));
					goto IL_068d;
				case 40:
					num8 = 0;
					goto IL_080a;
				case 28:
					if (((NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _frames[ExprUtility.Multiply((-1691519837), (0))].SelectedOccluders)))->Length == num15)
					{
						num = 10;
						break;
					}
					goto IL_00f4;
				case 15:
					if (((NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _indices)))->IsCreated)
					{
						num = 1;
						break;
					}
					goto IL_00f4;
				case 4:
					num9 = 0;
					goto IL_07fc;
				case 31:
					num8 = 1;
					goto IL_080a;
				case 29:
					num7 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Occluders.Length;
					goto IL_07ee;
				case 21:
					if (_occluderDataAssetId == num4)
					{
						num = 18;
						break;
					}
					goto IL_0262;
				case 32:
					((SoftwareOcclusionCameraContext)(this)).DisposeResources();
					_occlusionData = occlusionData;
					_revision = revision;
					return;
				case 17:
					num = ((num5 >= array2.Length) ? 38 : 25);
					break;
				case 36:
					num = ((num10 < array4.Length) ? 37 : 39);
					break;
				default:
					softwareOcclusionOccluderDataAsset = ((SoftwareOcclusionData)(occlusionData)).OccluderDataAsset;
					if (!(UnityEngine.Object)(softwareOcclusionOccluderDataAsset) == (UnityEngine.Object)(null))
					{
						num = 33;
						break;
					}
					goto IL_054c;
				case 37:
					(*(NativeArray<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _vertices)))[(num10)] = ((float3)(array4[num10]));
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_040d;
				case 3:
					num8 = ((((((NativeArray<SoftwareOcclusionJobOccluder>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _occluders)))->Length == num15) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_080a;
				case 5:
					num3 = num19;
					num18 = SoftwareOcclusionCameraContext.FrameBuffer.CalculateEventsPerBin((num2), (num3));
					num4 = ((UnityEngine.Object)(softwareOcclusionOccluderDataAsset)).GetInstanceID();
					num11 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).ContentRevision;
					num12 = ((SoftwareOcclusionData)(occlusionData)).BakedContentRevision;
					if (!(UnityEngine.Object)(_occlusionData) != (UnityEngine.Object)(occlusionData))
					{
						num = 35;
						break;
					}
					goto IL_0262;
				case 27:
					if (((NativeArray<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _vertices)))->Length == ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Vertices.Length)
					{
						num = 15;
						break;
					}
					goto IL_00f4;
				case 26:
					if (((NativeArray<SoftwareOcclusionJobOccluder>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _occluders)))->IsCreated)
					{
						num = 3;
						break;
					}
					goto IL_00f4;
				case 12:
					num15 = num17;
					num = ((UnityEngine.Object)(softwareOcclusionOccluderDataAsset) != (UnityEngine.Object)(null) ? 6 : 4);
					break;
				case 8:
					if (_bakedContentRevision == num12)
					{
						num = 24;
						break;
					}
					goto IL_0262;
				case 0:
					num2 = rendererOccludeeCount + instanceOccludeeCount;
					flag = ((SoftwareOcclusionData)(occlusionData)).OccludeeQueryMode == (SoftwareOcclusionOccludeeQueryMode)(1);
					num = (flag ? 23 : 16);
					break;
				case 34:
					if (_revision == revision)
					{
						num = 21;
						break;
					}
					goto IL_0262;
				case 13:
					if (((NativeArray<SoftwareOcclusionOccludeeBounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _frames[0].Occludees)))->Length == num2)
					{
						num = 11;
						break;
					}
					goto IL_00f4;
				case 30:
					if (((NativeArray<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _vertices)))->IsCreated)
					{
						num = 27;
						break;
					}
					goto IL_00f4;
				case 9:
					num8 = 1;
					goto IL_080a;
				case 19:
					num13 = num14;
					num = ((!(UnityEngine.Object)(softwareOcclusionOccluderDataAsset) != (UnityEngine.Object)(null)) ? 7 : 29);
					break;
				case 2:
					((SoftwareOcclusionCameraContext)(this)).DisposeResources();
					_occlusionData = occlusionData;
					_revision = revision;
					_occluderDataAssetId = num4;
					_occluderDataContentRevision = num11;
					_bakedContentRevision = num12;
					((SoftwareOcclusionCameraContext)(this)).RecordResourceRebuild();
					if (!((SoftwareOcclusionData)(occlusionData)).IsReady)
					{
						return;
					}
					num = 14;
					break;
				case 14:
					array4 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Vertices;
					array3 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Indices;
					array2 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Occluders;
					_vertices = new NativeArray<float3>(array4.Length, (Allocator)(4), (NativeArrayOptions)ExprUtility.Multiply((-1691519837), (0)));
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_040d;
				case 1:
					if (((NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _indices)))->Length == ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Indices.Length)
					{
						num = 26;
						break;
					}
					goto IL_00f4;
				case 33:
					if (((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).IsValid)
					{
						num = 0;
						break;
					}
					goto IL_054c;
				case 22:
					if (num6 != 0)
					{
						num = 2;
						break;
					}
					return;
				case 24:
					num = ((_frames != null) ? 13 : 40);
					break;
				case 38:
					{
						FrameBuffer[] array = new FrameBuffer[2];
						array[0] = new FrameBuffer(num2, array2.Length, num3, flag);
						array[1] = new FrameBuffer(num2, array2.Length, num3, flag);
						_frames = array;
						_pendingFrameIndex = -1;
						_readFrameIndex = -1;
						return;
					}
					IL_068d:
					num = 17;
					break;
					IL_080a:
					num6 = num8;
					num = 22;
					break;
					IL_07ee:
					num17 = num7;
					num = 12;
					break;
					IL_07e0:
					num14 = num16;
					num = 19;
					break;
					IL_040d:
					num = 36;
					break;
					IL_054c:
					num = 32;
					break;
					IL_0262:
					num = 9;
					break;
					IL_00f4:
					num = 31;
					break;
					IL_07fc:
					num19 = num9;
					num = 5;
					break;
				}
			}
		}

		private unsafe void DisposeResources()
		{
			int num = 0;
			int num2 = default;
			FrameBuffer frameBuffer = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_frames != null)
					{
						num = 1;
						break;
					}
					goto IL_011c;
				case 1:
					{
						num2 = 0;
						goto IL_0114;
					}
					IL_0114:
					num = 2;
					goto IL_00cf;
					IL_011c:
					num = 0;
					goto IL_00cf;
					IL_00cf:
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						default:
							goto end_IL_00cf;
						case 0:
							_frames = null;
							SoftwareOcclusionCameraContext.DisposeNativeArray<float3>(ref _vertices);
							SoftwareOcclusionCameraContext.DisposeNativeArray<int>(ref _indices);
							SoftwareOcclusionCameraContext.DisposeNativeArray<SoftwareOcclusionJobOccluder>(ref _occluders);
							_pendingFrameIndex = -1;
							_readFrameIndex = -1;
							_resultFrame = -1;
							_occluderDataAssetId = 0;
							_occluderDataContentRevision = 0;
							_bakedContentRevision = 0;
							return;
						}
						if (num2 < _frames.Length)
						{
							try
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
									{
										FrameBuffer obj = _frames[num2];
										if (obj == null)
										{
											frameBuffer = obj;
											num = 1;
										}
										else
										{
											frameBuffer = obj;
											num = 2;
										}
										continue;
									}
									case 2:
										((SoftwareOcclusionCameraContext.FrameBuffer)(frameBuffer)).Dispose();
										break;
									case 1:
										break;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
									UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(_camera));
									break;
								}
							}
							num = 1;
							continue;
						}
						goto IL_011c;
						continue;
						end_IL_00cf:
						break;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0114;
				}
			}
		}

		private static void DisposeNativeArray<T>(ref NativeArray<T> array) where T : struct
		{
			if (array.IsCreated)
			{
				array.Dispose();
			}
		}

		private unsafe bool Submit(FrameBuffer frame, SoftwareOcclusionData occlusionData, StaticInstanceManager instanceManager, SoftwareOcclusionInstanceOccludeeSource instanceOccludeeSource, Snapshot snapshot)
		{
			int num = 7;
			int num3 = default;
			float3x4 frustumPlaneNormals = default;
			int num4 = default;
			int num2 = default;
			Matrix4x4 matrix4x = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((num3 >= ((NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.BinEventCounts)))->Length) ? 1 : 6);
					break;
				default:
				{
					((SoftwareOcclusionCameraContext)(this)).FillOccludees((SoftwareOcclusionCameraContext.FrameBuffer)(frame), (SoftwareOcclusionData)(occlusionData), (StaticInstanceManager)(instanceManager));
					int num5 = ((SoftwareOcclusionCameraContext)(this)).SelectOccluders((SoftwareOcclusionCameraContext.FrameBuffer)(frame), (SoftwareOcclusionData)(occlusionData));
					frame.RendererOccludeeCount = snapshot.RendererOccludeeCount;
					frame.InstanceOccludeeCount = instanceOccludeeSource.OccludeeCount;
					frame.InstanceManagerId = instanceOccludeeSource.ManagerId;
					frame.InstanceRevision = instanceOccludeeSource.Revision;
					frame.Snapshot = snapshot;
					num = ((num5 == 0) ? 2 : 4);
					break;
				}
				case 0:
					(*(float3x4*)((nint)(&frustumPlaneNormals)))[(num4)] = (float3)(-(((Plane*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _frustumPlanes[num4])))->normal));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a4;
				case 1:
					(*(NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.FrustumCandidateCount)))[(0)] = (ExprUtility.Multiply((-1691519837), (0)));
					frame.Handle = default;
					frame.Running = (byte)(0) != 0;
					return (byte)(0) != 0;
				case 3:
					num = ((num4 >= 4) ? 5 : 0);
					break;
				case 8:
					(*(NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.Visibility)))[(num2)] = (((byte)ExprUtility.Xor((-2097817526), (-2097817525))));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0065;
				case 10:
					num = ((num2 < ((NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.Visibility)))->Length) ? 8 : 9);
					break;
				case 4:
					matrix4x = (snapshot.ViewMatrix) * (snapshot.RootMatrix);
					GeometryUtility.CalculateFrustumPlanes(((snapshot.ProjectionMatrix) * (snapshot.ViewMatrix)), (_frustumPlanes));
					frustumPlaneNormals = (float3x4)(1913848805);
					num4 = 0;
					goto IL_01a4;
				case 6:
					(*(NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.BinEventCounts)))[(num3)] = (0);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_02c7;
				case 9:
					num3 = 0;
					goto IL_02c7;
				case 2:
					num2 = 0;
					goto IL_0065;
				case 5:
					{
						SoftwareOcclusionJob softwareOcclusionJob = new SoftwareOcclusionJob
						{
							Vertices = _vertices,
							Indices = _indices,
							Occluders = _occluders,
							SelectedOccluders = frame.SelectedOccluders,
							Occludees = frame.Occludees,
							FrustumVisibility = frame.FrustumVisibility,
							FrustumCandidateIndices = frame.FrustumCandidateIndices,
							FrustumCandidateCount = frame.FrustumCandidateCount,
							OccludeeQueryShapes = frame.OccludeeQueryShapes,
							Events = frame.Events,
							BinEventCounts = frame.BinEventCounts,
							Coverage = frame.Coverage,
							Visibility = frame.Visibility,
							CameraPosition = (float3)(snapshot.CameraPosition),
							FrustumPlaneNormals = frustumPlaneNormals,
							RootLocalToView = SoftwareOcclusionCameraContext.ToFloat4x4((matrix4x)),
							Projection = SoftwareOcclusionCameraContext.ToFloat4x4((snapshot.ProjectionMatrix)),
							WorldToView = SoftwareOcclusionCameraContext.ToFloat4x4((snapshot.ViewMatrix)),
							WorldToClip = SoftwareOcclusionCameraContext.ToFloat4x4(((snapshot.ProjectionMatrix) * (snapshot.ViewMatrix))),
							NearClip = snapshot.NearClip,
							EventsPerBin = ((SoftwareOcclusionCameraContext.FrameBuffer)(frame)).EventsPerBin,
							OccludeeBoundsExpandPixels = snapshot.OccludeeBoundsExpandPixels,
							OccludeeQueryMode = snapshot.OccludeeQueryMode
						};
						frame.Handle = IJobExtensions.Schedule((softwareOcclusionJob), (default));
						frame.Running = (byte)(1) != 0;
						return (byte)(1) != 0;
					}
					IL_02c7:
					num = 11;
					break;
					IL_01a4:
					num = 3;
					break;
					IL_0065:
					num = 10;
					break;
				}
			}
		}

		private Snapshot CreateSnapshot(SoftwareOcclusionData occlusionData, SoftwareOcclusionInstanceOccludeeSource instanceOccludeeSource, ulong occluderStateHash, int revision, Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix)
		{
			int num = 8;
			ref Snapshot reference10 = default;
			ref Snapshot reference8 = default;
			int occluderDataContentRevision = default;
			Snapshot result = default;
			SoftwareOcclusionOccluderDataAsset softwareOcclusionOccluderDataAsset = default;
			ref Snapshot reference9 = default;
			ref Snapshot reference3 = default;
			ref Snapshot reference6 = default;
			ref Snapshot reference7 = default;
			int occluderDataAssetId = default;
			ref Snapshot reference2 = default;
			int occluderDataVersion = default;
			ref Snapshot reference = default;
			int occluderCount = default;
			while (true)
			{
				ref Snapshot reference11;
				int num4;
				ref Snapshot reference5;
				int num3;
				ref Snapshot reference4;
				int num2;
				ref Snapshot reference12;
				int num5;
				switch (num)
				{
				case 9:
					reference11 = ref reference10;
					num4 = 0;
					goto IL_01c8;
				case 5:
					reference8.OccluderDataContentRevision = occluderDataContentRevision;
					result.BakedContentRevision = ((SoftwareOcclusionData)(occlusionData)).BakedContentRevision;
					if (!(UnityEngine.Object)(softwareOcclusionOccluderDataAsset) != (UnityEngine.Object)(null))
					{
						reference9 = ref result;
						num = 10;
					}
					else
					{
						reference9 = ref result;
						num = 11;
					}
					break;
				case 1:
					reference5 = ref reference3;
					num3 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).ContentRevision;
					goto IL_021a;
				case 6:
					reference4 = ref reference6;
					num2 = 0;
					goto IL_01f1;
				case 10:
					reference12 = ref reference9;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0243;
				case 7:
					reference11 = ref reference10;
					num4 = ((UnityEngine.Object)(softwareOcclusionOccluderDataAsset)).GetInstanceID();
					goto IL_01c8;
				case 11:
					reference12 = ref reference9;
					num5 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Occluders.Length;
					goto IL_0243;
				default:
					softwareOcclusionOccluderDataAsset = ((SoftwareOcclusionData)(occlusionData)).OccluderDataAsset;
					result = new Snapshot
					{
						Frame = Time.frameCount,
						Revision = revision,
						OcclusionDataId = ((UnityEngine.Object)(occlusionData)).GetInstanceID()
					};
					if (!(UnityEngine.Object)(softwareOcclusionOccluderDataAsset) != (UnityEngine.Object)(null))
					{
						reference10 = ref result;
						num = 9;
					}
					else
					{
						reference10 = ref result;
						num = 7;
					}
					break;
				case 2:
					reference7.OccluderDataAssetId = occluderDataAssetId;
					if (!(UnityEngine.Object)(softwareOcclusionOccluderDataAsset) != (UnityEngine.Object)(null))
					{
						reference6 = ref result;
						num = 6;
					}
					else
					{
						reference6 = ref result;
						num = 3;
					}
					break;
				case 3:
					reference4 = ref reference6;
					num2 = ((SoftwareOcclusionOccluderDataAsset)(softwareOcclusionOccluderDataAsset)).Version;
					goto IL_01f1;
				case 4:
					reference5 = ref reference3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021a;
				case 12:
					reference2.OccluderDataVersion = occluderDataVersion;
					if (!(UnityEngine.Object)(softwareOcclusionOccluderDataAsset) != (UnityEngine.Object)(null))
					{
						reference3 = ref result;
						num = 4;
					}
					else
					{
						reference3 = ref result;
						num = 1;
					}
					break;
				case 0:
					{
						reference.OccluderCount = occluderCount;
						result.RendererOccludeeCount = ((SoftwareOcclusionData)(occlusionData)).RendererOccludees.Length;
						result.OccluderStateHash = occluderStateHash;
						result.CameraCullingMask = ((Camera)(_camera)).cullingMask;
						result.CameraPosition = ((Transform)(((UnityEngine.Component)(_camera)).transform)).position;
						result.NearClip = ((Camera)(_camera)).nearClipPlane;
						result.CullingMatrix = ((Camera)(_camera)).cullingMatrix;
						result.RootMatrix = ((Transform)(((UnityEngine.Component)(occlusionData)).transform)).localToWorldMatrix;
						result.ViewMatrix = viewMatrix;
						result.ProjectionMatrix = projectionMatrix;
						result.MaxOccluders = ((SoftwareOcclusionData)(occlusionData)).MaxOccluders;
						result.MaxOccluderTriangles = ((SoftwareOcclusionData)(occlusionData)).MaxOccluderTriangles;
						result.MaxOccluderDistance = ((SoftwareOcclusionData)(occlusionData)).MaxOccluderDistance;
						result.MinOccluderScreenRadius = ((SoftwareOcclusionData)(occlusionData)).MinOccluderScreenRadius;
						result.OccludeeBoundsExpandPixels = ((SoftwareOcclusionData)(occlusionData)).OccludeeBoundsExpandPixels;
						result.OccludeeQueryMode = ((SoftwareOcclusionData)(occlusionData)).OccludeeQueryMode;
						result.InstanceManagerId = instanceOccludeeSource.ManagerId;
						result.InstanceRevision = instanceOccludeeSource.Revision;
						result.InstanceOccludeeCount = instanceOccludeeSource.OccludeeCount;
						return result;
					}
					IL_01f1:
					occluderDataVersion = num2;
					reference2 = ref reference4;
					num = 12;
					break;
					IL_021a:
					occluderDataContentRevision = num3;
					reference8 = ref reference5;
					num = 5;
					break;
					IL_01c8:
					occluderDataAssetId = num4;
					reference7 = ref reference11;
					num = 2;
					break;
					IL_0243:
					occluderCount = num5;
					reference = ref reference12;
					num = 0;
					break;
				}
			}
		}

		private unsafe void FillOccludees(FrameBuffer frame, SoftwareOcclusionData occlusionData, StaticInstanceManager instanceManager)
		{
			int num = 4;
			SoftwareOcclusionRendererOccludeeRecord[] array = default;
			Matrix4x4 matrix4x = default;
			int num4 = default;
			SoftwareOcclusionCameraContext softwareOcclusionCameraContext3 = default;
			int num7 = default;
			SoftwareOcclusionCameraContext softwareOcclusionCameraContext = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				SoftwareOcclusionCameraContext softwareOcclusionCameraContext2;
				int num6;
				int num5;
				switch (num)
				{
				default:
					array = ((SoftwareOcclusionData)(occlusionData)).RendererOccludees;
					matrix4x = ((Transform)(((UnityEngine.Component)(occlusionData)).transform)).localToWorldMatrix;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d3;
				case 7:
					((StaticInstanceManager)(instanceManager)).CopySoftwareOcclusionOccludeeBounds((frame.Occludees), (array.Length));
					goto IL_00ad;
				case 0:
					softwareOcclusionCameraContext2 = softwareOcclusionCameraContext3;
					num6 = num7;
					num5 = 0;
					goto IL_0171;
				case 6:
					if ((UnityEngine.Object)(instanceManager) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00ad;
				case 3:
					(*(NativeArray<SoftwareOcclusionOccludeeBounds>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.Occludees)))[(num4)] = (new SoftwareOcclusionOccludeeBounds(SoftwareOcclusionCameraContext.TransformBounds((((SoftwareOcclusionRendererOccludeeRecord*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[num4])))->LocalBounds), (matrix4x))));
					num4 += 1;
					goto IL_00d3;
				case 1:
				{
					int num8 = array.Length;
					if (!(UnityEngine.Object)(instanceManager) != (UnityEngine.Object)(null))
					{
						num7 = num8;
						softwareOcclusionCameraContext3 = this;
						num = 0;
					}
					else
					{
						num7 = num8;
						softwareOcclusionCameraContext3 = this;
						num = 2;
					}
					break;
				}
				case 2:
					softwareOcclusionCameraContext2 = softwareOcclusionCameraContext3;
					num6 = num7;
					num5 = ((StaticInstanceManager)(instanceManager)).SoftwareOcclusionInstanceOccludeeCount;
					goto IL_0171;
				case 5:
					num = ((num4 < array.Length) ? 3 : 6);
					break;
				case 8:
					{
						((SoftwareOcclusionCameraContext)(softwareOcclusionCameraContext)).SetOccludeeCounts((num2), (num3));
						return;
					}
					IL_0171:
					num3 = num5;
					num2 = num6;
					softwareOcclusionCameraContext = softwareOcclusionCameraContext2;
					num = 8;
					break;
					IL_00ad:
					num = 1;
					break;
					IL_00d3:
					num = 5;
					break;
				}
			}
		}

		private unsafe int SelectOccluders(FrameBuffer frame, SoftwareOcclusionData occlusionData)
		{
			int num = 12;
			int num9 = default;
			GameObject gameObject = default;
			Bounds bounds = default;
			SoftwareOcclusionOccluderRecord[] array = default;
			int num4 = default;
			Matrix4x4 matrix4x = default;
			int num10 = default;
			object obj2 = default;
			Vector3 vector2 = default;
			float num7 = default;
			float num8 = default;
			float num11 = default;
			int num3 = default;
			OccluderCandidate occluderCandidate = default;
			int num2 = default;
			GameObject[] array2 = default;
			while (true)
			{
				Vector3 vector;
				object obj;
				switch (num)
				{
				case 11:
					num = ((num9 >= ((NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.SelectedOccluders)))->Length) ? 18 : 19);
					break;
				case 5:
					if (((GameObject)(gameObject)).activeInHierarchy)
					{
						num = 21;
						break;
					}
					goto IL_0372;
				case 0:
					bounds = SoftwareOcclusionCameraContext.TransformBounds((array[num4].LocalBounds), (matrix4x));
					if (GeometryUtility.TestPlanesAABB((_frustumPlanes), (bounds)))
					{
						num = 16;
						break;
					}
					goto IL_0372;
				case 20:
					num10 = ExprUtility.Add((num10), (1));
					goto IL_0232;
				case 7:
					gameObject = (GameObject)obj2;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0372;
				default:
					num9 = 0;
					goto IL_0087;
				case 16:
				{
					float num5 = 240918158;
					vector = (((Bounds*)((nint)(&bounds)))->center) - (vector2);
					float num6 = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
					vector = ((Bounds*)((nint)(&bounds)))->extents;
					num7 = Mathf.Max((num5), (ExprUtility.Subtract((num6), (((Vector3*)((nint)(&vector)))->sqrMagnitude))));
					if (!(num7 > num8))
					{
						num = 9;
						break;
					}
					goto IL_0372;
				}
				case 9:
					vector = ((Bounds*)((nint)(&bounds)))->extents;
					num11 = ((Vector3*)((nint)(&vector)))->magnitude / Mathf.Sqrt((num7));
					if (!(num11 < ((SoftwareOcclusionData)(occlusionData)).MinOccluderScreenRadius))
					{
						num = 17;
						break;
					}
					goto IL_0372;
				case 6:
					num = ((num10 < _occluderCandidates.Count) ? 3 : 14);
					break;
				case 2:
					if (ExprUtility.Add((num3), (occluderCandidate.TriangleCount)) <= ((SoftwareOcclusionData)(occlusionData)).MaxOccluderTriangles)
					{
						num = 8;
						break;
					}
					goto IL_0118;
				case 3:
					occluderCandidate = _occluderCandidates[num10];
					if (num2 < ((SoftwareOcclusionData)(occlusionData)).MaxOccluders)
					{
						num = 2;
						break;
					}
					goto IL_0118;
				case 18:
					_occluderCandidates.Clear();
					GeometryUtility.CalculateFrustumPlanes((Camera)(_camera), (_frustumPlanes));
					array = ((SoftwareOcclusionOccluderDataAsset)(((SoftwareOcclusionData)(occlusionData)).OccluderDataAsset)).Occluders;
					array2 = ((SoftwareOcclusionData)(occlusionData)).OccluderObjects;
					matrix4x = ((Transform)(((UnityEngine.Component)(occlusionData)).transform)).localToWorldMatrix;
					vector2 = ((Transform)(((UnityEngine.Component)(_camera)).transform)).position;
					num8 = ((SoftwareOcclusionData)(occlusionData)).MaxOccluderDistance * ((SoftwareOcclusionData)(occlusionData)).MaxOccluderDistance;
					num4 = 0;
					goto IL_0360;
				case 10:
					obj = array2[num4];
					goto IL_0559;
				case 17:
					_occluderCandidates.Add(new OccluderCandidate
					{
						Index = num4,
						TriangleCount = ExprUtility.Divide((array[num4].IndexCount), (3)),
						Weight = num11 + -606114301 / num7
					});
					goto IL_0372;
				case 21:
					if ((((Camera)(_camera)).cullingMask & ((1) << (((GameObject)(gameObject)).layer & (31)))) != 0)
					{
						num = 0;
						break;
					}
					goto IL_0372;
				case 8:
					(*(NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.SelectedOccluders)))[(occluderCandidate.Index)] = (((byte)(1)));
					num2 += 1;
					num3 += occluderCandidate.TriangleCount;
					goto IL_0118;
				case 15:
					_occluderCandidates.Sort(s_occluderCandidateComparison);
					num2 = 0;
					num3 = 0;
					num10 = 0;
					goto IL_0232;
				case 19:
					(*(NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.SelectedOccluders)))[(num9)] = (((byte)(0)));
					num9 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0087;
				case 1:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0360;
				case 4:
					if (num4 < array2.Length)
					{
						num = 10;
						break;
					}
					obj = null;
					goto IL_0559;
				case 13:
					num = ((num4 >= array.Length) ? 15 : 4);
					break;
				case 14:
					{
						((SoftwareOcclusionCameraContext)(this)).SetSelectedOccluderCounts((num2), (num3));
						return num2;
					}
					IL_0087:
					num = 11;
					break;
					IL_0559:
					obj2 = obj;
					num = 7;
					break;
					IL_0360:
					num = 13;
					break;
					IL_0118:
					num = 20;
					break;
					IL_0232:
					num = 6;
					break;
					IL_0372:
					num = 1;
					break;
				}
			}
		}

		private unsafe void ApplyRendererVisibility(FrameBuffer frame, bool synchronousFallback)
		{
			Renderer renderer = default;
			int rendererOccludeeCount = default;
			int num3 = default;
			int num2 = default;
			SoftwareOcclusionRendererOccludeeRecord[] array = default;
						goto __obf_state_66_default;
			__obf_state_66_9:
				if (!((Renderer)(renderer)).forceRenderingOff)
				{
					goto __obf_state_66_5;
				}
				goto IL_0210;
			__obf_state_66_10:
				if (((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_66_9;
				}
				goto IL_0210;
			__obf_state_66_8:
				rendererOccludeeCount = frame.RendererOccludeeCount;
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_010b;
			__obf_state_66_0:
				if (num3 >= frame.InstanceOccludeeCount)
				{
					return;
				}
				goto __obf_state_66_7;
			__obf_state_66_4:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_010b;
			__obf_state_66_14:
				if ((*(NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.Visibility)))[(num2)] == 0)
				{
					goto __obf_state_66_3;
				}
				goto IL_0210;
			__obf_state_66_11:
				if (((Renderer)(renderer)).enabled)
				{
					goto __obf_state_66_10;
				}
				goto IL_0210;
			__obf_state_66_7:
				if ((*(NativeArray<byte>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.Visibility)))[(rendererOccludeeCount + num3)] == 0)
				{
					goto __obf_state_66_12;
				}
				goto IL_0064;
			__obf_state_66_default:
				((SoftwareOcclusionCameraContext)(this)).BeginVisibilityStatistics();
				((SoftwareOcclusionCameraContext)(this)).SetFrustumCandidateCount(((*(NativeArray<int>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.FrustumCandidateCount)))[(0)]));
				if (((SoftwareOcclusionData)(_occlusionData)).CullOrdinaryRenderers)
				{
					goto __obf_state_66_13;
				}
				goto IL_00ff;
			__obf_state_66_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0117;
			__obf_state_66_2:
				if (num2 < array.Length)
				{
					goto __obf_state_66_14;
				}
				goto IL_00ff;
			__obf_state_66_5:
				_modifiedRenderers.Add(renderer);
				((Renderer)(renderer)).forceRenderingOff = (((byte)(1))) != 0;
				((SoftwareOcclusionCameraContext)(this)).RecordOccludedRenderer();
				goto IL_0210;
			__obf_state_66_3:
				renderer = ((SoftwareOcclusionRendererOccludeeRecord*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[num2])))->Renderer;
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_66_11;
				}
				goto IL_0210;
			__obf_state_66_12:
				((SoftwareOcclusionCameraContext)(this)).RecordOccludedInstance();
				goto IL_0064;
			__obf_state_66_13:
				{
					array = ((SoftwareOcclusionData)(_occlusionData)).RendererOccludees;
					num2 = 0;
					goto IL_0117;
				}
			IL_0117:
				goto __obf_state_66_2;
			IL_00ff:
				goto __obf_state_66_8;
			IL_010b:
				goto __obf_state_66_0;
			IL_0064:
				goto __obf_state_66_4;
			IL_0210:
				goto __obf_state_66_1;


		}

		private void RecordPendingJobCompletion()
		{
			ref int pendingJobCompletionCount = ref Statistics.PendingJobCompletionCount;
			pendingJobCompletionCount = ExprUtility.Add((pendingJobCompletionCount), (1));
		}

		private void RecordDiscardedPendingResult()
		{
			ref int discardedPendingResultCount = ref Statistics.DiscardedPendingResultCount;
			discardedPendingResultCount = ExprUtility.Add((discardedPendingResultCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		private void RecordIncompleteJob()
		{
			ref int incompleteJobCount = ref Statistics.IncompleteJobCount;
			incompleteJobCount = ExprUtility.Add((incompleteJobCount), (1));
		}

		private void SetResultAge(int ageFrames)
		{
			Statistics.LastResultAgeFrames = ageFrames;
		}

		private void RecordHistoryInvalidation()
		{
			Statistics.HistoryInvalidationCount += 1;
		}

		private void RecordNoValidResult()
		{
			Statistics.NoValidResultCount += 1;
		}

		private void RecordJobSubmission()
		{
			Statistics.JobSubmissionCount += 1;
		}

		private void RecordSynchronousFallback()
		{
			ref int synchronousFallbackCount = ref Statistics.SynchronousFallbackCount;
			synchronousFallbackCount = ExprUtility.Add((synchronousFallbackCount), (1));
		}

		private void RecordResourceRebuild()
		{
			ref int resourceRebuildCount = ref Statistics.ResourceRebuildCount;
			resourceRebuildCount = ExprUtility.Add((resourceRebuildCount), (1));
		}

		private void SetOccludeeCounts(int rendererCount, int instanceCount)
		{
			Statistics.RendererOccludeeCount = rendererCount;
			Statistics.InstanceOccludeeCount = instanceCount;
		}

		private void SetSelectedOccluderCounts(int occluderCount, int triangleCount)
		{
			Statistics.SelectedOccluders = occluderCount;
			Statistics.SelectedTriangles = triangleCount;
		}

		private void SetFrustumCandidateCount(int candidateCount)
		{
			Statistics.FrustumCandidateCount = candidateCount;
		}

		private void BeginVisibilityStatistics()
		{
			Statistics.OccludedRendererCount = 0;
			Statistics.OccludedInstanceCount = 0;
		}

		private void RecordOccludedRenderer()
		{
			Statistics.OccludedRendererCount += 1;
		}

		private void RecordOccludedInstance()
		{
			ref int occludedInstanceCount = ref Statistics.OccludedInstanceCount;
			occludedInstanceCount = ExprUtility.Add((occludedInstanceCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		private unsafe static bool IsSnapshotValid(Snapshot snapshot, Snapshot current)
		{
						goto __obf_state_67_default;
			__obf_state_67_10:
				if (snapshot.BakedContentRevision == current.BakedContentRevision)
				{
					goto __obf_state_67_20;
				}
				goto IL_038a;
			__obf_state_67_19:
				if (snapshot.CameraCullingMask == current.CameraCullingMask)
				{
					goto __obf_state_67_16;
				}
				goto IL_038a;
			__obf_state_67_22:
				if (((Matrix4x4*)((nint)(&snapshot.ProjectionMatrix)))->Equals((current.ProjectionMatrix)))
				{
					goto __obf_state_67_25;
				}
				goto IL_038a;
			__obf_state_67_8:
				if (snapshot.OcclusionDataId == current.OcclusionDataId)
				{
					goto __obf_state_67_18;
				}
				goto IL_038a;
			__obf_state_67_21:
				if (snapshot.NearClip.Equals(current.NearClip))
				{
					goto __obf_state_67_24;
				}
				goto IL_038a;
			__obf_state_67_6:
				if (snapshot.OccluderDataContentRevision == current.OccluderDataContentRevision)
				{
					goto __obf_state_67_10;
				}
				goto IL_038a;
			__obf_state_67_3:
				if (snapshot.Revision == current.Revision)
				{
					goto __obf_state_67_8;
				}
				goto IL_038a;
			__obf_state_67_4:
				if (snapshot.OccludeeBoundsExpandPixels == current.OccludeeBoundsExpandPixels)
				{
					goto __obf_state_67_7;
				}
				goto IL_038a;
			__obf_state_67_2:
				if (((Matrix4x4*)((nint)(&snapshot.ViewMatrix)))->Equals((current.ViewMatrix)))
				{
					goto __obf_state_67_22;
				}
				goto IL_038a;
			__obf_state_67_15:
				if (snapshot.MaxOccluderDistance.Equals(current.MaxOccluderDistance))
				{
					goto __obf_state_67_9;
				}
				goto IL_038a;
			__obf_state_67_25:
				if (snapshot.MaxOccluders == current.MaxOccluders)
				{
					goto __obf_state_67_12;
				}
				goto IL_038a;
			__obf_state_67_7:
				if (snapshot.OccludeeQueryMode == current.OccludeeQueryMode)
				{
					goto __obf_state_67_1;
				}
				goto IL_038a;
			__obf_state_67_default:
				if (snapshot.Frame <= current.Frame)
				{
					goto __obf_state_67_3;
				}
				goto IL_038a;
			__obf_state_67_5:
				if (snapshot.OccluderStateHash == current.OccluderStateHash)
				{
					goto __obf_state_67_19;
				}
				goto IL_038a;
			__obf_state_67_13:
				return snapshot.InstanceOccludeeCount == current.InstanceOccludeeCount;
			__obf_state_67_23:
				if (snapshot.OccluderDataVersion == current.OccluderDataVersion)
				{
					goto __obf_state_67_6;
				}
				goto IL_038a;
			__obf_state_67_24:
				if (((Matrix4x4*)((nint)(&snapshot.CullingMatrix)))->Equals((current.CullingMatrix)))
				{
					goto __obf_state_67_14;
				}
				goto IL_038a;
			__obf_state_67_20:
				if (snapshot.OccluderCount == current.OccluderCount)
				{
					goto __obf_state_67_26;
				}
				goto IL_038a;
			__obf_state_67_1:
				if (snapshot.InstanceManagerId == current.InstanceManagerId)
				{
					goto __obf_state_67_17;
				}
				goto IL_038a;
			__obf_state_67_16:
				if (((Vector3*)((nint)(&snapshot.CameraPosition)))->Equals((current.CameraPosition)))
				{
					goto __obf_state_67_21;
				}
				goto IL_038a;
			__obf_state_67_9:
				if (snapshot.MinOccluderScreenRadius.Equals(current.MinOccluderScreenRadius))
				{
					goto __obf_state_67_4;
				}
				goto IL_038a;
			__obf_state_67_12:
				if (snapshot.MaxOccluderTriangles == current.MaxOccluderTriangles)
				{
					goto __obf_state_67_15;
				}
				goto IL_038a;
			__obf_state_67_17:
				if (snapshot.InstanceRevision == current.InstanceRevision)
				{
					goto __obf_state_67_13;
				}
				goto IL_038a;
			__obf_state_67_14:
				if (((Matrix4x4*)((nint)(&snapshot.RootMatrix)))->Equals((current.RootMatrix)))
				{
					goto __obf_state_67_2;
				}
				goto IL_038a;
			__obf_state_67_18:
				if (snapshot.OccluderDataAssetId == current.OccluderDataAssetId)
				{
					goto __obf_state_67_23;
				}
				goto IL_038a;
			__obf_state_67_26:
				if (snapshot.RendererOccludeeCount == current.RendererOccludeeCount)
				{
					goto __obf_state_67_5;
				}
				goto IL_038a;
			__obf_state_67_11:
				{
					return (byte)(0) != 0;
				}
			IL_038a:
				goto __obf_state_67_11;


		}

		private ulong ComputeOccluderStateHash(SoftwareOcclusionData occlusionData)
		{
			int num = 4;
			int num8 = default;
			int num16 = default;
			long num20 = default;
			GameObject gameObject = default;
			long num10 = default;
			long num11 = default;
			int num12 = default;
			object obj2 = default;
			GameObject[] array = default;
			long num3 = default;
			ulong num5 = default;
			long num13 = default;
			int num14 = default;
			long num6 = default;
			int num7 = default;
			while (true)
			{
				long num19;
				int num21;
				long num17;
				int num18;
				long num9;
				object obj;
				long num2;
				int num4;
				switch (num)
				{
				case 8:
					if (num8 < num16)
					{
						num = 6;
						continue;
					}
					return num5;
				case 9:
					num19 = num20;
					num21 = ((UnityEngine.Object)(gameObject)).GetInstanceID();
					goto IL_029e;
				case 7:
					num17 = num10;
					num18 = 1;
					goto IL_02d8;
				case 13:
					num5 = SoftwareOcclusionCameraContext.AddHashValue(((ulong)num11), (num12), ((ulong)(6901114197204196789L * -838253881)));
					num9 = (long)num5;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num10 = num9;
						num = 12;
						continue;
					}
					goto IL_02bc;
				case 11:
				{
					gameObject = (GameObject)obj2;
					ulong num22 = num5;
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num20 = (long)num22;
						num = 5;
					}
					else
					{
						num20 = (long)num22;
						num = 9;
					}
					continue;
				}
				case 6:
					if (num8 >= array.Length)
					{
						obj = null;
						goto IL_0274;
					}
					num = 3;
					continue;
				case 0:
					num2 = num3;
					num4 = ((GameObject)(gameObject)).layer;
					break;
				case 3:
					obj = array[num8];
					goto IL_0274;
				default:
					num5 = (ulong)-2078137563;
					num5 = SoftwareOcclusionCameraContext.AddHashValue((num5), (((Camera)(_camera)).cullingMask), ((ulong)(6901114197204196789L * -838253881)));
					array = ((SoftwareOcclusionData)(occlusionData)).OccluderObjects;
					num16 = ((SoftwareOcclusionOccluderDataAsset)(((SoftwareOcclusionData)(occlusionData)).OccluderDataAsset)).Occluders.Length;
					num5 = SoftwareOcclusionCameraContext.AddHashValue((num5), (num16), ((ulong)ExprUtility.Multiply((6901114197204196789L), (-838253881))));
					num8 = 0;
					goto IL_0195;
				case 5:
					num19 = num20;
					num21 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029e;
				case 1:
					num17 = num10;
					num18 = 0;
					goto IL_02d8;
				case 2:
				{
					num5 = SoftwareOcclusionCameraContext.AddHashValue(((ulong)num13), (num14), ((ulong)(6901114197204196789L * -838253881)));
					ulong num15 = num5;
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num3 = (long)num15;
						num = 10;
					}
					else
					{
						num3 = (long)num15;
						num = 0;
					}
					continue;
				}
				case 12:
					num9 = num10;
					if (!((GameObject)(gameObject)).activeInHierarchy)
					{
						goto IL_02bc;
					}
					num10 = num9;
					num = 7;
					continue;
				case 14:
					num5 = SoftwareOcclusionCameraContext.AddHashValue(((ulong)num6), (num7), ((ulong)(6901114197204196789L * -838253881)));
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0195;
				case 10:
					{
						num2 = num3;
						num4 = -1;
						break;
					}
					IL_02bc:
					num10 = num9;
					num = 1;
					continue;
					IL_0195:
					num = 8;
					continue;
					IL_0274:
					obj2 = obj;
					num = 11;
					continue;
					IL_02d8:
					num14 = num18;
					num13 = num17;
					num = 2;
					continue;
					IL_029e:
					num12 = num21;
					num11 = num19;
					num = 13;
					continue;
				}
				num7 = num4;
				num6 = num2;
				num = 14;
			}
		}

		private static ulong AddHashValue(ulong hash, int value, ulong prime)
		{
			hash ^= (uint)value;
			return hash * prime;
		}

		private static int CompareOccluderCandidates(OccluderCandidate left, OccluderCandidate right)
		{
			return right.Weight.CompareTo(left.Weight);
		}

		private unsafe static Bounds TransformBounds(Bounds bounds, Matrix4x4 matrix)
		{
			Vector3 center = ((Matrix4x4*)((nint)(&matrix)))->MultiplyPoint3x4((((Bounds*)((nint)(&bounds)))->center));
			Vector3 vector = ((Bounds*)((nint)(&bounds)))->extents;
			Vector3 vector2 = ((Matrix4x4*)((nint)(&matrix)))->MultiplyVector((new Vector3(vector.x, 1913848805, 1913848805)));
			Vector3 vector3 = ((Matrix4x4*)((nint)(&matrix)))->MultiplyVector((new Vector3(1913848805, vector.y, 1913848805)));
			Vector3 vector4 = ((Matrix4x4*)((nint)(&matrix)))->MultiplyVector((new Vector3(1913848805, 1913848805, vector.z)));
			Vector3 vector5 = new Vector3(ExprUtility.Add((ExprUtility.Add((Mathf.Abs((vector2.x))), (Mathf.Abs((vector3.x))))), (Mathf.Abs((vector4.x)))), Mathf.Abs((vector2.y)) + Mathf.Abs((vector3.y)) + Mathf.Abs((vector4.y)), ExprUtility.Add((Mathf.Abs((vector2.z)) + Mathf.Abs((vector3.z))), (Mathf.Abs((vector4.z)))));
			return new Bounds(center, (vector5) * (-1492999995));
		}

		private static float4x4 ToFloat4x4(Matrix4x4 matrix)
		{
			return new float4x4(new float4(matrix.m00, matrix.m10, matrix.m20, matrix.m30), new float4(matrix.m01, matrix.m11, matrix.m21, matrix.m31), new float4(matrix.m02, matrix.m12, matrix.m22, matrix.m32), new float4(matrix.m03, matrix.m13, matrix.m23, matrix.m33));
		}
	}
}
