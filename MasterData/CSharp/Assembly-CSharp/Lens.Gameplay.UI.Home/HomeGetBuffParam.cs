using System.Collections.Generic;

namespace Lens.Gameplay.UI.Home;

public struct HomeGetBuffParam
{
	public ulong petGuid;

	public List<ulong> petGuids;

	public List<int> talentIds;

	public bool onlyPermanent;

	public bool isProduct;

	public int buildType;

	public int laborType;

	public List<int> laborTypes;
}
