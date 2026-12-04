using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class PetComponent : TComponent
{
	public Unit unit;

	public int petID;

	public int petSkill;

	protected override void OnDispose()
	{
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as Unit;
	}

	public void Initialize(int petID)
	{
		if (petID != 0)
		{
			this.petID = petID;
		}
	}
}
