namespace VGame.Battle.Model.EventDef
{
	[ViewScript]
	public struct Evt_PlayFlyEffect : IEventDispatcherArg
	{
		public int SelfId;

		public int FromId;

		public int ToId;

		public FlyEffectParam Param;

		public Evt_PlayFlyEffect(int fromId, int toId, in FlyEffectParam param, int timeOwnerId = 0)
		{
			int num = 0;
			ref Evt_PlayFlyEffect reference3 = default;
			ref Evt_PlayFlyEffect reference = default;
			int selfId = default;
			while (true)
			{
				ref Evt_PlayFlyEffect reference2;
				int num2;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					num2 = timeOwnerId;
					goto IL_0048;
				case 3:
					reference2 = ref reference3;
					num2 = fromId;
					goto IL_0048;
				case 2:
					{
						reference.SelfId = selfId;
						FromId = fromId;
						ToId = toId;
						Param = param;
						return;
					}
					IL_0048:
					selfId = num2;
					reference = ref reference2;
					num = 2;
					continue;
				}
				if (timeOwnerId != 0)
				{
					reference3 = ref this;
					num = 1;
				}
				else
				{
					reference3 = ref this;
					num = 3;
				}
			}
		}
	}
}
