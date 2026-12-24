namespace VGame.YIUI.Common
{
	public sealed class Btn_Common_Mid : Btn_Common_MidBase
	{
		public void SetBtnState(Etype state)
		{
			((Btn_Common_MidBase)(this)).ApplyStatetype((Btn_Common_MidBase.Etype)((int)state));
		}

		public void SetBtnName(string name)
		{
			((TMP_Text)(((Btn_Common_MidBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(name);
		}

		public void SetBtnAction(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Common_MidBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(action));
		}

		public void SetBtnAudio(int soundId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Btn_Common_MidBase)(this)).u_ComClickUIButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Btn_Common_MidBase)(this)).u_ComClickUIButton.btnAudioId = soundId;
					return;
				}
				num = 1;
			}
		}

		public void RemoveBtnAction(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Common_MidBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(action));
		}

		public void RemoveAllBtnAction()
		{
			((UnityEventBase)(((Button)(((Btn_Common_MidBase)(this)).u_ComClickUIButton)).onClick)).RemoveAllListeners();
		}

		public void SetBtnState(BtnPopupStyle state)
		{
			((UIStateBinder)(((Btn_Common_MidBase)(this)).u_ComBtn_Common_MidUIStateBinder)).ApplyState(((int)state));
		}
	}
}
