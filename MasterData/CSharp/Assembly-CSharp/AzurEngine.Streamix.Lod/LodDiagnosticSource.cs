using UnityEngine;

namespace AzurEngine.Streamix.Lod;

public struct LodDiagnosticSource
{
	public float LodBias;

	public float CameraAngleTan;

	public Vector3 CameraPosition;

	public bool IsValid;
}
