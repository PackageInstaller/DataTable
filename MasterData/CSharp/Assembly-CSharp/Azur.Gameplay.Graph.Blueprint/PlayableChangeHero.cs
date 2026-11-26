using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 切换主控", 0)]
[Category("世界/玩法")]
[Description("将主控切换为指定角色,此切换为强制切换,不管角色是否在编队内")]
public class PlayableChangeHero : WorldFlowNode
{
	private FlowInput m_InputChange;

	private FlowInput m_InputReset;

	private FlowOutput m_OutputChangeBefore;

	private FlowOutput m_OutputChangeAfter;

	private FlowOutput m_OutputResetBefore;

	private FlowOutput m_OutputResetAfter;

	private ValueInput<int> m_HeroConfigId;

	private ValueInput<bool> m_UseDefaultHero;

	private ValueInput<bool> m_IgnoreDeath;

	private ValueInput<bool> m_EnableBlackMask;

	private ValueInput<bool> m_BlackMaskOnlyDefaultHero;

	private BlackMaskHandle m_BlackMaskHandle;

	private PlayableUnitAdapter m_UnitAdapter;

	private Flow m_ResetFlow;

	private bool m_ShouldResumePlayerUnit;

	private bool m_IsResumePlayerUnitPending;

	private bool m_HasPendingResetOutput;

	protected override void RegisterPorts()
	{
		m_InputChange = AddFlowInput("切换角色", OnInputChange);
		m_InputReset = AddFlowInput("恢复角色", OnInputReset);
		m_UseDefaultHero = AddValueInput<bool>("切换为主角").SetDefaultAndSerializedValue(v: true);
		m_HeroConfigId = AddValueInput<int>("切换为其他角色(hero.csv)");
		m_IgnoreDeath = AddValueInput<bool>("忽略死亡状态").SetDefaultAndSerializedValue(v: false);
		m_EnableBlackMask = AddValueInput<bool>("开启切人黑幕").SetDefaultAndSerializedValue(v: false);
		m_BlackMaskOnlyDefaultHero = AddValueInput<bool>("仅切换为主角时开启黑幕").SetDefaultAndSerializedValue(v: true);
		m_OutputChangeBefore = AddFlowOutput("切换前Out");
		m_OutputChangeAfter = AddFlowOutput("切换后Out");
		m_OutputResetBefore = AddFlowOutput("恢复前Out");
		m_OutputResetAfter = AddFlowOutput("恢复后Out");
	}

	private void OnInputChange(Flow f)
	{
		if (m_IsResumePlayerUnitPending || m_HasPendingResetOutput)
		{
			return;
		}
		m_OutputChangeBefore?.Call(f);
		bool flag = m_UseDefaultHero?.value ?? true;
		int num = m_HeroConfigId?.value ?? 0;
		if (!flag && num <= 0)
		{
			m_OutputChangeAfter?.Call(f);
			return;
		}
		if (flag)
		{
			num = 0;
		}
		if (IsAlreadyTargetHero(num))
		{
			m_OutputChangeAfter?.Call(f);
			return;
		}
		if (m_UnitAdapter == null)
		{
			m_UnitAdapter = new PlayableUnitAdapter();
		}
		m_UnitAdapter.Create(AzurWorld.playerMgr.myPlayerId);
		m_UnitAdapter.SetHeroConfigId(num);
		m_UnitAdapter.SetForceIgnoreDeath(m_IgnoreDeath?.value ?? false);
		m_ShouldResumePlayerUnit = true;
		AzurWorld.playerMgr.myPlayerUnitAdapter.pause = true;
		BlackMaskHandle blackMaskHandle = OpenBlackMask(flag);
		m_UnitAdapter.SwitchToFormationMainControlInheritCurrentPos(() =>
		{
			blackMaskHandle?.Close("PlayableChangeHero change complete", 0f);
			m_OutputChangeAfter?.Call(f);
		}, isForce: false, isSyncLoad: true, recordControllingEnt: true);
	}

