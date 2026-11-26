using UnityEngine;

namespace Assets.Scripts.Gameplay.UI;

public class EntrustTaskNewItemOffset : MonoBehaviour
{
	public int Item0Y;

	public int Item1Y = 50;

	public GameObject gb;

	private void Awake()
	{
		if (gb == null)
		{
			gb = gameObject;
		}
	}

	public void SetIndex(int i)
	{
		gb.transform.localPosition = new Vector3(0f, (i % 2 == 0) ? Item0Y : Item1Y);
	}
}
