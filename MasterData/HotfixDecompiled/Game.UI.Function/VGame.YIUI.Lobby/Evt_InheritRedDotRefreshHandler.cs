namespace VGame.YIUI.Lobby
{
	[Event(SceneType.Client)]
	public class Evt_InheritRedDotRefreshHandler : AEvent<Evt_InheritRedDotRefresh>
	{
		protected override void Run(Scene scene, Evt_InheritRedDotRefresh evt)
		{
			int num = 1;
			PlayerComponent playerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Error((string)("[CultivationInherit][Complete] 红点刷新收束失败，PlayerComponent为空"));
					return;
				case 2:
					ReflectionCardInheritService.CompleteInherit((((PlayerComponent)(playerComponent)).GID), (string)("继承红点刷新确认结束"));
					return;
				}
				CultivationInheritUtil.RefreshCultivationInheritRedDot();
				playerComponent = ((Entity)(scene)).PlayerComp();
				num = ((playerComponent == null) ? 0 : 2);
			}
		}
	}
}
