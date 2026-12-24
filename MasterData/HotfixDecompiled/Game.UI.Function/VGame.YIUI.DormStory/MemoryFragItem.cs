namespace VGame.YIUI.DormStory
{
	public sealed class MemoryFragItem : MemoryFragItemBase
	{
		private MemoryFragDisplayData _data;

		protected override void Initialize()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void UpdateData(MemoryFragDisplayData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 3;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text2;
				TextMeshProUGUI textMeshProUGUI3;
				string text;
				switch (num)
				{
				case 5:
				{
					((MemoryFragItemBase)(this)).ApplyStatestatue((MemoryFragItemBase.Estatue)(ExprUtility.Xor((-2097817526), (-2097817525))));
					TextMeshProUGUI textMeshProUGUI8 = ((MemoryFragItemBase)(this)).u_ComTxt_NextTextMeshProUGUI;
					if (data.LockedTitle <= 0)
					{
						textMeshProUGUI5 = textMeshProUGUI8;
						num = 6;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI8;
						num = 1;
					}
					break;
				}
				case 6:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = "未解锁";
					goto IL_019e;
				case 2:
					textMeshProUGUI3 = textMeshProUGUI6;
					text = Lang.GetText((data.StoryTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0177;
				case 8:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj2);
					return;
				case 1:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = Lang.GetText((data.LockedTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_019e;
				case 7:
				{
					((MemoryFragItemBase)(this)).ApplyStatestatue((MemoryFragItemBase.Estatue)(0));
					TextMeshProUGUI textMeshProUGUI7 = ((MemoryFragItemBase)(this)).u_ComTxt_NextTextMeshProUGUI;
					if (data.StoryTitle <= 0)
					{
						textMeshProUGUI6 = textMeshProUGUI7;
						num = 4;
					}
					else
					{
						textMeshProUGUI6 = textMeshProUGUI7;
						num = 2;
					}
					break;
				}
				case 4:
					textMeshProUGUI3 = textMeshProUGUI6;
					text = string.Empty;
					goto IL_0177;
				default:
					num = ((!data.Unlocked) ? 5 : 7);
					break;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0177:
					obj2 = text;
					textMeshProUGUI2 = textMeshProUGUI3;
					num = 8;
					break;
					IL_019e:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI4;
					num = 0;
					break;
				}
			}
		}
	}
}
