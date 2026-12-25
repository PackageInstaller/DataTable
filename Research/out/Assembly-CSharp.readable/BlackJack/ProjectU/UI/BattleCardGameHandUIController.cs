using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardGameHandUIController : UIControllerBase
{
	public bool m_isCurrentNormalDummy;

	public List<RaycastResult> m_raycastResults = new List<RaycastResult>();

	public List<CommonUIStateController> m_manaUIList = new List<CommonUIStateController>();

	public List<BattleSouShenHandItemRootUI> m_handItemList = new List<BattleSouShenHandItemRootUI>();

	public GameObject m_handItemPrefab;

	public List<GameObject> m_normalCardDummyList;

	public List<GameObject> m_animateCardDummyList;

	public GameObjectPool<BattleSouShenHandItemRootUI> m_cardItemPool;

	public BattleSouShenHandItemRootUI m_discardCardUI;

	public PointerEventData m_pointerEventData;

	public ButtonEx m_manaAreaBtn;

	public BattleSouShenDragRefinerSKillItemUI mDragRefinerSKillItemUI;

	public BattleSouShenRefinerSKillItemUI m_refinerSkillItemUI;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./SwitchButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardDeckLeftCardNumTxt;

	[AutoBind("./BG/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroSkillImage;

	[AutoBind("./BG/SkillGroup/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroSkillCostNumText;

	[AutoBind("./BG/SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroSkillCostState;

	[AutoBind("./BG/SkillGroup/TagState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroSkillState;

	[AutoBind("./HeroItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_handRoot;

	[AutoBind("./BG/SkillGroup/CDCover", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cdCover;

	[AutoBind("./BG/SkillGroup/CDCover/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdText;

	[AutoBind("./BG/FrameGroup/CostGroup/Image/CostDiamondGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_manaRoot;

	[AutoBind("./BG/FrameGroup/CostGroup/Image/CostDiamondGroup/Diamond1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_manaItem;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroImageUIState;

	[AutoBind("./BG/FrameGroup/CostGroup/Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_manaTxt;

	[AutoBind("./BG/FrameGroup/CostGroup/Image/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_manaFireUIState;

	[AutoBind("./BG/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refinerSkillBtn;

	[AutoBind("./HeroItemGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy1;

	[AutoBind("./HeroItemGroup/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy2;

	[AutoBind("./HeroItemGroup/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy3;

	[AutoBind("./HeroItemGroup/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy4;

	[AutoBind("./HeroItemGroup/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy5;

	[AutoBind("./HeroItemGroup/Dummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy6;

	[AutoBind("./HeroItemGroup/Dummy7", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy7;

	[AutoBind("./HeroItemGroup/Dummy8", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy8;

	[AutoBind("./HeroItemGroup/Dummy9", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy9;

	[AutoBind("./HeroItemGroup_Ani/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy1;

	[AutoBind("./HeroItemGroup_Ani/Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy2;

	[AutoBind("./HeroItemGroup_Ani/Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy3;

	[AutoBind("./HeroItemGroup_Ani/Dummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy4;

	[AutoBind("./HeroItemGroup_Ani/Dummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy5;

	[AutoBind("./HeroItemGroup_Ani/Dummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy6;

	[AutoBind("./HeroItemGroup_Ani/Dummy7", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy7;

	[AutoBind("./HeroItemGroup_Ani/Dummy8", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy8;

	[AutoBind("./HeroItemGroup_Ani/Dummy9", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy9;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cancelArea;

	[AutoBind("./BG/FrameGroup/CostGroup/Image/ButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_manaArea;

	[AutoBind("./DragSkill", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dragSkill;

	[AutoBind("./SwitchButton/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_deckState;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodGroup.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_handItemPrefab = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxShortCardUIPrefab.prefab"), m_handRoot.transform);
		m_cardItemPool = new GameObjectPool<BattleSouShenHandItemRootUI>();
		m_handItemPrefab.SetActiveSafely(p2: false);
		m_cardItemPool.Setup(m_handItemPrefab, m_handRoot);
		InitManaBarUI();
		InitCardDummy();
		m_refinerSkillBtn.OnClick.AddListener(() =>
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.SouShenBattleRefinerSkillBtnClick);
		});
		m_manaAreaBtn = m_manaArea.GetComponent<ButtonEx>();
		if ((bool)m_manaAreaBtn)
		{
			m_manaAreaBtn.OnClick.AddListener(OnManaAreaClick);
		}
		mDragRefinerSKillItemUI = GameObjectUtility.AddControllerToGameObject<BattleSouShenDragRefinerSKillItemUI>(m_dragSkill);
		m_refinerSkillItemUI = GameObjectUtility.AddControllerToGameObject<BattleSouShenRefinerSKillItemUI>(m_heroSkillImage.gameObject);
	}

	public static BattleCardGameHandUIController Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleCardGameHandUIController>(UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodGroup.prefab"), p1));
	}

	public void ShowMainUI(bool p1, bool p2 = false, Action<bool> p3 = null)
	{
		m_mainUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: true, (bool obj) =>
		{
			if (p3 != null)
			{
				p3(obj);
			}
		});
	}

	public void RefreshUI()
	{
		RefreshHandUI();
		RefreshManaUI();
		RefreshHeroUI();
		RefreshCardDeckUI();
	}

	public UIProcess PlayPutCardInHandProcess(BattleSouShenCard p1)
	{
		int count = m_handItemList.Count;
		BattleSouShenHandItemRootUI battleSouShenHandItemRootUI = m_cardItemPool.Allocate(out var _, m_animateCardDummyList.get_Item(count));
		battleSouShenHandItemRootUI.SetData(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1, p3: true, p4: true);
		m_handItemList.Add(battleSouShenHandItemRootUI);
		CommonUIStateController component = m_animateCardDummyList.get_Item(count).GetComponent<CommonUIStateController>();
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(component, "Draw", p3: false, p4: true));
	}

	public UIProcess PlayCardDiscardProcess(BattleCardInstanceInfo p1)
	{
		m_discardCardUI.SetData(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1.CardInstanceId, p3: false, p4: true);
		m_discardCardUI.SetActiveSafely(p2: true);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_dummy7.GetComponent<CommonUIStateController>(), "Draw", p3: false, p4: true);
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_discardCardUI.m_mainUIState, "Disintegrate", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo, uIPlayingEffectInfo2);
	}

	public UIProcess PlayCardDisappearProcess(int p1)
	{
		int num = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
		if (num >= m_handItemList.Count || num < 0)
		{
			Debug.LogError($"[card battle) handItemList do not have card id = {p1}");
			return null;
		}
		CommonUIStateController mainUIState = m_handItemList.get_Item(num).m_mainUIState;
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(mainUIState, "Disappear"));
	}

	public UIProcess PlayCardAppearProcess(BattleSouShenCard p1)
	{
		int count = m_handItemList.Count;
		BattleSouShenHandItemRootUI battleSouShenHandItemRootUI = m_cardItemPool.Allocate(out var _, m_normalCardDummyList.get_Item(count));
		battleSouShenHandItemRootUI.SetData(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1, p3: true, p4: true);
		m_handItemList.Add(battleSouShenHandItemRootUI);
		CommonUIStateController mainUIState = m_handItemList.get_Item(count).m_mainUIState;
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(mainUIState, "Appear"));
	}

	public UIProcess PlayCardDummyDecreaseProcess(int p1)
	{
		int num = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
		if (num >= m_normalCardDummyList.Count || num < 0)
		{
			Debug.LogError($"[card battle) normalCardDummyList do not have card id = {p1}");
			return null;
		}
		CommonUIStateController component = m_normalCardDummyList.get_Item(num).GetComponent<CommonUIStateController>();
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(component, "Decrease"));
	}

	public UIProcess PlayCardDummyDecreaseProcess(List<int> p1)
	{
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[p1.Count];
		for (int i = 0; i < p1.Count; i++)
		{
			int p2 = p1.get_Item(i);
			int index = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p2);
			CommonUIStateController component = m_normalCardDummyList.get_Item(index).GetComponent<CommonUIStateController>();
			array[i] = new UIPlayingEffectInfo(component, "Decrease");
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public UIProcess PlayCardDisappearProcess(List<int> p1, SouShenCardRemoveSrcType p2)
	{
		string p3 = null;
		switch (p2)
		{
		case SouShenCardRemoveSrcType.Tag:
			p3 = "FumeDis";
			break;
		case SouShenCardRemoveSrcType.Mix:
			p3 = "Disappear";
			break;
		}
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[p1.Count];
		for (int i = 0; i < p1.Count; i++)
		{
			int p4 = p1.get_Item(i);
			int index = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p4);
			CommonUIStateController mainUIState = m_handItemList.get_Item(index).m_mainUIState;
			array[i] = new UIPlayingEffectInfo(mainUIState, p3);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public UIProcess PlayCardCostUpdateProcess(int p1)
	{
		int index = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p1);
		BattleSouShenHandItemRootUI battleSouShenHandItemRootUI = m_handItemList.get_Item(index);
		battleSouShenHandItemRootUI.RefreshUI(p1: true);
		return battleSouShenHandItemRootUI.m_internalUI.PlayUpdateCostManaProcess();
	}

	public UIProcess PlayPutHandCardIntoLibProcess(List<int> p1)
	{
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[p1.Count];
		for (int i = 0; i < p1.Count; i++)
		{
			int p2 = p1.get_Item(i);
			int index = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p2);
			CommonUIStateController component = m_animateCardDummyList.get_Item(index).GetComponent<CommonUIStateController>();
			array[i] = new UIPlayingEffectInfo(component, "BackToRightBottom", p3: false, p4: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public UIProcess PlayRemoveHandCardsProcess(List<BattleSouShenCard> p1)
	{
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[p1.Count];
		for (int i = 0; i < array.Length; i++)
		{
			int p2 = p1.get_Item(i)._0024imA();
			int index = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p2);
			CommonUIStateController component = m_animateCardDummyList.get_Item(index).GetComponent<CommonUIStateController>();
			array[i] = new UIPlayingEffectInfo(component, "MoveToBottom");
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, array);
	}

	public UIProcess PlayAddHandCardsProcess(List<BattleSouShenCard> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			int p2 = p1.get_Item(i)._0024imA();
			int index = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p2);
			m_animateCardDummyList.get_Item(index).SetActiveSafely(p2: false);
		}
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[p1.Count];
		for (int j = 0; j < array.Length; j++)
		{
			int p3 = p1.get_Item(j)._0024imA();
			int index2 = Singleton<SouShenBattleClientManager>.Instance.IndexOfHandCard(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p3);
			BattleSouShenHandItemRootUI battleSouShenHandItemRootUI = m_cardItemPool.Allocate(out var _, m_animateCardDummyList.get_Item(index2));
			battleSouShenHandItemRootUI.SetData(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, p3, p3: true, p4: true);
			m_handItemList.Add(battleSouShenHandItemRootUI);
			CommonUIStateController component = m_animateCardDummyList.get_Item(index2).GetComponent<CommonUIStateController>();
			array[j] = new UIPlayingEffectInfo(component, "ComeFromBottom");
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, array);
	}

	public UIProcess PlayDamageToRefinerProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_heroImageUIState, "Damage", p3: false, p4: true));
	}

	public bool TryUpdateCardCost(out UIProcess p1)
	{
		p1 = null;
		for (int i = 0; i < m_handItemList.Count; i++)
		{
			BattleSouShenHandItemRootUI battleSouShenHandItemRootUI = m_handItemList.get_Item(i);
			if (battleSouShenHandItemRootUI.m_cardInstanceInfo.IsNeedUpdateCostManaInView)
			{
				if (p1 == null)
				{
					p1 = PlayCardCostUpdateProcess(battleSouShenHandItemRootUI.m_cardInstanceInfo.CardInstanceId);
				}
				else
				{
					p1.AddChild(PlayCardCostUpdateProcess(battleSouShenHandItemRootUI.m_cardInstanceInfo.CardInstanceId));
				}
			}
		}
		return p1 != null;
	}

	public void RefreshHandUI(bool p1 = false)
	{
		SetHandItemList(p1);
		HideAllDeclineFeeEffect();
		List<GameObject> list = (p1 ? m_animateCardDummyList : m_normalCardDummyList);
		List<int> handCardList = Singleton<SouShenBattleClientManager>.Instance.GetHandCardList(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
		for (int i = 0; i < handCardList.Count && i < list.Count; i++)
		{
			list.get_Item(i).GetComponent<CommonUIStateController>().SetToUIStateExtra("None", p2: true, p3: false);
			BattleSouShenHandItemRootUI battleSouShenHandItemRootUI = m_handItemList.get_Item(i);
			battleSouShenHandItemRootUI.transform.localPosition = Vector3.zero;
			battleSouShenHandItemRootUI.SetData(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, handCardList.get_Item(i), p3: false, p4: true);
		}
		foreach (GameObject item in (!p1) ? m_animateCardDummyList : m_normalCardDummyList)
		{
			item.GetComponent<CommonUIStateController>().SetToUIStateExtra("None", p2: true, p3: false);
		}
	}

	private void SetHandItemList(bool p1)
	{
		List<int> handCardList = Singleton<SouShenBattleClientManager>.Instance.GetHandCardList(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
		bool flag = m_isCurrentNormalDummy == p1;
		m_isCurrentNormalDummy = !p1;
		if (m_handItemList.Count == handCardList.Count)
		{
			if (flag)
			{
				List<GameObject> list = (p1 ? m_animateCardDummyList : m_normalCardDummyList);
				for (int i = 0; i < handCardList.Count && i < list.Count; i++)
				{
					m_handItemList.get_Item(i).transform.SetParent(list.get_Item(i).transform);
				}
			}
			return;
		}
		m_cardItemPool.Deactive();
		m_handItemList.Clear();
		List<GameObject> list2 = (p1 ? m_animateCardDummyList : m_normalCardDummyList);
		for (int j = 0; j < handCardList.Count && j < list2.Count; j++)
		{
			bool p2 = false;
			BattleSouShenHandItemRootUI battleSouShenHandItemRootUI = m_cardItemPool.Allocate(out p2, list2.get_Item(j));
			battleSouShenHandItemRootUI.transform.SetParent(list2.get_Item(j).transform);
			m_handItemList.Add(battleSouShenHandItemRootUI);
		}
	}

	public bool IsMouseInCancelArea()
	{
		EventSystem current = EventSystem.current;
		if (m_pointerEventData == null)
		{
			m_pointerEventData = new PointerEventData(current);
		}
		if (Input.touchCount > 0)
		{
			m_pointerEventData.position = Input.GetTouch(0).position;
		}
		else
		{
			m_pointerEventData.position = Input.mousePosition;
		}
		current.RaycastAll(m_pointerEventData, m_raycastResults);
		if (m_raycastResults.Count == 0)
		{
			return false;
		}
		foreach (RaycastResult raycastResult in m_raycastResults)
		{
			if (raycastResult.gameObject == m_cancelArea)
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshManaUI()
	{
		int num = BattleCardGameHelper.CardGameCurrentCostLeft();
		int num2 = BattleCardGameHelper.CardGameCurrentManaLimit();
		int num3 = BattleCardGameHelper.CardGameTotalBattleManaLimit();
		m_manaTxt.text = $"{num.ToString()}/{num2.ToString()}";
		m_manaFireUIState.SetToUIStateExtra((num > 0) ? "Normal" : "Gray", p2: true);
		for (int i = 0; i < num3; i++)
		{
			if (i < num)
			{
				m_manaUIList.get_Item(i).SetToUIStateExtra("Activate", p2: true, p3: false);
			}
			else if (i < num2)
			{
				m_manaUIList.get_Item(i).SetToUIStateExtra("Inactivate", p2: true, p3: false);
			}
			else
			{
				m_manaUIList.get_Item(i).SetToUIStateExtra("None", p2: true, p3: false);
			}
		}
	}

	public void ShowPlayCardManaCostPreview(int p1)
	{
		for (int i = 0; i < p1; i++)
		{
			m_manaUIList.get_Item(i).SetToUIStateExtra("Preview", p2: false, p3: false);
		}
	}

	public void ShowCancelPlayCardManaCostUI(int p1)
	{
		if (BattleCardGameHelper.CardGameCurrentCostLeft() >= p1)
		{
			for (int i = 0; i < p1; i++)
			{
				m_manaUIList.get_Item(i).SetToUIStateExtra("Refill", p2: false, p3: false);
			}
		}
	}

	public void RefreshCardDeckUI()
	{
		m_cardDeckLeftCardNumTxt.text = BattleCardGameHelper.CardGameDeckLeftCardNum().ToString();
		m_deckState.SetToUIStateExtra((BattleCardGameHelper.CardGameDeckLeftCardNum() > 0) ? "Normal" : "HunFuSanJin", p2: true);
	}

	private void HideAllDeclineFeeEffect()
	{
		for (int i = 0; i < m_normalCardDummyList.Count; i++)
		{
			Transform transform = m_normalCardDummyList.get_Item(i).transform.Find("DeclineFeeEffect");
			if ((bool)transform)
			{
				transform.SetActiveSafely(p2: true);
				transform.localScale = Vector3.zero;
			}
		}
	}

	private void RefreshHeroUI()
	{
		m_heroImage.sprite = AssetUtility.GetSprite(BattleCardGameHelper.PlayerRefinerImage());
		m_heroSkillImage.sprite = AssetUtility.GetSprite(BattleCardGameHelper.PlayerRefinerSkillIcon());
		int num = BattleCardGameHelper.PlayerRefinerSkillCost();
		m_heroSkillCostNumText.text = num.ToString();
		bool flag = BattleCardGameHelper.GetPlayerRefiner()._0024MHA().SpellEffects.IsNullOrEmpty();
		bool flag2 = BattleCardGameHelper.GetPlayerRefiner()._0024MHA().TalentId.IsNullOrEmpty();
		bool flag3 = flag;
		string p = (flag3 ? "Passive" : "Cost");
		m_heroSkillState.SetToUIStateExtra(p);
		if (!flag3)
		{
			int num2 = BattleCardGameHelper.CardGameCurrentCostLeft();
			m_heroSkillCostState.SetToUIStateExtra((num2 >= num) ? "Normal" : "Gray");
		}
		int num3 = BattleCardGameHelper.GetPlayerRefiner()._0024oHA();
		MonoExtension.SetActiveSafely(p2: !flag3 & (num3 > 0), p1: m_cdCover);
		m_cdText.text = num3.ToString();
		bool flag4 = flag & flag2;
		m_heroSkillCostState.SetActiveSafely(!flag4 && !flag3);
	}

	private void OnManaAreaClick()
	{
		string p = StringTableId.StringTableId_SouShenMana.GetString();
		string p2 = StringTableId.StringTableId_SouShenManaTip.GetString();
		CharacterBuffDescUITask.StartTask(m_manaArea, p, p2);
	}

	private void InitManaBarUI()
	{
		int num = BattleCardGameHelper.CardGameTotalBattleManaLimit();
		m_manaItem.SetActiveSafely(p2: false);
		for (int i = 0; i < num; i++)
		{
			CommonUIStateController commonUIStateController = UnityEngine.Object.Instantiate(m_manaItem, m_manaRoot.transform);
			commonUIStateController.SetActiveSafely(p2: true);
			m_manaUIList.Add(commonUIStateController);
		}
	}

	private void InitCardDummy()
	{
		m_normalCardDummyList = new List<GameObject> { m_cardDummy1, m_cardDummy2, m_cardDummy3, m_cardDummy4, m_cardDummy5, m_cardDummy6, m_cardDummy8, m_cardDummy9 };
		m_animateCardDummyList = new List<GameObject> { m_dummy1.gameObject, m_dummy2.gameObject, m_dummy3.gameObject, m_dummy4.gameObject, m_dummy5.gameObject, m_dummy6.gameObject, m_dummy8, m_dummy9 };
		m_discardCardUI = BattleSouShenHandItemRootUI.Create(m_dummy7.transform);
		m_discardCardUI.SetActiveSafely(p2: false);
	}
}
