using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalTipInternalUICtrl : UIControllerBase
{
	private SBSectHuanShouCrystalInstance m_crystalIns;

	private HuanShouCrystalItemUIController m_itemCtrl;

	protected GameObjectPool<HuanShouCrystalipTermItemUICtrl> m_termPool = new GameObjectPool<HuanShouCrystalipTermItemUICtrl>();

	private Dictionary<ActorSign, GameObject> m_signItemDic = new Dictionary<ActorSign, GameObject>();

	private static List<ActorSign> m_signList = new List<ActorSign>
	{
		ActorSign.ActorSign_Fire,
		ActorSign.ActorSign_Electricity,
		ActorSign.ActorSign_Ice,
		ActorSign.ActorSign_Light,
		ActorSign.ActorSign_Shadow,
		ActorSign.ActorSign_Dusk
	};

	[AutoBind("./Detail/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockStateController;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./Detail/ButtonGroup/InstallButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_installButton;

	[AutoBind("./Detail/ButtonGroup/SmeltButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rongLianButton;

	[AutoBind("./Detail/ButtonGroup/StrengthenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelUpButton;

	[AutoBind("./Detail/ButtonGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_coveredButton;

	[AutoBind("./Detail/ButtonGroup/RemoveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_removeButton;

	[AutoBind("./Detail/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lockButton;

	[AutoBind("./Detail/Scroll/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_termContent;

	[AutoBind("./Detail/Scroll/Viewport/Content/WordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_termRoot;

	[AutoBind("./Detail/Scroll/Viewport/Content/WordGroup/Verb", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_termObj;

	[AutoBind("./Detail/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconRoot;

	[AutoBind("./Detail/TopPropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signRoot;

	[AutoBind("./Detail/BasicGroup/AttributeGroup/QiXueGroup/InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_baseHpText;

	[AutoBind("./Detail/BasicGroup/AttributeGroup/WuGongGroup/InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_atText;

	[AutoBind("./Detail/BasicGroup/AttributeGroup/WuFangGroup/InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dfText;

	[AutoBind("./Detail/BasicGroup/AttributeGroup/FaGongGroup/InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maText;

	[AutoBind("./Detail/BasicGroup/AttributeGroup/FaFangGroup/InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mdText;

	[AutoBind("./Detail/BasicGroup/AttributeGroup/HuiXinGroup/InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crText;

	public event Action<SBSectHuanShouCrystalInstance> EventOnRongLianButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnLevelUpButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnInstallButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnRemoveButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnLockButtonClick;

	public void UpdatePanel(SBSectHuanShouCrystalInstance _1, bool _1 = false)
	{
		m_crystalIns = _1;
		ShowInternal(_1);
	}

	public void SetButtonState(bool _1 = true, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		bool flag = BattleStaticVar.mainBattle != null;
		SetButtonFuncState(m_rongLianButton);
		SetButtonFuncState(m_levelUpButton);
		SetButtonFuncState(m_installButton);
		SetButtonFuncState(m_coveredButton);
		SetButtonFuncState(m_removeButton);
		m_rongLianButton.SetActiveSafely(!flag);
		m_levelUpButton.SetActiveSafely(!flag);
		m_installButton.SetActiveSafely(_1);
		m_coveredButton.SetActiveSafely(_1);
		m_removeButton.SetActiveSafely(_1);
		m_buttonGroup.SetActiveSafely(_1);
	}

	public void ClearEvent()
	{
		EventOnInstallButtonClick = null;
		EventOnRongLianButtonClick = null;
		EventOnLevelUpButtonClick = null;
		EventOnRemoveButtonClick = null;
		EventOnLockButtonClick = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = HuanShouCrystalItemUIController.CreateItemIcon(m_iconRoot.transform);
		int num = 0;
		m_signItemDic.Clear();
		foreach (GameObject child in m_signRoot.GetChildren())
		{
			child.SetActiveSafely(_1: false);
			if (num < m_signList.Count)
			{
				m_signItemDic.set_Item(m_signList.get_Item(num), child);
				num++;
				continue;
			}
			break;
		}
		GameObjectUtility.AddControllerToGameObject<HuanShouCrystalipTermItemUICtrl>(m_termObj);
		m_termPool.Setup(m_termObj, m_termRoot);
		m_termObj.SetActiveSafely(_1: false);
		SetButtonClickListener("m_rongLianButton", OnRongLianButtonClick);
		SetButtonClickListener("m_installButton", OnInstallButtonClick);
		SetButtonClickListener("m_coveredButton", OnInstallButtonClick);
		SetButtonClickListener("m_levelUpButton", OnLevelUpButtonClick);
		SetButtonClickListener("m_removeButton", OnRemoveButtonClick);
		SetButtonClickListener("m_lockButton", OnLockButtonClick);
	}

	protected void ShowInternal(bool _1 = false)
	{
		ShowBasicInfo();
		ShowSignInfo();
		ShowProp(_1);
		ShowTerm();
	}

	private void ShowBasicInfo()
	{
		m_itemCtrl.ShowItem(m_crystalIns);
		m_nameText.text = ConfigDataUtils._0024MGb(m_crystalIns._0024Fme().NameStrKey);
		bool isLocked = m_crystalIns._0024lme().IsLocked;
		m_lockStateController.SetToUIStateExtra(isLocked ? "Lock" : "Unlock");
	}

	private void ShowSignInfo()
	{
		foreach (ActorSign sign in m_signList)
		{
			if (m_signItemDic.ContainsKey(sign))
			{
				int num = m_crystalIns._0024Ome(sign);
				Text componentInChildren = m_signItemDic.get_Item(sign).GetComponentInChildren<Text>();
				if (componentInChildren != null && num > 0)
				{
					componentInChildren.text = num.ToString();
					m_signItemDic.get_Item(sign).SetActiveSafely(_1: true);
				}
				else
				{
					m_signItemDic.get_Item(sign).SetActiveSafely(_1: false);
				}
			}
		}
	}

	private void ShowProp(bool _1 = false)
	{
		m_baseHpText.text = GetPropValue(m_crystalIns._0024Lme(), _1).ToString();
		m_atText.text = GetPropValue(m_crystalIns._0024mme(), _1).ToString();
		m_dfText.text = GetPropValue(m_crystalIns._0024Mme(), _1).ToString();
		m_maText.text = GetPropValue(m_crystalIns._0024nme(), _1).ToString();
		m_mdText.text = GetPropValue(m_crystalIns._0024Nme(), _1).ToString();
		string propertyValueById = CharacterUtil.GetPropertyValueById(143, GetPropValue(m_crystalIns._0024ome(), _1));
		m_crText.text = propertyValueById;
	}

	private int GetPropValue(Fix64 _1, bool _1)
	{
		if (!_1)
		{
			return (int)(long)_1;
		}
		return (int)(long)(_1 + _1 * (Fix64)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalMainBonus) / new Fix64(10000));
	}

	private void ShowTerm()
	{
		m_termPool.Deactive();
		List<SBSectHuanShouCrystalTermInfo> list = new List<SBSectHuanShouCrystalTermInfo>(m_crystalIns._0024Jme());
		m_crystalIns._0024Jme();
		int num = ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalEvolutionCommonInfo().Count + 1;
		for (int i = list.Count; i < num; i++)
		{
			list.Add(null);
		}
		for (int j = 0; j < list.Count; j++)
		{
			bool  = false;
			m_termPool.Allocate(out ).ShowItem(j, list.get_Item(j), m_crystalIns);
		}
		m_termContent.anchoredPosition = Vector2.zero;
	}

	private void OnRongLianButtonClick(UIControllerBase _1)
	{
		if (EventOnRongLianButtonClick != null)
		{
			EventOnRongLianButtonClick(m_crystalIns);
		}
	}

	private void OnLevelUpButtonClick(UIControllerBase _1)
	{
		if (EventOnLevelUpButtonClick != null)
		{
			EventOnLevelUpButtonClick(m_crystalIns);
		}
	}

	private void OnInstallButtonClick(UIControllerBase _1)
	{
		if (EventOnInstallButtonClick != null)
		{
			EventOnInstallButtonClick(m_crystalIns);
		}
	}

	private void OnRemoveButtonClick(UIControllerBase _1)
	{
		if (EventOnRemoveButtonClick != null)
		{
			EventOnRemoveButtonClick(m_crystalIns);
		}
	}

	private void OnLockButtonClick(UIControllerBase _1)
	{
		if (EventOnLockButtonClick != null)
		{
			EventOnLockButtonClick(m_crystalIns);
		}
	}

	private void SetButtonFuncState(ButtonEx _1)
	{
		CommonUIStateController component = _1.gameObject.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(SBSectHomeUIUtil.IsOnSeason() ? "Normal" : "Grey");
		}
	}

	public ConfigDataSBSectHuanShouCrystalInfo GetConfig()
	{
		return m_crystalIns._0024Fme();
	}
}
