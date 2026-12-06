using Cinemachine;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.WorldModule;

public class VirtualCameraHolderMultiTarget : VirtualCameraHolder
{
	public float playerWeight = 2.5f;

	public float playerRadius;

	public float targetWeight = 1f;

	public float targetRadius;

	public bool alwaysLockTarget;

	private CinemachineTargetGroup _group;

	protected override void Awake()
	{
		base.Awake();
		_group = GetComponentInChildren<CinemachineTargetGroup>();
		_group.m_Targets = new CinemachineTargetGroup.Target[2];
	}

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater == null)
		{
			return;
		}
		if (alwaysLockTarget)
		{
			SetGroupParam(1);
			SetFollow();
			goto IL_0116;
		}
		if (validCombater.State != DCombatDefine.State.Think && validCombater.State != DCombatDefine.State.Move && validCombater.State != DCombatDefine.State.Status && validCombater.State != DCombatDefine.State.Fail)
		{
			if (validCombater.State == DCombatDefine.State.Attack)
			{
				DCombatCore core = validCombater.Core;
				if ((object)core != null && core.attackParams?.activeSkillAction?.Owner?.Data?.type == 2)
				{
					goto IL_0106;
				}
			}
			if (validCombater.SkillTarget != null && !validCombater.SkillTarget.InvalidOrFail)
			{
				SetGroupParam(1);
				goto IL_0116;
			}
		}
		goto IL_0106;
		IL_0116:
		SetLookAt();
		return;
		IL_0106:
		SetGroupParam(0);
		goto IL_0116;
	}

	protected void SetGroupParam(int count)
	{
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			_group.m_Targets[0].target = validCombater?.BindChar?.ActiveModel?[bindPoint];
			if (count > 0)
			{
				DCombater dCombater = ((!alwaysLockTarget) ? MonoSingleton<DCombatFramePlayer>.Get().MarkTarget : GetCombaterByAlias(alias));
				_group.m_Targets[1].target = dCombater?.BindChar?.ActiveModel?[bindPoint];
			}
			else
			{
				_group.m_Targets[1].target = null;
			}
			_group.m_Targets[0].weight = playerWeight;
			_group.m_Targets[0].radius = playerRadius;
			_group.m_Targets[1].weight = targetWeight;
			_group.m_Targets[1].radius = targetRadius;
		}
	}
}
