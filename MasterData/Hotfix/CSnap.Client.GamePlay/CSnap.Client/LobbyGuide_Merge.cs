using FlowCanvas.Nodes;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Merge))]
public class LobbyGuide_Merge : LobbyGuideNodeBase
{
	protected override void OnStart()
	{
		base.OnStart();
		DoOutput("Out");
	}
}
