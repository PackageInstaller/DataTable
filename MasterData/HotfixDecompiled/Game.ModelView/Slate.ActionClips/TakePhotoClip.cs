namespace Slate.ActionClips
{
	[Name("调用拍照系统")]
	[Description("调用拍照系统")]
	public class TakePhotoClip : ActionClip
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public Cutscene cutscene;

			internal void <OnEnter>b__0()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cutscene)(cutscene)).Resume();
						return;
					}
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		public bool pauseCutscene = (byte)(1) != 0;

		public bool scriptEndImmediately = (byte)(1) != 0;

		public override string info => "调用拍照系统";

		protected override void OnEnter()
		{
			<>c__DisplayClass4_0 obj = default;
						goto __obf_state_512_default;
			__obf_state_512_default:
				obj = new <>c__DisplayClass4_0();
				obj.cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				Log.LogInfo((string)("[Cultivation][TakePhoto] 拍照节点触发: pauseCutscene:{0} scriptEndImmediately(拍照后进结算):{1}"), ((pauseCutscene ? ((byte)1) : ((byte)0))) != 0, ((scriptEndImmediately ? ((byte)1) : ((byte)0))) != 0);
				if (pauseCutscene)
				{
					goto __obf_state_512_3;
				}
				goto IL_0091;
			__obf_state_512_3:
				if ((UnityEngine.Object)(obj.cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_512_2;
				}
				goto IL_0091;
			__obf_state_512_2:
				((Cutscene)(obj.cutscene)).Pause();
				goto IL_0091;
			__obf_state_512_0:
				{
					Action p = obj.<OnEnter>b__0;
					Log.LogInfo((string)("[Cultivation][TakePhoto] 发布等待剧情标志 ScriptEndWaitStory:{0} 并打开拍照面板"), ((((scriptEndImmediately ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CultivationScriptEndWaitStory evt_CultivationScriptEndWaitStory = new Evt_CultivationScriptEndWaitStory
					{
						ScriptEndWaitStory = ((scriptEndImmediately ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)))
					};
					TraceRt.ViewEnter((453969884));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_CultivationScriptEndWaitStory));
					TraceRt.ViewExit();
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<bool, bool, Action> evt_ShowUIPanel = new Evt_ShowUIPanel<bool, bool, Action>
					{
						PanelName = "StoryAdvancedPhotoPanel",
						p1 = ((byte)(0) != 0),
						p2 = scriptEndImmediately,
						p3 = p
					};
					TraceRt.ViewEnter((408050216));
					((ET.EventSystem)(eventSystem2)).Publish((ET.Scene)(clientScene2), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
			IL_0091:
				goto __obf_state_512_0;


		}
	}
}
