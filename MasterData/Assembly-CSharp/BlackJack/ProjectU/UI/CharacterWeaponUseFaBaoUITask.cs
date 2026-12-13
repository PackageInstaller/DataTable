using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class CharacterWeaponUseFaBaoUITask : UITask
{
	private const string s_keyCharId = "CharId";

	private int m_charId;

	private CharacterDetailDataType m_charDataType;

	private StaticActor m_sActor;

	private CharacterWeaponUseFaBaoUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterWeaponFaBaoUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/EnchantmentMagicPrefab.Prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterWeaponFaBaoUI",
			m_attachPath = "./",
			m_ctrlName = "CharacterWeaponUseFaBaoUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterWeaponUseFaBaoUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterWeaponUseFaBaoUITask StartTask(UIIntent _1, int _1, Action _1 = null, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterWeaponUseFaBaoUITask).Name);
		uIIntentReturnable.SetParam("CharId", _1);
		uIIntentReturnable.SetParam("equipType", _1);
		uIIntentReturnable.SetParam("charType", _1);
		CharacterWeaponUseFaBaoUITask characterWeaponUseFaBaoUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as CharacterWeaponUseFaBaoUITask;
		if (characterWeaponUseFaBaoUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(CharacterWeaponUseFaBaoUITask).Name);
		}
		return characterWeaponUseFaBaoUITask;
	}

	public CharacterWeaponUseFaBaoUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_charId = uIIntentCustom.GetStructParam<int>("CharId");
			m_charDataType = uIIntentCustom.GetStructParam<CharacterDetailDataType>("charType");
			EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (uIIntentCustom.TryGetParam("equipType", out var _2))
			{
				equipSeparatorType = (EquipSeparatorType)_2;
			}
			if (equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorType);
			}
			m_sActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_charId) as StaticActor;
		}
		else
		{
			m_charId = 0;
			m_sActor = null;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterWeaponUseFaBaoUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
		_ = (bool)m_mainCtrl;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			m_mainCtrl.RefreshView(m_sActor, _1: true, m_charDataType);
		}
		else
		{
			m_mainCtrl.RefreshView(m_sActor, _1: false, m_charDataType);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		m_mainCtrl.CloseFaBaoTip();
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void UpdateData()
	{
	}
}
