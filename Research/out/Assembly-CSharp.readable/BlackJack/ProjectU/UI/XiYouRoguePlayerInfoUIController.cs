using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRoguePlayerInfoUIController : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouDownListUIPrefab.prefab";

	private GameObjectPool<XiYouRogueRelicItemUIController> m_relicItemPool = new GameObjectPool<XiYouRogueRelicItemUIController>();

	private bool m_cardDisappearInit;

	private List<SplineEffectPlayer> m_cardSplinePlayerList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./EditCardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardGroupButton;

	[AutoBind("./HeroGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refinerSkillButton;

	[AutoBind("./HeroGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_refinerImage;

	[AutoBind("./HeroGroup/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_refinerSkillImage;

	[AutoBind("./HeroGroup/BarBgImage/BarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_hpImage;

	[AutoBind("./HeroGroup/BarBgImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hpText;

	[AutoBind("./HeroGroup/SkillGroup/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_refinerSkillCost;

	[AutoBind("./EditCardButton/ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardCountText;

	[AutoBind("./HeroGroup/SkillGroup/TagState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillTagStetCtrl;

	[AutoBind("./ItemListGroup/ItemScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./ItemListGroup/ItemScrollView/PrefabGroup/ItemDummyPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./CardDisappear", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cardDisappearStateCtrl;

	[AutoBind("./EditCardButton/State", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_getCardShowStateCtrl;

	[AutoBind("./CardDisappear/MovingGlow", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_cardDisappearMovingGlow;

	public event Action<XiYouRogueRelicItemUIController> EventOnRelicItemClick;

	public static XiYouRoguePlayerInfoUIController CreateUIController(Transform p1)
	{
		return UIUtility.CreateUIController<XiYouRoguePlayerInfoUIController>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouDownListUIPrefab.prefab", p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardGroupButton.OnClick.AddListener(OnCardGroupClick);
		m_refinerSkillButton.OnClick.AddListener(OnRefinerSkillButtonClick);
		GameObjectUtility.AddControllerToGameObject<XiYouRogueRelicItemUIController>(m_itemObj);
		m_relicItemPool.Setup(m_itemObj, m_itemRoot);
	}

	public void Show(bool p1, bool p2)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2);
	}

	public void UpdatePlayerInfo(XiyouGameInfo p1, bool p2 = false)
	{
		if (p2 && m_cardDisappearStateCtrl != null)
		{
			m_cardDisappearStateCtrl.gameObject.SetActiveSafely(p2: false);
		}
		if (p1 == null || p1.CardGroupInfo == null)
		{
			return;
		}
		int p3 = p1.CardGroupInfo._0024Wmb();
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p3);
		m_refinerImage.sprite = UIUtility.GetHeadIconWithSkin((configDataSouShenMonsterRefinerInfo.CharacterId != 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId, p2: false);
		m_refinerSkillImage.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
		m_refinerSkillCost.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
		m_skillTagStetCtrl.SetToUIStateExtra(configDataSouShenMonsterRefinerInfo.SpellEffects.IsNullOrEmpty() ? "Passive" : "Cost");
		m_cardCountText.text = p1.CardGroupInfo._0024Omb().ToString();
		m_hpText.text = $"{p1.MosterRefinerCurHp}/{p1.MosterRefinerHpMax}";
		m_hpImage.fillAmount = Mathf.Clamp01(1f * (float)p1.MosterRefinerCurHp / (float)p1.MosterRefinerHpMax);
		m_relicItemPool.Deactive();
		Dictionary<int, List<XiyouRelicInfo>> dictionary = new Dictionary<int, List<XiyouRelicInfo>>();
		foreach (XiyouRelicInfo visibleRelic in p1.GetVisibleRelicList())
		{
			if (dictionary.ContainsKey(visibleRelic.m_id))
			{
				dictionary.get_Item(visibleRelic.m_id).Add(visibleRelic);
				continue;
			}
			dictionary.set_Item(visibleRelic.m_id, new List<XiyouRelicInfo> { visibleRelic });
		}
		foreach (int key in dictionary.Keys)
		{
			if (XiYouRogueUIUtil.GetRelicTimeLimit(key) == -1)
			{
				CreateCtrl().UpdateItem(dictionary.get_Item(key));
				continue;
			}
			foreach (XiyouRelicInfo item in dictionary.get_Item(key))
			{
				CreateCtrl().UpdateItem(item);
			}
		}
	}

	public void PlayCardDisappearFx(bool p1, List<int> p2, Action p3, Action<bool> p4)
	{
		InitCardDisappearFx();
		if (!m_cardDisappearInit)
		{
			return;
		}
		m_cardDisappearStateCtrl.SetToUIStateExtra(p1 ? "5Card" : "3Card", p2: false, p3: true, (bool obj) =>
		{
			if (p3 != null)
			{
				p3();
			}
			if (p2 == null || p2.Count == 0)
			{
				p4(obj);
				return;
			}
			int finishCount = p2.Count;
			Action<bool> waitEndAction = (bool flag) =>
			{
				finishCount--;
				if (finishCount <= 0 && p4 != null)
				{
					Action<bool> action = p4;
					p4 = null;
					action(obj);
				}
			};
			foreach (int item in p2)
			{
				SplineEffectPlayer splineEffectPlayer = m_cardSplinePlayerList.get_Item(item + (p1 ? 3 : 0));
				if (splineEffectPlayer != null)
				{
					splineEffectPlayer._0024Wqb(() =>
					{
						CardDisappearSplineEndFx(waitEndAction);
					});
				}
				else
				{
					CardDisappearSplineEndFx(waitEndAction);
				}
			}
		});
	}

	private void CardDisappearSplineEndFx(Action<bool> p1)
	{
		if (m_getCardShowStateCtrl != null)
		{
			Action<bool> p2 = (bool flag) =>
			{
				if (m_cardDisappearStateCtrl != null)
				{
					m_cardDisappearStateCtrl.gameObject.SetActiveSafely(p2: false);
				}
				if (p1 != null)
				{
					p1(obj: false);
				}
			};
			m_getCardShowStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, p2);
		}
		else if (p1 != null)
		{
			p1(obj: false);
		}
	}

	private void InitCardDisappearFx()
	{
		if (!m_cardDisappearInit && !(m_cardDisappearStateCtrl == null))
		{
			m_cardDisappearInit = true;
			m_cardSplinePlayerList = new List<SplineEffectPlayer>(8);
			Transform transform = m_cardDisappearStateCtrl.transform;
			for (int i = 1; i <= 3; i++)
			{
				Transform transform2 = transform.Find("3Card/MovingGlowState" + i);
				m_cardSplinePlayerList.Add((transform2 != null) ? transform2.GetComponent<SplineEffectPlayer>() : null);
			}
			for (int j = 1; j <= 5; j++)
			{
				Transform transform3 = transform.Find("5Card/MovingGlowState" + j);
				m_cardSplinePlayerList.Add((transform3 != null) ? transform3.GetComponent<SplineEffectPlayer>() : null);
			}
		}
	}

	private XiYouRogueRelicItemUIController CreateCtrl()
	{
		bool p = false;
		XiYouRogueRelicItemUIController xiYouRogueRelicItemUIController = m_relicItemPool.Allocate(out p);
		if (p)
		{
			xiYouRogueRelicItemUIController.Init();
			xiYouRogueRelicItemUIController.EventOnRelicItemClick += OnRelicItemClick;
		}
		return xiYouRogueRelicItemUIController;
	}

	private void OnRelicItemClick(XiYouRogueRelicItemUIController p1)
	{
		if (EventOnRelicItemClick != null)
		{
			EventOnRelicItemClick(p1);
		}
		else
		{
			p1.OnDefaultButtonClick(null);
		}
	}

	private void OnCardGroupClick()
	{
		Debug.Log("XiYouRoguePlayerInfoUIController.OnRefinerSkillButtonClick");
		XiyouGameInfo p = GameStaticVar.gamePlayer?._0024nbe();
		XiYouRogueGroupInfoUITask.StartUITask(null, p);
	}

	private void OnRefinerSkillButtonClick()
	{
		Debug.Log("XiYouRoguePlayerInfoUIController.OnRefinerSkillButtonClick");
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		if (xiyouGameInfo != null)
		{
			SouShenCardSpellTipUITask.StartRefinerUITask(xiyouGameInfo.CardGroupInfo._0024Wmb(), p2: false);
		}
	}
}
