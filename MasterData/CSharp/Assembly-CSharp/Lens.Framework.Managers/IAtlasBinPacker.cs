using System.Collections.Generic;

namespace Lens.Framework.Managers;

public interface IAtlasBinPacker
{
	AtlasRegin Insert(int width, int height);

	bool Remove(AtlasRegin regin);

	void Reset();

	void Destroy();

	float GetOccupancy();

	List<AtlasRegin> GetAllRegions();
}
