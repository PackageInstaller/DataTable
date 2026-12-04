using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class WeaponVariantLoopCell : AUILoopCell
{
	[SerializeField]
	public Button button;

	[SerializeField]
	public GameObject isOnRoot;

	[SerializeField]
	public Image isOnIcon;

	[SerializeField]
	public GameObject isOffRoot;

	[SerializeField]
	public Image isOffIcon;

	[SerializeField]
	public GameObject conent_lock;

	public bool isOn
	{
		get
		{
			return isOnRoot.activeSelf;
		}
		set
		{
			isOnRoot.SetActive(value);
			isOffRoot.SetActive(!value);
		}
	}
}
