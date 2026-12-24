namespace VGame.YIUI.Common
{
	public sealed class Item_DetailText : Item_DetailTextBase
	{
		protected override void Initialize()
		{
			((TMP_Text)(((Item_DetailTextBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).AddListenClickLink((Action<string>)(new Action<string>(OnClickLinkCallback)));
		}

		private void OnClickLinkCallback(string linkValue)
		{
			UITipsPanelHelper.ShowLinkTips((string)(linkValue), (RectTransform)(((TMP_Text)(((Item_DetailTextBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).rectTransform));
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
			((TMP_Text)(((Item_DetailTextBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).RemoveListenClickLink();
		}

		public void SetText(string text)
		{
			((TMP_Text)(((Item_DetailTextBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void ApplyState(bool isLocked)
		{
			((UIStateBinder)(((Item_DetailTextBase)(this)).u_ComTextStates)).ApplyState(((isLocked ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
