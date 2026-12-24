namespace Slate.ActionClips
{
	[Name("剧情/设置剧情黑板值")]
	public class AT_SetStoryVariable : DirectorActionClip
	{
		public GlobalStoryFieldType targetVariable;

		public int targetValue;

		public override bool isValid => (byte)(1) != 0;

		protected override void OnEnter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (Enum.IsDefined(typeof(GlobalStoryFieldType), targetVariable) ? 3 : 0);
					break;
				case 0:
					Log.LogError((string)("[AT_SetStoryVariable] 未配置有效的剧情黑板字段(值={0})，已跳过"), ((int)targetVariable));
					return;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					if (!Application.isPlaying)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					if (ET.Singleton<ET.EventSystem>.Instance == null || YIUIComponent.ClientScene == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					Log.LogInfo((string)("[AT_SetStoryVariable] 设置剧情黑板值 {0} = {1}"), (GlobalStoryFieldType)((int)targetVariable), (targetValue));
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_StoryVariable evt_StoryVariable = new Evt_StoryVariable
					{
						Name = targetVariable,
						Value = targetValue
					};
					TraceRt.ViewEnter((ExprUtility.Add((-946331332), (1162289223))));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_StoryVariable));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				}
			}
		}
	}
}
