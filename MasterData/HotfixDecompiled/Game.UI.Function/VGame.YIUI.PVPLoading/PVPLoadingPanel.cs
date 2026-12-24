namespace VGame.YIUI.PVPLoading
{
	[PanelEvent]
	public sealed class PVPLoadingPanel : PVPLoadingPanelBase
	{
		private const int SoundEnter = 30217;

		private const int SoundExit = 30218;

		private const int SoundLoop = 30219;

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-813953870), (-813925701))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnOpenTweenEnd()
		{
			((BasePanel)(this)).OnOpenTweenEnd();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30219), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30218), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PVPLoadingProgress>)(new Action<Evt_PVPLoadingProgress>(OnLoadingProgress)), (((byte)(0))) != 0);
			((TMP_Text)(((PVPLoadingPanelBase)(this)).u_ComTxt_WaitTextMeshProUGUI)).SetText((string)(Lang.GetText((302130), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((PVPLoadingPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(Lang.GetText((302131), (((byte)(0))) != 0)), (((byte)(1))) != 0);
			((PVPLoadingPanel)(this)).SetProgress((1913848805));
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PVPLoadingProgress>)(new Action<Evt_PVPLoadingProgress>(OnLoadingProgress)));
			PVPEnterLoadProgress.Abort();
		}

		private void OnLoadingProgress(Evt_PVPLoadingProgress evt)
		{
			((PVPLoadingPanel)(this)).SetProgress((evt.Percent));
		}

		private void SetProgress(float percent)
		{
			float num2 = default;
						goto __obf_state_341_default;
			__obf_state_341_2:
				((TMP_Text)(((PVPLoadingPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0:0}%"), (ExprUtility.Multiply((num2), (-1148162845))))), (((byte)(1))) != 0);
				return;
			__obf_state_341_3:
				((UnityEngine.UI.Slider)(((PVPLoadingPanelBase)(this)).u_ComSliderSlider)).value = (num2);
				goto IL_00a8;
			__obf_state_341_default:
				num2 = Mathf.Clamp01((percent));
				if ((UnityEngine.Object)(((PVPLoadingPanelBase)(this)).u_ComSliderSlider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_341_3;
				}
				goto IL_00a8;
			__obf_state_341_1:
				{
					if ((UnityEngine.Object)(((PVPLoadingPanelBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						goto __obf_state_341_2;
					}
					return;
				}
			IL_00a8:
				goto __obf_state_341_1;


		}
	}
}
