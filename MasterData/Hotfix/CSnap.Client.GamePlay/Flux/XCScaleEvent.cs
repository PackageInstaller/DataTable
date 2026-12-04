using System;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCScaleEvent : XCLineEvent
{
	public override void ApplyDetalVec(Vector3 detalMove)
	{
		OwnerTF.localScale += detalMove;
	}
}
