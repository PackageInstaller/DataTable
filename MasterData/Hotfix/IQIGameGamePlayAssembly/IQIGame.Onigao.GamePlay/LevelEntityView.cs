using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class LevelEntityView : Entity
{
	public override uint MaxStore => 100u;

	public override void OnGetFromPool()
	{
		base.OnGetFromPool();
	}

	public override void OnPutBackToPool()
	{
		base.OnPutBackToPool();
	}
}
