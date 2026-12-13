using UnityEngine;

namespace BlackJack.ShaderLibrary;

public struct ActorShadingContext
{
	public Vector3 lightIncomingDir;

	public Vector3 headPos;

	public Vector3 headForward;

	public Vector3 headUp;

	public Vector3 headRight;

	public Vector3 bodyCenter;

	public float bodyHeight;

	public Vector3 bodyExtent;

	public Bounds bounds;
}
