using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CatPickUpUIController : RotaryTableBaseUIController
{
	private List<CatPickUpRewardItemUIController> m_rewardItemList = new List<CatPickUpRewardItemUIController>();

	private const string m_ssrItemDummyName = "BigItemDummy_Yellow";

	private const string m_srItemDummyName = "BigItemDummy_Purple";

	private const string m_rItemDummyName = "LittleItemDummy";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CatPickUpWinkParamComp m_winkParam;

	[AutoBind("./Detail/OverState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_overStateCtrl;

	[AutoBind("./Detail/LuckGroup/Slider/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_luckyFillImage;

	[AutoBind("./Detail/LuckGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_luckyText;

	[AutoBind("./Detail/LuckGroup/Slider/Handle Slide Area/Mask", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_handleRoot;

	[AutoBind("./Detail/LuckGroup/Slider/Handle Slide Area/Mask/Handle1", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_handleObj;

	[AutoBind("./Detail/ItemGroup/BigItemDummy_Yellow1/BigItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_SSRItemPrefab;

	[AutoBind("./Detail/ItemGroup/BigItemDummy_Purple1/BigItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_SRItemPrefab;

	[AutoBind("./Detail/ItemGroup/LittleItemDummy1/ItemLittle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalItemPrefab;

	[AutoBind("./Detail/OneTimeButton/CilckArea", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneButtonClickArea;

	[AutoBind("./Detail/TenTimesButton/CilckArea", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenButtonClickArea;

	public CommonUIStateController m_oneBtnStateCtrl;

	public CommonUIStateController m_tenBtnStateCtrl;

	[AutoBind("./BlockUIImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_blockUIImage;

	[AutoBind("./BlockUIImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipWinkButton;

	[AutoBind("./TimesGroup/Count", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_leftDrawTimeText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_winkParam == null)
		{
			m_winkParam = m_rootStateCtrl.gameObject.AddComponent<CatPickUpWinkParamComp>();
		}
		m_oneBtnStateCtrl = m_oneBtn.GetComponent<CommonUIStateController>();
		m_tenBtnStateCtrl = m_tenBtn.GetComponent<CommonUIStateController>();
		if (m_oneBtnCostValueTxt == null)
		{
			m_oneBtnCostValueTxt = UIUtility.FindChildComponent<Text>(gameObject, "Detail/OneTimeButton/ValueText", p3: false);
			m_tenBtnCostValueTxt = UIUtility.FindChildComponent<Text>(gameObject, "Detail/TenTimesButton/ValueText", p3: false);
		}
	}

	public void StopWink()
	{
		m_isPlaying = false;
	}

	public void SetFinalRollItem(List<BagItem> p1, Action p2 = null)
	{
		if (p1 != null && p1.Count > 0)
		{
			foreach (CatPickUpRewardItemUIController rewardItem in m_rewardItemList)
			{
				if (IsLightItem(p1, rewardItem.ItemInfo))
				{
					rewardItem.SetItemLight(p1: true);
					rewardItem.ShowEffect();
				}
				else
				{
					rewardItem.SetItemLight(p1: false, p2: true);
				}
			}
		}
		else
		{
			foreach (CatPickUpRewardItemUIController rewardItem2 in m_rewardItemList)
			{
				rewardItem2.SetItemLight(p1: true);
				rewardItem2.ShowEffect();
			}
		}
		StartCoroutine(WaitLightEnd(m_winkParam.LightTime, p2));
	}

	public void SetOverState(bool p1)
	{
		m_overStateCtrl.SetToUIStateExtra(p1 ? "Over" : "Empty", p2: false, p3: false);
		m_oneBtn.SetActiveSafely(!p1);
		m_tenBtn.SetActiveSafely(!p1);
	}

	public void SetRollButtonIntractable(bool p1)
	{
		m_blockUIImage.SetActiveSafely(!p1);
		m_oneButtonClickArea.SetActiveSafely(p1);
		m_tenButtonClickArea.SetActiveSafely(p1);
	}

	public void SetRollButtonUIState(bool p1, bool p2)
	{
		if (m_oneBtnStateCtrl == null || m_tenBtnStateCtrl == null)
		{
			return;
		}
		if (p1)
		{
			if (p2)
			{
				m_tenBtnStateCtrl.SetToUIStateExtra("OnClick");
			}
			else
			{
				m_oneBtnStateCtrl.SetToUIStateExtra("OnClick");
			}
		}
		else
		{
			m_oneBtnStateCtrl.SetToUIStateExtra("Normal", p2: true);
			m_tenBtnStateCtrl.SetToUIStateExtra("Normal", p2: true);
		}
	}

	public void InitPanel()
	{
		m_isPlaying = false;
		SetRollButtonIntractable(p1: true);
		SetRollButtonUIState(p1: false, p2: false);
	}

	protected override void CreateTable()
	{
		GameObjectUtility.AddControllerToGameObject<CatPickUpRewardItemUIController>(m_SSRItemPrefab);
		GameObjectUtility.AddControllerToGameObject<CatPickUpRewardItemUIController>(m_SRItemPrefab);
		GameObjectUtility.AddControllerToGameObject<CatPickUpRewardItemUIController>(m_normalItemPrefab);
		m_rewardItemList.Clear();
		List<CatPickUpRewardItemUIController> list = new List<CatPickUpRewardItemUIController>();
		List<CatPickUpRewardItemUIController> list2 = new List<CatPickUpRewardItemUIController>();
		List<CatPickUpRewardItemUIController> list3 = new List<CatPickUpRewardItemUIController>();
		foreach (GameObject child in m_tableRoot.gameObject.GetChildren())
		{
			if (child.name.Contains("BigItemDummy_Yellow"))
			{
				CatPickUpRewardItemUIController catPickUpRewardItemUIController = child.GetComponentInChildren<CatPickUpRewardItemUIController>();
				if (catPickUpRewardItemUIController == null)
				{
					catPickUpRewardItemUIController = GameObjectInstanteUtil.Instantiate(m_SSRItemPrefab, child.transform).GetComponent<CatPickUpRewardItemUIController>();
				}
				list.Add(catPickUpRewardItemUIController);
			}
			else if (child.name.Contains("BigItemDummy_Purple"))
			{
				CatPickUpRewardItemUIController catPickUpRewardItemUIController2 = child.GetComponentInChildren<CatPickUpRewardItemUIController>();
				if (catPickUpRewardItemUIController2 == null)
				{
					catPickUpRewardItemUIController2 = GameObjectInstanteUtil.Instantiate(m_SRItemPrefab, child.transform).GetComponent<CatPickUpRewardItemUIController>();
				}
				list2.Add(catPickUpRewardItemUIController2);
			}
			else if (child.name.Contains("LittleItemDummy"))
			{
				CatPickUpRewardItemUIController catPickUpRewardItemUIController3 = child.GetComponentInChildren<CatPickUpRewardItemUIController>();
				if (catPickUpRewardItemUIController3 == null)
				{
					catPickUpRewardItemUIController3 = GameObjectInstanteUtil.Instantiate(m_normalItemPrefab, child.transform).GetComponent<CatPickUpRewardItemUIController>();
				}
				list3.Add(catPickUpRewardItemUIController3);
			}
		}
		m_rewardItemList.AddRange(list);
		m_rewardItemList.AddRange(list2);
		m_rewardItemList.AddRange(list3);
		List<ItemInfo> curActivityRewardList = RotaryTableUtils.GetCurActivityRewardList();
		for (int i = 0; i < m_rewardItemList.Count; i++)
		{
			if (curActivityRewardList != null && i < curActivityRewardList.Count)
			{
				m_rewardItemList.get_Item(i).UpdateItem(i, curActivityRewardList.get_Item(i));
				m_rewardItemList.get_Item(i).SetActiveSafely(p2: true);
			}
		}
		ItemInfo curDiceConsumeItem = RotaryTableUtils.GetCurDiceConsumeItem();
		if (curDiceConsumeItem != null)
		{
			UIUtility.SetItemIcon(m_oneBtnCostIcon, curDiceConsumeItem.ItemId, curDiceConsumeItem.ItemType);
			m_tenBtnCostIcon.sprite = m_oneBtnCostIcon.sprite;
		}
	}

	public override void RefreshView()
	{
		base.RefreshView();
		RefreshTable();
		SetOverState(!RotaryTableUtils.IsActivityInOperation(p1: false));
		UpdateLeftTime();
	}

	public void UpdateLeftTime()
	{
		int p = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceDrawDailyCount) - GameStaticVar.gamePlayer._0024lRD();
		m_leftDrawTimeText.SetTextSafely(p);
	}

	protected override void RefreshLuckyProgress()
	{
		int currentLuckyValue = GetCurrentLuckyValue();
		int maxLuckyValue = GetMaxLuckyValue();
		float num = (float)currentLuckyValue * 1f / (float)maxLuckyValue;
		m_luckyText.text = currentLuckyValue.ToString();
		m_luckyFillImage.fillAmount = num;
		Vector2 anchoredPosition = m_handleObj.anchoredPosition;
		anchoredPosition.y = num * m_handleRoot.rect.height;
		m_handleObj.anchoredPosition = anchoredPosition;
	}

	protected override void RefreshPlayBtn()
	{
		base.RefreshPlayBtn();
		m_oneBtnOverObj.SetActiveSafely(p2: false);
		m_oneBtnTitleObj.SetActiveSafely(m_oneBtnTitleObj.activeSelf && !m_oneBtnFreeObj.activeSelf);
		m_tenBtnOverObj.SetActiveSafely(p2: false);
	}

	protected override IEnumerator PlayAnimCoroutine(int p1, bool p2, int p3, int p4, bool p5, Action p6)
	{
		m_isPlaying = true;
		System.Random random = new System.Random();
		int winkFrequency = random.Next(m_winkParam.MinWinkFrequency, m_winkParam.MaxWinkFrequency);
		float safeEndTime = Time.time + m_winkParam.MaxTotalTime;
		int winkCount = 0;
		bool isWinking = false;
		while (m_isPlaying && winkCount < winkFrequency && safeEndTime > Time.time)
		{
			if (!isWinking)
			{
				isWinking = true;
				int nextWinkIndex = random.Next(m_rewardItemList.Count);
				float time = Mathf.Clamp01((float)winkCount * 1f / (float)winkFrequency);
				float p7 = m_winkParam.Curve.Evaluate(time) * m_winkParam.MaxSingleWinkTime;
				m_rewardItemList.get_Item(nextWinkIndex).SetItemFlash(p7, (bool flag) =>
				{
					int num = winkCount;
					winkCount = num + 1;
					m_rewardItemList.get_Item(nextWinkIndex).SetItemLight(p1: false, p2: true);
					isWinking = false;
				});
			}
			yield return null;
		}
		m_isPlaying = false;
		p6?.Invoke();
	}

	private IEnumerator WaitLightEnd(float p1 = 1f, Action p2 = null)
	{
		float endTime = Time.time + p1;
		while (Time.time < endTime)
		{
			yield return null;
		}
		p2?.Invoke();
	}

	private void RefreshTable()
	{
		foreach (CatPickUpRewardItemUIController rewardItem in m_rewardItemList)
		{
			rewardItem.SetItemLight(p1: false);
		}
	}

	private bool IsLightItem(List<BagItem> p1, ItemInfo p2)
	{
		foreach (BagItem item in p1)
		{
			if (item.m_itemId == p2.ItemId)
			{
				return true;
			}
		}
		return false;
	}
}
