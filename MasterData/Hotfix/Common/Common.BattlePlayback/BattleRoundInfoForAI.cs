using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Common.BattlePlayback;

[Serializable]
public class BattleRoundInfoForAI
{
	[NonSerialized]
	[JsonIgnore]
	public long RoleId;

	public int Round;

	public long RoleStcId;

	public string RoleGrid;

	public int CanMoveGridCount;

	public List<string> MoveGridList;

	public int EnemyCount;

	public List<GPFKECAHLGJ> EnemyList;

	public List<GFKPHDHPBBM> SkillList;

	public List<PAMENGFELGO> FriendList;

	public List<string> CoverGridList;

	public long CastSkillId;

	public int CastSkillType;

	public string CastSkillGrid;

	public string SkillTargetGrid;

	public string EndRoleGrid;

	public BattleRoundInfoForAI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
