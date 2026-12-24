namespace VGame.UniScript.Impl
{
	public class CLIP_ClearHurtColliderHandler : AActionClipHandler<CLIP_ClearHurtCollider>
	{
		public override void OnEnter(CLIP_ClearHurtCollider clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CLIP_ClearHurtCollider cLIP_ClearHurtCollider = default;
			while (true)
			{
				CLIP_ClearHurtCollider cLIP_ClearHurtCollider2;
				int num3;
				switch (num)
				{
				case 3:
					cLIP_ClearHurtCollider2 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_ClearHurtCollider = cLIP_ClearHurtCollider2;
						num = 2;
						continue;
					}
					goto IL_0095;
				case 2:
					cLIP_ClearHurtCollider2 = cLIP_ClearHurtCollider;
					num3 = TraceRt.WI((num2), (397691925));
					goto IL_0095;
				case 1:
					{
						cLIP_ClearHurtCollider.bEnter = (byte)num2 != 0;
						((CLIP_ClearHurtColliderHandler)(this)).ClearCollider((CLIP_ClearHurtCollider)(clip));
						return;
					}
					IL_0095:
					num2 = num3;
					cLIP_ClearHurtCollider = cLIP_ClearHurtCollider2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1708459901), (-1482809952))));
			goto IL_0020;
		}

		public override void OnExit(CLIP_ClearHurtCollider clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_007d;
			IL_007d:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			CLIP_ClearHurtCollider cLIP_ClearHurtCollider = default;
			while (true)
			{
				CLIP_ClearHurtCollider cLIP_ClearHurtCollider2;
				int num3;
				switch (num)
				{
				case 4:
					cLIP_ClearHurtCollider2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_ClearHurtCollider = cLIP_ClearHurtCollider2;
						num = 2;
						continue;
					}
					goto IL_00c6;
				case 2:
					cLIP_ClearHurtCollider2 = cLIP_ClearHurtCollider;
					num3 = TraceRt.WI((num2), (302737496));
					goto IL_00c6;
				case 1:
					if (clip.bEnter)
					{
						num = 4;
						continue;
					}
					goto IL_006d;
				case 0:
					cLIP_ClearHurtCollider.bEnter = (byte)num2 != 0;
					((CLIP_ClearHurtColliderHandler)(this)).RestoreCollider((CLIP_ClearHurtCollider)(clip));
					goto IL_006d;
				case 5:
					{
						((AActionClipHandler<CLIP_ClearHurtCollider>)(this)).OnExit((CLIP_ClearHurtCollider)(clip));
						return;
					}
					IL_00c6:
					num2 = num3;
					cLIP_ClearHurtCollider = cLIP_ClearHurtCollider2;
					num = 0;
					continue;
					IL_006d:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((164503840));
			goto IL_007d;
		}

		public override void OnRootDestroyed(CLIP_ClearHurtCollider clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00ac;
			IL_00ac:
			num = 0;
			goto IL_0008;
			IL_0008:
			CLIP_ClearHurtCollider cLIP_ClearHurtCollider2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_ClearHurtCollider cLIP_ClearHurtCollider;
				int num2;
				switch (num)
				{
				case 2:
					cLIP_ClearHurtCollider2.bEnter = (byte)num3 != 0;
					((CLIP_ClearHurtColliderHandler)(this)).RestoreCollider((CLIP_ClearHurtCollider)(clip));
					goto IL_00b7;
				case 5:
					cLIP_ClearHurtCollider = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_ClearHurtCollider2 = cLIP_ClearHurtCollider;
						num = 3;
						continue;
					}
					goto IL_00cf;
				case 0:
					if (clip.bEnter)
					{
						num = 5;
						continue;
					}
					goto IL_00b7;
				case 3:
					cLIP_ClearHurtCollider = cLIP_ClearHurtCollider2;
					num2 = TraceRt.WI((num3), (271856096));
					goto IL_00cf;
				case 1:
					{
						((AActionClipHandler<CLIP_ClearHurtCollider>)(this)).OnRootDestroyed((CLIP_ClearHurtCollider)(clip));
						return;
					}
					IL_00b7:
					num = 1;
					continue;
					IL_00cf:
					num3 = num2;
					cLIP_ClearHurtCollider2 = cLIP_ClearHurtCollider;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((126142435));
			goto IL_00ac;
		}

		private void ClearCollider(CLIP_ClearHurtCollider clip)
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
				ColliderComponent colliderComponent = ((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).GetComponent<ColliderComponent>();
				((ColliderComponent)(colliderComponent)).GetHurtColliders((List<ColliderInfo>)(clip.tempColliders));
				((ColliderComponent)(colliderComponent)).ClearHurtColliders();
				return;
			}
			}
			TraceRt.E0((159516588));
			goto IL_0018;
		}

		private void RestoreCollider(CLIP_ClearHurtCollider clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list = default;
			while (true)
			{
				List<ColliderInfo> list2;
				switch (num)
				{
				case 2:
					if (clip.tempColliders.Count > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((ColliderComponent)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).GetComponent<ColliderComponent>())).SetHurtColliders((List<ColliderInfo>)(clip.tempColliders));
					list2 = clip.tempColliders;
					if (TraceRt.On)
					{
						list = list2;
						num = 1;
						continue;
					}
					goto IL_00f5;
				case 1:
					list2 = list;
					TraceRt.WS((0x76906767 ^ 1726717251));
					goto IL_00f5;
				case 0:
					{
						list.Clear();
						return;
					}
					IL_00f5:
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((0xE585216 ^ 166308315));
			goto IL_0050;
		}
	}
}
