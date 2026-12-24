namespace VGame.YIUI.Common
{
	public sealed class MemoryCardDetailContent : MemoryCardDetailContentBase
	{
		public System.Action OnCloseRequested;

		protected override void Initialize()
		{
			((TMP_Text)(((MemoryCardDetailContentBase)(this)).u_ComTxt_titleTextMeshProUGUI)).text = (string)(Lang.GetText((300244), (((byte)(0))) != 0));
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
			OnCloseRequested = null;
		}

		protected override void OnEventClosePanelAction()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action();
					return;
				}
				System.Action onCloseRequested = OnCloseRequested;
				if (onCloseRequested == null)
				{
					action = onCloseRequested;
					num = 1;
				}
				else
				{
					action = onCloseRequested;
					num = 0;
				}
			}
		}

		public void SetData(MemoryCardBriefData data)
		{
			if (data != null)
			{
				switch (0)
				{
				}
				MemoryCoverComp memoryCoverComp = ((MemoryCardDetailContentBase)(this)).u_UIMemoryCoverComp;
				MemoryCardDetailData memoryCardDetailData = new MemoryCardDetailData();
				((MemoryCardDetailData)(memoryCardDetailData)).BriefData = (MemoryCardBriefData)(data);
				((MemoryCoverComp)(memoryCoverComp)).Open((MemoryCardDetailData)(memoryCardDetailData));
			}
		}
	}
}
