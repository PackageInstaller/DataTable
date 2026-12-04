using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class FormationHeroData
{
	public HeroData heroData { get; private set; }

	public FormationData formation { get; private set; }

	public int pos { get; private set; }

	public long id => heroData?.id ?? 0;

	public int cid => heroData?.cid ?? 0;

	public bool isRegularHeroPos => pos < FormationConst.BenchStartPos;

	public bool isCaptain
	{
		get
		{
			if (cid > 0)
			{
				return formation.captainHeroCid == cid;
			}
			return false;
		}
	}

	public FormationHeroData Init(FormationData belong, int pos)
	{
		formation = belong;
		this.pos = pos;
		return this;
	}

	public FormationHeroData Sync(FormationHeroPOD heroPod)
	{
		HeroData heroData;
		if (heroPod == null)
		{
			heroData = null;
		}
		else
		{
			heroData = (GameDataCenter.PlayerData.hero.FindHeroDataByCid(heroPod.cid, out heroData) ? heroData : null);
		}
		if (heroData == null)
		{
			ClearHero();
		}
		else
		{
			this.heroData = heroData;
		}
		return this;
	}

	public FormationHeroPOD GenerateToPOD()
	{
		return new FormationHeroPOD
		{
			id = id,
			cid = cid
		};
	}

	public void Clear()
	{
		ClearHero();
		pos = 0;
		formation = null;
	}

	private void ClearHero()
	{
		heroData = null;
	}
}
