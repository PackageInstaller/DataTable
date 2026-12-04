#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using UnityEngine;

namespace CSnap.Client;

public class InvincibleBuffPanelController : APanelController
{
	private MonoInvincibleBuffPanelController monoData;

	private HudDataService _hudDataService;

	private int invincibleBuffId;

	private float MaxTime;

	private float ResidueTime = -1f;

	private const string mInAnimName = "Ani_InvincibleBuffPanelController_In";

	private const string mOutAnimName = "Ani_InvincibleBuffPanelController_Out";

	protected override void OnOpen()
	{
		_hudDataService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<HudDataService>("HudDataService");
		InitGameModeInfo();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IMessageSystem>("MessageService").AddListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OnEntityPassiveRemove);
		world.GetService<IMessageSystem>("MessageService").AddListenerCB<PassiveSkillAddMsgArgs>(9013u, OnEntityPassiveAdd);
	}

	protected override void OnClose()
	{
		invincibleBuffId = 0;
		MaxTime = 0f;
		ResidueTime = -1f;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		world.GetService<IMessageSystem>("MessageService").RemoveListenerCB<PassiveSkillRemoveMsgArgs>(9008u, OnEntityPassiveRemove);
		world.GetService<IMessageSystem>("MessageService").RemoveListenerCB<PassiveSkillAddMsgArgs>(9013u, OnEntityPassiveAdd);
		RemoveUpdate();
	}

	protected override void OnShow()
	{
		Animation component = gameObject.GetComponent<Animation>();
		if (!CheckInShowPhase())
		{
			Hide();
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(world);
		if (localRoleEntityId == 0 || !PassiveSkillUtils.IsPassiveSkillExist(world, localRoleEntityId, invincibleBuffId))
		{
			RemoveUpdate();
			Hide();
			return;
		}
		if (!component.enabled)
		{
			component.enabled = true;
		}
		component.Play("Ani_InvincibleBuffPanelController_In");
	}

	protected override void OnHide()
	{
		gameObject.GetComponent<Animation>().Play("Ani_InvincibleBuffPanelController_Out");
	}

	protected override void OnUpdate()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractivePanelController");
			return;
		}
		uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(world);
		if (localRoleEntityId != 0)
		{
			if (!PassiveSkillUtils.IsPassiveSkillExist(MonoSingleton<UIViewManager>.Instance.GetWorld(), localRoleEntityId, invincibleBuffId))
			{
				RemoveUpdate();
				Hide();
			}
			else if (ResidueTime >= 0f)
			{
				Show();
				ResidueTime -= Time.deltaTime;
				float num = Mathf.Max(ResidueTime, 0f);
				monoData.imgSliderProcess.fillAmount = Mathf.Clamp01(num / MaxTime);
				int value = Mathf.CeilToInt(num);
				monoData.txtLeftTime.SetText(IntToStringCache.ToStringCached(value));
			}
			else
			{
				RemoveUpdate();
				Hide();
			}
		}
	}

	private void InitGameModeInfo()
	{
		invincibleBuffId = GameConfigManager.GetCurModeConfigData(MonoSingleton<UIViewManager>.Instance.GetWorld()).InvincibleBuffId;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkill.DataMap.TryGetValue(invincibleBuffId, out var value))
		{
			MaxTime = (float)value.LifeTime * 0.001f;
			OnRefreshInvincibleBuff(world);
		}
		else
		{
			Log.Error($"InvincibleBuffPanelController Not Find Mode InvincibleBuffId In TbPassiveSkill!!!! ID : {invincibleBuffId}");
			MaxTime = 0f;
			monoData.imgSliderProcess.fillAmount = 0f;
		}
	}

	private void OnRefreshInvincibleBuff(World world)
	{
		ResidueTime = MaxTime;
		monoData.imgSliderProcess.fillAmount = Mathf.Clamp01(ResidueTime / MaxTime);
		monoData.txtLeftTime.SetText(IntToStringCache.ToStringCached(Mathf.CeilToInt(MaxTime)));
	}

	private void OnEntityPassiveRemove(PassiveSkillRemoveMsgArgs msgArgs)
	{
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		if (passiveSkillBase.GetCarrierId() == _hudDataService.LocalRoleEntityID && passiveSkillBase.SkillID == invincibleBuffId)
		{
			RemoveUpdate();
			Hide();
		}
	}

	private void OnEntityPassiveAdd(PassiveSkillAddMsgArgs msgArgs)
	{
		PassiveSkillBase passiveSkillBase = msgArgs.PassiveSkillBase;
		if (passiveSkillBase.GetCarrierId() == _hudDataService.LocalRoleEntityID && passiveSkillBase.SkillID == invincibleBuffId)
		{
			OnRefreshInvincibleBuff(MonoSingleton<UIViewManager>.Instance.GetWorld());
			AddUpdate();
			Show();
		}
	}

	private bool CheckInShowPhase()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (GameModeUtils.IsTDMMode(world))
		{
			if (!LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress))
			{
				return LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchPhaseRoundPrepare);
			}
			return true;
		}
		return LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoInvincibleBuffPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
