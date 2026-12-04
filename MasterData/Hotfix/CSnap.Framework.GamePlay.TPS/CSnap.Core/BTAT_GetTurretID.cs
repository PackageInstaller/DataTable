using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("获取防御塔id", 0)]
[Category("行为树/目标")]
public class BTAT_GetTurretID : BT_ActionTask
{
	[Header("1:队伍一 2：队伍二")]
	public BBParameter<int> Team;

	[Header("防御塔ID")]
	public BBParameter<int> TargetID;

	protected override void OnExecute()
	{
		uint turretId;
		if (Team.value != 1 && Team.value != 2)
		{
			EndAction(success: false);
		}
		else if (BotUtility.GetTurretID(Context.AttachedEntityWorld, Team.value, out turretId))
		{
			TargetID.value = (int)turretId;
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
