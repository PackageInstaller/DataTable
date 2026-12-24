namespace VGame.YIUI.Common
{
	public sealed class Btn_Common_Popup : Btn_Common_PopupBase
	{
		private int _refId;

		private string _btnName = "";

		private string cutDownTime = "{0}s";

		private int _cutDownTime;

		private EType _resumeType = (EType)ExprUtility.Xor((-2097817526), (-2097817525));

		public unsafe void SetBtnWithCutDownMode(string name, double time, UnityAction callback, EType resumeType = EType.State1_White)
		{
			int num = 1;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((CountDownMgr)(countDownMgr)).Add(ref _refId, (time), (-690150853), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(TimerCallback)), (((byte)(1))) != 0);
					return;
				}
				((Btn_Common_Popup)(this)).RemoveAllBtnActions();
				((Btn_Common_Popup)(this)).SetBtnAction((UnityAction)(callback));
				_btnName = name;
				_cutDownTime = (int)time;
				_resumeType = resumeType;
				((TMP_Text)(((Btn_Common_PopupBase)(this)).u_ComTxt_MainTextMeshProUGUI)).text = (string)(_btnName);
				((GameObject)(((UnityEngine.Component)(((Btn_Common_PopupBase)(this)).u_ComText_TimeRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 0;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 2;
				}
			}
		}

		private void TimerCallback(double residueTime, double elapseTime, double totalTime)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Btn_Common_PopupBase)(this)).ApplyStateType((Btn_Common_PopupBase.EType)((int)_resumeType));
					((Selectable)(((Btn_Common_PopupBase)(this)).u_ComClickUIButton)).interactable = (((byte)(1))) != 0;
					((GameObject)(((UnityEngine.Component)(((Btn_Common_PopupBase)(this)).u_ComText_TimeRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00f7;
				case 0:
					((Btn_Common_PopupBase)(this)).ApplyStateType((Btn_Common_PopupBase.EType)(2));
					((Selectable)(((Btn_Common_PopupBase)(this)).u_ComClickUIButton)).interactable = (((byte)(0))) != 0;
					((TMP_Text)(((Btn_Common_PopupBase)(this)).u_ComTxt_TimeTextMeshProUGUI)).SetText((string)(ZString.Format((string)(cutDownTime), (_cutDownTime))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_00f7;
				default:
					num = ((_cutDownTime <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 3:
					{
						_cutDownTime = ExprUtility.Subtract((_cutDownTime), (ExprUtility.Xor((-2097817526), (-2097817525))));
						return;
					}
					IL_00f7:
					num = 3;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			CountDownMgr countDownMgr = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((CountDownMgr)(countDownMgr)).Remove((_refId));
					return;
				}
				CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
				if (countDownMgr2 == null)
				{
					countDownMgr = countDownMgr2;
					num = 2;
				}
				else
				{
					countDownMgr = countDownMgr2;
					num = 1;
				}
			}
		}

		public void SetBtnInteractable(bool interactable)
		{
			((Selectable)(((Btn_Common_PopupBase)(this)).u_ComClickUIButton)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
		}

		public void SetBtnType(int state)
		{
			((UIStateBinder)(((Btn_Common_PopupBase)(this)).u_ComType)).ApplyState((state));
		}

		public void SetBtnName(string name)
		{
			((TMP_Text)(((Btn_Common_PopupBase)(this)).u_ComTxt_MainTextMeshProUGUI)).text = (string)(name);
		}

		public void SetBtnAudio(int soundId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Btn_Common_PopupBase)(this)).u_ComClickUIButton.btnAudioId = soundId;
					return;
				}
				if ((UnityEngine.Object)(((Btn_Common_PopupBase)(this)).u_ComClickUIButton) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetBtnText(string pt)
		{
			int num = 1;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num3 = 1;
					goto IL_008d;
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_008d;
				case 3:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_008d:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 3;
					continue;
				}
				((TMP_Text)(((Btn_Common_PopupBase)(this)).u_ComTxt_PTTextMeshProUGUI)).text = (string)(pt);
				UIStateBinder uIStateBinder4 = ((Btn_Common_PopupBase)(this)).u_ComPT;
				if (pt.Length <= 0)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 0;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 2;
				}
			}
		}

		public void SetBtnAction(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Common_PopupBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(action));
		}

		public void RemoveBtnAction(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Common_PopupBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(action));
		}

		public void RemoveAllBtnActions()
		{
			((UnityEventBase)(((Button)(((Btn_Common_PopupBase)(this)).u_ComClickUIButton)).onClick)).RemoveAllListeners();
		}
	}
}
