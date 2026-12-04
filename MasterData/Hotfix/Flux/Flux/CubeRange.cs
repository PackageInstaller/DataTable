using System;
using UnityEngine;

namespace Flux;

[Serializable]
public class CubeRange
{
	public Vector3 pos;

	public Vector3 rotation;

	public Vector3 size = Vector3.one;

	public Vector3 halfSize => size / 2f;
}
