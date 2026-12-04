using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("设置是否在打大小龙", 0)]
[Category("行为树/战斗")]
public class BTAT_SetIsFightingDragon : BT_ActionTask
{
	public BBParameter<bool> IsFightingDragon;

	protected override void OnExecute()
	{
		base.OnExecute();
		LevelUtils.SetIsFightingDragon(Context.AttachedEntityWorld, IsFightingDragon.value);
		EndAction(success: true);
	}
}
