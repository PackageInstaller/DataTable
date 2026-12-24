namespace VGame.YIUI.ActivityCenter
{
	public sealed class VtuberBlessActivity : VtuberBlessActivityBase, IActivity
	{
		private ActivityData activityData;

		private const string SoundOpen = "Play_ui_system_activity_letter_enter";

		private const string SoundClickMission = "Play_ui_system_common_entrance_tiny";

		private const string SoundClickGoBless = "Play_ui_system_common_entrance_middle";

		protected override void Initialize()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_UI_VtuberBlessMissionRedDot>)(new Action<Evt_UI_VtuberBlessMissionRedDot>(OnMissionRedDot)), (((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_UI_VtuberBlessMissionRedDot>)(new Action<Evt_UI_VtuberBlessMissionRedDot>(OnMissionRedDot)));
		}

		private void OnMissionRedDot(Evt_UI_VtuberBlessMissionRedDot evt)
		{
			((VtuberBlessActivity)(this)).SetRedDotCount((evt.Count));
		}

		protected override void OnEventClickHelpBtnAction()
		{
			VtuberBlessMainPanel.ShowRulesPopup((ActivityData)(activityData));
		}

		protected override void OnEventClickGotoBlessBtnAction()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_common_entrance_middle"), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<VtuberBlessMainPanel, ActivityData>((ActivityData)(activityData), (EWindowOpenOption)(0)))).Coroutine();
		}

		protected override void OnEventClickActivityTaskBtnAction()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_common_entrance_tiny"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<VtuberBlessMissionPanel>((EWindowOpenOption)(0)))).Coroutine();
		}

		public void SetActivity(ActivityData data)
		{
			activityData = data;
		}

		private void SetRedDotCount(int count)
		{
			((VGameRedDotBindSingle)(((VtuberBlessActivityBase)(this)).u_ComRedDotVGameRedDotBindSingle)).ApplyCount((count));
		}

		public ETTask OnOpen()
		{
			int num2 = default;
						goto __obf_state_1132_default;
			__obf_state_1132_default:
				((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_activity_letter_enter"), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
				num2 = 0;
				if (activityData != null)
				{
					goto __obf_state_1132_2;
				}
				goto IL_00aa;
			__obf_state_1132_2:
				num2 = activityData.RedDotCount;
				goto IL_00aa;
			__obf_state_1132_0:
				{
					((VtuberBlessActivity)(this)).SetRedDotCount((num2));
					return ETTask.CompletedTask;
				}
			IL_00aa:
				goto __obf_state_1132_0;


		}
	}
}
