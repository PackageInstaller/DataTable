using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectHeroDetailUITask(string _1) : UITask(typeof(SBSectHeroDetailUITask).Name)
{
	private const string ParamKeyHeroId = "HeroId";

	private int m_heroId;

	private PeakArenaHeroDetailsUIController m_mainCtrl;

	private CharacterSelectSkillUIController m_characterSelectSkillUICtrl;

	private SceneLayerBase m_characterSelectSkillUILayer;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "SBSectHeroDetailUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastHeroEquipPresetUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SBSectCharacterSkillSelectUI",
			m_layerResPath = ConstDefine.m_selectSkillResPath
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectHeroDetailUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaHeroDetailsUIController"),
			m_ctrlName = "PeakArenaHeroDetailsUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectCharacterSkillSelectUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_ctrlName = "CharacterSelectSkillUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectHeroDetailUITask).Name);
		uIIntentReturnable.SetParam("HeroId", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaHeroDetailsUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnHeroDetailsCloseBtnClick);
			m_mainCtrl.EventOnSkillChangeClick = OnEventHeroDetailsChangeSkill;
			m_mainCtrl.EventOnWeaponChangeClick = OnEventHeroDetailsChangeWeapon;
			m_mainCtrl.EventOnEquipmentChangeClick = OnEventHeroDetailsChangeEquipment;
		}
		m_characterSelectSkillUILayer = m_layerArray[1];
		m_characterSelectSkillUICtrl = m_uiCtrlArray[1] as CharacterSelectSkillUIController;
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose += OnEventCloseCharacterSelectSkill;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect += OnEventCharacterSkillSelect;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
		}
		m_mainCtrl.RefreshView(m_heroId, _1: false, CharacterDetailDataType.SBSect);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			m_heroId = uIIntentReturnable.GetStructParam<int>("HeroId");
		}
	}

	private void OnHeroDetailsCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnEventHeroDetailsChangeSkill(int _1, bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ChangeSkillInUI) && _1 != 0 && m_playerContext.GamePlayer._0024yde(_1) is StaticActor staticActor)
		{
			SceneManager.Instance.PushLayer(m_characterSelectSkillUILayer);
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(staticActor, _1: true), CharacterSelectChgType.SBSect);
		}
	}

	private void OnEventCloseCharacterSelectSkill()
	{
		SceneManager.Instance.PopLayer(m_characterSelectSkillUILayer);
		StartUpdatePipeLine();
	}

	private void OnEventCharacterSkillSelect(int _1, int _1, bool _1, bool _1, string _1)
	{
		if (CustomizedCharacterUIUtility.GetStaticActor(CharacterDetailDataType.SBSect, _1) is StaticActor staticActor)
		{
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(staticActor, _1: true), CharacterSelectChgType.SBSect);
		}
	}

	private void OnEventHeroDetailsChangeWeapon(int _1, bool _1)
	{
		if (_1 != 0 && CustomizedCharacterUIUtility.GetStaticActor(CharacterDetailDataType.SBSect, _1) is StaticActor staticActor)
		{
			Pause();
			SoulInsertUITask.StartTask(staticActor._0024HMd(), 0, m_currIntent, _1: false, CharacterDetailDataType.SBSect);
		}
	}

	private void OnEventHeroDetailsChangeEquipment(int _1, bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment) && _1 != 0)
		{
			CharacterEquipInfo characterEquipInfo = ((CustomizedCharacterUIUtility.GetStaticActor(CharacterDetailDataType.SBSect, _1) is StaticActor staticActor) ? staticActor._0024DLd(CharacterEquipType.CharacterEquipType_Cuirass) : null);
			if (characterEquipInfo != null)
			{
				Pause();
				CharacterEquipForgeUITask.StartTask(_1, characterEquipInfo, m_currIntent, CharacterEquipForgeUITask.ForgePanelMode.Enchante, _1: false, CharacterDetailDataType.SBSect);
			}
		}
	}
}
