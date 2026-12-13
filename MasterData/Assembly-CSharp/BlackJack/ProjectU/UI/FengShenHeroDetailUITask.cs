using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenHeroDetailUITask(string _1) : UITask(_1)
{
	private FengShenHeroDetailUIController m_mainCtrl;

	private CharacterSelectSkillUIController m_skillCtrl;

	private List<CharacterShowInfo> m_teamCharacters = new List<CharacterShowInfo>(8);

	private CharacterShowInfo m_previewInfo;

	private int m_mode;

	public const int MODE_PREVIEW = 0;

	public const int MODE_TEAM = 1;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenHeroDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenHeroListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenHeroDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenHeroDetailUIController"),
			m_ctrlName = "FengShenHeroDetailUIController"
		}
	};

	private CharacterSelectSkillUIController skillCtrl
	{
		get
		{
			if (null == m_skillCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SkillChangeUIPrefab.prefab"), MainLayer.transform);
				m_skillCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSelectSkillUIController>(gameObject);
				m_skillCtrl.EventOnClose += OnEventCloseCharacterSelectSkill;
				m_skillCtrl.EventOnHeroSkillsSelect += OnEventCharacterSkillSelect;
			}
			return m_skillCtrl;
		}
	}

	private CharacterShowInfo ShowInfo => m_mainCtrl.ShowInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, IStaticActor _1, Action<bool> _1 = null)
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FengShenHeroDetailUITask).Name);
			uIIntentReturnable.SetParam("sactor", _1);
			uIIntentReturnable.SetParam("mode", 0);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
		}
	}

	public static void StartUITaskForTeam(UIIntent _1, Action<bool> _1 = null)
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FengShenHeroDetailUITask).Name);
			uIIntentReturnable.SetParam("mode", 1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FengShenHeroDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.m_detailCtrl.EventOnAddExp += OnAddExpClick;
			m_mainCtrl.m_detailCtrl.EventOnSelectSkill += OnChangeSkillBtnClick;
			m_mainCtrl.m_detailCtrl.EventOnJobButtonClick += OnJobClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		if (m_mode == 0)
		{
			m_mainCtrl.UpdatePanel(m_previewInfo);
		}
		else
		{
			m_mainCtrl.UpdatePanel(m_teamCharacters, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if ((m_currIntent as UIIntentReturnable).PrevTaskIntent != null)
		{
			ReturnPrevUITask();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (!(_1 is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		m_mode = uIIntentCustom.GetStructParam<int>("mode");
		if (m_mode == 0)
		{
			IStaticActor classParam = uIIntentCustom.GetClassParam<IStaticActor>("sactor");
			m_previewInfo = new CharacterShowInfo(classParam as StaticActor, _1: true);
			return;
		}
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024zND();
		m_teamCharacters.Clear();
		foreach (IStaticActor item in enumerable)
		{
			m_teamCharacters.Add(new CharacterShowInfo(item as StaticActor, _1: true));
		}
		m_teamCharacters.Sort((CharacterShowInfo characterShowInfo, CharacterShowInfo characterShowInfo2) =>
		{
			FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
			int num = roundInfo?.ChiefId ?? 0;
			int num2 = roundInfo?.AssistId ?? 0;
			int num3 = ((characterShowInfo.m_confInfo.ID == num) ? 1 : 0);
			int num4 = ((characterShowInfo2.m_confInfo.ID == num) ? 1 : 0);
			int num5 = ((characterShowInfo.m_confInfo.ID == num2) ? 1 : 0);
			int num6 = ((characterShowInfo2.m_confInfo.ID == num2) ? 1 : 0);
			if (num3 != num4)
			{
				return num4 - num3;
			}
			return (num5 != num6) ? (num6 - num5) : (characterShowInfo.m_confInfo.ID - characterShowInfo2.m_confInfo.ID);
		});
	}

	private void OnAddExpClick()
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		FengShenLearnSkillUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnChangeSkillBtnClick()
	{
		if (FengShenGameUtil.CanOpen())
		{
			skillCtrl.UpdateCharacterView(ShowInfo, (m_mode == 1) ? CharacterSelectChgType.FengShen : CharacterSelectChgType.FengShenPreview);
		}
	}

	private void OnJobClick(CareerType _1, GameObject _1)
	{
		CareerDescUITask.StartUITask(_1, new Vector2(0.3f, 1.1f), _1, null);
	}

	private void OnEventCloseCharacterSelectSkill()
	{
		m_skillCtrl.SetActiveSafely(_1: false);
	}

	private void OnEventCharacterSkillSelect(int _1, int _1, bool _1, bool _1, string _1)
	{
		if (m_mode != 0)
		{
			m_mainCtrl.UpdateDetail(ShowInfo);
			OnChangeSkillBtnClick();
		}
	}
}
