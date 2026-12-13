using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class YunShanHeroInfoUITask : UITask
{
	public enum UITab
	{
		BasicInfo,
		HuJia
	}

	private const string s_keyEntryId = "EntryID";

	private const string s_keyCharId = "CharId";

	private const string s_keySelectTab = "UITab";

	private const string s_keyCloseAction = "CloseAction";

	private UITab m_initUITab;

	private int m_entryId;

	private int m_initCharId;

	private Action m_closeAction;

	private YunShanHeroInfoUIController m_mainCtrl;

	private CharacterSelectSkillUIController m_characterSelectSkillUICtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "YunShanHeroInfoUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XuanYuanJianEscortPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "YunShanCharacterSkillSelect",
			m_layerResPath = ConstDefine.m_selectSkillResPath
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShanHeroInfoUI",
			m_attachPath = "./",
			m_ctrlName = "YunShanHeroInfoUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YunShanHeroInfoUIController")
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterSelectSkillUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSelectSkillUIController"),
			m_attachLayerName = "YunShanCharacterSkillSelect"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static YunShanHeroInfoUITask StartTask(UIIntent _1, int _1, int _1 = 0, UITab _1 = UITab.BasicInfo, Action _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(YunShanHeroInfoUITask).Name);
		uIIntentReturnable.SetParam("EntryID", _1);
		uIIntentReturnable.SetParam("UITab", _1);
		uIIntentReturnable.SetParam("CharId", _1);
		uIIntentReturnable.SetParam("CloseAction", _1);
		YunShanHeroInfoUITask yunShanHeroInfoUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as YunShanHeroInfoUITask;
		if (yunShanHeroInfoUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(YunShanHeroInfoUITask).Name);
		}
		return yunShanHeroInfoUITask;
	}

	public YunShanHeroInfoUITask(string _1)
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
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryID");
			m_initUITab = uIIntentCustom.GetStructParam<UITab>("UITab");
			m_initCharId = uIIntentCustom.GetStructParam<int>("CharId");
			m_closeAction = uIIntentCustom.GetClassParam<Action>("CloseAction");
		}
		else
		{
			m_entryId = 0;
			m_initUITab = UITab.BasicInfo;
			m_initCharId = 0;
			m_closeAction = null;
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
		m_playerContext.GamePlayer._0024wkd(OnYunShanEventFinish);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024Wkd(OnYunShanEventFinish);
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as YunShanHeroInfoUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
			m_mainCtrl.EventOnSkillChangeClick += OnEventOpenCharChangeSkill;
		}
		m_characterSelectSkillUICtrl = m_uiCtrlArray[1] as CharacterSelectSkillUIController;
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose += OnEventCloseCharacterSelectSkill;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect += OnEventCharacterSkillSelect;
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnSkillChangeClick -= OnEventOpenCharChangeSkill;
		}
		if ((bool)m_characterSelectSkillUICtrl)
		{
			m_characterSelectSkillUICtrl.EventOnClose -= OnEventCloseCharacterSelectSkill;
			m_characterSelectSkillUICtrl.EventOnHeroSkillsSelect -= OnEventCharacterSkillSelect;
		}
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
			m_mainCtrl.RefreshView(m_entryId, m_initCharId, m_initUITab);
		}
		else
		{
			m_mainCtrl.RefreshView(m_entryId, m_mainCtrl.currCharId, m_mainCtrl.currUITab);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			m_mainCtrl.Dispose();
			Pause();
			ReturnPrevUITask();
			if (m_closeAction != null)
			{
				Action closeAction = m_closeAction;
				m_closeAction = null;
				closeAction();
			}
		});
	}

	private void OnEventOpenCharChangeSkill(IStaticActor _1)
	{
		if (_1 is StaticActor staticActor)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(staticActor, _1: true), CharacterSelectChgType.YunShan);
		}
	}

	private void OnEventCloseCharacterSelectSkill()
	{
		SceneManager.Instance.PopLayer(m_layerArray[1]);
	}

	private void OnEventCharacterSkillSelect(int _1, int _1, bool _1, bool _1, string _1)
	{
		m_mainCtrl.RefreshRight();
		StaticActor staticActor = null;
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SZD(m_entryId))
		{
			if (item != null && item._0024QeC() == _1)
			{
				staticActor = item as StaticActor;
				break;
			}
		}
		if (staticActor != null)
		{
			m_characterSelectSkillUICtrl.UpdateCharacterView(new CharacterShowInfo(staticActor, _1: true), CharacterSelectChgType.YunShan);
		}
	}

	private void OnYunShanEventFinish(int _1, int _1)
	{
		if (_1 == m_entryId)
		{
			CheckGuardUnlock(_1, _1);
		}
	}

	private void UpdateData()
	{
	}

	private void CheckGuardUnlock(int _1, int _1)
	{
		ConfigDataYunShanEntryInfo configDataYunShanEntryInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEntryInfo(_1);
		if (configDataYunShanEntryInfo != null && configDataYunShanEntryInfo.UnlockGuardEventId == _1)
		{
			UpdateView();
		}
	}
}
