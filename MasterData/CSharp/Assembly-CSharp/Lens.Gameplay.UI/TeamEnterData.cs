using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class TeamEnterData : IClass
{
	public ulong PlayerId;

	public string PlayerName;

	public string PrefixTitle;

	public int Prefix;

	public int Suffix;

	public string suffixTitle;

	public string AllTitle;

	public int level;

	public string Icon;

	public Sprite sprite;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		PlayerId = 0uL;
		PlayerName = string.Empty;
		PrefixTitle = string.Empty;
		suffixTitle = string.Empty;
		AllTitle = string.Empty;
		level = 0;
		Icon = string.Empty;
		sprite = null;
	}
}
