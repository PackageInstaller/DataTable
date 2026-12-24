namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamBadge : Item_TeamBadgeBase, IUIBasePoolable
	{
		private int _badgeId;

		public Action<int> OnBadgeClicked;

		public Action<int> OnBadgeRevoke;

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

		protected override void OnEventClickAction()
		{
			int num = 0;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(_badgeId);
					return;
				}
				Action<int> onBadgeClicked = OnBadgeClicked;
				if (onBadgeClicked == null)
				{
					action = onBadgeClicked;
					num = 2;
				}
				else
				{
					action = onBadgeClicked;
					num = 1;
				}
			}
		}

		protected override void OnEventRevokeAction()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(_badgeId);
					return;
				}
				Action<int> onBadgeRevoke = OnBadgeRevoke;
				if (onBadgeRevoke == null)
				{
					action = onBadgeRevoke;
					num = 1;
				}
				else
				{
					action = onBadgeRevoke;
					num = 0;
				}
			}
		}

		public void OnRelease()
		{
			OnBadgeClicked = null;
			OnBadgeRevoke = null;
		}

		public void SetData(int badgeId, bool isShowName, bool isShowRevoke)
		{
			int num = 1;
			Item_TeamBadge item_TeamBadge4 = default;
			Item_TeamBadge item_TeamBadge5 = default;
			int num4 = default;
			Item_TeamBadge item_TeamBadge7 = default;
			Item_TeamBadge item_TeamBadge3 = default;
			Item_TeamBadge item_TeamBadge8 = default;
			int num6 = default;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			Item_TeamBadge item_TeamBadge = default;
			int num2 = default;
			while (true)
			{
				Item_TeamBadge item_TeamBadge9;
				int num7;
				Item_TeamBadge item_TeamBadge6;
				int num5;
				Item_TeamBadge item_TeamBadge2;
				int num3;
				switch (num)
				{
				case 10:
					item_TeamBadge9 = item_TeamBadge4;
					num7 = 0;
					goto IL_01ac;
				case 4:
					((Item_TeamBadgeBase)(item_TeamBadge5)).ApplyStateIsShowName((Item_TeamBadgeBase.EIsShowName)(num4));
					if (!isShowRevoke)
					{
						item_TeamBadge7 = this;
						num = 9;
					}
					else
					{
						item_TeamBadge7 = this;
						num = 8;
					}
					break;
				case 8:
					item_TeamBadge6 = item_TeamBadge7;
					num5 = 0;
					goto IL_01fd;
				case 11:
					item_TeamBadge2 = item_TeamBadge3;
					num3 = 1;
					goto IL_01d4;
				case 2:
					if (!isShowName)
					{
						item_TeamBadge3 = this;
						num = 11;
					}
					else
					{
						item_TeamBadge3 = this;
						num = 7;
					}
					break;
				case 6:
					item_TeamBadge9 = item_TeamBadge4;
					num7 = 1;
					goto IL_01ac;
				case 0:
					((Item_TeamBadgeBase)(item_TeamBadge8)).ApplyStateIsShowRevoke((Item_TeamBadgeBase.EIsShowRevoke)(num6));
					cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((badgeId));
					num = ((cGloryMemoryBadge == null) ? 3 : 5);
					break;
				case 9:
					item_TeamBadge6 = item_TeamBadge7;
					num5 = 1;
					goto IL_01fd;
				default:
					_badgeId = badgeId;
					if (badgeId != -1)
					{
						item_TeamBadge4 = this;
						num = 6;
					}
					else
					{
						item_TeamBadge4 = this;
						num = 10;
					}
					break;
				case 7:
					item_TeamBadge2 = item_TeamBadge3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d4;
				case 3:
					Log.LogError((string)("[GloryMemory][UI] 勋章配置不存在: badgeId={0}"), (badgeId));
					return;
				case 12:
					((Item_TeamBadgeBase)(item_TeamBadge)).ApplyStateIsEmpty((Item_TeamBadgeBase.EIsEmpty)(num2));
					((Item_TeamBadgeBase)(this)).ApplyStateCanDrop((Item_TeamBadgeBase.ECanDrop)(1));
					if (badgeId == -1)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					{
						((TMP_Text)(((Item_TeamBadgeBase)(this)).u_ComTxt_LabelTextMeshProUGUI)).text = (string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).Name);
						((ETTask)(((Image)(((Item_TeamBadgeBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).IconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_01d4:
					num4 = num3;
					item_TeamBadge5 = item_TeamBadge2;
					num = 4;
					break;
					IL_01fd:
					num6 = num5;
					item_TeamBadge8 = item_TeamBadge6;
					num = 0;
					break;
					IL_01ac:
					num2 = num7;
					item_TeamBadge = item_TeamBadge9;
					num = 12;
					break;
				}
			}
		}
	}
}
