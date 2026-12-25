using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AtlasUITask(string p1) : UITask(typeof(AtlasUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		SwitchScroll,
		SwitchDetailToggle,
		RefreshSelectHero,
		RefreshSelectEnchantment
	}

	private AtlasUIController m_mainCtrl;

	private AtlasFrontUIController m_frontUICtrl;

	private AtlasHeroListUIController m_heroListUICtrl;

	private AtlasHeroDetailUIController m_heroDetailUICtrl;

	private AtlasEnchantmentListUIController m_enchantmentListUICtrl;

	private AtlasEnchantmentDetailUIController m_enchantmentDetailUICtrl;

	private int m_selectHeroId;

	private int m_selectEnchantmentId;

	private EAtlasType m_atlasType;

	private EAtlasDetailToggle m_atlasDetailToggle;

	private CharFiltrateInfo m_heroFiltrateInfo = new CharFiltrateInfo();

	private EnchantmentFiltrateInfo m_enchantmentFiltrateInfo = new EnchantmentFiltrateInfo();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "AtlasMainLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinYanPuPrefab_ABS/LinYanPuBookInfoUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "AtlasFrontLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinYanPuPrefab_ABS/BookFrontGroup.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[6]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AtlasMainLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.UI.AtlasUIController"),
			m_ctrlName = "AtlasUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "AtlasMainLayer",
			m_attachPath = "./DetailGroup/Detail/HeroScrollViewPanel",
			m_ctrlTypeDNName = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.UI.AtlasHeroListUIController"),
			m_ctrlName = "AtlasHeroListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "AtlasMainLayer",
			m_attachPath = "./DetailGroup/Detail/JeweryScrollViewPanel",
			m_ctrlTypeDNName = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.UI.AtlasEnchantmentListUIController"),
			m_ctrlName = "AtlasEnchantmentListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "AtlasFrontLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.UI.AtlasFrontUIController"),
			m_ctrlName = "AtlasFrontUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "AtlasFrontLayer",
			m_attachPath = "./LeftInfoGroup/HeroDetail",
			m_ctrlTypeDNName = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.UI.AtlasHeroDetailUIController"),
			m_ctrlName = "AtlasHeroDetailUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "AtlasFrontLayer",
			m_attachPath = "./LeftInfoGroup/JeweryDetail",
			m_ctrlTypeDNName = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.UI.AtlasEnchantmentDetailUIController"),
			m_ctrlName = "AtlasEnchantmentDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AtlasUITask ShowAtlasUITask(UIIntent p1 = null, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, "AtlasUITask");
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as AtlasUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		bool result = base.OnStart(p1, p2);
		InitDataFromUIIntent(p1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return result;
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.PrevTaskIntent.TargetTaskName == typeof(CampBookUITask).Name && CampBookUITask.Instance != null && CampBookUITask.Instance.State == TaskState.Paused && uIIntentReturnable.PrevTaskIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("GameFunctionType", GameFunctionType.GameFunctionType_Atlas);
			CampBookUITask.Instance.Resume(uIIntentCustom);
		}
		InitDataFromUIIntent(p1);
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		ClearData();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as AtlasUIController;
		m_heroListUICtrl = m_uiCtrlArray[1] as AtlasHeroListUIController;
		m_enchantmentListUICtrl = m_uiCtrlArray[2] as AtlasEnchantmentListUIController;
		m_frontUICtrl = m_uiCtrlArray[3] as AtlasFrontUIController;
		m_heroDetailUICtrl = m_uiCtrlArray[4] as AtlasHeroDetailUIController;
		m_enchantmentDetailUICtrl = m_uiCtrlArray[5] as AtlasEnchantmentDetailUIController;
		RegisterAction();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterAction();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(p1: true);
			UIProcess p = m_frontUICtrl.CreateUIProcess(p1: true);
			uIProcess.AddChild(p);
			PlayUIProcess(uIProcess);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchScroll))
		{
			m_mainCtrl.RefreshAtlasType(m_atlasType);
			if (m_atlasType == EAtlasType.Hero)
			{
				m_heroListUICtrl.RefreshScroll(m_heroFiltrateInfo, m_selectHeroId);
				m_mainCtrl.RefreshKeepNum(m_heroListUICtrl.OwnNum, m_heroListUICtrl.SumNum);
				m_mainCtrl.RefreshFilterButtonState(m_heroFiltrateInfo.HasValue());
			}
			else
			{
				m_enchantmentListUICtrl.RefreshScroll(m_enchantmentFiltrateInfo, m_selectEnchantmentId);
				m_mainCtrl.RefreshKeepNum(m_enchantmentListUICtrl.OwnNum, m_enchantmentListUICtrl.SumNum);
				m_mainCtrl.RefreshFilterButtonState(m_enchantmentFiltrateInfo.HasValue());
			}
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchDetailToggle))
		{
			m_frontUICtrl.RefreshAtlasDetailToggle(m_atlasDetailToggle);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshSelectHero))
		{
			m_heroDetailUICtrl.RefreshHeroDetail(m_selectHeroId);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshSelectEnchantment))
		{
			m_enchantmentDetailUICtrl.RefreshEnchantment(m_selectEnchantmentId, m_atlasDetailToggle);
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (m_atlasType == EAtlasType.None)
		{
			m_atlasType = EAtlasType.Hero;
			m_atlasDetailToggle = EAtlasDetailToggle.None;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchScroll);
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
		}
	}

	private void ClearData()
	{
		m_selectHeroId = 0;
		m_selectEnchantmentId = 0;
		m_heroFiltrateInfo.ClearValue();
		m_enchantmentFiltrateInfo.ClearValue();
		m_atlasType = EAtlasType.None;
		m_atlasDetailToggle = EAtlasDetailToggle.None;
	}

	private void RegisterAction()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_heroButton", OnClickHeroButton);
			m_mainCtrl.SetButtonClickListener("m_enchantmentButton", OnClickEnchantmentButton);
			m_mainCtrl.SetButtonClickListener("m_filterButton", OnClickFilterButton);
			m_mainCtrl.SetButtonClickListener("m_filterSelectedButton", OnClickFilterButton);
			m_mainCtrl.SetButtonClickListener("m_explainButton", (UIControllerBase p1) =>
			{
				FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Atlas);
			});
		}
		if (m_frontUICtrl != null)
		{
			m_frontUICtrl.SetButtonClickListener("m_backButton", OnClickCloseButton);
			m_frontUICtrl.SetButtonClickListener("m_enchantmentDetailToggleButton", OnClickEnchantmentDetailToggleButton);
			m_frontUICtrl.SetButtonClickListener("m_recommandHeroToggleButton", OnClickEnchantmentRecommandToggleButton);
		}
		if (m_heroListUICtrl != null)
		{
			m_heroListUICtrl.EventOnSelectItem += OnSelectHeroItem;
		}
		if (m_enchantmentListUICtrl != null)
		{
			m_enchantmentListUICtrl.EventOnSelectItem += OnSelectEnchantmentItem;
		}
		if (m_heroDetailUICtrl != null)
		{
			m_heroDetailUICtrl.SetButtonClickListener("m_strategyButton", OnClickHeroStrategyButton);
			m_heroDetailUICtrl.SetButtonClickListener("m_magnifierButton", OnClickHeroPreviewButton);
			m_heroDetailUICtrl.SetButtonClickListener("m_shenBinButton", OnClickHeroShenBinButton);
		}
		_ = (bool)m_enchantmentDetailUICtrl;
	}

	private void UnRegisterAction()
	{
		_ = m_mainCtrl != null;
		if (m_heroListUICtrl != null)
		{
			m_heroListUICtrl.EventOnSelectItem -= OnSelectHeroItem;
		}
		if (m_enchantmentListUICtrl != null)
		{
			m_enchantmentListUICtrl.EventOnSelectItem -= OnSelectEnchantmentItem;
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return GetPipeLineCtx().IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void OnClickCloseButton(UIControllerBase p1)
	{
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(p1: false);
		UIProcess p2 = m_frontUICtrl.CreateUIProcess(p1: false);
		uIProcess.AddChild(p2);
		PlayUIProcess(uIProcess, p2: true, (UIProcess uIProcess2, bool flag) =>
		{
			ClearData();
			Pause();
			if (CampBookUITask.Instance != null)
			{
				CampBookUITask.Instance.Pause();
			}
			ReturnPrevUITask();
		});
	}

	private void OnClickHeroButton(UIControllerBase p1)
	{
		if (m_atlasType != EAtlasType.Hero)
		{
			m_atlasType = EAtlasType.Hero;
			m_atlasDetailToggle = EAtlasDetailToggle.None;
			m_selectHeroId = 0;
			m_selectEnchantmentId = 0;
			m_heroFiltrateInfo.ClearValue();
			m_enchantmentFiltrateInfo.ClearValue();
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchScroll);
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
			StartUpdatePipeLine();
		}
	}

	private void OnClickEnchantmentButton(UIControllerBase p1)
	{
		if (m_atlasType != EAtlasType.Enchantment && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_AtlasEquip))
		{
			m_atlasType = EAtlasType.Enchantment;
			m_atlasDetailToggle = EAtlasDetailToggle.None;
			m_selectHeroId = 0;
			m_selectEnchantmentId = 0;
			m_heroFiltrateInfo.ClearValue();
			m_enchantmentFiltrateInfo.ClearValue();
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchScroll);
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
			StartUpdatePipeLine();
		}
	}

	private void OnClickEnchantmentDetailToggleButton(UIControllerBase p1)
	{
		if (m_atlasDetailToggle != EAtlasDetailToggle.EnchantmentDetail && m_atlasType == EAtlasType.Enchantment)
		{
			m_atlasDetailToggle = EAtlasDetailToggle.EnchantmentDetail;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshSelectEnchantment);
			StartUpdatePipeLine();
		}
	}

	private void OnClickEnchantmentRecommandToggleButton(UIControllerBase p1)
	{
		if (m_atlasDetailToggle != EAtlasDetailToggle.EnchantmentRecommandHero && m_atlasType == EAtlasType.Enchantment)
		{
			m_atlasDetailToggle = EAtlasDetailToggle.EnchantmentRecommandHero;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshSelectEnchantment);
			StartUpdatePipeLine();
		}
	}

	private void OnClickFilterButton(UIControllerBase p1)
	{
		if (m_atlasType == EAtlasType.Hero)
		{
			List<Type> p2 = new List<Type>
			{
				typeof(Rarity),
				typeof(ActorSign),
				typeof(CareerType),
				typeof(OwnStateCharFiltrateType),
				typeof(BattleAssistCharFiltrateType)
			};
			CharacterFiltrateUITask.StartUITask(m_currIntent, m_heroFiltrateInfo, p2, () =>
			{
				m_atlasDetailToggle = EAtlasDetailToggle.None;
				m_selectHeroId = 0;
				m_selectEnchantmentId = 0;
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchScroll);
				StartUpdatePipeLine();
			});
		}
		else if (m_atlasType == EAtlasType.Enchantment)
		{
			List<Type> p3 = new List<Type>
			{
				typeof(CharacterEquipType),
				typeof(CareerType),
				typeof(TrinketType),
				typeof(OwnStateEnchantmentFiltrateType),
				typeof(SuitStateEnchantmentFiltrateType)
			};
			EnchantmentFiltrateUITask.StartUITask(m_currIntent, m_enchantmentFiltrateInfo, p3, () =>
			{
				m_atlasDetailToggle = EAtlasDetailToggle.None;
				m_selectHeroId = 0;
				m_selectEnchantmentId = 0;
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchScroll);
				StartUpdatePipeLine();
			});
		}
	}

	private void OnSelectHeroItem(int p1)
	{
		if (m_atlasType == EAtlasType.Hero)
		{
			m_selectHeroId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshSelectHero);
			if (m_atlasDetailToggle != EAtlasDetailToggle.HeroDetail)
			{
				m_atlasDetailToggle = EAtlasDetailToggle.HeroDetail;
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
			}
			StartUpdatePipeLine();
		}
	}

	private void OnSelectEnchantmentItem(int p1)
	{
		if (m_atlasType == EAtlasType.Enchantment)
		{
			m_selectEnchantmentId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshSelectEnchantment);
			if (m_atlasDetailToggle != EAtlasDetailToggle.EnchantmentDetail && m_atlasDetailToggle != EAtlasDetailToggle.EnchantmentRecommandHero)
			{
				m_atlasDetailToggle = EAtlasDetailToggle.EnchantmentDetail;
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchDetailToggle);
			}
			StartUpdatePipeLine();
		}
	}

	private void OnClickHeroStrategyButton(UIControllerBase p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_heroListUICtrl.SelectID);
		if (configDataCharacterInfo != null)
		{
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam("userInfo");
			windowJumpIntent.PushParam(configDataCharacterInfo.GetCharacterShowInfo().NamePingYing);
			windowJumpIntent.PushParam("hero");
			WindowJump.JumpTo(WindowJump.JumpType.WebAction, windowJumpIntent);
		}
	}

	private void OnClickHeroShenBinButton(UIControllerBase p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_heroListUICtrl.SelectID);
		if (configDataCharacterInfo != null)
		{
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam("userInfo");
			windowJumpIntent.PushParam(new List<string> { "hero", "subpage" });
			windowJumpIntent.PushParam(new List<string>
			{
				configDataCharacterInfo.GetCharacterShowInfo().NamePingYing,
				"wepon"
			});
			WindowJump.JumpTo(WindowJump.JumpType.WebActionCustom, windowJumpIntent);
		}
	}

	private void OnClickHeroPreviewButton(UIControllerBase p1)
	{
		int curHeroId = m_heroListUICtrl.SelectID;
		if (curHeroId == 0)
		{
			return;
		}
		List<int> heroIds = m_heroListUICtrl.ShowHeroIDList;
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CharacterListUITask.StartTask(m_currIntent, heroIds, curHeroId, () =>
			{
				if (CampBookUITask.Instance != null)
				{
					CampBookUITask.Instance.Pause();
				}
				Pause();
				UIUtility.UITaskLoadAllResCompleted(typeof(CharacterListUITask));
			});
		});
	}
}
