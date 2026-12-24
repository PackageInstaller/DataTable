namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class HurtHitEvent_PlayEffect : AEvent<Evt_HurtHitEffect>
	{
		private const int PointID_VFX_Spine2 = 4;

		private const int PointID_VFX_Head = 6;

		private const int PointID_VFX_L_Calf = 16;

		protected unsafe override void Run(Scene scene, Evt_HurtHitEffect args)
		{
			int num = 21;
			string assetPath = default;
			Transform target = default;
			Transform transform2 = default;
			Transform cameraTrans = default;
			string effectRes = default;
			int effectSoundId = default;
			TSVector tSVector = default;
			UnitView unitView = default;
			Vector3 vector = default;
			bool flag2 = default;
			string path = default;
			bool flag = default;
			int num2 = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
				{
					ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
					Evt_PlayUnityTimeline evt_PlayUnityTimeline3 = new Evt_PlayUnityTimeline
					{
						UnitId = args.DefenderId,
						AssetPath = assetPath,
						IsCharacter = ((byte)(1) != 0),
						AttachType = (eTimelineAttachType)(0)
					};
					TraceRt.ViewEnter((ExprUtility.Xor((-536477550), (-280842629))));
					((ET.EventSystem)(eventSystem6)).Publish((Scene)(scene), (evt_PlayUnityTimeline3));
					TraceRt.ViewExit();
					goto IL_0106;
				}
				case 0:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Evt_ShowFx evt_ShowFx2 = new Evt_ShowFx
					{
						FxInfo = new FxInfo
						{
							target = target,
							path = TbEffect.FocusEffect,
							pos = Vector3.zero,
							rot = ((Transform)(transform2)).rotation,
							isHurtEffect = ((byte)(0) != 0),
							cameraTrans = cameraTrans,
							unitFromId = args.AttackerId,
							lockMask = (LockMask)(0)
						}
					};
					TraceRt.ViewEnter((81299366));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(scene), (evt_ShowFx2));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
					Evt_PlayUnityTimeline evt_PlayUnityTimeline2 = new Evt_PlayUnityTimeline
					{
						UnitId = args.DefenderId,
						AssetPath = TbEffect.FocusMaterialEffect,
						IsCharacter = ((byte)(1) != 0),
						AttachType = (eTimelineAttachType)(0)
					};
					TraceRt.ViewEnter((ExprUtility.Xor((1601616754), (1360694971))));
					((ET.EventSystem)(eventSystem4)).Publish((Scene)(scene), (evt_PlayUnityTimeline2));
					TraceRt.ViewExit();
					goto IL_0106;
				}
				case 23:
					effectRes = args.EffectRes;
					effectSoundId = args.EffectSoundId;
					if (!string.IsNullOrEmpty(effectRes))
					{
						num = 14;
						break;
					}
					goto IL_081c;
				case 10:
					num = (args.EffectIgnoreHitbox ? 20 : 11);
					break;
				case 13:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Evt_PlayUnityTimeline evt_PlayUnityTimeline = new Evt_PlayUnityTimeline
					{
						UnitId = args.DefenderId,
						AssetPath = TbEffect.HurtMaterialEffect,
						IsCharacter = ((byte)(1) != 0),
						AttachType = (eTimelineAttachType)(0)
					};
					TraceRt.ViewEnter((278969245));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene), (evt_PlayUnityTimeline));
					TraceRt.ViewExit();
					goto IL_0106;
				}
				case 11:
				{
					tSVector = ((UnitView)(unitView)).HurtHitPos;
					TSQuaternion tSQuaternion = ((UnitView)(unitView)).HurtHitRot;
					vector = (((TSQuaternion*)((nint)(&tSQuaternion)))->eulerAngles).ToVector3();
					goto IL_0753;
				}
				case 3:
					num = ((!args.PlayFocusFx) ? 12 : 0);
					break;
				case 5:
					vector.x += args.EffectAngleX;
					vector.y += args.EffectAngleY;
					vector.z += args.EffectAngleZ;
					goto IL_03f8;
				case 20:
					tSVector = (args.DefenderPosition) + (((UnitView)(unitView)).HurtHitOffset);
					vector = (((TSQuaternion*)((nint)(&args.RootAttackerRotation)))->eulerAngles).ToVector3();
					goto IL_0753;
				case 14:
					transform2 = ((GameObject)(((GameObjectComponent)(((Entity)(unitView)).GetComponent<GameObjectComponent>())).GameObject)).transform;
					if (!args.IsParry)
					{
						num = 24;
						break;
					}
					goto IL_0747;
				case 22:
					assetPath = EffectConfUtil.ResolveEffectPath((args.DefenderConfigId), (109), out *(bool*)((UIntPtr)(&flag2)));
					if (!flag2)
					{
						num = 4;
						break;
					}
					goto IL_0106;
				case 9:
				{
					ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
					Evt_ShowFx evt_ShowFx3 = new Evt_ShowFx
					{
						FxInfo = new FxInfo
						{
							target = target,
							path = path,
							pos = Vector3.zero,
							rot = ((Transform)(transform2)).rotation,
							isHurtEffect = ((byte)(0) != 0),
							cameraTrans = cameraTrans,
							unitFromId = args.AttackerId,
							lockMask = (LockMask)(1)
						}
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((348458693), (417305327))));
					((ET.EventSystem)(eventSystem5)).Publish((Scene)(scene), (evt_ShowFx3));
					TraceRt.ViewExit();
					goto IL_048a;
				}
				case 24:
					if (args.AttackResult != (EAttackResult)5)
					{
						num = 10;
						break;
					}
					goto IL_0747;
				case 1:
					if (effectSoundId > 0)
					{
						num = 19;
						break;
					}
					goto IL_081c;
				case 8:
					path = EffectConfUtil.ResolveEffectPath((args.DefenderConfigId), (103), out *(bool*)((UIntPtr)(&flag)));
					if (!flag)
					{
						num = 9;
						break;
					}
					goto IL_048a;
				case 12:
					num = ((!args.PlayCrushFx) ? 13 : 8);
					break;
				case 7:
				{
					Quaternion rot = Quaternion.Euler((vector));
					cameraTrans = ((UnityEngine.Component)(((CameraComponent)(((Entity)(scene)).GetComponent<CameraComponent>())).GetMainCamera())).transform;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Evt_ShowFx evt_ShowFx = new Evt_ShowFx
					{
						FxInfo = new FxInfo
						{
							posMode = (EffectPosMode)ExprUtility.Xor((-2097817526), (-2097817525)),
							target = transform2,
							path = effectRes,
							pos = (tSVector).ToVector3(),
							rot = rot,
							isHurtEffect = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
							cameraTrans = cameraTrans,
							unitFromId = args.AttackerId
						}
					};
					TraceRt.ViewEnter((509960489));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowFx));
					TraceRt.ViewExit();
					target = transform2;
					num2 = 3;
					virtualSkeletonPointComponent = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					if (virtualSkeletonPointComponent != null)
					{
						num = 15;
						break;
					}
					goto IL_0599;
				}
				case 19:
					BattleAudioManager.PlaySound((effectSoundId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(((UnityEngine.Component)(transform2)).gameObject));
					goto IL_081c;
				default:
					unitView = UnitViewRegistry.ViewOf((args.DefenderId));
					if (unitView == null)
					{
						obj = null;
						goto IL_0842;
					}
					num = 17;
					break;
				case 6:
					HurtHitEvent_PlayEffect.ApplyParryEffectPose((args.DefenderConfigId), (args.AttackDir), (VirtualSkeletonPointComponent)(virtualSkeletonPointComponent2), (Transform)(transform2), out *(TSVector*)((UIntPtr)(&tSVector)), out *(Vector3*)((UIntPtr)(&vector)));
					goto IL_03f8;
				case 18:
					virtualSkeletonPointComponent2 = (VirtualSkeletonPointComponent)obj2;
					if (virtualSkeletonPointComponent2 == null)
					{
						return;
					}
					num = 23;
					break;
				case 15:
				{
					Transform transform = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetEffectPointByID((num2));
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						target = transform;
					}
					goto IL_0599;
				}
				case 16:
					tSVector = (tSVector) + ((args.AttackerRotation) * (args.EffectOffset));
					if (args.AttackResult != (EAttackResult)3)
					{
						num = 5;
						break;
					}
					goto IL_03f8;
				case 17:
					obj = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					goto IL_0842;
				case 2:
					{
						HurtHitEvent_PlayEffect.PublishJumpText(in *(Evt_HurtHitEffect*)((UIntPtr)(&args)));
						return;
					}
					IL_03f8:
					num = 7;
					break;
					IL_0842:
					obj2 = obj;
					num = 18;
					break;
					IL_0106:
					num = 1;
					break;
					IL_081c:
					num = 2;
					break;
					IL_0599:
					num = 3;
					break;
					IL_0753:
					num = 16;
					break;
					IL_048a:
					num = 22;
					break;
					IL_0747:
					num = 6;
					break;
				}
			}
		}

		private static int GetParryEffectPointID(EAttackDirType? attackDir)
		{
			int num = 5;
			EAttackDirType valueOrDefault = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					valueOrDefault = attackDir.GetValueOrDefault();
					num = ((valueOrDefault != (EAttackDirType)2) ? 0 : 1);
					continue;
				case 1:
					return 6;
				default:
					if (attackDir.HasValue)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					if (valueOrDefault != (EAttackDirType)3)
					{
						break;
					}
					num = 4;
					continue;
				case 3:
					return 4;
				case 4:
					return 16;
				}
				num = 3;
			}
		}

		private unsafe static void ApplyParryEffectPose(int configId, EAttackDirType? attackDir, VirtualSkeletonPointComponent pointComp, Transform defenderTrans, out TSVector vfxPoint, out Vector3 vfxAngle)
		{
			int num = 1;
			CCharacterHitEffect cCharacterHitEffect = default;
			int key = default;
			CHitEffectPose cHitEffectPose = default;
			CHitEffectPose cHitEffectPose3 = default;
			Transform transform = default;
			Transform transform2 = default;
			Vector3 vector = default;
			while (true)
			{
				CHitEffectPose cHitEffectPose2;
				Transform valueOrDefault;
				switch (num)
				{
				case 0:
					cHitEffectPose2 = ((CCharacterHitEffect)(cCharacterHitEffect)).Up;
					goto IL_031f;
				case 5:
					key = ((CHitEffectPose)(cHitEffectPose)).SkeletonPoint;
					goto IL_0148;
				case 7:
					cHitEffectPose = cHitEffectPose3;
					if (cHitEffectPose != null)
					{
						num = 2;
						break;
					}
					goto IL_00e8;
				case 6:
					valueOrDefault = ((VirtualSkeletonPointComponent)(pointComp)).EffectVirtualPoints.GetValueOrDefault(4);
					goto IL_033b;
				case 14:
					cHitEffectPose2 = ((CCharacterHitEffect)(cCharacterHitEffect)).Mid;
					goto IL_031f;
				case 11:
					transform = transform2;
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 4 : 10);
					break;
				case 2:
					if (((CHitEffectPose)(cHitEffectPose)).SkeletonPoint > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_0148;
				case 12:
				{
					EAttackDirType? eAttackDirType = attackDir;
					EAttackDirType eAttackDirType2 = (EAttackDirType)2;
					num = ((ExprUtility.And(((eAttackDirType.GetValueOrDefault() == eAttackDirType2) ? 1 : 0), (eAttackDirType.HasValue ? 1 : 0)) == 0) ? 3 : 0);
					break;
				}
				case 3:
					num = ((attackDir != (EAttackDirType?)3) ? 14 : 8);
					break;
				case 4:
					vfxPoint = (((Transform)(defenderTrans)).position).ToTSVector();
					return;
				case 13:
					valueOrDefault = ((VirtualSkeletonPointComponent)(pointComp)).EffectVirtualPoints.GetValueOrDefault(key);
					if ((object)valueOrDefault == null)
					{
						transform2 = valueOrDefault;
						num = 6;
						break;
					}
					goto IL_033b;
				case 8:
					cHitEffectPose2 = ((CCharacterHitEffect)(cCharacterHitEffect)).Down;
					goto IL_031f;
				default:
					key = HurtHitEvent_PlayEffect.GetParryEffectPointID((attackDir));
					vector = Vector3.zero;
					vfxAngle = Vector3.zero;
					cCharacterHitEffect = ((TbCharacterHitEffect)(((Tables)(CfgManager.tables)).TbCharacterHitEffect)).GetOrDefault((configId));
					if (cCharacterHitEffect != null)
					{
						num = 12;
						break;
					}
					goto IL_00e8;
				case 9:
				{
					FP fP = ((CHitEffectPose)(cHitEffectPose)).PosX;
					float x = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CHitEffectPose)(cHitEffectPose)).PosY;
					float y = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CHitEffectPose)(cHitEffectPose)).PosZ;
					vector = new Vector3(x, y, ((FP*)((nint)(&fP)))->AsFloat());
					fP = ((CHitEffectPose)(cHitEffectPose)).RotX;
					float x2 = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CHitEffectPose)(cHitEffectPose)).RotY;
					float y2 = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CHitEffectPose)(cHitEffectPose)).RotZ;
					vfxAngle = new Vector3(x2, y2, ((FP*)((nint)(&fP)))->AsFloat());
					goto IL_00e8;
				}
				case 10:
					{
						vfxPoint = ((((Transform)(transform)).position) + ((((Transform)(defenderTrans)).rotation) * (vector))).ToTSVector();
						return;
					}
					IL_033b:
					transform2 = valueOrDefault;
					num = 11;
					break;
					IL_031f:
					cHitEffectPose3 = cHitEffectPose2;
					num = 7;
					break;
					IL_00e8:
					num = 13;
					break;
					IL_0148:
					num = 9;
					break;
				}
			}
		}

		private static void PublishJumpText(in Evt_HurtHitEffect args)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (args.jumpTextType == JumpTextType.None)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_HurtHitJumpText
					{
						jumpTextType = args.jumpTextType,
						AttackerId = args.AttackerId,
						DefenderId = args.DefenderId,
						RootAttackerId = args.RootAttackerId,
						AttackResult = args.AttackResult,
						JumpText = args.JumpText
					}));
					return;
				}
				num = 1;
			}
		}
	}
}
