namespace Patch
{
	public class LaunchErrorPopup : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI titleText;

		[SerializeField]
		private TextMeshProUGUI messageText;

		[SerializeField]
		private TextMeshProUGUI middleBtnTxt;

		[SerializeField]
		private Button middleBtn;

		public void ShowPopup(string title, string message, string middleBtnText, System.Action middleBtnClick)
		{
			if (WrappersManagerImpl.IsPatched(240))
			{
				WrappersManagerImpl.GetPatch(240).__Gen_Wrap_65(this, title, message, middleBtnText, middleBtnClick);
				return;
			}
			System.Action middleBtnClick2 = middleBtnClick;
			titleText.text = title;
			messageText.text = message;
			middleBtnTxt.text = middleBtnText;
			middleBtn.onClick.AddListener(() =>
			{
				middleBtnClick2();
			});
		}
	}
}
