namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class HideFxEvent : AEvent<Evt_HideFx>
	{
		protected override void Run(Scene scene, Evt_HideFx a)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					a.FxInfo.removed = (byte)(1) != 0;
					return;
				}
				if (a.FxInfo != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
