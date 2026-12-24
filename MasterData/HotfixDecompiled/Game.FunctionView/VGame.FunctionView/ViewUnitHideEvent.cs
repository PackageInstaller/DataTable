namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ViewUnitHideEvent : AEvent<Evt_ViewUnitHide>
	{
		protected override void Run(Scene scene, Evt_ViewUnitHide args)
		{
			int num = 1;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((UnitView)(unitView)).SetHidden(((args.Hide ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				UnitView unitView2 = UnitViewRegistry.ViewOf((args.LogicId));
				if (unitView2 == null)
				{
					unitView = unitView2;
					num = 2;
				}
				else
				{
					unitView = unitView2;
					num = 0;
				}
			}
		}
	}
}
