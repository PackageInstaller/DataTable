using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectHeroDetailUITask(string p1) : UITask(typeof(SBSectHeroDetailUITask).Name)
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

	public static void StartUITask(int p1, UIIntent p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(SBSectHeroDetailUITask).Name);
		uIIntentReturnable.SetParam("HeroId", p1);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.RefreshView(m_heroId, p2: false, CharacterDetailDataType.SBSect);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable)
		{
			m_heroId = uIIntentReturnable.GetStructParam<int>("HeroId");
		}
	}

	private void OnHeroDetailsCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnEventHeroDetailsChangeSkill(int p1, bool p2)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ChangeSkillInUI) && p1 != 0 && m_playerContext.GamePlayer._0024GEe(p1) is StaticActor p3)
		{
			SceneManager.Instance.PushLayer(m_characterSelectSkillUILayer);
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p3, p2: true), CharacterSelectChgType.SBSect);
		}
	}

	private void OnEventCloseCharacterSelectSkill()
	{
		SceneManager.Instance.PopLayer(m_characterSelectSkillUILayer);
		StartUpdatePipeLine();
	}

	private void OnEventCharacterSkillSelect(int p1, int p2, bool p3, bool p4, string p5)
	{
		if (CustomizedCharacterUIUtility.GetStaticActor(CharacterDetailDataType.SBSect, p1) is StaticActor p6)
		{
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p6, p2: true), CharacterSelectChgType.SBSect);
		}
	}

	private void OnEventHeroDetailsChangeWeapon(int p1, bool p2)
	{
		if (p1 != 0 && CustomizedCharacterUIUtility.GetStaticActor(CharacterDetailDataType.SBSect, p1) is StaticActor staticActor)
		{
			Pause();
			SoulInsertUITask.StartTask(staticActor._0024JNd(), 0, m_currIntent, p4: false, CharacterDetailDataType.SBSect);
		}
	}

	private void OnEventHeroDetailsChangeEquipment(int p1, bool p2)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment) && p1 != 0)
		{
			CharacterEquipInfo characterEquipInfo = ((CustomizedCharacterUIUtility.GetStaticActor(CharacterDetailDataType.SBSect, p1) is StaticActor staticActor) ? staticActor._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass) : null);
			if (characterEquipInfo != null)
			{
				Pause();
				CharacterEquipForgeUITask.StartTask(p1, characterEquipInfo, m_currIntent, CharacterEquipForgeUITask.ForgePanelMode.Enchante, p5: false, CharacterDetailDataType.SBSect);
			}
		}
	}
}
