using UnityEngine;
using UnityEngine.UI;

public class UserDataUI<T> : MonoBehaviour where T : MaskableGraphic
{
	protected MaskableGraphic LBJCPDAMMCL;

	[SerializeField]
	public string Prefix = "";

	public bool IsLocalizedText;

	[SerializeField]
	public int hintId;

	private void OnEnable()
	{
		GJNDFMIFFCH();
	}

	private void Awake()
	{
		IPNFKGMIGKJ();
	}

	public void GJNDFMIFFCH()
	{
		if (Application.isPlaying)
		{
			if (null == LBJCPDAMMCL)
			{
				IPNFKGMIGKJ();
			}
			PKBKGFGNFBL();
		}
	}

	public virtual void IPNFKGMIGKJ()
	{
		LBJCPDAMMCL = gameObject.GetComponent<T>();
	}

	public virtual void PKBKGFGNFBL()
	{
	}
}
