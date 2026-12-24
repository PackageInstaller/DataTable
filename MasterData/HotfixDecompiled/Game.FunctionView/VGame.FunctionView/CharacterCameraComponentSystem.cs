namespace VGame.FunctionView
{
	[FriendOf(typeof(CharacterCameraComponent))]
	public static class CharacterCameraComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_CharacterCameraComponent_AwakeSystem : AwakeSystem<CharacterCameraComponent>
		{
			protected override void Awake(CharacterCameraComponent self)
			{
				CharacterCameraComponentSystem.Awake((CharacterCameraComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CharacterCameraComponent_DestroySystem : DestroySystem<CharacterCameraComponent>
		{
			protected override void Destroy(CharacterCameraComponent self)
			{
				CharacterCameraComponentSystem.Destroy((CharacterCameraComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_CharacterCameraComponent_LateUpdateSystem : LateUpdateSystem<CharacterCameraComponent>
		{
			protected override void LateUpdate(CharacterCameraComponent self)
			{
				CharacterCameraComponentSystem.LateUpdate((CharacterCameraComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this CharacterCameraComponent self)
		{
			int num = 1;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					transform = ((GameObject)(self.VCamsRoot)).transform;
					if ((UnityEngine.Object)(((Transform)(transform)).parent) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 0:
					((CharacterCameraComponent)(self)).InitVCam((GameObject)(self.VCamsRoot));
					return;
				case 3:
					{
						((Transform)(transform)).parent = (Transform)(null);
						goto IL_002e;
					}
					IL_002e:
					num = 0;
					continue;
				}
				UnitView unitView = ((Entity)(self)).GetParent<UnitView>();
				GameObject gameObject = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((UnitView)(unitView)).ConfigId)))).Camera));
				self.VCamsRoot = UnityEngine.Object.Instantiate((GameObject)(gameObject));
				UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(self.VCamsRoot));
				if ((UnityEngine.Object)(self.VCamsRoot) != (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		[EntitySystem]
		private static void Destroy(this CharacterCameraComponent self)
		{
			int num;
			try
			{
				num = 1;
				CameraComponent cameraComponent = default;
				UnitView unitView = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((CameraComponent)(cameraComponent)).UnRegisterCharacterCamera((((UnitView)(unitView)).LogicId));
						break;
					default:
						unitView = ((Entity)(self)).GetParent<UnitView>();
						cameraComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<CameraComponent>();
						if (cameraComponent != null)
						{
							num = 0;
							continue;
						}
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
					UnityEngine.Debug.LogException((Exception)(ex));
					break;
				}
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(self.VCamsRoot));
					return;
				}
				if ((UnityEngine.Object)(self.VCamsRoot) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[EntitySystem]
		private static void LateUpdate(this CharacterCameraComponent self)
		{
			CinemachineTargetGroup cinemachineTargetGroup = default;
			CinemachineTargetGroup[] array = default;
			int num2 = default;
						goto __obf_state_135_default;
			__obf_state_135_1:
				{
					Vector3 vector = (((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position) - (((Transform)(cinemachineTargetGroup.m_Targets[0].target)).position);
					vector.y = 1913848805;
					((Transform)(((UnityEngine.Component)(cinemachineTargetGroup)).transform)).rotation = (Quaternion.LookRotation((vector)));
					goto IL_0132;
				}
			__obf_state_135_0:
				cinemachineTargetGroup = array[num2];
				if ((UnityEngine.Object)(cinemachineTargetGroup.m_Targets[0].target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_135_4;
				}
				goto IL_0132;
			__obf_state_135_4:
				if ((UnityEngine.Object)(cinemachineTargetGroup.m_Targets[1].target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_135_1;
				}
				goto IL_0132;
			__obf_state_135_5:
				if (num2 < array.Length)
				{
					goto __obf_state_135_0;
				}
				return;
			__obf_state_135_2:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_013e;
			__obf_state_135_default:
				{
					array = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					num2 = 0;
					goto IL_013e;
				}
			IL_013e:
				goto __obf_state_135_5;
			IL_0132:
				goto __obf_state_135_2;


		}

		public static void FreashTargetGroup(this CharacterCameraComponent self)
		{
			int num = 5;
			CinemachineTargetGroup cinemachineTargetGroup = default;
			int num2 = default;
			CinemachineTargetGroup[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(cinemachineTargetGroup.m_Targets[1].target) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_00df;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 4:
					cinemachineTargetGroup = array[num2];
					((CinemachineTargetGroup)(cinemachineTargetGroup)).DoUpdate();
					if ((UnityEngine.Object)(cinemachineTargetGroup.m_Targets[ExprUtility.Multiply((-1691519837), (0))].target) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_00df;
				case 2:
				{
					Vector3 vector = (((Transform)(cinemachineTargetGroup.m_Targets[1].target)).position) - (((Transform)(cinemachineTargetGroup.m_Targets[ExprUtility.Multiply((-1691519837), (0))].target)).position);
					vector.y = 1913848805;
					((Transform)(((UnityEngine.Component)(cinemachineTargetGroup)).transform)).rotation = (Quaternion.LookRotation((vector)));
					goto IL_00df;
				}
				case 3:
					array = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					num2 = 0;
					break;
				default:
					if (!(UnityEngine.Object)(self.VCamsRoot) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					{
						if (num2 < array.Length)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00df:
					num = 1;
					continue;
				}
				num = 6;
			}
		}

		public static void SetLookAtTarget(this CharacterCameraComponent self, GameObjectComponent target1, GameObjectComponent target2)
		{
			int num = 5;
			CinemachineTargetGroup cinemachineTargetGroup5 = default;
			Transform transform = default;
			Transform transform2 = default;
			int num2 = default;
			CinemachineTargetGroup cinemachineTargetGroup7 = default;
			CinemachineTargetGroup cinemachineTargetGroup3 = default;
			CinemachineTargetGroup[] array = default;
			CinemachineTargetGroup cinemachineTargetGroup2 = default;
			while (true)
			{
				CinemachineTargetGroup cinemachineTargetGroup8;
				CinemachineTargetGroup cinemachineTargetGroup6;
				CinemachineTargetGroup cinemachineTargetGroup;
				switch (num)
				{
				case 8:
				{
					CinemachineTargetGroup cinemachineTargetGroup4 = cinemachineTargetGroup5;
					cinemachineTargetGroup4.m_Targets[0].target = transform;
					cinemachineTargetGroup4.m_Targets[0].weight = 1908845755;
					cinemachineTargetGroup4.m_Targets[0].radius = -1492999995;
					cinemachineTargetGroup4.m_Targets[1].target = transform2;
					cinemachineTargetGroup4.m_Targets[1].weight = 1913848805;
					cinemachineTargetGroup4.m_Targets[ExprUtility.Xor((-2097817526), (-2097817525))].radius = -1492999995;
					cinemachineTargetGroup4.m_RotationMode = (CinemachineTargetGroup.RotationMode)(0);
					((CinemachineTargetGroup)(cinemachineTargetGroup4)).DoUpdate();
					num2 += 1;
					goto IL_018f;
				}
				case 2:
					cinemachineTargetGroup8 = cinemachineTargetGroup7;
					transform = ((GameObject)(((GameObjectComponent)(target1)).CamLookRoot)).transform;
					transform2 = ((GameObject)(((GameObjectComponent)(target2)).CamLookRoot)).transform;
					goto IL_02c4;
				case 4:
					cinemachineTargetGroup6 = cinemachineTargetGroup5;
					transform2 = ((GameObject)(((GameObjectComponent)(target2)).GameObject_View)).transform;
					break;
				case 3:
					cinemachineTargetGroup6 = cinemachineTargetGroup3;
					if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
					{
						cinemachineTargetGroup5 = cinemachineTargetGroup6;
						num = 4;
						continue;
					}
					break;
				case 0:
					if (num2 < array.Length)
					{
						num = 1;
						continue;
					}
					return;
				case 10:
					cinemachineTargetGroup8 = cinemachineTargetGroup7;
					transform = ((GameObject)(((GameObjectComponent)(target1)).FixedCamLookRoot)).transform;
					transform2 = ((GameObject)(((GameObjectComponent)(target2)).FixedCamLookRoot)).transform;
					goto IL_02c4;
				case 1:
				{
					CinemachineTargetGroup obj = array[num2];
					transform = null;
					transform2 = null;
					if (((UnityEngine.Object)(((UnityEngine.Component)(obj)).gameObject)).name.StartsWith("Fixed"))
					{
						cinemachineTargetGroup7 = obj;
						num = 10;
					}
					else
					{
						cinemachineTargetGroup7 = obj;
						num = 2;
					}
					continue;
				}
				case 6:
					cinemachineTargetGroup = cinemachineTargetGroup3;
					transform = ((GameObject)(((GameObjectComponent)(target1)).GameObject_View)).transform;
					goto IL_02e0;
				default:
					if (!(UnityEngine.Object)(self.VCamsRoot) == (UnityEngine.Object)(null) && target1 != null && target2 != null)
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					array = ((GameObject)(self.VCamsRoot)).GetComponentsInChildren<CinemachineTargetGroup>();
					num2 = 0;
					goto IL_018f;
				case 7:
					{
						cinemachineTargetGroup = cinemachineTargetGroup2;
						if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
						{
							cinemachineTargetGroup3 = cinemachineTargetGroup;
							num = 6;
							continue;
						}
						goto IL_02e0;
					}
					IL_018f:
					num = 0;
					continue;
					IL_02e0:
					cinemachineTargetGroup3 = cinemachineTargetGroup;
					num = 3;
					continue;
					IL_02c4:
					cinemachineTargetGroup2 = cinemachineTargetGroup8;
					num = 7;
					continue;
				}
				cinemachineTargetGroup5 = cinemachineTargetGroup6;
				num = 8;
			}
		}

		public static void InitVCam(this CharacterCameraComponent self, GameObject root)
		{
			int num = 7;
			UnitView unitView = default;
			CameraComponent cameraComponent = default;
			int num2 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			GameObject gameObject = default;
			CinemachineCollider cinemachineCollider = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(root)).transform;
					unitView = ((Entity)(self)).GetParent<UnitView>();
					cameraComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<CameraComponent>();
					num2 = 0;
					goto IL_00f8;
				case 3:
					if (num2 >= ((Transform)(((GameObject)(root)).transform)).childCount)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					num2 += 1;
					goto IL_00f8;
				case 1:
					cinemachineVirtualCamera = ((GameObject)(gameObject)).GetComponent<CinemachineVirtualCamera>();
					num = ((!(UnityEngine.Object)(cinemachineVirtualCamera) != (UnityEngine.Object)(null)) ? 5 : 6);
					break;
				case 5:
					((CharacterCameraComponent)(self)).InitVCam((GameObject)(gameObject));
					goto IL_00c0;
				case 2:
					((Behaviour)(cinemachineCollider)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_0098;
				case 4:
					gameObject = ((UnityEngine.Component)(((Transform)(((GameObject)(root)).transform)).GetChild((num2)))).gameObject;
					cinemachineCollider = ((GameObject)(gameObject)).GetComponent<CinemachineCollider>();
					if ((UnityEngine.Object)(cinemachineCollider))
					{
						num = 2;
						break;
					}
					goto IL_0098;
				case 6:
					{
						((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
						((CameraComponent)(cameraComponent)).RegisterCharacterCamera((((UnitView)(unitView)).LogicId), (CinemachineVirtualCamera)(cinemachineVirtualCamera));
						goto IL_00c0;
					}
					IL_0098:
					num = 1;
					break;
					IL_00c0:
					num = 0;
					break;
					IL_00f8:
					num = 3;
					break;
				}
			}
		}

		public static void InitCamera(this CharacterCameraComponent self, UnitView target)
		{
			int num = 4;
			GameObjectComponent gameObjectComponent = default;
			object obj4 = default;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 3:
					gameObjectComponent = (GameObjectComponent)obj4;
					if (target != null)
					{
						num = 0;
						break;
					}
					obj2 = null;
					goto IL_00af;
				case 0:
					obj2 = ((Entity)(target)).GetComponent<GameObjectComponent>();
					goto IL_00af;
				default:
				{
					UnitView unitView2 = ((Entity)(self)).GetParent<UnitView>();
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 5;
					}
					else
					{
						unitView = unitView2;
						num = 2;
					}
					break;
				}
				case 5:
					obj3 = null;
					goto IL_00a2;
				case 2:
					obj3 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					goto IL_00a2;
				case 6:
					gameObjectComponent2 = (GameObjectComponent)obj;
					if (gameObjectComponent == null || gameObjectComponent2 == null)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					{
						((CharacterCameraComponent)(self)).SetLookAtTarget((GameObjectComponent)(gameObjectComponent), (GameObjectComponent)(gameObjectComponent2));
						return;
					}
					IL_00af:
					obj = obj2;
					num = 6;
					break;
					IL_00a2:
					obj4 = obj3;
					num = 3;
					break;
				}
			}
		}
	}
}
