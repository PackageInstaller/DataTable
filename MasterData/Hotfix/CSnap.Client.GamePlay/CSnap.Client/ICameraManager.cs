using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public interface ICameraManager
{
	IRenderCamera mainObserveCamera { get; }

	ILogicCamera mainControlCamera { get; }

	IEnumerable<ILogicCamera> allOutputCameras { get; }

	void AddOutputCamera(ILogicCamera outputCamera);

	void RemoveOutputCamera(ILogicCamera outputCamera);

	void AddVirtualCamera(IVirtualCamera virtualCamera);

	void RemoveVirtualCamera(IVirtualCamera virtualCamera);

	void SetMainObserve(IRenderCamera camera);

	IVirtualCamera ObtainVirtualCamera(GameObject compObj);
}
