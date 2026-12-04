using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot ChooseTeamSplineLine", 0)]
[Category("行为树/Bot")]
public class BATA_ChooseTeamSplineIndex : BT_ActionTask
{
	public BBParameter<int> splineIndex;

	protected override void OnExecute()
	{
		splineIndex.value = 0;
		if (Context.OwnerEntity != null)
		{
			splineIndex.value = AIDispatchUtility.HandleChooseTeamSpline(Context.AttachedEntityWorld, Context.OwnerEntity);
		}
		EndAction(splineIndex.value > 0);
	}
}
