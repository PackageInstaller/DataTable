using UnityEngine;

namespace Lens.Simulate.Boid;

[ExecuteAlways]
public class BoidFlowExtension : MonoBehaviour
{
	[SerializeField]
	public BoidCtr boidsCtr;

	[SerializeField]
	public SplineObjectsDrawer splineObjectsDrawer;

	[SerializeField]
	public SplineObjectsDrawerTrailExtension splineObjectsDrawerTrailExtension;

	public float flowWidth = 1f;

	public float flowLengthRange = 1f;

	private float length;

	private float speed;

	private void Start()
	{
		Init();
		UpdateSpeed();
		UpdateLength();
	}

	private void Init()
	{
		splineObjectsDrawerTrailExtension.randomLengthRange = new Vector2(flowLengthRange, flowLengthRange);
		splineObjectsDrawerTrailExtension.time = 0f;
		splineObjectsDrawer.randomSizeRange = new Vector2(flowWidth, flowWidth);
		splineObjectsDrawer.count = 1;
	}

	private void UpdateLength()
	{
		length = boidsCtr.GetBoidsLength();
		splineObjectsDrawer.lengthRange = length;
	}

	private void UpdateSpeed()
	{
		speed = boidsCtr.GetBoidsSpeed();
		splineObjectsDrawerTrailExtension.playSpeed = speed;
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
		UpdateSpeed();
	}

	public void CheckReference()
	{
		if (boidsCtr == null)
		{
			boidsCtr = GetComponent<BoidCtr>();
		}
		if (splineObjectsDrawer == null)
		{
			splineObjectsDrawer = GetComponentInChildren<SplineObjectsDrawer>();
		}
		if (splineObjectsDrawerTrailExtension == null)
		{
			splineObjectsDrawerTrailExtension = GetComponentInChildren<SplineObjectsDrawerTrailExtension>();
		}
	}
}
