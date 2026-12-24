namespace VGame.YIUI.PlotRecapPopup
{
	public sealed class PlotTreePopUpPictureItem : PlotTreePopUpPictureItemBase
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

		public void SetLocked(bool locked)
		{
			int num = 3;
			PlotTreePopUpPictureItem plotTreePopUpPictureItem3 = default;
			PlotTreePopUpPictureItem plotTreePopUpPictureItem = default;
			int num2 = default;
			while (true)
			{
				PlotTreePopUpPictureItem plotTreePopUpPictureItem2;
				int num3;
				switch (num)
				{
				case 2:
					plotTreePopUpPictureItem2 = plotTreePopUpPictureItem3;
					num3 = 1;
					goto IL_005a;
				case 1:
					plotTreePopUpPictureItem2 = plotTreePopUpPictureItem3;
					num3 = 0;
					goto IL_005a;
				case 0:
					{
						((PlotTreePopUpPictureItemBase)(plotTreePopUpPictureItem)).ApplyStateStatue((PlotTreePopUpPictureItemBase.EStatue)(num2));
						return;
					}
					IL_005a:
					num2 = num3;
					plotTreePopUpPictureItem = plotTreePopUpPictureItem2;
					num = 0;
					continue;
				}
				if (!locked)
				{
					plotTreePopUpPictureItem3 = this;
					num = 1;
				}
				else
				{
					plotTreePopUpPictureItem3 = this;
					num = 2;
				}
			}
		}

		public void SetSelected(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((PlotTreePopUpPictureItemBase)(this)).u_ComImg_OutLineRectTransform)).gameObject)).SetActive(((selected ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
