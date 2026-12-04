using System.Linq;
using CSnap.Core;

namespace CustomGamePlay;

public class C2SReportPkgLossReliableMsg : BaseReliableMsg
{
	public uint ConnectId;

	public uint RoleId;

	public uint ServerPkgNumber;

	public uint ClientPkgNumber;

	public VersionList<StatusEffectOverTimeRecord> StatusEffectOvertimeList = new VersionList<StatusEffectOverTimeRecord>();

	public string GetDebugInfo()
	{
		if (StatusEffectOvertimeList.Count == 0)
		{
			return $"Pkg loss!! ConnectId:{ConnectId} RoleId:{RoleId} ClientPkgNumber:{ClientPkgNumber} expected:{ClientPkgNumber + 1}, but ServerPkgNumber:{ServerPkgNumber} ";
		}
		return string.Format("Status Overtime!! ConnectId:{0} RoleId:{1} status:{2}", ConnectId, RoleId, string.Join(", ", StatusEffectOvertimeList.Select((StatusEffectOverTimeRecord x) => $"{x.type}-frame{x.durationFrame}")));
	}

	public override void OnReset()
	{
		ConnectId = 0u;
		RoleId = 0u;
		ServerPkgNumber = 0u;
		ClientPkgNumber = 0u;
		StatusEffectOvertimeList.Clear();
	}
}
