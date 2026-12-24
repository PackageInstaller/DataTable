namespace VGame.YIUI.Common
{
	public sealed class Item_CharaHead_2 : Item_CharaHead_2Base
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((GameObject)(((UnityEngine.Component)(((Item_CharaHead_2Base)(this)).u_ComPic_CharaHeadRawImage)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void UpdateName(string name)
		{
			((TMP_Text)(((Item_CharaHead_2Base)(this)).u_ComNameTextMeshProUGUI)).text = (string)(name);
		}

		public void UpdateIcon(string path)
		{
			VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(((Item_CharaHead_2Base)(this)).u_ComPic_CharaHeadRawImage), (string)(path), (string)("Item_CharaHead_2"), (((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_CharaHead_2Base)(this)).u_ComPic_CharaHeadRawImage)).gameObject)).SetActive((((byte)(1))) != 0);
		}
	}
}
