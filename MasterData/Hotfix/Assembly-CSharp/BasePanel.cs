using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
	private CanvasGroup DOBGCNIGHBB;

	private float GJKBLFJOKLE = 10f;

	private bool JMIBAFKJDJF;

	private UnityAction PMCDMFOOKJE;

	public virtual void JCMDILNCMJE(UnityAction LBMGENDDBAI)
	{
		JMIBAFKJDJF = false;
		DOBGCNIGHBB.alpha = 1f;
		PMCDMFOOKJE = LBMGENDDBAI;
		LBMGENDDBAI();
	}

	protected virtual void Start()
	{
		LPGHBBNLIFA();
	}

	public virtual void MGJDHGMPCIB()
	{
		JMIBAFKJDJF = true;
		DOBGCNIGHBB.alpha = 1f;
	}

	public abstract void LPGHBBNLIFA();

	private void Update()
	{
	}

	protected virtual void Awake()
	{
		DOBGCNIGHBB = GetComponent<CanvasGroup>();
		if (DOBGCNIGHBB == null)
		{
			DOBGCNIGHBB = gameObject.AddComponent<CanvasGroup>();
		}
	}
}
