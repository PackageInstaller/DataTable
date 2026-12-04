using CSnap.Core;

namespace CustomGamePlay;

public class SkillNotifyReliable : BaseReliableMsg
{
	public uint EntityId;

	public VersionList<FAISKillNotifyData> SkillDatas = new VersionList<FAISKillNotifyData>();

	public override void OnReset()
	{
		EntityId = 0u;
		SkillDatas.Clear();
	}
}
