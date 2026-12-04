using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LevelFormationHeroData
{
	public long id;

	public int cid;

	public bool isBench;

	public LogicHeroData heroData;

	public bool HasHero => cid > 0;

	public LevelFormationHeroData(FormationHeroPOD formHeroPOD)
	{
		id = formHeroPOD.id;
		cid = formHeroPOD.cid;
	}
}
