using UnityEngine;

public class GachaRollMark : MonoBehaviour
{
	private void OnPress(bool isPressed)
	{
		Debug.LogError("++++++++++++++++" + isPressed);
	}

	private void OnTriggerEnter(Collider other)
	{
		Debug.LogError("-----------" + other.name.ToString());
	}
}
