using System.Runtime.CompilerServices;
using UnityEngine;

public class DzSphereCollider : MonoBehaviour
{
	public LayerMask mask;

	[CompilerGenerated]
	private SphereCollider CBPGKBEOJOD__BackingField;

	public SphereCollider EPPPFONIGIL
	{
		[CompilerGenerated]
		get
		{
			return CBPGKBEOJOD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CBPGKBEOJOD__BackingField = value;
		}
	}

	public event HBIEINFDJBN FBPMMFLFPFK;

	public event HBIEINFDJBN FMNAJEPJBCC;

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider KILFPECINGN)
	{
		if (KILFPECINGN.gameObject.layer == 19)
		{
			FBPMMFLFPFK?.Invoke(KILFPECINGN);
		}
	}

	private void Start()
	{
	}

	private void OnTriggerExit(Collider KILFPECINGN)
	{
		if (KILFPECINGN.gameObject.layer == 19)
		{
			FMNAJEPJBCC?.Invoke(KILFPECINGN);
		}
	}

	public DzSphereCollider()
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
