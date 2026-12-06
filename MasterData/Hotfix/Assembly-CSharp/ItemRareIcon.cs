using UnityEngine;

public class ItemRareIcon : MonoBehaviour
{
	public GameObject uiObj_1;

	public GameObject uiObj_2;

	public GameObject uiObj_3;

	public GameObject uiObj_4;

	public GameObject uiObj_5;

	public GameObject uiObj_6;

	public void SetRare(int in_rare)
	{
		uiObj_1.SetActive(value: false);
		uiObj_2.SetActive(value: false);
		uiObj_3.SetActive(value: false);
		uiObj_4.SetActive(value: false);
		uiObj_5.SetActive(value: false);
		uiObj_6.SetActive(value: false);
		switch (in_rare)
		{
		case 1:
			uiObj_1.SetActive(value: true);
			break;
		case 2:
			uiObj_2.SetActive(value: true);
			break;
		case 3:
			uiObj_3.SetActive(value: true);
			break;
		case 4:
			uiObj_4.SetActive(value: true);
			break;
		case 5:
			uiObj_5.SetActive(value: true);
			break;
		case 6:
			uiObj_6.SetActive(value: true);
			break;
		}
	}
}
