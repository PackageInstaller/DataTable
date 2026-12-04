using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class SideCRBoxData : IParameterData
{
	public Vector3 v3;

	public SideCRBoxData(Vector3 v3)
	{
		this.v3 = v3;
	}
}
