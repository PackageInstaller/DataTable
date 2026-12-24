namespace VGame.YIUI.MonoUI.Phone
{
	public class Item_CharaHead_Mono : VGameMonoUIBase
	{
		public TextMeshProUGUI u_ComNameTextMeshProUGUI;

		public RectTransform u_ComNameRectTransform;

		public RawImage u_ComPic_CharaHeadRawImage;

		public UIButton u_ComClickableUIButton;

		public UIButton u_ComBtn_SwitchUIButton;

		protected override void OnEnable()
		{
			((GameObject)(((UnityEngine.Component)(u_ComPic_CharaHeadRawImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public void UpdateName(string name)
		{
			((TMP_Text)(u_ComNameTextMeshProUGUI)).text = (string)(name);
		}

		public void UpdateIcon(string path)
		{
			VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(u_ComPic_CharaHeadRawImage), (string)(path), (string)("Item_CharaHead_Mono"), (((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(u_ComPic_CharaHeadRawImage)).gameObject)).SetActive((((byte)(1))) != 0);
		}
	}
}
