namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamStoryChapterTab : Item_TeamStoryChapterTabBase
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

		public void SetData(string text, GloryMemoryChapterProgressData chapterProgress = null)
		{
			int num = 9;
			Item_TeamStoryChapterTab item_TeamStoryChapterTab4 = default;
			int num4 = default;
			Item_TeamStoryChapterTab item_TeamStoryChapterTab3 = default;
			Item_TeamStoryChapterTab item_TeamStoryChapterTab6 = default;
			int num7 = default;
			Item_TeamStoryChapterTab item_TeamStoryChapterTab = default;
			int num2 = default;
			while (true)
			{
				int num6;
				Item_TeamStoryChapterTab item_TeamStoryChapterTab5;
				int num5;
				Item_TeamStoryChapterTab item_TeamStoryChapterTab2;
				int num3;
				switch (num)
				{
				case 1:
					((Item_TeamStoryChapterTabBase)(item_TeamStoryChapterTab4)).ApplyStateIsLock((Item_TeamStoryChapterTabBase.EIsLock)(num4));
					if (chapterProgress != null)
					{
						item_TeamStoryChapterTab3 = this;
						num = 5;
					}
					else
					{
						item_TeamStoryChapterTab3 = this;
						num = 2;
					}
					break;
				case 6:
					num6 = (((((GloryMemoryChapterProgressData)(chapterProgress)).IsUnlocked ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0109;
				case 3:
					item_TeamStoryChapterTab5 = item_TeamStoryChapterTab6;
					num5 = 1;
					goto IL_012d;
				case 2:
					item_TeamStoryChapterTab2 = item_TeamStoryChapterTab3;
					num3 = 0;
					goto IL_0156;
				case 7:
					if (num7 == 0)
					{
						item_TeamStoryChapterTab6 = this;
						num = 3;
					}
					else
					{
						item_TeamStoryChapterTab6 = this;
						num = 8;
					}
					break;
				case 8:
					item_TeamStoryChapterTab5 = item_TeamStoryChapterTab6;
					num5 = 0;
					goto IL_012d;
				case 4:
					num6 = 0;
					goto IL_0109;
				default:
					((TMP_Text)(((Item_TeamStoryChapterTabBase)(this)).u_ComTxt_LabelTextMeshProUGUI)).text = (string)(text);
					num = ((chapterProgress == null) ? 4 : 6);
					break;
				case 5:
					item_TeamStoryChapterTab2 = item_TeamStoryChapterTab3;
					num3 = ((chapterProgress.State == (ZoneGloryMemoryChapterProgressMsg.Types.ChapterState)(1)) ? 1 : 0);
					goto IL_0156;
				case 0:
					{
						((Item_TeamStoryChapterTab)(item_TeamStoryChapterTab)).SetRedpointActive((((byte)num2)) != 0);
						return;
					}
					IL_012d:
					num4 = num5;
					item_TeamStoryChapterTab4 = item_TeamStoryChapterTab5;
					num = 1;
					break;
					IL_0109:
					num7 = num6;
					num = 7;
					break;
					IL_0156:
					num2 = num3;
					item_TeamStoryChapterTab = item_TeamStoryChapterTab2;
					num = 0;
					break;
				}
			}
		}

		private void SetRedpointActive(bool isActive)
		{
			((GameObject)(((UnityEngine.Component)(((Item_TeamStoryChapterTabBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((isActive ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
