namespace VGame.YIUI.Common
{
	public sealed class Popup_CommonContent_1 : Popup_CommonContent_1Base
	{
		private UnityAction _CloseAction;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Popup_CommonContent_1Base)(this)).u_ComBtn_CloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1)).RemoveAllBtnAction();
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2)).RemoveAllBtnAction();
		}

		public void SetData(string title, UnityAction leftAction, UnityAction rightAction, string leftLabel = "取消", string rightLabel = "确认", BtnPopupStyle leftStyle = BtnPopupStyle.Black, BtnPopupStyle rightStyle = BtnPopupStyle.Yellow, bool showCloseBtn = false, UnityAction closeAction = null)
		{
			((TMP_Text)(((Popup_CommonContent_1Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1)).SetBtnAction((UnityAction)(leftAction));
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2)).SetBtnAction((UnityAction)(rightAction));
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1)).SetBtnName((string)(leftLabel));
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2)).SetBtnName((string)(rightLabel));
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_1)).SetBtnState((BtnPopupStyle)((int)leftStyle));
			((Btn_Common_Mid)(((Popup_CommonContent_1Base)(this)).u_UIBtn_Common_Mid_2)).SetBtnState((BtnPopupStyle)((int)rightStyle));
			_CloseAction = closeAction;
			((GameObject)(((UnityEngine.Component)(((Popup_CommonContent_1Base)(this)).u_ComBtn_CloseRectTransform)).gameObject)).SetActive(((showCloseBtn ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetTitle(string title)
		{
			((TMP_Text)(((Popup_CommonContent_1Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(title);
		}

		private void OnClickClose()
		{
			int num = 2;
			UnityAction unityAction = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					unityAction();
					return;
				}
				UnityAction closeAction = _CloseAction;
				if (closeAction == null)
				{
					unityAction = closeAction;
					num = 1;
				}
				else
				{
					unityAction = closeAction;
					num = 0;
				}
			}
		}
	}
}
