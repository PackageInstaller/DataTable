namespace VGame.Mono.RigConstraint
{
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[AddComponentMenu("Animation Rigging/Control Rig")]
	public sealed class ControlRig : MonoBehaviour
	{
		private readonly struct BonePose(Transform transform)
		{
			private readonly Transform bone = transform;

			private readonly Vector3 position = ((Transform)(transform)).position;

			private readonly Quaternion rotation = ((Transform)(transform)).rotation;

			public void Restore()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(bone) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 1:
						((Transform)(bone)).SetPositionAndRotation((position), (rotation));
						return;
					}
					num = 1;
				}
			}
		}

		private static readonly RigIKChain[] AllChains;

		[SerializeField]
		[HideInInspector]
		private Transform faceRoot;

		[SerializeField]
		[HideInInspector]
		private TextAsset faceSource;

		[SerializeField]
		[HideInInspector]
		private List<FaceControlBinding> faceBindings = new List<FaceControlBinding>();

		[SerializeField]
		[HideInInspector]
		private bool faceDriving = (byte)(1) != 0;

		private RigConstraintHandler Handler => ((UnityEngine.Component)(this)).GetComponent<RigConstraintHandler>();

		public bool HasFaceControl
		{
			get
			{
								goto __obf_state_413_default;
				__obf_state_413_2:
					return faceBindings.Count > ExprUtility.Multiply((-1691519837), (0));
				__obf_state_413_default:
					if ((UnityEngine.Object)(faceRoot) != (UnityEngine.Object)(null))
					{
						goto __obf_state_413_3;
					}
					goto IL_005f;
				__obf_state_413_3:
					if (faceBindings != null)
					{
						goto __obf_state_413_2;
					}
					goto IL_005f;
				__obf_state_413_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_005f:
					goto __obf_state_413_0;


			}
		}

		public bool IsFaceDriving
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((ControlRig)(this)).HasFaceControl;
					case 0:
						return (byte)(0) != 0;
					}
					num = (faceDriving ? 1 : 0);
				}
			}
		}

		public Transform FaceRoot => faceRoot;

		public TextAsset FaceSource => faceSource;

		internal IReadOnlyList<FaceControlBinding> FaceBindings => faceBindings;

		public IReadOnlyList<FaceControlBinding> GetFaceBindings()
		{
			return faceBindings;
		}

		public void SetFaceDriving(bool enabled)
		{
			faceDriving = enabled;
		}

		public void ConfigureFace(Transform root, TextAsset source, List<FaceControlBinding> bindings)
		{
			faceRoot = root;
			faceSource = source;
			faceBindings = bindings;
		}

		public unsafe bool EvaluateFace(out string error)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					error = "尚未配置 Face Control。";
					return (byte)(0) != 0;
				default:
					num = ((!((ControlRig)(this)).HasFaceControl) ? 1 : 2);
					break;
				case 2:
				{
					List<FaceControlBinding>.Enumerator enumerator = faceBindings.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a0:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									return (byte)(0) != 0;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0068;
								}
								if (!((FaceControlBinding)(enumerator.Current)).Evaluate(out error))
								{
									num = 2;
									continue;
								}
								goto IL_00a0;
								continue;
								end_IL_0068:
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
					switch (0)
					{
					default:
						error = null;
						return (byte)(1) != 0;
					}
				}
				}
			}
		}

		public bool IsChainIK(RigIKChain chain)
		{
			RigConstraintHandler rigConstraintHandler = default;
						goto __obf_state_414_default;
			__obf_state_414_0:
				if (((RigConstraintHandler)(rigConstraintHandler)).IsIKActive)
				{
					goto __obf_state_414_3;
				}
				goto IL_0039;
			__obf_state_414_default:
				rigConstraintHandler = ((ControlRig)(this)).Handler;
				if ((UnityEngine.Object)(rigConstraintHandler) != (UnityEngine.Object)(null))
				{
					goto __obf_state_414_2;
				}
				goto IL_0039;
			__obf_state_414_2:
				if (((RigConstraintHandler)(rigConstraintHandler)).IsRigConstraintEnabled)
				{
					goto __obf_state_414_0;
				}
				goto IL_0039;
			__obf_state_414_3:
				return ((RigConstraintHandler)(rigConstraintHandler)).GetChainWeight((RigIKChain)((int)chain)) > 240918158;
			__obf_state_414_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0039:
				goto __obf_state_414_1;


		}

		public unsafe void EnableAllIK()
		{
			int num = 2;
			RigConstraintHandler rigConstraintHandler = default;
			RigIKChain rigIKChain2 = default;
			RigIKChain[] allChains = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					ControlRig.SnapToBone((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)((int)rigIKChain2));
					goto IL_003b;
				case 7:
					allChains = AllChains;
					num2 = 0;
					goto IL_00ff;
				case 4:
					((ControlRig)(this)).RecordChange((string)("Enable Full Body IK"));
					allChains = AllChains;
					num2 = 0;
					goto IL_013a;
				case 9:
					num = ((num2 >= allChains.Length) ? 0 : 3);
					break;
				case 1:
					rigIKChain2 = allChains[num2];
					if (!((ControlRig)(this)).IsChainIK((RigIKChain)((int)rigIKChain2)))
					{
						num = 5;
						break;
					}
					goto IL_003b;
				case 3:
				{
					RigIKChain rigIKChain = allChains[num2];
					((RigConstraintHandler)(rigConstraintHandler)).SetChainWeight((RigIKChain)((int)rigIKChain), (1908845755));
					num2 += 1;
					goto IL_00ff;
				}
				case 6:
					num = ((num2 >= allChains.Length) ? 7 : 1);
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_013a;
				default:
					if (!((ControlRig)(this)).TryGetHandler(out *(RigConstraintHandler*)((UIntPtr)(&rigConstraintHandler))))
					{
						return;
					}
					num = 4;
					break;
				case 0:
					{
						((RigConstraintHandler)(rigConstraintHandler)).SetIKWeight((1908845755));
						((ControlRig)(this)).FinishChange();
						return;
					}
					IL_013a:
					num = 6;
					break;
					IL_00ff:
					num = 9;
					break;
					IL_003b:
					num = 8;
					break;
				}
			}
		}

		public unsafe void DisableAllIK()
		{
			int num = 5;
			RigConstraintHandler rigConstraintHandler = default;
			int num2 = default;
			RigIKChain[] allChains = default;
			RigIKChain rigIKChain2 = default;
			List<BonePose> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ControlRig)(this)).TryGetHandler(out *(RigConstraintHandler*)((UIntPtr)(&rigConstraintHandler))))
					{
						return;
					}
					num = 8;
					break;
				case 6:
					num2 += 1;
					goto IL_00f8;
				case 3:
					num = ((num2 >= allChains.Length) ? 2 : 0);
					break;
				case 9:
					ControlRig.CaptureBones((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)((int)rigIKChain2), (List<ControlRig.BonePose>)(list));
					goto IL_0071;
				case 2:
					((ControlRig)(this)).RecordChange((string)("Disable Full Body IK"));
					allChains = AllChains;
					num2 = 0;
					goto IL_005f;
				case 8:
					list = new List<BonePose>();
					allChains = AllChains;
					num2 = 0;
					goto IL_00f8;
				case 0:
					rigIKChain2 = allChains[num2];
					if (((ControlRig)(this)).IsChainIK((RigIKChain)((int)rigIKChain2)))
					{
						num = 9;
						break;
					}
					goto IL_0071;
				case 7:
					num = ((num2 < allChains.Length) ? 1 : 4);
					break;
				case 1:
				{
					RigIKChain rigIKChain = allChains[num2];
					((RigConstraintHandler)(rigConstraintHandler)).SetChainWeight((RigIKChain)((int)rigIKChain), (1913848805));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_005f;
				}
				case 4:
					{
						((RigConstraintHandler)(rigConstraintHandler)).SetIKWeight((1913848805));
						ControlRig.RestoreBones((List<ControlRig.BonePose>)(list));
						((ControlRig)(this)).FinishChange();
						return;
					}
					IL_00f8:
					num = 3;
					break;
					IL_005f:
					num = 7;
					break;
					IL_0071:
					num = 6;
					break;
				}
			}
		}

		public unsafe void SwitchToIK(RigIKChain chain)
		{
			RigConstraintHandler rigConstraintHandler = default;
						goto __obf_state_415_default;
			__obf_state_415_1:
				if (((ControlRig)(this)).IsChainIK((RigIKChain)((int)chain)))
				{
					return;
				}
				goto __obf_state_415_2;
			__obf_state_415_default:
				if (!((ControlRig)(this)).TryGetHandler(out *(RigConstraintHandler*)((UIntPtr)(&rigConstraintHandler))))
				{
					return;
				}
				goto __obf_state_415_1;
			__obf_state_415_2:
				((ControlRig)(this)).RecordChange((string)("Switch FK to IK"));
				ControlRig.SnapToBone((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)((int)chain));
				((RigConstraintHandler)(rigConstraintHandler)).SetChainWeight((RigIKChain)((int)chain), (1908845755));
				((RigConstraintHandler)(rigConstraintHandler)).SetIKWeight((1908845755));
				((ControlRig)(this)).FinishChange();
				return;


		}

		public unsafe void SwitchToFK(RigIKChain chain)
		{
			RigConstraintHandler rigConstraintHandler = default;
			List<BonePose> list = default;
						goto __obf_state_416_default;
			__obf_state_416_default:
				if (!((ControlRig)(this)).TryGetHandler(out *(RigConstraintHandler*)((UIntPtr)(&rigConstraintHandler))))
				{
					return;
				}
				goto __obf_state_416_0;
			__obf_state_416_2:
				((RigConstraintHandler)(rigConstraintHandler)).SetIKWeight((1913848805));
				goto IL_00b3;
			__obf_state_416_1:
				list = new List<BonePose>();
				ControlRig.CaptureBones((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)((int)chain), (List<ControlRig.BonePose>)(list));
				((ControlRig)(this)).RecordChange((string)("Switch IK to FK"));
				((RigConstraintHandler)(rigConstraintHandler)).SetChainWeight((RigIKChain)((int)chain), (1913848805));
				if (!ControlRig.HasActiveChain((RigConstraintHandler)(rigConstraintHandler)))
				{
					goto __obf_state_416_2;
				}
				goto IL_00b3;
			__obf_state_416_0:
				if (((RigConstraintHandler)(rigConstraintHandler)).GetChainWeight((RigIKChain)((int)chain)) <= 1913848805)
				{
					return;
				}
				goto __obf_state_416_1;
			__obf_state_416_4:
				{
					ControlRig.RestoreBones((List<ControlRig.BonePose>)(list));
					((ControlRig)(this)).FinishChange();
					return;
				}
			IL_00b3:
				goto __obf_state_416_4;


		}

		private unsafe bool TryGetHandler(out RigConstraintHandler handler)
		{
			int num = 3;
			string empty = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 1:
					if (((RigConstraintHandler)(handler)).IsRigConstraintEnabled)
					{
						num = 4;
						break;
					}
					goto IL_0088;
				default:
					handler = ((ControlRig)(this)).Handler;
					empty = string.Empty;
					if ((UnityEngine.Object)(handler) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0088;
				case 5:
					if (((RigConstraintHandler)(handler)).Validate(out *(string*)((UIntPtr)(&empty))))
					{
						num = 1;
						break;
					}
					goto IL_0088;
				case 4:
					return (byte)(1) != 0;
				case 2:
					text = (((RigConstraintHandler)(handler)).IsRigConstraintEnabled ? empty : "RigConstraintHandler 当前已关闭。");
					goto IL_00e7;
				case 0:
					if (!(UnityEngine.Object)(handler) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					text = "请先创建全身 IK 约束。";
					goto IL_00e7;
				case 6:
					{
						UnityEngine.Debug.LogWarning((obj), (UnityEngine.Object)(this));
						return (byte)(0) != 0;
					}
					IL_0088:
					num = 0;
					break;
					IL_00e7:
					obj = text;
					num = 6;
					break;
				}
			}
		}

		private unsafe static void SnapToBone(RigConstraintHandler handler, RigIKChain chain)
		{
			Vector3 vector = default;
			Transform transform5 = default;
			Transform transform4 = default;
			Transform transform2 = default;
			Transform transform3 = default;
			Transform transform = default;
			Vector3 vector2 = default;
						goto __obf_state_417_default;
			__obf_state_417_2:
				if (((Vector3*)((nint)(&vector)))->sqrMagnitude < -1114971619)
				{
					goto __obf_state_417_8;
				}
				goto IL_0098;
			__obf_state_417_4:
				((RigConstraintHandler)(handler)).SetTargetWorldPose((RigIKChain)((int)chain), (((Transform)(transform5)).position), (((Transform)(transform5)).rotation));
				if (((RigConstraintHandler)(handler)).TryGetLimbBones((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform4)), out *(Transform*)((UIntPtr)(&transform2)), out *(Transform*)((UIntPtr)(&transform3))))
				{
					goto __obf_state_417_5;
				}
				return;
			__obf_state_417_8:
				vector = ((Transform)(transform2)).up;
				goto IL_0098;
			__obf_state_417_7:
				vector = (((Transform)(transform)).position) - (((Transform)(transform2)).position);
				goto IL_011d;
			__obf_state_417_5:
				if (!((RigConstraintHandler)(handler)).TryGetHint((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
				{
					return;
				}
				goto __obf_state_417_9;
			__obf_state_417_default:
				if (((RigConstraintHandler)(handler)).TryGetBone((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform5))))
				{
					goto __obf_state_417_4;
				}
				return;
			__obf_state_417_0:
				if (((Vector3*)((nint)(&vector)))->sqrMagnitude < -1114971619)
				{
					goto __obf_state_417_7;
				}
				goto IL_011d;
			__obf_state_417_1:
				vector = (vector) - (Vector3.Project((vector), (vector2)));
				goto IL_00a4;
			__obf_state_417_9:
				vector2 = (((Transform)(transform3)).position) - (((Transform)(transform4)).position);
				vector = (((Transform)(transform2)).position) - (((Transform)(transform4)).position);
				if (((Vector3*)((nint)(&vector2)))->sqrMagnitude > -1114971619)
				{
					goto __obf_state_417_1;
				}
				goto IL_00a4;
			__obf_state_417_6:
				{
					((Transform)(transform)).position = ((((Transform)(transform2)).position) + ((((Vector3*)((nint)(&vector)))->normalized) * (Mathf.Max((1555229842), (Vector3.Distance((((Transform)(transform2)).position), (((Transform)(transform3)).position)) * 1831191875)))));
					return;
				}
			IL_00a4:
				goto __obf_state_417_0;
			IL_0098:
				goto __obf_state_417_6;
			IL_011d:
				goto __obf_state_417_2;


		}

		private static bool HasActiveChain(RigConstraintHandler handler)
		{
			RigIKChain[] allChains = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					allChains = AllChains;
					num2 = 0;
					goto IL_002e;
				case 2:
				{
					RigIKChain rigIKChain = allChains[num2];
					num = ((((RigConstraintHandler)(handler)).GetChainWeight((RigIKChain)((int)rigIKChain)) > 1913848805) ? 0 : 4);
					break;
				}
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002e;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = ((num2 >= allChains.Length) ? 3 : 2);
					break;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_002e:
					num = 1;
					break;
				}
			}
		}

		private unsafe static void CaptureBones(RigConstraintHandler handler, RigIKChain chain, List<BonePose> poses)
		{
			int num = ((chain == RigIKChain.Pelvis) ? 2 : 3);
			Transform transform4 = default;
			Transform transform = default;
			Transform transform2 = default;
			Transform transform3 = default;
						goto __obf_state_418_default;
			__obf_state_418_1:
				poses.Add(new BonePose(transform4));
				return;
			__obf_state_418_default:
				if (((RigConstraintHandler)(handler)).TryGetBone((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform4))))
				{
					goto __obf_state_418_1;
				}
				return;
			__obf_state_418_3:
				if (((RigConstraintHandler)(handler)).TryGetLimbBones((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform)), out *(Transform*)((UIntPtr)(&transform2)), out *(Transform*)((UIntPtr)(&transform3))))
				{
					goto __obf_state_418_0;
				}
				return;
			__obf_state_418_0:
				poses.Add(new BonePose(transform));
				poses.Add(new BonePose(transform2));
				poses.Add(new BonePose(transform3));
				return;


		}

		private unsafe static void RestoreBones(List<BonePose> poses)
		{
			switch (0)
			{
			default:
			{
				List<BonePose>.Enumerator enumerator = poses.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						BonePose current = enumerator.Current;
						((ControlRig.BonePose*)((nint)(&current)))->Restore();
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
			}
			}
		}

		private void RecordChange(string label)
		{
		}

		private void FinishChange()
		{
		}

		static ControlRig()
		{
			RigIKChain[] array = new RigIKChain[5];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.E528F4309E1413E6BC35AEA5D8DB8519384D2FCC33F9DD5D1126D73F104CF92A), 20, 55, -497032463);
			AllChains = array;
		}
	}
}
