namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class HurtHitEvent_CalcVirtualPoint : AEvent<Evt_HurtHit>
	{
		public int HeadVirtualPointID = 4;

		protected unsafe override void Run(Scene scene, Evt_HurtHit args)
		{
			int num = 15;
			UnitView unitView = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			Transform transform2 = default;
			Vector3 vector = default;
			UnitView unitView2 = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			Transform transform = default;
			OBBClosestPoint.BoxFace boxFace = default;
			TSVector zero = default;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (unitView != null)
					{
						num = 5;
						break;
					}
					goto case 17;
				case 7:
					((UnitView)(unitView)).HurtHitRot = (args.AttackerRotation);
					goto IL_0378;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(unitView)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent4;
						num = 17;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent4;
						num = 1;
					}
					break;
				}
				case 17:
					num = 10;
					break;
				case 14:
					((UnitView)(unitView)).HurtHitRot = ((((Transform)(transform2)).rotation).ToTsQuaternion());
					goto IL_0360;
				case 10:
					vector = BattleViewUtil.GetAttackPoint((args.AttackerId), (args.AttackPoint), (args.AttackerPosition), (args.SkillGraphId), (args.SubSkillIndex));
					if (unitView2 != null)
					{
						num = 9;
						break;
					}
					goto IL_01af;
				case 16:
					virtualSkeletonPointComponent = ((Entity)(unitView2)).GetComponent<VirtualSkeletonPointComponent>();
					if (virtualSkeletonPointComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0378;
				case 0:
					transform2 = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetAtkVirtualPoint((args.AttackPoint));
					if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null) && unitView != null)
					{
						num = 14;
						break;
					}
					goto IL_0360;
				case 18:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(unitView2)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent3;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent3;
						num = 12;
					}
					break;
				}
				case 3:
					transform = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetHurtPointByID((HeadVirtualPointID));
					num = ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) ? 8 : 6);
					break;
				case 9:
					if (((UnitView)(unitView2)).Type != (EEntityType)2)
					{
						goto IL_01af;
					}
					if (unitView != null)
					{
						num = 7;
						break;
					}
					goto IL_0378;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((default));
					goto case 17;
				default:
					unitView2 = UnitViewRegistry.ViewOf((args.AttackerId));
					unitView = UnitViewRegistry.ViewOf((args.DefenderId));
					if (unitView2 != null)
					{
						num = 18;
						break;
					}
					goto case 4;
				case 12:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					goto case 4;
				case 13:
				{
					TSVector tSVector = OBBClosestPoint.ClosestPointOnSurface((args.DefenderPosition), (args.DefenderRotation), (args.HurtCenter), (args.HurtRotation), (args.HurtSize), ((vector).ToTSVector()), out *(OBBClosestPoint.BoxFace*)((UIntPtr)(&boxFace)));
					TSVector tSVector2 = (args.DefenderPosition) - (tSVector);
					tSVector2.y = (FP)(0);
					((UnitView)(unitView)).HurtHitPos = ((tSVector) + ((tSVector2) * (args.HurtPosCorrect)));
					zero = TSVector.zero;
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((UnitView)(unitView)).ConfigId)) as CCharacter;
					if (cCharacter != null)
					{
						num = 2;
						break;
					}
					goto IL_0383;
				}
				case 8:
					((UnitView)(unitView2)).AttackHeadPos = ((((Transform)(transform)).position).ToTSVector());
					goto IL_0378;
				case 2:
				{
					ref FP x2 = ref zero.x;
					x2 = (x2) + (((CCharacter)(cCharacter)).DefaultHurtOffsetX);
					ref FP y2 = ref zero.y;
					y2 = (y2) + (((CCharacter)(cCharacter)).DefaultHurtOffsetY);
					ref FP z2 = ref zero.z;
					z2 = (z2) + (((CCharacter)(cCharacter)).DefaultHurtOffsetZ);
					goto IL_0383;
				}
				case 6:
					((UnitView)(unitView2)).AttackHeadPos = (TSVector.zero);
					goto IL_0378;
				case 11:
					{
						ref FP x = ref zero.x;
						x = (x) + (args.SelfPosOffset.x);
						ref FP y = ref zero.y;
						y = (y) + (args.SelfPosOffset.y);
						ref FP z = ref zero.z;
						z = (z) + (args.SelfPosOffset.z);
						((UnitView)(unitView)).HurtHitOffset = ((args.DefenderRotation) * (zero));
						return;
					}
					IL_0383:
					num = 11;
					break;
					IL_01af:
					if (unitView2 != null)
					{
						num = 16;
						break;
					}
					goto IL_0378;
					IL_0378:
					if (unitView != null)
					{
						num = 13;
						break;
					}
					return;
					IL_0360:
					num = 3;
					break;
				}
			}
		}
	}
}
