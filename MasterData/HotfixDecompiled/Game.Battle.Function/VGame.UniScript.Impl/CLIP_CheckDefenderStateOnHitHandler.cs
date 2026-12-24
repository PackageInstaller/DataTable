namespace VGame.UniScript.Impl
{
	public class CLIP_CheckDefenderStateOnHitHandler : EventClipHandler<CLIP_CheckDefenderStateOnHit>
	{
		public override void OnEnter(CLIP_CheckDefenderStateOnHit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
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
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_DefenderHitState>)(new Action<Evt_DefenderHitState>(clip.OnHit)), (((byte)(0))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((522541252));
			goto IL_004a;
		}

		public override void OnExit(CLIP_CheckDefenderStateOnHit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 2;
			goto IL_0008;
			IL_0008:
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
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_DefenderHitState>)(new Action<Evt_DefenderHitState>(clip.OnHit)));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1890978245), (1984123304))));
			goto IL_0081;
		}

		public override void OnRootDestroyed(CLIP_CheckDefenderStateOnHit clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0034;
			IL_0034:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 0:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_DefenderHitState>)(new Action<Evt_DefenderHitState>(clip.OnHit)));
					return;
				}
				break;
			}
			TraceRt.E0((209955135));
			goto IL_0034;
		}
	}
}
