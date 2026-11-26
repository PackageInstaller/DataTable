using Azur.Gameplay.Rogue;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellRogueSkillLineOptions : UIOptions
{
	public Vector3 centerPos;

	public Vector3 skillAPos;

	public Vector3 skillBPos;

	public RogueSkillLine skillLine;

	public override void OnReset()
	{
		base.OnReset();
		skillLine = null;
	}
}
