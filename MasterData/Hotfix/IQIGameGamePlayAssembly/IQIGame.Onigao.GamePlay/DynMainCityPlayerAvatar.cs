using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class DynMainCityPlayerAvatar : BaseDynMainCityEntity
{
	private HashSet<MainCityOccupation> _occupationState = new HashSet<MainCityOccupation>();

	public override int id => 1;

	public override int mcid => 0;

	public override int mapUIEntityCid => TableCenter.mapUiEntity.PlayerCid;

	public override IReadOnlyList<int> offeredQuests => null;

	public bool isOccupied => _occupationState.Count > 0;

	public void SetOccupation(MainCityOccupation op, bool value)
	{
		if (value)
		{
			_occupationState.Add(op);
		}
		else
		{
			_occupationState.Remove(op);
		}
	}
}
