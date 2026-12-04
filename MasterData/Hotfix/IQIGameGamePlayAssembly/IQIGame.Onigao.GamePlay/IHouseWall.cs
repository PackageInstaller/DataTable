using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public interface IHouseWall : IReusableClass
{
	void MakeTransparent(HouseWallTransparentMode mode);

	void ResetTransparent();
}
