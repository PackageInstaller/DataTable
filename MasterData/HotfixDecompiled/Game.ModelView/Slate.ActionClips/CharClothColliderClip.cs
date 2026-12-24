namespace Slate.ActionClips
{
	[Name("布料_局部碰撞")]
	[Attachable(new System.Type[] { typeof(CharClothTrack) })]
	[Category("C类编辑器")]
	public class CharClothColliderClip : BaseDialogueActorActionClip<CharClothColliderPatchConfig>, IPrepareAbleClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharClothColliderClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharClothColliderClip charClothColliderClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0055;
						case 3:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0055;
						case 0:
							((CharClothColliderClip)(charClothColliderClip)).ActivatePatch();
							goto IL_0129;
						default:
							if (((Slate.ActionClip)(charClothColliderClip)).startTime <= 269102542)
							{
								num2 = 0;
								continue;
							}
							goto IL_0129;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0129:
							num2 = 3;
							continue;
							IL_0055:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[NonSerialized]
		private MagClothHandler _handler;

		[NonSerialized]
		private GameObject _cachedActor;

		[NonSerialized]
		private readonly List<GameObject> _spawnedProxies = new List<GameObject>(4);

		[NonSerialized]
		private readonly List<(MagicaCloth2.ColliderComponent collider, EClothCategoryMask affectMask)> _leaseBuffer = new List<(MagicaCloth2.ColliderComponent, EClothCategoryMask)>(4);

		[NonSerialized]
		private bool _isActiveApplied;

		private int SourceId => ((UnityEngine.Object)(this)).GetInstanceID();

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((755033775), (value));
			}
		}

		public override string info
		{
			get
			{
				int num = 8;
				int num2 = default;
				CharClothColliderPatchConfig charClothColliderPatchConfig = default;
				int num4 = default;
				List<ClothProxyVolumeItem> list = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 4:
						if (num2 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 3;
							break;
						}
						goto IL_00f9;
					case 7:
						if (!charClothColliderPatchConfig.suppressAutoColliders)
						{
							num = 5;
							break;
						}
						return "碰撞 [屏蔽自动碰撞]";
					case 1:
						num3 = 0;
						goto IL_0137;
					default:
						charClothColliderPatchConfig = ((BaseDialogueActorActionClip<CharClothColliderPatchConfig>)(this)).GetCfg();
						if (charClothColliderPatchConfig == null)
						{
							return "局部碰撞";
						}
						num = 0;
						break;
					case 3:
						return $"局部碰撞 [{num2}个 + 禁自动]";
					case 9:
						num2 = num4;
						if (charClothColliderPatchConfig.suppressAutoColliders)
						{
							num = 4;
							break;
						}
						goto IL_00f9;
					case 0:
					{
						List<ClothProxyVolumeItem> proxyVolumes = charClothColliderPatchConfig.proxyVolumes;
						if (proxyVolumes == null)
						{
							list = proxyVolumes;
							num = 1;
						}
						else
						{
							list = proxyVolumes;
							num = 2;
						}
						break;
					}
					case 2:
						num3 = list.Count;
						goto IL_0137;
					case 5:
						if (num2 > 0)
						{
							num = 6;
							break;
						}
						return "局部碰撞";
					case 6:
						{
							return $"局部碰撞 [{num2}个]";
						}
						IL_00f9:
						num = 7;
						break;
						IL_0137:
						num4 = num3;
						num = 9;
						break;
					}
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__13))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharClothColliderClip.<Prepare>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			((CharClothColliderClip)(this)).ActivatePatch();
		}

		protected override void OnReverseEnter()
		{
			((CharClothColliderClip)(this)).ActivatePatch();
		}

		protected override void OnExit()
		{
			CharClothColliderPatchConfig charClothColliderPatchConfig = default;
						goto __obf_state_601_default;
			__obf_state_601_default:
				charClothColliderPatchConfig = ((BaseDialogueActorActionClip<CharClothColliderPatchConfig>)(this)).GetCfg();
				if (charClothColliderPatchConfig != null)
				{
					goto __obf_state_601_0;
				}
				goto IL_003b;
			__obf_state_601_0:
				if (charClothColliderPatchConfig.keepUntilCutsceneEnd)
				{
					return;
				}
				goto IL_003b;
			__obf_state_601_2:
				{
					((CharClothColliderClip)(this)).CleanupPatch();
					return;
				}
			IL_003b:
				goto __obf_state_601_2;


		}

		protected override void OnReverse()
		{
			((CharClothColliderClip)(this)).CleanupPatch();
		}

		protected override void OnRootDisabled()
		{
			((CharClothColliderClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnRootDestroyed()
		{
			((CharClothColliderClip)(this)).ReleaseAndClearRefs();
			((Slate.ActionClip)(this)).OnRootDestroyed();
		}

		public override void OnCutsceneStopped()
		{
			((CharClothColliderClip)(this)).ReleaseAndClearRefs();
		}

		private void ReleaseAndClearRefs()
		{
			((CharClothColliderClip)(this)).CleanupPatch();
			_handler = null;
			_cachedActor = null;
		}

		private unsafe void ActivatePatch()
		{
			int num = 19;
			int num2 = default;
			CharClothColliderPatchConfig charClothColliderPatchConfig2 = default;
			CharClothColliderPatchConfig charClothColliderPatchConfig3 = default;
			Transform transform = default;
			MagClothHandler magClothHandler = default;
			ClothProxyVolumeItem clothProxyVolumeItem = default;
			GameObject gameObject = default;
			MagicaCloth2.ColliderComponent colliderComponent = default;
			while (true)
			{
				CharClothColliderPatchConfig charClothColliderPatchConfig;
				switch (num)
				{
				case 4:
					if (_leaseBuffer.Count > 0)
					{
						num = 12;
						break;
					}
					goto IL_03c5;
				case 10:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_03d1;
				case 7:
					if (charClothColliderPatchConfig2.proxyVolumes.Count > 0)
					{
						num = 6;
						break;
					}
					goto IL_03c5;
				case 0:
					charClothColliderPatchConfig = ((BaseDialogueActorActionClip<CharClothColliderPatchConfig>)(this)).GetCfg();
					if (charClothColliderPatchConfig == null)
					{
						charClothColliderPatchConfig3 = charClothColliderPatchConfig;
						num = 9;
						break;
					}
					goto IL_04b2;
				case 21:
				{
					transform = ((CharClothColliderClip)(this)).ResolveAnchorTransform((Transform)(((UnityEngine.Component)(magClothHandler)).transform), (EClothProxyAnchorSpace)((int)clothProxyVolumeItem.anchorSpace), (string)(clothProxyVolumeItem.boneName));
					GameObject gameObject2 = new GameObject($"[ClothPatch_{num2}]");
					((UnityEngine.Object)(gameObject2)).hideFlags = (HideFlags)(ExprUtility.Add((582985239), (-582985187)));
					gameObject = gameObject2;
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 11 : 16);
					break;
				}
				case 17:
					if (!((CharClothColliderClip)(this)).TryResolveHandler(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						return;
					}
					num = 15;
					break;
				case 13:
					((MagClothHandler)(magClothHandler)).SetAutoExternalCollidersSuppressed((((CharClothColliderClip)(this)).SourceId), (((byte)(1))) != 0);
					goto IL_00e1;
				case 3:
					colliderComponent = CharClothColliderClip.AttachColliderPrimitive((GameObject)(gameObject), (ClothProxyVolumeItem)(clothProxyVolumeItem));
					_spawnedProxies.Add(gameObject);
					if ((UnityEngine.Object)(colliderComponent) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_021d;
				case 9:
					charClothColliderPatchConfig = DefaultConfig;
					if (charClothColliderPatchConfig == null)
					{
						charClothColliderPatchConfig3 = charClothColliderPatchConfig;
						num = 8;
						break;
					}
					goto IL_04b2;
				case 11:
					((Transform)(((GameObject)(gameObject)).transform)).position = (((Transform)(((UnityEngine.Component)(magClothHandler)).transform)).TransformPoint((clothProxyVolumeItem.localPosition)));
					((Transform)(((GameObject)(gameObject)).transform)).rotation = ((((Transform)(((UnityEngine.Component)(magClothHandler)).transform)).rotation) * (Quaternion.Euler((clothProxyVolumeItem.localEulerAngles))));
					goto IL_0371;
				case 15:
					if (_isActiveApplied)
					{
						return;
					}
					num = 0;
					break;
				case 18:
					_leaseBuffer.Add((colliderComponent, clothProxyVolumeItem.affectMask));
					goto IL_021d;
				case 2:
					clothProxyVolumeItem = charClothColliderPatchConfig2.proxyVolumes[num2];
					if (clothProxyVolumeItem != null)
					{
						num = 22;
						break;
					}
					goto IL_021d;
				case 22:
					if (clothProxyVolumeItem.affectMask != EClothCategoryMask.None)
					{
						num = 21;
						break;
					}
					goto IL_021d;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 17;
					break;
				case 1:
					charClothColliderPatchConfig2 = charClothColliderPatchConfig3;
					if (charClothColliderPatchConfig2.suppressAutoColliders)
					{
						num = 13;
						break;
					}
					goto IL_00e1;
				case 6:
					_leaseBuffer.Clear();
					num2 = 0;
					goto IL_03d1;
				case 14:
					num = ((num2 < charClothColliderPatchConfig2.proxyVolumes.Count) ? 2 : 4);
					break;
				case 5:
					if (charClothColliderPatchConfig2.proxyVolumes != null)
					{
						num = 7;
						break;
					}
					goto IL_03c5;
				case 16:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(transform), (((byte)(0))) != 0);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (clothProxyVolumeItem.localPosition);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.Euler((clothProxyVolumeItem.localEulerAngles)));
					goto IL_0371;
				case 8:
					charClothColliderPatchConfig = (DefaultConfig = new CharClothColliderPatchConfig());
					goto IL_04b2;
				case 12:
					((MagClothHandler)(magClothHandler)).AcquireExternalColliders((((CharClothColliderClip)(this)).SourceId), (IReadOnlyList<(MagicaCloth2.ColliderComponent collider, EClothCategoryMask affectMask)>)(_leaseBuffer));
					goto IL_03c5;
				case 20:
					{
						_isActiveApplied = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_00e1:
					num = 5;
					break;
					IL_03c5:
					num = 20;
					break;
					IL_03d1:
					num = 14;
					break;
					IL_0371:
					num = 3;
					break;
					IL_04b2:
					charClothColliderPatchConfig3 = charClothColliderPatchConfig;
					num = 1;
					break;
					IL_021d:
					num = 10;
					break;
				}
			}
		}

		private void CleanupPatch()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0052;
				case 5:
					num = ((num2 >= _spawnedProxies.Count) ? 4 : 0);
					break;
				case 6:
					((MagClothHandler)(_handler)).SetAutoExternalCollidersSuppressed((((CharClothColliderClip)(this)).SourceId), (((byte)(0))) != 0);
					((MagClothHandler)(_handler)).ReleaseExternalColliders((((CharClothColliderClip)(this)).SourceId));
					goto IL_0106;
				case 0:
					if ((UnityEngine.Object)(_spawnedProxies[num2]) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0122;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_spawnedProxies[num2]));
					goto IL_0122;
				case 1:
					num2 = 0;
					goto IL_0052;
				default:
					if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0106;
				case 4:
					{
						_spawnedProxies.Clear();
						_leaseBuffer.Clear();
						_isActiveApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					}
					IL_0052:
					num = 5;
					break;
					IL_0122:
					num = 7;
					break;
					IL_0106:
					num = 1;
					break;
				}
			}
		}

		private Transform ResolveAnchorTransform(Transform actorRoot, EClothProxyAnchorSpace space, string boneName)
		{
			int num = 8;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((space == (EClothProxyAnchorSpace)2) ? 5 : 3);
					break;
				default:
					if (space == (EClothProxyAnchorSpace)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return actorRoot;
					}
					num = 4;
					break;
				case 1:
				{
					Transform transform = CharClothColliderClip.FindBoneRecursive((Transform)(actorRoot), (string)(boneName));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						return transform;
					}
					goto IL_007a;
				}
				case 0:
					return null;
				case 2:
					return ((Transform)(actorRoot)).parent;
				case 5:
					if (!string.IsNullOrEmpty(boneName))
					{
						num = 1;
						break;
					}
					goto IL_007a;
				case 3:
					num = ((UnityEngine.Object)(((Transform)(actorRoot)).parent) != (UnityEngine.Object)(null) ? 2 : 6);
					break;
				case 6:
				{
					Cutscene obj = ((Slate.ActionClip)(this)).root as Cutscene;
					if ((object)obj == null)
					{
						cutscene = obj;
						num = 0;
					}
					else
					{
						cutscene = obj;
						num = 7;
					}
					break;
				}
				case 7:
					{
						return ((UnityEngine.Component)(cutscene)).transform;
					}
					IL_007a:
					return actorRoot;
				}
			}
		}

		private static Transform FindBoneRecursive(Transform current, string targetName)
		{
			int num2 = default;
						goto __obf_state_602_default;
			__obf_state_602_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0075;
			__obf_state_602_0:
				num2 = 0;
				goto IL_0075;
			__obf_state_602_default:
				if (!string.Equals(((UnityEngine.Object)(current)).name, targetName, (StringComparison)5))
				{
					goto __obf_state_602_0;
				}
				return current;
			__obf_state_602_2:
				{
					Transform transform = CharClothColliderClip.FindBoneRecursive((Transform)(((Transform)(current)).GetChild((num2))), (string)(targetName));
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_602_4;
					}
					return transform;
				}
			__obf_state_602_1:
				{
					if (num2 < ((Transform)(current)).childCount)
					{
						goto __obf_state_602_2;
					}
					return null;
				}
			IL_0075:
				goto __obf_state_602_1;


		}

		private static MagicaCloth2.ColliderComponent AttachColliderPrimitive(GameObject go, ClothProxyVolumeItem item)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					MagicaSphereCollider magicaSphereCollider = ((GameObject)(go)).AddComponent<MagicaSphereCollider>();
					((MagicaSphereCollider)(magicaSphereCollider)).SetSize((Mathf.Max((755033775), (item.sphereRadius))));
					((MagicaCloth2.ColliderComponent)(magicaSphereCollider)).UpdateParameters();
					return magicaSphereCollider;
				}
				default:
					num = item.shape switch
					{
						EClothProxyShape.Sphere => 3, 
						EClothProxyShape.Capsule => 1, 
						EClothProxyShape.Box => 2, 
						_ => 0, 
					};
					break;
				case 1:
				{
					MagicaCapsuleCollider magicaCapsuleCollider = ((GameObject)(go)).AddComponent<MagicaCapsuleCollider>();
					magicaCapsuleCollider.direction = item.capsuleAxis;
					magicaCapsuleCollider.alignedOnCenter = (byte)(1) != 0;
					float num2 = Mathf.Max((755033775), (item.capsuleRadius));
					((MagicaCapsuleCollider)(magicaCapsuleCollider)).SetSize((num2), (num2), (Mathf.Max((num2 * -1492999995), (item.capsuleLength))));
					((MagicaCloth2.ColliderComponent)(magicaCapsuleCollider)).UpdateParameters();
					return magicaCapsuleCollider;
				}
				case 2:
				{
					MagicaBoxCollider magicaBoxCollider = ((GameObject)(go)).AddComponent<MagicaBoxCollider>();
					((MagicaCloth2.ColliderComponent)(magicaBoxCollider)).SetSize((new Vector3(Mathf.Max((755033775), (item.boxSize.x)), Mathf.Max((755033775), (item.boxSize.y)), Mathf.Max((755033775), (item.boxSize.z)))));
					((MagicaCloth2.ColliderComponent)(magicaBoxCollider)).UpdateParameters();
					return magicaBoxCollider;
				}
				case 0:
				{
					MagicaPlaneCollider magicaPlaneCollider = ((GameObject)(go)).AddComponent<MagicaPlaneCollider>();
					((MagicaCloth2.ColliderComponent)(magicaPlaneCollider)).UpdateParameters();
					return magicaPlaneCollider;
				}
				}
			}
		}

		private unsafe bool TryResolveHandler(out MagClothHandler handler)
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					_cachedActor = null;
					_handler = null;
					handler = null;
					return (byte)(0) != 0;
				case 3:
					if (_isActiveApplied)
					{
						num = 4;
						break;
					}
					goto IL_00e8;
				case 4:
					((CharClothColliderClip)(this)).CleanupPatch();
					goto IL_00e8;
				case 7:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 3;
						break;
					}
					goto IL_00e8;
				case 10:
					_cachedActor = gameObject;
					((GameObject)(gameObject)).TryGetComponent(out _handler);
					goto IL_00d2;
				case 5:
					((CharClothColliderClip)(this)).CleanupPatch();
					goto IL_0175;
				case 2:
					if ((UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
					{
						goto IL_00b7;
					}
					goto IL_00d2;
				default:
					gameObject = ((Slate.ActionClip)(this)).GetActor();
					num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 6 : 1);
					break;
				case 6:
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(_cachedActor))
					{
						num = 2;
						break;
					}
					goto IL_00b7;
				case 1:
					if (_isActiveApplied)
					{
						num = 5;
						break;
					}
					goto IL_0175;
				case 8:
					{
						handler = _handler;
						return (UnityEngine.Object)(handler) != (UnityEngine.Object)(null);
					}
					IL_00e8:
					num = 10;
					break;
					IL_00b7:
					num = 7;
					break;
					IL_0175:
					num = 9;
					break;
					IL_00d2:
					num = 8;
					break;
				}
			}
		}
	}
}
