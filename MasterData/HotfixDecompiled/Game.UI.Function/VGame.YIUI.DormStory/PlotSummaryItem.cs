namespace VGame.YIUI.DormStory
{
	public sealed class PlotSummaryItem : PlotSummaryItemBase
	{
		private TextMeshProUGUI _text;

		protected override void Initialize()
		{
			_text = ((GameObject)(OwnerGameObject)).GetComponent<TextMeshProUGUI>();
		}

		public void SetText(string text)
		{
			int num = 2;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text2;
				switch (num)
				{
				case 1:
					textMeshProUGUI = _text;
					text2 = text;
					if (text2 == null)
					{
						obj = text2;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 0;
						break;
					}
					goto IL_0071;
				default:
					if ((UnityEngine.Object)(_text) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					return;
				case 0:
					{
						textMeshProUGUI = textMeshProUGUI2;
						text2 = string.Empty;
						goto IL_0071;
					}
					IL_0071:
					obj = text2;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 3;
					break;
				}
			}
		}
	}
}
