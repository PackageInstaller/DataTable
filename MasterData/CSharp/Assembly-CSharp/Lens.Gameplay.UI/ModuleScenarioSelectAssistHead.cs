using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Scenario;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleScenarioSelectAssistHead : UIModule
{
	protected const string CG_HEAD = "cg_head";

	protected const string GO_LOCK = "go_lock";

	protected const string GO_LEADER = "go_leader";

	protected const string GO_IN_TEAM = "go_inTeam";

	protected const string BTN_HEAD = "btn_head";

	protected const string GO_LEADER2 = "go_leader2";

	protected const string CG_HEAD_MAIN = "cg_headMain";

	protected const string MODULE_PROGRESS = "module_progress";

	protected const string GO_PREGRESS = "go_pregress";

	protected const string BTN_GAMEPAD = "btn_gamepad";

	protected const string GO_PET_SHINING = "go_pet_shining";

	protected CanvasGroupBinderWrapFloat m_cgHead;

	protected GameObjectBinderWrapBool m_goLock;

	protected GameObjectBinderWrapBool m_goLeader;

	protected GameObjectBinderWrapBool m_goInTeam;

	protected LButtonBinderWrap<UnityAction> m_btnHead;

	protected GameObjectBinderWrapBool m_goLeader2;

	protected CanvasGroupBinderWrapFloat m_cgHeadMain;

	protected UIBindingBinderWrap<ModuleBondBar> m_moduleProgress;

	protected GameObjectBinderWrapBool m_goPregress;

	protected LButtonBinderWrap<UnityAction> m_btnGamepad;

	protected GameObjectBinderWrapBool m_goPetShining;

	protected const string IMG_HEAD_MAIN = "img_headMain";

	protected const string IMG_HEAD = "img_head";

	protected const string M_POS = "m_pos";

	protected RectTransform m_imgHeadMain;

	protected RectTransform m_imgHead;

	protected RectTransform m_mPos;

	private int m_assistId;

	private Action<int> m_onClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgHeadMain = bind.GetComponent<RectTransform>("img_headMain");
		m_imgHead = bind.GetComponent<RectTransform>("img_head");
		m_mPos = bind.GetComponent<RectTransform>("m_pos");
		m_cgHead = new CanvasGroupBinderWrapFloat("cg_head", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goLeader = new GameObjectBinderWrapBool("go_leader", bind);
		m_goInTeam = new GameObjectBinderWrapBool("go_inTeam", bind);
		m_btnHead = new LButtonBinderWrap<UnityAction>("btn_head", bind);
		m_goLeader2 = new GameObjectBinderWrapBool("go_leader2", bind);
		m_cgHeadMain = new CanvasGroupBinderWrapFloat("cg_headMain", bind);
		if (bind.Get<LButton>("btn_gamepad") != null)
		{
			m_btnGamepad = new LButtonBinderWrap<UnityAction>("btn_gamepad", bind);
		}
		if (bind.Get<UIBinding>("module_progress") != null)
		{
			m_moduleProgress = new UIBindingBinderWrap<ModuleBondBar>("module_progress", bind, this);
		}
		if (bind.Get<GameObject>("go_pregress") != null)
		{
			m_goPregress = new GameObjectBinderWrapBool("go_pregress", bind);
		}
		m_goPetShining = new GameObjectBinderWrapBool("go_pet_shining", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleProgress.Dispose();
	}

	public override void Created()
	{
		m_btnHead.Add = OnClickHead;
		if (m_btnGamepad.bindData.obj != null)
		{
			m_btnGamepad.Add = OnClickGamepad;
		}
	}

	public override void Destroy()
	{
		m_btnHead.Remove = OnClickHead;
		if (m_btnGamepad.bindData.obj != null)
		{
			m_btnGamepad.Remove = OnClickGamepad;
		}
		base.Destroy();
	}

	public void RefreshIcon(int assisId, ModuleScenarioSelectAssistCell.AssistCellState state, Action<int> action = null)
	{
		RefreshIcon(assisId, state, showBondProgress: false, action);
	}

	public void RefreshIcon(int assisId, ModuleScenarioSelectAssistCell.AssistCellState state, bool showBondProgress, Action<int> action = null)
	{
		m_assistId = assisId;
		RefreshAssistIcon(assisId);
		SetLock(state == ModuleScenarioSelectAssistCell.AssistCellState.Locked);
		SetInLeader(!showBondProgress && (state == ModuleScenarioSelectAssistCell.AssistCellState.Quit || state == ModuleScenarioSelectAssistCell.AssistCellState.Default));
		SetInTeam(isShow: false);
		SetBondProgress(assisId, showBondProgress);
		m_onClick = action;
	}

	public void RefreshSelect(int assisId, ModuleScenarioSelectAssistCell.AssistCellState state, Action<int> action = null)
	{
		m_assistId = assisId;
		int level = 0;
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assisId, out var value))
		{
			level = value.level;
		}
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assisId, level);
		if (data != null)
		{
			if (data.assistoriginid != 0)
			{
				if (data.assistoriginid == 1)
				{
					m_cgHeadMain.Value = 1f;
					m_cgHead.Value = 0f;
					AzurWorld.scenarioManager.SetHeroIcon(m_imgHeadMain.GetComponent<LPhotoImage>(), data.assistoriginid);
				}
				else
				{
					m_cgHeadMain.Value = 0f;
					m_cgHead.Value = 1f;
					AzurWorld.scenarioManager.SetHeroIcon(m_imgHead.GetComponent<LPhotoImage>(), data.assistoriginid);
				}
			}
			else if (data.icon != null && data.icon.Length != 0)
			{
				m_cgHeadMain.Value = 0f;
				m_cgHead.Value = 1f;
				m_imgHead.GetComponent<LPhotoImage>()?.LoadSprite(data.icon[0]);
			}
		}
		SetLock(state == ModuleScenarioSelectAssistCell.AssistCellState.Locked);
		SetInLeader(state == ModuleScenarioSelectAssistCell.AssistCellState.Quit);
		SetInTeam(state == ModuleScenarioSelectAssistCell.AssistCellState.Default);
		SetBondProgress(assisId, isShow: false);
		m_onClick = action;
	}

	public int GetAssistId()
	{
		return m_assistId;
	}

	public Vector3 GetBuffPos()
	{
		return m_mPos?.position ?? Vector3.one;
	}

	private void OnClickHead()
	{
		m_onClick?.Invoke(m_assistId);
	}

	private void RefreshAssistIcon(int assistId)
	{
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistId);
		int level = 0;
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistId, out var value))
		{
			level = value.level;
		}
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistId, level);
		if (!(data2 == null))
		{
			if (data != null && data.assisttype == 2)
			{
				SetNormalHeadVisible();
				RefreshKiboIcon(data2);
			}
			else
			{
				RefreshHeroOrNpcIcon(data2);
			}
		}
	}

	private void RefreshHeroOrNpcIcon(TDGameEventsCulAssistlevel config)
	{
		m_goPetShining.Value = false;
		if (config.assistoriginid != 0)
		{
			if (config.assistoriginid == 1)
			{
				m_cgHeadMain.Value = 1f;
				m_cgHead.Value = 0f;
				AzurWorld.scenarioManager.SetHeroIcon(m_imgHeadMain.GetComponent<LPhotoImage>(), config.assistoriginid);
			}
			else
			{
				SetNormalHeadVisible();
				AzurWorld.scenarioManager.SetHeroIcon(m_imgHead.GetComponent<LPhotoImage>(), config.assistoriginid);
			}
		}
		else if (config.icon != null && config.icon.Length != 0)
		{
			SetNormalHeadVisible();
			m_imgHead.GetComponent<LPhotoImage>()?.LoadSprite(config.icon[0]);
		}
	}

	private void RefreshKiboIcon(TDGameEventsCulAssistlevel config)
	{
		m_goPetShining.Value = config.isflash;
		if (config.assistoriginid > 0)
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(config.assistoriginid);
			if (data != null && data.petIcon != null && data.petIcon.Length != 0)
			{
				m_cgHeadMain.Value = 1f;
				m_cgHead.Value = 0f;
				m_imgHeadMain.GetComponent<LPhotoImage>()?.UnLoadPhoto();
				m_imgHeadMain.GetComponent<LImage>()?.LoadSprite(data.petIcon[0]);
				return;
			}
		}
		if (config.icon != null && config.icon.Length != 0)
		{
			m_imgHead.GetComponent<LPhotoImage>()?.UnLoadPhoto();
			m_imgHead.GetComponent<LImage>()?.LoadSprite(config.icon[0]);
		}
	}

	private void SetNormalHeadVisible()
	{
		m_cgHeadMain.Value = 0f;
		m_cgHead.Value = 1f;
	}

	private string LoadHeroIcon(int heroId)
	{
		return GameUtil.GetAvatarTexturePath(heroId, 1);
	}

	private void SetLock(bool isShow)
	{
		m_goLock.Value = isShow;
	}

	private void SetInLeader(bool isShow)
	{
		m_goLeader.Value = isShow;
		m_goLeader2.Value = isShow;
	}

	private void SetInTeam(bool isShow)
	{
		m_goInTeam.Value = isShow;
	}

	private void SetBondProgress(int assistId, bool isShow)
	{
		if (m_moduleProgress.Value != null)
		{
			m_goPregress.Value = isShow;
			if (isShow)
			{
				m_moduleProgress.Value?.SetAssistID(assistId);
			}
		}
	}

	private void OnClickGamepad()
	{
		if (InputManager.IsEnableGamePad)
		{
			OnClickHead();
		}
	}
}
