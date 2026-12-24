namespace VGame.YIUI.Common
{
	public sealed class Btn_Mid_1 : Btn_Mid_1Base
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
			((UnityEngine.Events.UnityEvent)(((Button)(((Btn_Mid_1Base)(this)).u_ComBtn_Mid_1UIButton)).onClick)).AddListener((UnityAction)(action));
		}

		public void SetText(string text)
		{
			((TMP_Text)(((Btn_Mid_1Base)(this)).u_ComTxt_BtnTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
		}

		public void SetStyle(int style)
		{
			((UIStateBinder)(((Btn_Mid_1Base)(this)).u_ComIconStyle)).ApplyState((style));
		}

		public void SetColor(BtnColor color)
		{
			((UIStateBinder)(((Btn_Mid_1Base)(this)).u_ComBtnColor)).ApplyState(((int)color));
		}
	}
}
