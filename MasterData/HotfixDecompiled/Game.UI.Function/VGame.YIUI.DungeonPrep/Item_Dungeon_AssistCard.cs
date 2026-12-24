namespace VGame.YIUI.DungeonPrep
{
	public sealed class Item_Dungeon_AssistCard : Item_Dungeon_AssistCardBase
	{
		private Item_AssistCardData _card;

		private System.Action _openSelectAction;

		private Action<Item_AssistCardData> _openDetailAction;

		private bool _editable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_AssistCardBase)(this)).u_ComBtnUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickBtn)));
			((Item_AssistCardSelect)(((Item_Dungeon_AssistCardBase)(this)).u_UIItem_AssistCardSelect)).SetUseSelectState((((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_AssistCardBase)(this)).u_ComBtnUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickBtn)));
			_openSelectAction = null;
			_openDetailAction = null;
		}

		protected override void OnEnable()
		{
		}

		public void SetData(Item_AssistCardData card)
		{
			int num = 3;
			Item_Dungeon_AssistCard item_Dungeon_AssistCard2 = default;
			Item_Dungeon_AssistCard item_Dungeon_AssistCard = default;
			int num2 = default;
			while (true)
			{
				Item_Dungeon_AssistCard item_Dungeon_AssistCard3;
				int num3;
				switch (num)
				{
				case 2:
					item_Dungeon_AssistCard3 = item_Dungeon_AssistCard2;
					num3 = 1;
					goto IL_0149;
				case 4:
					((Item_Dungeon_AssistCardBase)(this)).ApplyStateCardStates((Item_Dungeon_AssistCardBase.ECardStates)(ExprUtility.Multiply((-1691519837), (0))));
					((Item_AssistCardSelect)(((Item_Dungeon_AssistCardBase)(this)).u_UIItem_AssistCardSelect)).SetCardClickAction((Action<Item_AssistCardData>)((Action<Item_AssistCardData>)((Item_AssistCardData _) =>
					{
						int num4 = 0;
						System.Action action = default;
						while (true)
						{
							switch (num4)
							{
							default:
							{
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
								System.Action openSelectAction = _openSelectAction;
								if (openSelectAction == null)
								{
									action = openSelectAction;
									num4 = 1;
								}
								else
								{
									action = openSelectAction;
									num4 = 2;
								}
								break;
							}
							case 1:
								return;
							case 2:
								action();
								return;
							}
						}
					})));
					((Item_AssistCardSelect)(((Item_Dungeon_AssistCardBase)(this)).u_UIItem_AssistCardSelect)).SetDetailCallback((Action<Item_AssistCardData>)(_openDetailAction));
					((Item_AssistCardSelect)(((Item_Dungeon_AssistCardBase)(this)).u_UIItem_AssistCardSelect)).UpdateData((Item_AssistCardData)(card));
					return;
				default:
					_card = card;
					((GameObject)(((UnityEngine.Component)(((Item_Dungeon_AssistCardBase)(this)).u_ComImg_MaskProceduralImage)).gameObject)).SetActive(((CommissionPrepUtil.IsRunning() ? ((byte)1) : ((byte)0))) != 0);
					num = ((card != null) ? 4 : 5);
					break;
				case 1:
					item_Dungeon_AssistCard3 = item_Dungeon_AssistCard2;
					num3 = 0;
					goto IL_0149;
				case 5:
					((Item_Dungeon_AssistCardBase)(this)).ApplyStateCardStates((Item_Dungeon_AssistCardBase.ECardStates)(1));
					if (!_editable)
					{
						item_Dungeon_AssistCard2 = this;
						num = 2;
					}
					else
					{
						item_Dungeon_AssistCard2 = this;
						num = 1;
					}
					break;
				case 0:
					{
						((Item_Dungeon_AssistCardBase)(item_Dungeon_AssistCard)).ApplyStateEmptyStates((Item_Dungeon_AssistCardBase.EEmptyStates)(num2));
						return;
					}
					IL_0149:
					num2 = num3;
					item_Dungeon_AssistCard = item_Dungeon_AssistCard3;
					num = 0;
					break;
				}
			}
		}

		public void SetClickAction(System.Action openSelect, Action<Item_AssistCardData> openDetail)
		{
			_openSelectAction = openSelect;
			_openDetailAction = openDetail;
		}

		public void SetEditable(bool editable)
		{
			_editable = editable;
		}

		private void OnClickBtn()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					System.Action openSelectAction = _openSelectAction;
					if (openSelectAction == null)
					{
						action = openSelectAction;
						num = 1;
					}
					else
					{
						action = openSelectAction;
						num = 2;
					}
					break;
				}
				default:
					if (_card != null)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					return;
				case 2:
					action();
					return;
				}
			}
		}
	}
}
