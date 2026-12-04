using CSnap.Client.Flows;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_CheckUIOpen))]
public class LobbyGuide_CheckUIOpen : LobbyGuideStepNodeBase
{
	public string alreadyOpenWindowName;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		alreadyOpenWindowName = tbData.StringParam1;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (!string.IsNullOrEmpty(alreadyOpenWindowName) && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(alreadyOpenWindowName))
		{
			DoOutput("Out");
		}
		else
		{
			DoOutput("Failure");
		}
	}
}
