using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CustomGamePlay;

public interface IAsyncRaycastService : IService
{
	void RaycastAsync(RaycastCommand command, Action<RaycastCommand, RaycastHit> callback);

	void BatchRaycastAsync(List<RaycastCommand> commands, Action<List<(RaycastCommand, RaycastHit)>> callback);
}
