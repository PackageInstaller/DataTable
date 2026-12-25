using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantUICtrl : UIControllerBase
{
	private IStaticActor m_staticActor;

	private CharacterEquipInfo m_curequipInfo;

	private CharacterEquipType m_curequipType;

	private BagItem m_scrollItem;

	public EquipItemUICtrl[] equipItCtrl = new EquipItemUICtrl[4];

	public ConsumeUICtrl consumeCtrl;

	public PropertyGroupUICtrl leftPropCtrl;

	public PropertyGroupUICtrl rightPropCtrl;

	public Action OnEnchantAction;

	public Action OnUnLoadAction;

	public Action<CharacterEquipInfo> OnChangeEquip;

	public Action<int> OnRecommendBtClick;

	public Action<int> OnSuitBtClick;

	[AutoBind("./EqiupInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantEquip;

	[AutoBind("./PropretyResult", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PropCur;

	[AutoBind("./EnchantmentResult", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PropNext;

	[AutoBind("./ConsumePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Consume;

	[AutoBind("./RecommendButtonBig", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRecommand;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < 4; i++)
		{
			equipItCtrl[i] = new EquipItemUICtrl();
			equipItCtrl[i].ItemDummyRoot = m_enchantEquip.transform.Find("ItemDummy" + (i + 1));
			equipItCtrl[i].EnchantRoot = m_enchantEquip.transform.Find("Enchantment" + (i + 1)).gameObject;
			equipItCtrl[i].EnchantImg = equipItCtrl[i].EnchantRoot.transform.GetChild(0).GetComponent<Image>();
			equipItCtrl[i].Initialize(EquiptItemCb);
		}
		leftPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyGroupUICtrl>(m_PropCur);
		leftPropCtrl.Initialize();
		leftPropCtrl.SetButtonClickListener("mbtnUnload", OnUnLoad);
		leftPropCtrl.EventRecommendBtClick = OnPrefabRecommendClick;
		leftPropCtrl.EventSuitBtClick = OnPrefabSuitButtonClick;
		rightPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyGroupUICtrl>(m_PropNext);
		rightPropCtrl.Initialize();
		rightPropCtrl.EventRecommendBtClick = OnPrefabRecommendClick;
		rightPropCtrl.EventSuitBtClick = OnPrefabSuitButtonClick;
		consumeCtrl = GameObjectUtility.AddControllerToGameObject<ConsumeUICtrl>(m_Consume);
		consumeCtrl.Initialize();
		consumeCtrl.mBtn.OnClick.AddListener(OnEnchant);
		consumeCtrl.mUnLoadBtn.OnClick.AddListener(OnUnload);
		if (m_btnRecommand != null)
		{
			m_btnRecommand.SetActiveSafely(p2: true);
			m_btnRecommand.OnClick.AddListener(OnRec);
		}
	}

	public void Show(IStaticActor p1, CharacterEquipInfo p2 = null)
	{
		int num = 0;
		foreach (CharacterEquipInfo item in p1._0024gMd())
		{
			if (num >= 4)
			{
				break;
			}
			EquipItemUICtrl obj = equipItCtrl[num];
			num++;
			obj.SetEquip(item.EquipType, item);
			if (item == p2)
			{
				m_curequipType = item.EquipType;
			}
		}
		m_curequipInfo = p1._0024FMd(m_curequipType);
		m_staticActor = p1;
		UpdateInfo();
		gameObject.SetActiveSafely(p2: true);
	}

	public void OnRec()
	{
		string namePingYing = m_staticActor._0024Qmd().GetCharacterShowInfo().NamePingYing;
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
		windowJumpIntent.PushParam("userInfo");
		windowJumpIntent.PushParam(new List<string> { "hero", "subpage" });
		windowJumpIntent.PushParam(new List<string> { namePingYing, "shipintuijian" });
		WindowJump.JumpTo(WindowJump.JumpType.WebActionCustom, windowJumpIntent);
	}

	public void UpdateInfo()
	{
		for (int i = 0; i < equipItCtrl.Length; i++)
		{
			equipItCtrl[i].Selected(m_curequipInfo == equipItCtrl[i].EquipInfo);
		}
		leftPropCtrl.Show(m_curequipInfo, m_staticActor);
	}

	public void ShowNext(BagItem p1)
	{
		rightPropCtrl.ShowNext(m_curequipInfo, p1, m_staticActor);
		int p2 = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<InstanceBagItem>(m_curequipInfo.ScrollInstanceId)?.m_itemId ?? 0;
		consumeCtrl.Show(p1, rightPropCtrl.mbCareerMatch, p2);
		m_scrollItem = p1;
	}

	private void OnEnchant()
	{
		if (OnEnchantAction != null)
		{
			OnEnchantAction();
		}
	}

	private void OnUnload()
	{
		if (OnUnLoadAction != null)
		{
			OnUnLoadAction();
		}
	}

	private void OnUnLoad(UIControllerBase p1)
	{
		if (OnUnLoadAction != null)
		{
			OnUnLoadAction();
		}
	}

	private void OnPrefabRecommendClick(int p1)
	{
		if (leftPropCtrl != null && OnRecommendBtClick != null)
		{
			OnRecommendBtClick(p1);
		}
	}

	private void OnPrefabSuitButtonClick(int p1)
	{
		if (leftPropCtrl != null && OnSuitBtClick != null)
		{
			OnSuitBtClick(p1);
		}
	}

	private void EquiptItemCb(EquipItemUICtrl p1)
	{
		m_curequipInfo = p1.EquipInfo;
		m_curequipType = p1.EquipType;
		UpdateInfo();
		if (OnChangeEquip != null)
		{
			OnChangeEquip(m_curequipInfo);
		}
		ShowNext(null);
	}

	public static bool IsEnchantNew(long p1, bool p2 = true)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool result = projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_EquipEnhantment, p1.GetHashCode());
		if (p2)
		{
			projectUPlayerContext.GamePlayer._0024WaD(GameFunctionType.GameFunctionType_EquipEnhantment, p1.GetHashCode());
		}
		return result;
	}
}
