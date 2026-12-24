namespace VGame.UniScript.Impl
{
	public class CLIP_OnColliderHitHandler : EventClipHandler<CLIP_OnColliderHit>
	{
		public override void OnEnter(CLIP_OnColliderHit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ColliderHit>)(new Action<Evt_ColliderHit>(clip.OnAttackHit)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((240853148));
			goto IL_0023;
		}

		public override void OnExit(CLIP_OnColliderHit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0089;
			IL_0089:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ColliderHit>)(new Action<Evt_ColliderHit>(clip.OnAttackHit)));
					return;
				}
				break;
			}
			TraceRt.E0((108294744));
			goto IL_0089;
		}

		public override void OnRootDestroyed(CLIP_OnColliderHit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 2;
					continue;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ColliderHit>)(new Action<Evt_ColliderHit>(clip.OnAttackHit)));
					return;
				}
				break;
			}
			TraceRt.E0((15105183));
			goto IL_0041;
		}
	}
}
