using Azur.Core.MMap;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class InputIgnoreBehavior : SkillBehaviorBase
{
	private EntityHandle m_unit;

	private ConfigInputIgnoreData m_data;

	private bool isActive;

	private int ignoreMoveHandle;

	private int ignoreJumpHandle;

	private int ignoreAttackHandle;

	private int ignoreEvadeHandle;

	private int ignoreSkillHandle;

	private int ignoreUltimateSkillHandle;

	private int ignorePetSkillHandle;

	private int ignorePetCatchHandle;

	private int ignoreJointStrikeSkillHandle;

	private int ignoreLookAtHandle;

	private int ignoreSwitchHeroHandle;

	private int ignoreCounterAttackHandle;

	private const int INVALIDE_HANDLE = -1;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "InputIgnoreBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_unit = unit;
		m_data = data.ReadAs<ConfigInputIgnoreData>();
	}

	public override void Start()
	{
		base.Start();
		isActive = false;
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (!BattleManager.IsInKiBoBattle())
		{
			if (m_data.enableWhenTimeline && !CameraManager.IsCurrentCamera(ECameraType.SkillTimeline))
			{
				SetIgnore(ignore: false);
			}
			else
			{
				SetIgnore(ignore: true);
			}
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	private void SetIgnore(bool ignore)
	{
		if (ignore == isActive)
		{
			return;
		}
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null)
		{
			return;
		}
		if (ignore)
		{
			if (m_data.ignoreMove || m_data.ignoreAll)
			{
				mainPlayer.GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(Vector2.zero);
				ignoreMoveHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreMove);
			}
			if (m_data.ignoreJump || m_data.ignoreAll)
			{
				ignoreJumpHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreJump);
			}
			if (m_data.ignoreAttack || m_data.ignoreAll)
			{
				ignoreAttackHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreAttack);
			}
			if (m_data.ignoreEvade || m_data.ignoreAll)
			{
				ignoreEvadeHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreEvade);
			}
			if (m_data.ignoreSkill || m_data.ignoreAll)
			{
				ignoreSkillHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreSkill);
			}
			if (m_data.ignoreUltimateSkill || m_data.ignoreAll)
			{
				ignoreUltimateSkillHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreUltimateSkill);
			}
			if (m_data.ignorePetSkill || m_data.ignoreAll)
			{
				ignorePetSkillHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignorePetSkill);
			}
			if (m_data.ignorePetCatch || m_data.ignoreAll)
			{
				ignorePetCatchHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignorePetCatch);
			}
			if (m_data.ignoreJointStrikeSkill || m_data.ignoreAll)
			{
				ignoreJointStrikeSkillHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreJointStrikeSkill);
			}
			if (m_data.ignoreLookAt || m_data.ignoreAll)
			{
				ignoreLookAtHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreLookAt);
			}
			if (m_data.ignoreSwitchHero || m_data.ignoreAll)
			{
				ignoreSwitchHeroHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero);
			}
			if (m_data.ignoreCountermeasures || m_data.ignoreAll)
			{
				ignoreCounterAttackHandle = mainPlayer.GetEntity<PlayerEntity>().data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreCountermeasures);
			}
			isActive = true;
		}
		else
		{
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreMove, ignoreMoveHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreJump, ignoreJumpHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreAttack, ignoreAttackHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreEvade, ignoreEvadeHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreSkill, ignoreSkillHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreUltimateSkill, ignoreUltimateSkillHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignorePetSkill, ignorePetSkillHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignorePetCatch, ignorePetCatchHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreJointStrikeSkill, ignoreJointStrikeSkillHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreLookAt, ignoreLookAtHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreSwitchHero, ignoreSwitchHeroHandle);
			mainPlayer.GetEntity<PlayerEntity>().data.RemovePlayerSkillInputIgnore(EPlayerInputType.ignoreCountermeasures, ignoreCounterAttackHandle);
			isActive = false;
		}
	}

	public override void End()
	{
		base.End();
		SetIgnore(ignore: false);
	}

	public override void OnReset()
	{
		base.OnReset();
		isActive = false;
	}
}
