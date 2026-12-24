namespace VGame.FunctionView
{
	public class DeletePhoneHistory : DirectorActionClip
	{
		protected override void OnEnter()
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = SceneUtil.FirstClientScene();
			TraceRt.ViewEnter((ExprUtility.Add((987998759), (-453288259))));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
			TraceRt.ViewExit();
			((Slate.ActionClip)(this)).OnEnter();
		}
	}
}
