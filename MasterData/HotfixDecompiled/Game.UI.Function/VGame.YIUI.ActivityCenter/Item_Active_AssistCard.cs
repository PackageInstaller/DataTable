namespace VGame.YIUI.ActivityCenter
{
	public sealed class Item_Active_AssistCard : Item_Active_AssistCardBase
	{
		private NewSevenGuideActivityTaskData m_Data;

		private CItemConf _itemConf;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Active_AssistCardBase)(this)).u_ComImg_BgUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTips)));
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

		public void SetData(NewSevenGuideActivityTaskData data)
		{
			int num = 0;
			CAssistConf cAssistConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					m_Data = data;
					_itemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((m_Data.RewardItemIds[0]));
					cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((m_Data.RewardItemIds[ExprUtility.Multiply((-1691519837), (0))]));
					if (cAssistConf == null)
					{
						return;
					}
					break;
				case 1:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((Item_Active_AssistCardBase)(this)).u_ComImg_CharacterImage), (string)(((CAssistConf)(cAssistConf)).CardArtwork), (string)("Item_AssistCard_Big"), (((byte)(0))) != 0);
					((TMP_Text)(((Item_Active_AssistCardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CAssistConf)(cAssistConf)).Name);
					((Item_Active_AssistCardBase)(this)).ApplyStateCardRarity((Item_Active_AssistCardBase.ECardRarity)((int)Item_Active_AssistCard.ToCardRarityState((CardRarityEnum)((int)((CAssistConf)(cAssistConf)).Rarity))));
					return;
				}
				num = 1;
			}
		}

		private static ECardRarity ToCardRarityState(CardRarityEnum rarity)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (ECardRarity)ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					return (ECardRarity)ExprUtility.Multiply((-1691519837), (0));
				}
				switch (rarity - 2)
				{
				case CardRarityEnum.RARITYN:
					return (ECardRarity)2;
				case CardRarityEnum.None:
					num = 0;
					break;
				default:
					num = 2;
					break;
				case CardRarityEnum.RARITYR:
					return (ECardRarity)3;
				}
			}
		}

		private void OnClickTips()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_itemConf == null)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((Graphic)(((Item_Active_AssistCardBase)(this)).u_ComImg_CharacterImage)).rectTransform), (string)(((CItemConf)(_itemConf)).Desc), (string)(((CItemConf)(_itemConf)).Name), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				num = 1;
			}
		}
	}
}
