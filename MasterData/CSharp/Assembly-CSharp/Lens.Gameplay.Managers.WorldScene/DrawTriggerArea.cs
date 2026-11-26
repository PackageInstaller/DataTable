using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class DrawTriggerArea : MonoBehaviour
{
	public class TriggerAreaInfo
	{
		public Matrix4x4 worldToLocalMatrix;

		public float height;

		public List<Vector2> points;
	}

	public Color color = Color.green;

	public float height = 50f;
}