	private void OnInputReset(Flow f)
	{
		if (!m_IsResumePlayerUnitPending && !m_HasPendingResetOutput)
		{
			CloseBlackMask();
			m_ResetFlow = f;
			m_HasPendingResetOutput = true;
			m_OutputResetBefore?.Call(f);
			DisposeUnitAdapter(completeResetWhenNoResume: true);
		}
	}

	protected override void OnStop()
	{
		CloseBlackMask();
		m_HasPendingResetOutput = false;
		m_ResetFlow = default;
		DisposeUnitAdapter(completeResetWhenNoResume: false);
	}

	private BlackMaskHandle OpenBlackMask(bool useDefaultHero)
	{
		CloseBlackMask();
		ValueInput<bool> enableBlackMask = m_EnableBlackMask;
		if (enableBlackMask != null && enableBlackMask.value)
		{
			ValueInput<bool> blackMaskOnlyDefaultHero = m_BlackMaskOnlyDefaultHero;
			if ((blackMaskOnlyDefaultHero != null && !blackMaskOnlyDefaultHero.value) || useDefaultHero)
			{
				BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, 0f, 0f, 2f, blockInput: true, isContinuous: false, isSkipFadeIn: true, autoClose: true);
				blackMaskRequest.BlockWorldTime = false;
				blackMaskRequest.TimeoutSeconds = 2f;
				m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
				return m_BlackMaskHandle;
			}
		}
		return null;
	}

	private void CloseBlackMask()
	{
		m_BlackMaskHandle?.Close("PlayableChangeHero cleanup", 0f);
		m_BlackMaskHandle = null;
	}

	private void DisposeUnitAdapter(bool completeResetWhenNoResume)
	{
		PlayerUnitAdapter playerUnitAdapter = AzurWorld.playerMgr?.myPlayerUnitAdapter;
		bool flag = false;
		Vector3 pos = Vector3.zero;
		Quaternion rot = Quaternion.identity;
		if (m_ShouldResumePlayerUnit && playerUnitAdapter != null)
		{
			flag = (AzurWorld.playerMgr?.myPlayerData)?.TryGetControllingEntPosRot(out pos, out rot) ?? false;
		}
		if (m_UnitAdapter != null)
		{
			m_UnitAdapter.Dispose();
			m_UnitAdapter = null;
		}
		if (!m_ShouldResumePlayerUnit)
		{
			if (completeResetWhenNoResume)
			{
				OnResumePlayerUnitComplete();
			}
			return;
		}
		m_ShouldResumePlayerUnit = false;
		if (playerUnitAdapter == null)
		{
			if (completeResetWhenNoResume)
			{
				OnResumePlayerUnitComplete();
			}
			return;
		}
		playerUnitAdapter.pause = false;
		m_IsResumePlayerUnitPending = true;
		if (flag)
		{
			playerUnitAdapter.ResumePlayerUnit(OnResumePlayerUnitComplete, isForce: false, isSyncLoad: false, pos, rot);
		}
		else
		{
			playerUnitAdapter.ResumePlayerUnit(OnResumePlayerUnitComplete, isForce: false);
		}
	}

	private void OnResumePlayerUnitComplete()
	{
		m_IsResumePlayerUnitPending = false;
		if (m_HasPendingResetOutput)
		{
			m_HasPendingResetOutput = false;
			Flow resetFlow = m_ResetFlow;
			m_ResetFlow = default;
			m_OutputResetAfter?.Call(resetFlow);
		}
	}

	private bool IsAlreadyTargetHero(int configId)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return false;
		}
		HeroEntity heroEntity = controllingEntity.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			return false;
		}
		if (configId == 0)
		{
			ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
			return heroEntity.data.UUID == defaultHeroGuid;
		}
		if (configId > 0)
		{
			if (heroEntity.data.unitConfig != null)
			{
				return heroEntity.data.unitConfig.id == configId;
			}
			return false;
		}
		return false;
	}
}
