using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameHeroUITask(string p1) : UITask(typeof(FlopGameHeroUITask).Name)
{
	private FlopGameHeroUIController m_mainCtrl;

	private List<CharacterShowInfo> m_unlockedList = new List<CharacterShowInfo>();

	private CharacterSelectSkillUIController m_characterSelectSkillUICtrl;

	private int m_clickCharId;

	private const string ParamCharacterCharId = "CharacterCharID";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameHeroUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsDetailUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FlopSkillSelect",
			m_layerResPath = ConstDefine.m_selectSkillResPath
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameHeroUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameHeroUIController"),
			m_ctrlName = "FlopGameHeroUIController"
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "FlopSkillSelect"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameHeroUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FlopGameHeroUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as FlopGameHeroUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameHeroUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.m_detailCtrl.EventOnSkillChangeClick = OnEventHeroDetailsChangeSkill;
			m_mainCtrl.m_detailCtrl.EventOnWeaponChangeClick = OnEventHeroDetailsChangeWeapon;
			m_mainCtrl.m_detailCtrl.EventOnEquipmentChangeClick = OnEventHeroDetailsChangeEquipment;
		}
		m_characterSelectSkillUICtrl = m_uiCtrlArray[1] as CharacterSelectSkillUIController;
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose += OnEventCloseCharacterSelectSkill;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect += OnEventCharacterSkillSelect;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		InitHeroListInfo();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_unlockedList, m_clickCharId);
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateCloseProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.CleanCache();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEventHeroDetailsChangeSkill(StaticActor p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ChangeSkillInUI) && p1 != null)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p1, p2: true));
		}
	}

	private void OnEventCloseCharacterSelectSkill()
	{
		SceneManager.Instance.PopLayer(m_layerArray[1]);
	}

	private void OnEventCharacterSkillSelect(int p1, int p2, bool p3, bool p4, string p5)
	{
		m_mainCtrl.m_detailCtrl.RefreshView();
		if (m_playerContext.GamePlayer._0024snD(p1) is StaticActor p6)
		{
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(p6, p2: true));
		}
	}

	private void OnEventHeroDetailsChangeWeapon(StaticActor p1)
	{
		if (p1 != null)
		{
			SaveIntent();
			Pause();
			SoulInsertUITask.StartTask(p1._0024JNd(), 0, m_currIntent, p4: false);
		}
	}

	private void OnEventHeroDetailsChangeEquipment(StaticActor p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment))
		{
			CharacterEquipInfo characterEquipInfo = p1._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass);
			if (characterEquipInfo != null)
			{
				SaveIntent();
				Pause();
				CharacterEquipForgeUITask.StartTask(p1._0024IJC(), characterEquipInfo, m_currIntent, CharacterEquipForgeUITask.ForgePanelMode.Enchante, p5: false);
			}
		}
	}

	private void SaveIntent()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("CharacterCharID", m_mainCtrl.GetCurHeroId());
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_clickCharId = uIIntentCustom.GetStructParam<int>("ParamCharacterCharId");
		}
	}

	private void InitHeroListInfo()
	{
		m_unlockedList.Clear();
		foreach (IStaticActor item2 in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024SnD())
		{
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item2._0024IJC()) != null)
			{
				CharacterShowInfo item = new CharacterShowInfo(item2 as StaticActor);
				m_unlockedList.Add(item);
				CharacterUtil.HeroSort(m_unlockedList, (CharacterSortType)LocalUserConfig.Instance.Data.m_characterSortType);
			}
		}
	}
}
