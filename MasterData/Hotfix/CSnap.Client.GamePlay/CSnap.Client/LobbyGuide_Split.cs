using FlowCanvas.Nodes;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Split))]
public class LobbyGuide_Split : LobbyGuideNodeBase
{
	private static readonly string[] PORTS = new string[4] { "0", "1", "2", "3" };

	protected override void OnStart()
	{
		base.OnStart();
		string[] pORTS = PORTS;
		foreach (string text in pORTS)
		{
			if (_dcOutputPorts.ContainsKey(text))
			{
				DoOutput(text);
			}
		}
	}
}
