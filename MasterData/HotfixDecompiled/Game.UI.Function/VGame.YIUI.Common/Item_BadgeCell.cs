namespace VGame.YIUI.Common
{
	public sealed class Item_BadgeCell : Item_BadgeCellBase
	{
		private int _teamId;

		private int _badgeId;

		private bool _equipped;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			RedPointComponent redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
			System.Action action = OnBadgeRedPointChanged;
			int[] array = new int[1];
			array[0] = ExprUtility.Xor((1470916642), (1470916667));
			((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
		}

		protected override void OnDisable()
		{
			((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).UnSubscribeRedPointChange((System.Action)(new System.Action(OnBadgeRedPointChanged)));
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventSelectAction()
		{
			int num = 0;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
					if (((RedPointComponent)(redPointComponent)).HasSys((25), (_badgeId)))
					{
						break;
					}
					return;
				case 1:
				{
					((RedPointComponent)(redPointComponent)).RemoveSysList((25), (IList<int>)(new List<int> { _badgeId }));
					Scene clientScene = YIUIComponent.ClientScene;
					List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (ExprUtility.Xor((1470916642), (1470916667)));
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((_badgeId));
					list.Add(zoneCultivateRedPointClearItem);
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}

		public void SetData(int teamId, int badgeId, bool isActive, bool equipped, bool selected)
		{
			int num = 9;
			Item_BadgeCell item_BadgeCell5 = default;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			Item_BadgeCell item_BadgeCell7 = default;
			int num6 = default;
			Item_BadgeCell item_BadgeCell3 = default;
			Item_BadgeCell item_BadgeCell9 = default;
			Item_BadgeCell item_BadgeCell4 = default;
			int num4 = default;
			Item_BadgeCell item_BadgeCell = default;
			int num2 = default;
			while (true)
			{
				Item_BadgeCell item_BadgeCell6;
				int num5;
				Item_BadgeCell item_BadgeCell8;
				int num7;
				Item_BadgeCell item_BadgeCell2;
				int num3;
				switch (num)
				{
				case 11:
					item_BadgeCell6 = item_BadgeCell5;
					num5 = 1;
					goto IL_0278;
				default:
					_teamId = teamId;
					_badgeId = badgeId;
					_equipped = equipped;
					((Item_BadgeCell)(this)).SetRedPointActive(((((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).HasSys((25), (badgeId)) ? ((byte)1) : ((byte)0))) != 0);
					cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((badgeId));
					num = ((cGloryMemoryBadge == null) ? 1 : 4);
					break;
				case 7:
					item_BadgeCell6 = item_BadgeCell5;
					num5 = 0;
					goto IL_0278;
				case 10:
					((Item_BadgeCellBase)(item_BadgeCell7)).ApplyStateIsSelected((Item_BadgeCellBase.EIsSelected)(num6));
					if (!equipped)
					{
						item_BadgeCell3 = this;
						num = 6;
					}
					else
					{
						item_BadgeCell3 = this;
						num = 5;
					}
					break;
				case 4:
					((TMP_Text)(((Item_BadgeCellBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).Name);
					((ETTask)(((Image)(((Item_BadgeCellBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).IconName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((ETTask)(((Image)(((Item_BadgeCellBase)(this)).u_ComImg_IconShadowImage)).SetImageSpriteByIconStr((string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).IconName), (((byte)(1))) != 0, (((byte)(1))) != 0))).Coroutine();
					if (!isActive)
					{
						item_BadgeCell9 = this;
						num = 2;
					}
					else
					{
						item_BadgeCell9 = this;
						num = 0;
					}
					break;
				case 2:
					item_BadgeCell8 = item_BadgeCell9;
					num7 = 1;
					goto IL_0250;
				case 0:
					item_BadgeCell8 = item_BadgeCell9;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0250;
				case 3:
					((Item_BadgeCellBase)(item_BadgeCell4)).ApplyStateIsActive((Item_BadgeCellBase.EIsActive)(num4));
					if (!selected)
					{
						item_BadgeCell5 = this;
						num = 11;
					}
					else
					{
						item_BadgeCell5 = this;
						num = 7;
					}
					break;
				case 5:
					item_BadgeCell2 = item_BadgeCell3;
					num3 = 0;
					goto IL_02a1;
				case 6:
					item_BadgeCell2 = item_BadgeCell3;
					num3 = 1;
					goto IL_02a1;
				case 1:
					Log.LogError((string)("[Item_BadgeCell] 勋章配置不存在: badgeId={0}"), (badgeId));
					return;
				case 8:
					{
						((Item_BadgeCellBase)(item_BadgeCell)).ApplyStateIsEquipped((Item_BadgeCellBase.EIsEquipped)(num2));
						return;
					}
					IL_02a1:
					num2 = num3;
					item_BadgeCell = item_BadgeCell2;
					num = 8;
					break;
					IL_0278:
					num6 = num5;
					item_BadgeCell7 = item_BadgeCell6;
					num = 10;
					break;
					IL_0250:
					num4 = num7;
					item_BadgeCell4 = item_BadgeCell8;
					num = 3;
					break;
				}
			}
		}

		public void SetSelected(bool selected)
		{
			int num = 1;
			Item_BadgeCell item_BadgeCell3 = default;
			Item_BadgeCell item_BadgeCell = default;
			int num2 = default;
			while (true)
			{
				Item_BadgeCell item_BadgeCell2;
				int num3;
				switch (num)
				{
				case 2:
					item_BadgeCell2 = item_BadgeCell3;
					num3 = 1;
					goto IL_0063;
				case 0:
					item_BadgeCell2 = item_BadgeCell3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 3:
					{
						((Item_BadgeCellBase)(item_BadgeCell)).ApplyStateIsSelected((Item_BadgeCellBase.EIsSelected)(num2));
						return;
					}
					IL_0063:
					num2 = num3;
					item_BadgeCell = item_BadgeCell2;
					num = 3;
					continue;
				}
				if (!selected)
				{
					item_BadgeCell3 = this;
					num = 2;
				}
				else
				{
					item_BadgeCell3 = this;
					num = 0;
				}
			}
		}

		public void SetRedPointActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_BadgeCellBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnBadgeRedPointChanged()
		{
			((Item_BadgeCell)(this)).SetRedPointActive(((((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).HasSys((25), (_badgeId)) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
