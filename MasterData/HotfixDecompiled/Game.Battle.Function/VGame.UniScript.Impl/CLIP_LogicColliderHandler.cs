namespace VGame.UniScript.Impl
{
	public class CLIP_LogicColliderHandler : AActionClipHandler<CLIP_LogicCollider>
	{
		public unsafe override void OnEnter(CLIP_LogicCollider clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000c;
			}
			goto IL_0494;
			IL_0494:
			num = 19;
			goto IL_000c;
			IL_000c:
			ColliderComponent colliderComponent = default;
			Unit unit = default;
			ActorColliderTrack actorColliderTrack = default;
			while (true)
			{
				TSVector tSVector;
				switch (num)
				{
				case 20:
					tSVector = ((ColliderInfo)(clip.preParryAttackColliders[0])).Size;
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) == ((0)))
					{
						num = 9;
						continue;
					}
					goto IL_008c;
				case 26:
					if (clip.attackColliders.Count == (1))
					{
						num = 5;
						continue;
					}
					goto IL_020e;
				case 13:
					tSVector = ((ColliderInfo)(clip.performAttackColliders[0])).Size;
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) == ((0)))
					{
						num = 2;
						continue;
					}
					goto IL_0098;
				case 12:
					((ColliderComponent)(colliderComponent)).ClearAttackColliders();
					goto IL_04a0;
				case 19:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 21;
						continue;
					}
					return;
				case 0:
					((ColliderComponent)(colliderComponent)).ClearPreDodgeAttackColliders();
					goto IL_0546;
				case 15:
					((ColliderComponent)(colliderComponent)).SetFakeAttackColliders((List<ColliderInfo>)(clip.fakeAttackColliders));
					return;
				case 5:
					tSVector = ((ColliderInfo)(clip.attackColliders[0])).Size;
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) == ((0)))
					{
						num = 12;
						continue;
					}
					goto IL_020e;
				case 7:
					((ColliderComponent)(colliderComponent)).SetPreParryAttackColliders((List<ColliderInfo>)(clip.preParryAttackColliders));
					goto IL_0488;
				case 25:
					if (clip.performAttackColliders.Count == (1))
					{
						num = 13;
						continue;
					}
					goto IL_0098;
				case 4:
					if (clip.preParryAttackColliders.Count == (1))
					{
						num = 20;
						continue;
					}
					goto IL_008c;
				case 3:
					if (actorColliderTrack.enableHurtCollider)
					{
						num = 11;
						continue;
					}
					goto IL_02a7;
				case 21:
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					((Entity)(((Unit)(unit)).RootUnit)).GetComponent<BuffViewComponent>();
					if (colliderComponent != null)
					{
						num = 23;
						continue;
					}
					return;
				case 24:
					((ColliderComponent)(colliderComponent)).SetPerformAttackColliders((List<ColliderInfo>)(clip.performAttackColliders));
					goto IL_0381;
				case 14:
					if (clip.preDodgeAttackColliders.Count == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						continue;
					}
					goto IL_04e4;
				case 22:
					actorColliderTrack = ((ActionClip)(clip)).parent as ActorColliderTrack;
					if (actorColliderTrack != null)
					{
						num = 3;
						continue;
					}
					goto IL_02a7;
				case 28:
					if (clip.attackColliders.Count > 0)
					{
						num = 26;
						continue;
					}
					goto IL_04a0;
				case 23:
					if (clip.performAttackColliders.Count > 0)
					{
						num = 25;
						continue;
					}
					goto IL_0381;
				case 16:
					if (clip.preParryAttackColliders.Count > 0)
					{
						num = 4;
						continue;
					}
					goto IL_0488;
				case 27:
					tSVector = ((ColliderInfo)(clip.preDodgeAttackColliders[0])).Size;
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) == ((0)))
					{
						num = 0;
						continue;
					}
					goto IL_04e4;
				case 6:
					if (clip.fakeAttackColliders.Count > 0)
					{
						num = 15;
						continue;
					}
					return;
				case 11:
					if (clip.hurtColliders.Count > 0)
					{
						num = 8;
						continue;
					}
					goto IL_02a7;
				case 18:
					((ColliderComponent)(colliderComponent)).SetAttackColliders((List<ColliderInfo>)(clip.attackColliders));
					goto IL_04a0;
				case 10:
					((ColliderComponent)(colliderComponent)).SetPreDodgeAttackColliders((List<ColliderInfo>)(clip.preDodgeAttackColliders));
					goto IL_0546;
				case 9:
					((ColliderComponent)(colliderComponent)).ClearPreParryAttackColliders();
					goto IL_0488;
				case 1:
					if (clip.preDodgeAttackColliders.Count > 0)
					{
						num = 14;
						continue;
					}
					goto IL_0546;
				case 2:
					((ColliderComponent)(colliderComponent)).ClearPerformAttackColliders();
					goto IL_0381;
				case 8:
					{
						((ColliderComponent)(colliderComponent)).SetHurtColliders((List<ColliderInfo>)(clip.hurtColliders));
						goto IL_02a7;
					}
					IL_008c:
					num = 7;
					continue;
					IL_0546:
					num = 28;
					continue;
					IL_020e:
					num = 18;
					continue;
					IL_04a0:
					num = 22;
					continue;
					IL_04e4:
					num = 10;
					continue;
					IL_0381:
					num = 16;
					continue;
					IL_02a7:
					num = 6;
					continue;
					IL_0098:
					num = 24;
					continue;
					IL_0488:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((325901484));
			goto IL_0494;
		}

		public static ColliderInfo ConvertOldBoxToNewBox(CLIP_LogicCollider clip, ColliderInfo oldBox)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				TSVector tSVector = (((ColliderInfo)(oldBox)).Rotation) * (((ColliderInfo)(oldBox)).Center);
				TSVector tSVector2 = (TSQuaternion.Inverse((((ColliderInfo)(oldBox)).Rotation))) * (tSVector);
				((ColliderInfo)(oldBox)).Center = (tSVector2);
				return oldBox;
			}
			}
			TraceRt.E0((ExprUtility.Add((848431032), (-568263449))));
			goto IL_0018;
		}
	}
}
