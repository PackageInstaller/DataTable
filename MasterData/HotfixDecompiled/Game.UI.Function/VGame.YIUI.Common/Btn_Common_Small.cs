namespace VGame.YIUI.Common
{
	public sealed class Btn_Common_Small : Btn_Common_SmallBase
	{
		public enum EBtn_Cultivation_BigState
		{
			Yellow,
			White,
			Disable,
			Black
		}

		public void SetBtnState(EBtn_Cultivation_BigState state)
		{
			((UIStateBinder)(((Btn_Common_SmallBase)(this)).u_ComType)).ApplyState(((int)state));
		}

		public void SetBtnName(string name)
		{
			((TMP_Text)(((Btn_Common_SmallBase)(this)).u_ComTxt_BtnTextMeshProUGUI)).text = (string)(name);
		}

		public void SetBtnAction(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Common_SmallBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(action));
		}

		public void RemoveBtnAction(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Common_SmallBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(action));
		}

		public void SetBtnAudio(int soundId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Btn_Common_SmallBase)(this)).u_ComClickUIButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Btn_Common_SmallBase)(this)).u_ComClickUIButton.btnAudioId = soundId;
					return;
				}
				num = 0;
			}
		}

		public void RemoveAllBtnActions()
		{
			((UnityEventBase)(((Button)(((Btn_Common_SmallBase)(this)).u_ComClickUIButton)).onClick)).RemoveAllListeners();
		}
	}
}
