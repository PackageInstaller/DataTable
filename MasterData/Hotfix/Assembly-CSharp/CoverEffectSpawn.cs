using CommonFrameWork;
using UnityEngine;

public class CoverEffectSpawn : MonoBehaviour
{
	public string ArtEffectPrefab;

	private GameObject MFNPFCDMICB;

	public bool applyWorldRotation;

	public Vector3 worldRotation;

	public void OnDisable()
	{
		if (!(MFNPFCDMICB == null))
		{
			MFNPFCDMICB.gameObject.SetActive(value: false);
		}
	}

	public void OnEnable()
	{
	}

	public CoverEffectSpawn()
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

	public void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MFNPFCDMICB);
	}

	public GameObject JLKACOMDNID(string OEGJLBAHNMI)
	{
		if (string.IsNullOrEmpty(OEGJLBAHNMI))
		{
			return null;
		}
		GameObject gameObject = (GameObject)Singleton<JIHMNDGPNMF>.Instance.NHBIPOGGIAJ(OEGJLBAHNMI);
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.SetParent(transform);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.position = transform.position;
		if (applyWorldRotation)
		{
			gameObject.transform.eulerAngles = worldRotation;
		}
		else
		{
			gameObject.transform.eulerAngles = transform.eulerAngles;
		}
		return gameObject;
	}

	private void Start()
	{
		if (MFNPFCDMICB == null)
		{
			MFNPFCDMICB = JLKACOMDNID(ArtEffectPrefab);
		}
		if (!(MFNPFCDMICB == null))
		{
			MFNPFCDMICB.gameObject.SetActive(value: true);
			if (applyWorldRotation && MFNPFCDMICB != null)
			{
				MFNPFCDMICB.transform.eulerAngles = worldRotation;
			}
		}
	}
}
