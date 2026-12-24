namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class LockstepNetworkTipsEvent : AEvent<Evt_LockstepNetworkTips>
	{
		protected override void Run(Scene scene, Evt_LockstepNetworkTips args)
		{
			while (true)
			{
				switch (num)
				{
				case 2:
					UIHelper.ShowLoadingTipsStack((string)(Lang.GetText((302113), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
					return;
				default:
					num = ((!args.Show) ? 0 : 2);
					break;
				case 0:
					UIHelper.HideLoadingTipsStack();
					return;
				}
			}
		}
	}
}
