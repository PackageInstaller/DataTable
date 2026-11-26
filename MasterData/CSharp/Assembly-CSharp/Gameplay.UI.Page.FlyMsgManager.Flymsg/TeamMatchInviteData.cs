using Lens.Framework;
using UnityEngine;

namespace Gameplay.UI.Page.FlyMsgManager.Flymsg;

public class TeamMatchInviteData : IClass
{
	public uint InvitePlayerId;

	public string InvitePlayerName;

	public int SystemId;

	public long TeamId;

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
		InvitePlayerId = 0u;
		InvitePlayerName = string.Empty;
		TeamId = 0L;
		DungeonId = 0;
		TeamType = 0;
		Title = string.Empty;
		TitleColor = Color.white;
		SmallTitle = string.Empty;
	}
}
