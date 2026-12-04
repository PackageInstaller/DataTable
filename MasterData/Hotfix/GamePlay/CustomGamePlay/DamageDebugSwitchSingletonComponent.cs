using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class DamageDebugSwitchSingletonComponent : BaseComponent
{
	public bool IsDamageLogEnabled = true;

	public bool IsOnlyRoleDamageLogEnabled = true;

	public bool IsSendDamageDetailDebugLogToClient;

	public override void OnReset()
	{
		IsDamageLogEnabled = true;
		IsOnlyRoleDamageLogEnabled = true;
		IsSendDamageDetailDebugLogToClient = false;
	}
}
