using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI.TeamMatch;

public class TeamMatchShowListenComp : MonoBehaviour
{
	private void Awake()
	{
		EventAdapter<TeamMatchEvents>.instance.RegisterEvent(TeamMatchEvents.TeamMatchViewOpen, OnMultiTeamMatchOpen);
	}

	private void OnDestroy()
	{
		EventAdapter<TeamMatchEvents>.instance.UnregisterEvent(TeamMatchEvents.TeamMatchViewOpen, OnMultiTeamMatchOpen);
	}

	private void OnMultiTeamMatchOpen(TeamMatchEvents events, VarList param)
	{
		gameObject.GetComponent<Volume>()?.SetActive(!param.GetBool(0));
	}
}
