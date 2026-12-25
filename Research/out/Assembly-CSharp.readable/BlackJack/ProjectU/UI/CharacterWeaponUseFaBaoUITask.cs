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

	public static CharacterWeaponUseFaBaoUITask StartTask(UIIntent p1, int p2, Action p3 = null, EquipSeparatorType p4 = EquipSeparatorType.EquipSeparatorType_Unknow, CharacterDetailDataType p5 = CharacterDetailDataType.Normal)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CharacterWeaponUseFaBaoUITask).Name);
		uIIntentReturnable.SetParam("CharId", p2);
		uIIntentReturnable.SetParam("equipType", p4);
		uIIntentReturnable.SetParam("charType", p5);
		CharacterWeaponUseFaBaoUITask characterWeaponUseFaBaoUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as CharacterWeaponUseFaBaoUITask;
		if (characterWeaponUseFaBaoUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(CharacterWeaponUseFaBaoUITask).Name);
		}
		return characterWeaponUseFaBaoUITask;
	}

	public CharacterWeaponUseFaBaoUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_charId = uIIntentCustom.GetStructParam<int>("CharId");
			m_charDataType = uIIntentCustom.GetStructParam<CharacterDetailDataType>("charType");
			EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (uIIntentCustom.TryGetParam("equipType", out var p2))
			{
				equipSeparatorType = (EquipSeparatorType)p2;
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			m_mainCtrl.RefreshView(m_sActor, p2: true, m_charDataType);
		}
		else
		{
			m_mainCtrl.RefreshView(m_sActor, p2: false, m_charDataType);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		m_mainCtrl.CloseFaBaoTip();
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void UpdateData()
	{
	}
}
