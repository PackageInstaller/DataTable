namespace VGame.YIUI.Common
{
	public sealed class Btn_Big : Btn_BigBase
	{
		protected override void Initialize()
		{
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
		}

		public void AddClickListener(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_BigBase)(this)).u_ComBtn_BigButton)).onClick)).AddListener((UnityAction)(action));
		}

		public void RemoveClickListener(UnityAction action)
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_BigBase)(this)).u_ComBtn_BigButton)).onClick)).RemoveListener((UnityAction)(action));
		}

		public void RemoveClickListener()
		{
			((UnityEventBase)(((Button)(((Btn_BigBase)(this)).u_ComBtn_BigButton)).onClick)).RemoveAllListeners();
		}

		public void SetYellowBtnColor(Color color)
		{
			((Graphic)(((Btn_BigBase)(this)).u_ComNomal_GreenImage)).color = (color);
		}

		public void SetTxtColorState(BtnBigTxtColor btnBigTxtColor)
		{
			((UIStateBinder)(((Btn_BigBase)(this)).u_ComTextColor)).ApplyState(((int)btnBigTxtColor));
		}

		public void SetBtnState(BtnBGStyle state)
		{
			((UIStateBinder)(((Btn_BigBase)(this)).u_ComBtnStates)).ApplyState(((int)state));
		}

		public void SetBtnName(string name)
		{
			((TMP_Text)(((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI)).SetText((string)(name), (((byte)(1))) != 0);
			((TMP_Text)(((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI_1)).SetText((string)(name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI_2)).SetText((string)(name), (((byte)(1))) != 0);
			((TMP_Text)(((Btn_BigBase)(this)).u_ComTxt_btnTextMeshProUGUI_3)).SetText((string)(name), (((byte)(1))) != 0);
		}

		public void SetBtnTxt(string txt)
		{
			((TMP_Text)(((Btn_BigBase)(this)).u_ComTxt_BuyTextTextMeshProUGUI)).SetText((string)(txt), (((byte)(1))) != 0);
		}
	}
}
