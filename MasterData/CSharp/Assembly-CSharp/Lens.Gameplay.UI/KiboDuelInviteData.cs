using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class KiboDuelInviteData : IClass
{
	public int InvitedPlayerId;

	public string InvitedPlayerName;

	public int TeamId;

	public int DungeonId;

	public int TeamType;

	public float TickTime;

	public string Title;

	public Color TitleColor;

	public string SmallTitle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		InvitedPlayerId = 0;
		InvitedPlayerName = string.Empty;
		TeamId = 0;
		DungeonId = 0;
		TeamType = 0;
		Title = string.Empty;
		TitleColor = Color.white;
		SmallTitle = string.Empty;
	}
}
