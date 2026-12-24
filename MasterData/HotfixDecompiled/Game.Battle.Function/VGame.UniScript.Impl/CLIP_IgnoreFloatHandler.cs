namespace VGame.UniScript.Impl
{
	public class CLIP_IgnoreFloatHandler : AActionClipHandler<CLIP_IgnoreFloat>
	{
		public override void OnEnter(CLIP_IgnoreFloat clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00cc;
			IL_00cc:
			num = 0;
			goto IL_000b;
			IL_000b:
			CLIP_IgnoreFloat cLIP_IgnoreFloat = default;
			int num2 = default;
			Unit unit = default;
			object obj3 = default;
			CLIP_IgnoreFloat cLIP_IgnoreFloat3 = default;
			PhysicsComponent physicsComponent2 = default;
			SerializableUnit serializableUnit = default;
			while (true)
			{
				CLIP_IgnoreFloat cLIP_IgnoreFloat4;
				int num3;
				object obj;
				CLIP_IgnoreFloat cLIP_IgnoreFloat2;
				PhysicsComponent physicsComponent;
				switch (num)
				{
				case 1:
					cLIP_IgnoreFloat4 = cLIP_IgnoreFloat;
					num3 = TraceRt.WI((num2), (507156521));
					goto IL_0188;
				case 6:
					unit = (Unit)obj3;
					if (unit == null)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					cLIP_IgnoreFloat3.physicsComp = physicsComponent2;
					((PhysicsComponent)(clip.physicsComp)).IgnoreFloat = (((byte)(1))) != 0;
					cLIP_IgnoreFloat4 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_IgnoreFloat = cLIP_IgnoreFloat4;
						num = 1;
						continue;
					}
					goto IL_0188;
				case 2:
					obj = ((SerializableUnit)(serializableUnit)).Unit;
					goto IL_014f;
				case 3:
					cLIP_IgnoreFloat2 = cLIP_IgnoreFloat3;
					physicsComponent = physicsComponent2;
					TraceRt.WO((physicsComponent), (39097223));
					goto IL_016a;
				case 0:
				{
					SerializableUnit obj2 = ((ActionClip)(clip)).actor as SerializableUnit;
					if (obj2 == null)
					{
						serializableUnit = obj2;
						num = 9;
					}
					else
					{
						serializableUnit = obj2;
						num = 2;
					}
					continue;
				}
				case 5:
					cLIP_IgnoreFloat2 = clip;
					physicsComponent = ((Entity)(unit)).GetComponent<PhysicsComponent>();
					if (TraceRt.On)
					{
						physicsComponent2 = physicsComponent;
						cLIP_IgnoreFloat3 = cLIP_IgnoreFloat2;
						num = 3;
						continue;
					}
					goto IL_016a;
				case 9:
					obj = null;
					goto IL_014f;
				case 8:
					{
						cLIP_IgnoreFloat.needRestore = (byte)num2 != 0;
						return;
					}
					IL_0188:
					num2 = num3;
					cLIP_IgnoreFloat = cLIP_IgnoreFloat4;
					num = 8;
					continue;
					IL_016a:
					physicsComponent2 = physicsComponent;
					cLIP_IgnoreFloat3 = cLIP_IgnoreFloat2;
					num = 4;
					continue;
					IL_014f:
					obj3 = obj;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((28408152));
			goto IL_00cc;
		}

		public override void OnExit(CLIP_IgnoreFloat clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 2;
			goto IL_000b;
			IL_000b:
			CLIP_IgnoreFloat cLIP_IgnoreFloat2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_IgnoreFloat cLIP_IgnoreFloat;
				int num2;
				switch (num)
				{
				case 3:
					if (clip.needRestore)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					cLIP_IgnoreFloat2.needRestore = (byte)num3 != 0;
					((PhysicsComponent)(clip.physicsComp)).IgnoreFloat = (((byte)(0))) != 0;
					return;
				case 2:
					if (clip.physicsComp != null)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					cLIP_IgnoreFloat = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_IgnoreFloat2 = cLIP_IgnoreFloat;
						num = 4;
						continue;
					}
					goto IL_00eb;
				case 4:
					{
						cLIP_IgnoreFloat = cLIP_IgnoreFloat2;
						num2 = TraceRt.WI((num3), (0x1078374E ^ 8375339));
						goto IL_00eb;
					}
					IL_00eb:
					num3 = num2;
					cLIP_IgnoreFloat2 = cLIP_IgnoreFloat;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((212951168));
			goto IL_002b;
		}

		public override void OnRootDisabled(CLIP_IgnoreFloat clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00df;
			IL_00df:
			num = 0;
			goto IL_0008;
			IL_0008:
			CLIP_IgnoreFloat cLIP_IgnoreFloat = default;
			int num2 = default;
			while (true)
			{
				CLIP_IgnoreFloat cLIP_IgnoreFloat2;
				int num3;
				switch (num)
				{
				case 5:
					cLIP_IgnoreFloat2 = cLIP_IgnoreFloat;
					num3 = TraceRt.WI((num2), (135928595));
					goto IL_00f7;
				case 1:
					if (clip.needRestore)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					if (clip.physicsComp != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					cLIP_IgnoreFloat2 = clip;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_IgnoreFloat = cLIP_IgnoreFloat2;
						num = 5;
						continue;
					}
					goto IL_00f7;
				case 3:
					{
						cLIP_IgnoreFloat.needRestore = (byte)num2 != 0;
						((PhysicsComponent)(clip.physicsComp)).IgnoreFloat = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						return;
					}
					IL_00f7:
					num2 = num3;
					cLIP_IgnoreFloat = cLIP_IgnoreFloat2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((130778720));
			goto IL_00df;
		}
	}
}
