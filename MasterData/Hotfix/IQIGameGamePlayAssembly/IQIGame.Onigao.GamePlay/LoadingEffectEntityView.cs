using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class LoadingEffectEntityView : Entity
{
	public override uint MaxStore => 1u;

	public void Put()
	{
		ManagerCenter.Entity.HideEntity(this);
	}
}
