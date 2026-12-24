namespace VGame.YIUI.Common
{
	public sealed class Item_Corebox_Inbattle : Item_Corebox_InbattleBase
	{
		private int _boardId;

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Button button = ((GameObject)(((UnityEngine.Component)(((Item_Corebox_InbattleBase)(this)).u_ComBg_CoreBoxImage)).gameObject)).AddComponent<Button>();
					((Selectable)(button)).transition = (Selectable.Transition)(0);
					((UnityEngine.Events.UnityEvent)(((Button)(button)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickShowCoreBoxTips)));
					return;
				}
				}
				((Graphic)(((Item_Corebox_InbattleBase)(this)).u_ComBg_CoreBoxImage)).raycastTarget = (((byte)(1))) != 0;
				if ((UnityEngine.Object)(((GameObject)(((UnityEngine.Component)(((Item_Corebox_InbattleBase)(this)).u_ComBg_CoreBoxImage)).gameObject)).GetComponent<Button>()) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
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

		public void SetData(int boardID)
		{
			int num = 0;
			cfg.Board.CBoard cBoard = default;
			while (true)
			{
				switch (num)
				{
				default:
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID));
					num = ((cBoard == null) ? 1 : 2);
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
				{
					_boardId = boardID;
					((TMP_Text)(((Item_Corebox_InbattleBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(((Item_Corebox_InbattleBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CBoard)(cBoard)).BoardIcon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					CBoardRarityConf cBoardRarityConf = ((TbBoardRarityConf)(((Tables)(CfgManager.tables)).TbBoardRarityConf)).GetOrDefault((cfg.Board.EBoardRarityType)((int)((cfg.Board.CBoard)(cBoard)).Rarity));
					((ETTask)(((Image)(((Item_Corebox_InbattleBase)(this)).u_ComBg_CoreBoxImage)).SetImageSpriteByIconStr((string)(((CBoardRarityConf)(cBoardRarityConf)).BgIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((ETTask)(((Image)(((Item_Corebox_InbattleBase)(this)).u_ComImg_CoreRankImage)).SetImageSpriteByIconStr((string)(((CBoardRarityConf)(cBoardRarityConf)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((ETTask)(((UIAnimationAdapter)(((Item_Corebox_InbattleBase)(this)).u_ComItem_Corebox_InbattleUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
					return;
				}
				}
			}
		}

		private void OnClickShowCoreBoxTips()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					if (_boardId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					break;
				case 1:
					UITipsPanelHelper.ShowCoreBoxTips((RectTransform)(OwnerRectTransform), (_boardId), (string)(""), (TipsAlignCorner)(1), (TipsAlignDir)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				num = 1;
			}
		}
	}
}
