namespace VGame.Battle.Function
{
	[FriendOf(typeof(BTComponent))]
	public static class BTComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BTComponent_AwakeSystem : AwakeSystem<BTComponent>
		{
			protected override void Awake(BTComponent self)
			{
				BTComponentSystem.Awake((BTComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_BTComponent_DestroySystem : DestroySystem<BTComponent>
		{
			protected override void Destroy(BTComponent self)
			{
				BTComponentSystem.Destroy((BTComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BTComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BTComponent)(self)).BT = (UniBT)(BTComponentSystem.StartBTInfo((BTComponent)(self), (333)));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((1986459043), (2106649856))));
			goto IL_0038;
		}

		public static void ResetForBattleStart(this BTComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Graph)(((BTComponent)(self)).BT)).Stop((((byte)(0))) != 0);
				BTComponentSystem.Awake((BTComponent)(self));
				return;
			}
			TraceRt.E0((299870295));
			goto IL_0029;
		}

		[EntitySystem]
		private static void Destroy(this BTComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Graph)(((BTComponent)(self)).BT)).Stop((((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((328284185));
			goto IL_0031;
		}

		private static UniBT StartBTInfo(this BTComponent self, int stateId)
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
			UniBT uniBT = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					uniBT = SerializeHelper.Deserialize<UniBT>((string)(PathUtil.GetBehaviorTreePath((stateId))), (((byte)(1))) != 0);
					if (uniBT != null)
					{
						goto IL_0076;
					}
					return null;
				case 0:
					((Graph)(uniBT)).StartGraph((IUniAgent)(self), (IBlackboard)(((Graph)(uniBT)).localBlackboard), (Graph.UpdateMode)(3), (Action<bool>)(null), (ETCancellationToken)(null), (((byte)(0))) != 0);
					return uniBT;
				}
				break;
				IL_0076:
				num = 0;
			}
			TraceRt.E1((260066195), (stateId));
			goto IL_001c;
		}

		public static void Restart(this BTComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Graph)(((BTComponent)(self)).BT)).Restart();
				return;
			}
			TraceRt.E0((423007608));
			goto IL_0040;
		}
	}
}
