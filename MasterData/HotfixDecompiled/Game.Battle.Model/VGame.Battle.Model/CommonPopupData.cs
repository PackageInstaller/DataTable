namespace VGame.Battle.Model
{
	public class CommonPopupData
	{
		public MessageBoxStyle Style;

		public string Title;

		public string Content;

		public string ContentSmallTips;

		public string ContentCheckBox;

		public string OkLabel = "确认";

		public string CancelLabel = "取消";

		public object[] Args;

		public Action<CommonPopupCallbackData> Callback;

		public bool EnableUIBlur = (byte)(1) != 0;

		public CommonPopupState CommonPopupState;

		public List<CommonItemData> ItemCouponDataList;

		public bool ConfirmBtnInteractable = (byte)(1) != 0;

		public Action<int, Action<string>> OnItemSelected;

		public Action<bool> OnCheckBoxValueChanged;

		public BtnUseModeData CancelData;

		public BtnUseModeData ConfirmData;
	}
}
