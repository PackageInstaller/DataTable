using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BattleTeam : IPODFactory
{
	public int cid;

	public int teamIndex = -1;

	public List<Unit> units = new List<Unit>();

	public BattleUnitPOD subtitute;

	public BattleTeam Initialize(int teamIndex, int cid)
	{
		this.teamIndex = teamIndex;
		this.cid = cid;
		return this;
	}

	public IPOD GeneratePOD()
	{
		BattleTeamViewPOD battleTeamViewPOD = new BattleTeamViewPOD
		{
			teamIndex = (byte)teamIndex
		};
		for (int i = 0; i < units.Count; i++)
		{
			battleTeamViewPOD.units.Add(units.get_Item(i).GeneratePOD() as BattleUnitViewPOD);
		}
		return battleTeamViewPOD;
	}

	public static int GetTargetTeamIndex(int nCurIndex, ETargetRelation rRelation)
	{
		if (rRelation == ETargetRelation.Friend)
		{
			return nCurIndex;
		}
		if (nCurIndex != 0)
		{
			return 0;
		}
		return 1;
	}
}
