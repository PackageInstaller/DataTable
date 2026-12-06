using UnityEngine;

namespace DarkSpace;

public class DZMonoDebug : MonoBehaviour
{
	private void Awake()
	{
		ICGIBJMKKJL.HCACLDKOOCC("DZMonoDebug Awake gameObject:{0}", gameObject.name);
	}

	private void OnEnable()
	{
		ICGIBJMKKJL.HCACLDKOOCC("DZMonoDebug OnEnabled gameObject:{0}", gameObject.name);
	}

	private void OnDisable()
	{
		ICGIBJMKKJL.HCACLDKOOCC("DZMonoDebug OnDisabled gameObject:{0}", gameObject.name);
	}

	private void Start()
	{
		ICGIBJMKKJL.HCACLDKOOCC("DZMonoDebug Start gameObject:{0}", gameObject.name);
	}

	private void OnDestroy()
	{
		Debug.LogErrorFormat("DZMonoDebug OnDestroy gameObject:{0}", gameObject.name);
	}

	public DZMonoDebug()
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
}
