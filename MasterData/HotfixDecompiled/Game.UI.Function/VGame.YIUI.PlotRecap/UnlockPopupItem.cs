namespace VGame.YIUI.PlotRecap
{
	public sealed class UnlockPopupItem : UnlockPopupItemBase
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

		public void SetLockedText(string text)
		{
			int num = 0;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text2;
				switch (num)
				{
				case 1:
					textMeshProUGUI2 = textMeshProUGUI;
					text2 = string.Empty;
					goto IL_007b;
				default:
					if ((UnityEngine.Object)(((UnlockPopupItemBase)(this)).u_ComLockedText) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					textMeshProUGUI2 = ((UnlockPopupItemBase)(this)).u_ComLockedText;
					text2 = text;
					if (text2 == null)
					{
						obj = text2;
						textMeshProUGUI = textMeshProUGUI2;
						num = 1;
						break;
					}
					goto IL_007b;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_007b:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}
	}
}
