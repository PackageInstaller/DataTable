using Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;
using UnityEngine;

public class BreakTempControl : MonoBehaviour
{
	public FractureComponent fractureComponent;

	public string objName = " ";

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.name.Contains(objName))
		{
			Vector3 vector = other.transform.position - transform.position;
			vector.Normalize();
			Vector3 position = other.transform.position;
			fractureComponent.explosionPoint = position;
			fractureComponent.extraVelocity = vector * 5f;
			fractureComponent.StartFracture();
		}
	}
}
