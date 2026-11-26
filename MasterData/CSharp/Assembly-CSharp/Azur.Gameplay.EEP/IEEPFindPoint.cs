using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public interface IEEPFindPoint
{
	bool GetPoint(WorldConst.EEEPPoint pointID, out Vector3 point);
}
