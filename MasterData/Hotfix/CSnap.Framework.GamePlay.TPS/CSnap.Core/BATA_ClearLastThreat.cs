using CSnap.Math;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot ClearLastThreat", 0)]
[Category("行为树/Bot")]
public class BATA_ClearLastThreat : BT_ActionTask
{
	protected override void OnExecute()
	{
		if (Context.OwnerEntity == null)
		{
			EndAction(success: false);
			return;
		}
		BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (component != null)
		{
			component.LastSene = new BotSeneInfo(0u, 0f, float3.zero);
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
