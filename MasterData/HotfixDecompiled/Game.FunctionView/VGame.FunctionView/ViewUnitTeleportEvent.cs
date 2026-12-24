namespace VGame.FunctionView
{
	[FriendOf(typeof(UnitView))]
	[Event(SceneType.Current)]
	public class ViewUnitTeleportEvent : AEvent<Evt_ViewUnitTeleport>
	{
		protected override void Run(Scene scene, Evt_ViewUnitTeleport args)
		{
			int num = 1;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unitView.Teleported = (byte)(1) != 0;
					return;
				}
				unitView = UnitViewRegistry.ViewOf((args.LogicId));
				if (unitView != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
