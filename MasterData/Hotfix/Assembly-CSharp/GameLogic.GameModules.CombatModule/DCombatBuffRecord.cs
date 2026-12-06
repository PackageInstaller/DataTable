namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffRecord : DCombatBuff
{
	public string alias;

	public float time;

	public int buffCount;

	public int buffMaxCount;

	protected override void Start()
	{
		buffMaxCount = MaxCount;
	}

	protected override void Trigger()
	{
		alias = _buffData.stringParam[0];
		DCombatBuff oneBuffOfAlias = _core.Self.GetOneBuffOfAlias(alias);
		if (oneBuffOfAlias != null)
		{
			time = oneBuffOfAlias.Life;
			buffCount = oneBuffOfAlias.Count;
		}
	}

	public override bool Tick(float deltaTime)
	{
		DCombatBuff oneBuffOfAlias = _core.Self.GetOneBuffOfAlias(alias);
		if (oneBuffOfAlias != null)
		{
			buffCount = oneBuffOfAlias.Count;
		}
		else
		{
			buffCount = 0;
		}
		return base.Tick(deltaTime);
	}
}
