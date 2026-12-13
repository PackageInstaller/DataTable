using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SelectCardUIResultCtrl : UIControllerBase
{
	private List<ConfigDataCharacterInfo> chrForShareInfos = new List<ConfigDataCharacterInfo>(12);

	private Coroutine m_showItemCoroutine;

	public List<BagItem> m_rewardItems = new List<BagItem>();

	public List<RewardItem> m_extraItems = new List<RewardItem>();

	public bool m_beginShow;

	public const string m_strItemPoolName = "item";

	public List<SelectCardRewardItem> m_showItems = new List<SelectCardRewardItem>();

	public EasyObjectPool m_itemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./Detail/Group", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemRoot;

	[AutoBind("./Detail/Group/HeroSelectItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProtype;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btnGroup;

	[AutoBind("./Detail/ButtonGroup/SelectOneButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDrawOnce;

	[AutoBind("./Detail/ButtonGroup/SelectOneButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnDrawOnceState;

	[AutoBind("./Detail/ButtonGroup/SelectOneButton/DescSpecialText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtOneSpecialCost;

	[AutoBind("./Detail/ButtonGroup/SelectOneButton/WishIconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_imgOneSpecialCost;

	[AutoBind("./Detail/ButtonGroup/SelectTenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDrawTen;

	[AutoBind("./Detail/ButtonGroup/SelectTenButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnDrawTenState;

	[AutoBind("./Detail/ButtonGroup/SelectTenButton/DescSpecialText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_txtTenSpecialCost;

	[AutoBind("./Detail/ButtonGroup/SelectTenButton/WishIconImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_imgTenSpecialCost;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnConfirm;

	[AutoBind("./Detail/ShareGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ShareGroup;

	[AutoBind("./Detail/ShareGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnShare;

	[AutoBind("./Detail/ShareGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sharebtnState;

	[AutoBind("./Detail/ListPanel/BGImages/LineImage2/MustComeGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_mustComeGroup;

	[AutoBind("./Detail/ListPanel/BGImages/LineImage2/MustComeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mustComeContText;

	[AutoBind("./Detail/ListPanel/BGImages/LineImage2/MustComeGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mustComeHeroImage;

	[AutoBind("./Detail/ListPanel/BGImages/LineImage2/MustComeGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mustComeHeroRarityImage;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public event Action EventOnContinueDraw;

	public void ShowResult(int _1, List<BagItem> _1, List<RewardItem> _1)
	{
		if (m_showItemCoroutine != null)
		{
			StopCoroutine(m_showItemCoroutine);
		}
		m_rewardItems.Clear();
		m_rewardItems.AddRange(_1);
		m_extraItems.Clear();
		m_extraItems.AddRange(_1);
		m_beginShow = false;
		StartShowItem();
	}

	public void UpdateResultPanel(int _1)
	{
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024IRD(_1);
		if (cardPoolInfo.Config.PoolUpType == CardPoolUpType.CardPoolUpType_GuaranteeSP)
		{
			m_mustComeGroup.SetActiveSafely(_1: true);
			CardGuaranteeTimesInfo cardGuaranteeTimesInfo = GameStaticVar.gamePlayer._0024rvd(_1);
			m_mustComeContText.SetTextSafely(cardGuaranteeTimesInfo.GuaranteedTimes - cardGuaranteeTimesInfo.CurSelectedTimes);
			int num = 0;
			if (cardPoolInfo._0024LKb())
			{
				int num2 = cardPoolInfo._0024nKb().FirstOrDefault();
				num = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(num2).CardItems.FirstOrDefault((ItemInfo itemInfo) => itemInfo.ItemType == ItemType.ItemType_Character).ItemId;
			}
			else
			{
				num = cardPoolInfo.Config.HeroPreview.FirstOrDefault();
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
				m_mustComeHeroImage.sprite = AssetUtility.GetSprite(characterShowInfo.CircleHead);
				UIUtility.SetCircleRarityImgByCharId(configDataCharacterInfo.ID, configDataCharacterInfo.GetRarity(configDataCharacterInfo.InitStar), m_mustComeHeroRarityImage);
			}
		}
		else
		{
			m_mustComeGroup.SetActiveSafely(_1: false);
		}
	}

	public UIProcess CreateShowUIProcess(bool _1, int _1)
	{
		m_btnGroup.SetActiveSafely(_1: false);
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		int num = int.MaxValue;
		if (_1)
		{
			if (configDataCardPoolInfo.TenSelectTimesMax >= 0)
			{
				num = configDataCardPoolInfo.TenSelectTimesMax - PlayerContext.GamePlayer._0024Pvd(_1, _1: false);
			}
			SelectCardCostTypeResult selectCardCostTypeResult = PlayerContext.GamePlayer._0024FRD(_1, _1: false, PlayerContext.GamePlayer._0024Jpd());
			if (selectCardCostTypeResult.CostType == SelectCardCostType.SpecialTicket)
			{
				SelectCardUIUtil.UpdateSpecialTicketCostView(SelectCardUIUtil.GetSpecialTicketId(configDataCardPoolInfo, selectCardCostTypeResult, _1: false), m_txtTenSpecialCost, m_imgTenSpecialCost, _1: false);
			}
			m_btnDrawTenState.SetToUIStateExtra((selectCardCostTypeResult.CostType == SelectCardCostType.SpecialTicket) ? "Special" : "Normal", true);
			m_btnDrawTen.SetActiveSafely(num > 0);
			m_btnDrawOnce.SetActiveSafely(_1: false);
			m_ShareGroup.SetActiveSafely(_1: true);
		}
		else
		{
			DateTime currServerTime = PlayerContext.GetCurrServerTime();
			SelectCardCostTypeResult selectCardCostTypeResult2 = PlayerContext.GamePlayer._0024FRD(_1, _1: true, currServerTime);
			UpdateSingleSpecialTicketCostView(configDataCardPoolInfo, selectCardCostTypeResult2);
			if (!selectCardCostTypeResult2.CanSelect)
			{
				m_btnDrawOnce.SetActiveSafely(_1: false);
			}
			else
			{
				m_btnDrawOnce.SetActiveSafely(_1: true);
				switch (selectCardCostTypeResult2.CostType)
				{
				case SelectCardCostType.ActivityFreeTen:
					m_btnDrawOnceState.SetToUIStateExtra("Free2");
					break;
				case SelectCardCostType.DailyFirstFree:
					m_btnDrawOnceState.SetToUIStateExtra("Free");
					break;
				case SelectCardCostType.MonthCardSingleSelectFree:
					m_btnDrawOnceState.SetToUIStateExtra("Free3");
					break;
				case SelectCardCostType.SpecialTicket:
					m_btnDrawOnceState.SetToUIStateExtra("Special");
					break;
				default:
					m_btnDrawOnceState.SetToUIStateExtra("One");
					break;
				}
			}
			m_btnDrawTen.SetActiveSafely(_1: false);
			m_ShareGroup.SetActiveSafely(_1: false);
		}
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	private void StartShowItem()
	{
		m_beginShow = true;
		m_showItemCoroutine = StartCoroutine(ShowItem());
	}

	public void ClearItem()
	{
		for (int num = m_itemRoot.childCount - 1; num >= 0; num--)
		{
			m_itemPool.ReturnObjectToPool(m_itemRoot.GetChild(num).gameObject);
		}
		m_showItems.Clear();
	}

	private IEnumerator ShowItem()
	{
		int i = m_showItems.Count;
		while (i < m_rewardItems.Count)
		{
			SelectCardRewardItem selectCardRewardItem = GameObjectUtility.AddControllerToGameObject<SelectCardRewardItem>(m_itemPool.GetObjectFromPool("item"));
			selectCardRewardItem.ShowData(m_rewardItems.get_Item(i), m_rewardItems.get_Item(i).m_type == ItemType.ItemType_Character);
			m_showItems.Add(selectCardRewardItem);
			selectCardRewardItem.transform.SetParent(m_itemRoot);
			yield return new WaitForSeconds(0.1f);
			int num = i + 1;
			i = num;
		}
		if (m_showItems.Count > 0)
		{
			UIStateDesc lastState = m_showItems.get_Item(m_showItems.Count - 1).m_commonUIState.GetCurrentUIState();
			while (lastState != null && !lastState.TweenFinished)
			{
				yield return null;
			}
		}
		m_btnShare.SetActiveSafely(m_beginShow);
		for (int j = 0; j < m_showItems.Count; j++)
		{
			m_showItems.get_Item(j).FinalStateChange();
		}
		if (m_extraItems.Count > 0)
		{
			List<BagItem> list = new List<BagItem>(m_extraItems.Count);
			for (int k = 0; k < m_extraItems.Count; k++)
			{
				list.Add(m_extraItems.get_Item(k));
			}
			ShowRewardUITask.StartUITask(list);
		}
		yield return null;
		m_btnGroup.SetActiveSafely(_1: true);
	}

	private void UpdateSingleSpecialTicketCostView(ConfigDataCardPoolInfo _1, SelectCardCostTypeResult _1)
	{
		if (_1 != null && _1.CostType == SelectCardCostType.SpecialTicket)
		{
			SelectCardUIUtil.UpdateSpecialTicketCostView(SelectCardUIUtil.GetSpecialTicketId(_1, _1, _1: true), m_txtOneSpecialCost, m_imgOneSpecialCost, _1: true);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnDrawOnce.onClick.AddListener(OnContinueDraw);
		m_btnDrawTen.onClick.AddListener(OnContinueDraw);
		if (m_itemPool == null)
		{
			m_itemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 12,
						poolName = "item",
						prefab = m_itemProtype
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
		}
		m_itemProtype.SetActiveSafely(_1: false);
		m_btnShare.OnClick.AddListener(OnShare);
		if (m_sharebtnState != null)
		{
			m_sharebtnState.SetToUIStateExtra("fenxiang");
		}
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void OnContinueDraw()
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.Sound, "UI_Drawcard_ResultItemFrag_Gather");
		if (EventOnContinueDraw != null)
		{
			EventOnContinueDraw();
		}
	}

	private void OnShare()
	{
		chrForShareInfos.Clear();
		for (int i = 0; i < m_rewardItems.Count; i++)
		{
			BagItem bagItem = m_rewardItems.get_Item(i);
			if (bagItem.m_type == ItemType.ItemType_CharacterFragment)
			{
				int num = CharacterUtil.FragmentToCharId(bagItem.m_itemId);
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
				chrForShareInfos.Add(configDataCharacterInfo);
			}
			else if (bagItem.m_type == ItemType.ItemType_Character)
			{
				ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(bagItem.m_itemId);
				chrForShareInfos.Add(configDataCharacterInfo2);
			}
		}
		ShareUITask.StartTask(null, null, null, OnBeforeShare, null, chrForShareInfos);
	}

	private void OnBeforeShare()
	{
		PlayerContext.SendShareReq(15);
	}
}
