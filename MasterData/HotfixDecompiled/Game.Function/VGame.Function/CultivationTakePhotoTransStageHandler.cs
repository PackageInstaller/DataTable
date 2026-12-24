namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class CultivationTakePhotoTransStageHandler : AEvent<Evt_CultivationScriptEndWaitStory>
	{
		protected override void Run(Scene scene, Evt_CultivationScriptEndWaitStory evt)
		{
			CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).ScheduleComp();
			Log.LogInfo((string)("[Cultivation][ScriptEnd] 收到拍照等待剧情标志事件: ScriptEndWaitStory:{0}"), ((evt.ScriptEndWaitStory ? ((byte)1) : ((byte)0))) != 0);
			((CultivationScheduleComponent)(cultivationScheduleComponent)).SetScriptEndWaitStory(((evt.ScriptEndWaitStory ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
