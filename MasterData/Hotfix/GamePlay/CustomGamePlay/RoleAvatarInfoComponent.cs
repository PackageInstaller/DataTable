using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class RoleAvatarInfoComponent : BaseComponent
{
	public bool m_EnableRagDoll;

	public uint m_PlayerRoleId;

	public uint GroupId;

	public uint PlayerEntityId;

	public uint PlayerId;

	public uint BotTag;

	public uint OBRoleTag;

	public int level;

	[DontSerialize]
	public int PlayerSoundEffectIndex;

	[DontSerialize]
	public float KillDissolveDuration = 1f;

	[DontSerialize]
	public float KillDissolveDelay = 3f;

	[DontSerialize]
	public RoleGrade mRoleGrade;

	public int AiId;

	public override void OnReset()
	{
		m_EnableRagDoll = false;
		m_PlayerRoleId = 0u;
		PlayerEntityId = 0u;
		PlayerId = 0u;
		BotTag = 0u;
		OBRoleTag = 0u;
		level = 0;
		AiId = 0;
		mRoleGrade = null;
		PlayerSoundEffectIndex = 0;
	}
}
