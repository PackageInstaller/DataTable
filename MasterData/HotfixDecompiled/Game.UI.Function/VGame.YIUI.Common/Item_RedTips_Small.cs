namespace VGame.YIUI.Common
{
	public sealed class Item_RedTips_Small : Item_RedTips_SmallBase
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

		public void SetData(string content)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Text)(((Item_RedTips_SmallBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(content);
					return;
				}
				if (!string.IsNullOrEmpty(content))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
