using UnityEngine.Playables;

namespace Lens.Gameplay.DormProcess;

public class DormProcessQteUIBehaviour : PlayableBehaviour
{
	public DormProcessSingleQteConfig singleQteConfig = new DormProcessSingleQteConfig();

	public double startTime;

	public double clipTime;
}
