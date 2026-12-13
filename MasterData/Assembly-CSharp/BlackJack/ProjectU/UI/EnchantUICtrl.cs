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
			m_btnRecommand.SetActiveSafely(_1: true);
			m_btnRecommand.OnClick.AddListener(OnRec);
		}
	}

	public void Show(IStaticActor _1, CharacterEquipInfo _1 = null)
	{
		int num = 0;
		foreach (CharacterEquipInfo item in _1._0024eLd())
		{
			if (num >= 4)
			{
				break;
			}
			EquipItemUICtrl obj = equipItCtrl[num];
			num++;
			obj.SetEquip(item.EquipType, item);
			if (item == _1)
			{
				m_curequipType = item.EquipType;
			}
		}
		m_curequipInfo = _1._0024DLd(m_curequipType);
		m_staticActor = _1;
		UpdateInfo();
		gameObject.SetActiveSafely(_1: true);
	}

	public void OnRec()
	{
		string namePingYing = m_staticActor._0024Old().GetCharacterShowInfo().NamePingYing;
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

	public void ShowNext(BagItem _1)
	{
		rightPropCtrl.ShowNext(m_curequipInfo, _1, m_staticActor);
		int num = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024JhD<InstanceBagItem>(m_curequipInfo.ScrollInstanceId)?.m_itemId ?? 0;
		consumeCtrl.Show(_1, rightPropCtrl.mbCareerMatch, num);
		m_scrollItem = _1;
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

	private void OnUnLoad(UIControllerBase _1)
	{
		if (OnUnLoadAction != null)
		{
			OnUnLoadAction();
		}
	}

	private void OnPrefabRecommendClick(int _1)
	{
		if (leftPropCtrl != null && OnRecommendBtClick != null)
		{
			OnRecommendBtClick(_1);
		}
	}

	private void OnPrefabSuitButtonClick(int _1)
	{
		if (leftPropCtrl != null && OnSuitBtClick != null)
		{
			OnSuitBtClick(_1);
		}
	}

	private void EquiptItemCb(EquipItemUICtrl _1)
	{
		m_curequipInfo = _1.EquipInfo;
		m_curequipType = _1.EquipType;
		UpdateInfo();
		if (OnChangeEquip != null)
		{
			OnChangeEquip(m_curequipInfo);
		}
		ShowNext(null);
	}

	public static bool IsEnchantNew(long _1, bool _1 = true)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool result = projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_EquipEnhantment, _1.GetHashCode());
		if (_1)
		{
			projectUPlayerContext.GamePlayer._0024Uzd(GameFunctionType.GameFunctionType_EquipEnhantment, _1.GetHashCode());
		}
		return result;
	}
}
