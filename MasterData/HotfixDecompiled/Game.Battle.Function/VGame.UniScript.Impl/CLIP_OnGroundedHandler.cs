namespace VGame.UniScript.Impl
{
	public class CLIP_OnGroundedHandler : EventClipHandler<CLIP_OnGrounded>
	{
		public override bool OnInitialize(CLIP_OnGrounded clip)
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public override void OnEnter(CLIP_OnGrounded clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_GroundedState>)(new Action<Evt_GroundedState>(clip.OnGroundedState)), (((byte)(0))) != 0);
					return;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						goto IL_0063;
					}
					return;
				}
				break;
				IL_0063:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Add((-1766324957), (1788730973))));
			goto IL_001c;
		}

		public override void OnExit(CLIP_OnGrounded clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_001f;
			IL_001f:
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
						goto IL_0067;
					}
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_GroundedState>)(new Action<Evt_GroundedState>(clip.OnGroundedState)));
					return;
				}
				break;
				IL_0067:
				num = 1;
			}
			TraceRt.E0((346284366));
			goto IL_001f;
		}

		public override void OnRootDestroyed(CLIP_OnGrounded clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004e;
			IL_004e:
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
						goto IL_001c;
					}
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_GroundedState>)(new Action<Evt_GroundedState>(clip.OnGroundedState)));
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((436356945));
			goto IL_004e;
		}
	}
}
