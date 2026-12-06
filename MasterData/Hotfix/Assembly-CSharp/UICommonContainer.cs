using UnityEngine;

public class UICommonContainer : MonoBehaviour
{
	[SerializeField]
	protected GameObject prefab;

	protected GameObject KNACCEJCOMG;

	public UICommonContainer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void OnEnable()
	{
		HFMJBAMEBMN();
	}

	public GameObject HFMJBAMEBMN()
	{
		if (KNACCEJCOMG == null)
		{
			if (prefab == null)
			{
				return null;
			}
			LKIABHJKILA();
			KNACCEJCOMG = Object.Instantiate(prefab, transform);
		}
		return KNACCEJCOMG;
	}

	protected virtual void OnDisable()
	{
	}

	private void LKIABHJKILA()
	{
		string value = prefab.name + "(Clone)";
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Transform child = transform.GetChild(num);
			if (child.name.Equals(value))
			{
				if (Application.isPlaying)
				{
					Object.Destroy(child.gameObject);
				}
				else
				{
					Object.DestroyImmediate(child.gameObject);
				}
			}
		}
	}
}
