namespace Lens.Gameplay.Modules.BigWorld;

public class AliveSummonedData : AliveData
{
	public string sourceSummonerName { get; private set; }

	public EntityHandle summoner { get; private set; }

	public MyFloat lifeSpan { get; private set; }

	public ESummonedEntityType summonedEntityType { get; private set; }

	public bool dieWithOwner { get; private set; }

	public AliveSummonedData()
	{
		dataType = EDataType.Persistent;
	}

	public void SetSourceSummonerName(string e)
	{
		sourceSummonerName = e;
	}

	public void SetSummoner(EntityHandle e)
	{
		summoner = e;
	}

	public void SetDieWithOwner(bool b)
	{
		dieWithOwner = b;
	}

	public void SetSummonedEntityType(ESummonedEntityType e)
	{
		summonedEntityType = e;
	}

	public void SetLifeSpan(MyFloat t)
	{
		lifeSpan = t;
	}

	public override void OnReset()
	{
		base.OnReset();
		dieWithOwner = false;
		summoner = null;
		lifeSpan = 0;
		sourceSummonerName = "";
		summonedEntityType = ESummonedEntityType.Enemy;
	}
}
