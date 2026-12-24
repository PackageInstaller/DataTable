namespace VGame.UniScript.Impl
{
	public class CLIP_ApexCheckHandler : EventClipHandler<CLIP_ApexCheck>
	{
		public PhysicsComponent PhysicsComp;

		public override bool OnInitialize(CLIP_ApexCheck clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0093;
			IL_0093:
			num = 1;
			goto IL_000b;
			IL_000b:
			CLIP_ApexCheckHandler cLIP_ApexCheckHandler = default;
			PhysicsComponent physicsComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_ApexCheckHandler cLIP_ApexCheckHandler2;
				PhysicsComponent physicsComponent2;
				switch (num)
				{
				case 5:
					cLIP_ApexCheckHandler2 = cLIP_ApexCheckHandler;
					physicsComponent2 = physicsComponent;
					TraceRt.WO((physicsComponent2), (55684779));
					goto IL_00dd;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_006a;
				case 3:
					cLIP_ApexCheckHandler2 = this;
					physicsComponent2 = ((Entity)(unit)).GetComponent<PhysicsComponent>();
					if (TraceRt.On)
					{
						physicsComponent = physicsComponent2;
						cLIP_ApexCheckHandler = cLIP_ApexCheckHandler2;
						num = 5;
						continue;
					}
					goto IL_00dd;
				case 0:
					cLIP_ApexCheckHandler.PhysicsComp = physicsComponent;
					goto IL_006a;
				case 2:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00dd:
					physicsComponent = physicsComponent2;
					cLIP_ApexCheckHandler = cLIP_ApexCheckHandler2;
					num = 0;
					continue;
					IL_006a:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1324089095), (-995866179))));
			goto IL_0093;
		}

		public override void OnEnter(CLIP_ApexCheck clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						goto IL_001c;
					}
					return;
				case 0:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_FloatApex>)(new Action<Evt_FloatApex>(clip.OnFloatApex)), (((byte)(0))) != 0);
					return;
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E0((518582596));
			goto IL_002c;
		}

		public override void OnExit(CLIP_ApexCheck clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0048;
			IL_0048:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_FloatApex>)(new Action<Evt_FloatApex>(clip.OnFloatApex)));
					return;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						goto IL_0050;
					}
					return;
				}
				break;
				IL_0050:
				num = 0;
			}
			TraceRt.E0((206697316));
			goto IL_0048;
		}

		public override void OnRootDestroyed(CLIP_ApexCheck clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_008d;
			IL_008d:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_FloatApex>)(new Action<Evt_FloatApex>(clip.OnFloatApex)));
					return;
				case 0:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						goto IL_0082;
					}
					return;
				}
				break;
				IL_0082:
				num = 1;
			}
			TraceRt.E0((223315555));
			goto IL_008d;
		}
	}
}
