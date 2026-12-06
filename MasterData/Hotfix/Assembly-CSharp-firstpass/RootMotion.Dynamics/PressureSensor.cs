using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Dynamics;

public class PressureSensor : MonoBehaviour
{
	public bool visualize;

	public LayerMask layers;

	[CompilerGenerated]
	private Vector3 EFALNCDDJAO__BackingField;

	[CompilerGenerated]
	private bool DNEEEKCGHHC__BackingField;

	[CompilerGenerated]
	private Vector3 GNLNMNIBANG__BackingField;

	[CompilerGenerated]
	private Rigidbody LOHKEGLANFP__BackingField;

	private bool NGKOODNEALI;

	private Vector3 MIHHAEEDEGI;

	private int CCFNJIAIHMB;

	public Vector3 OEKBDIEELED
	{
		[CompilerGenerated]
		get
		{
			return EFALNCDDJAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EFALNCDDJAO__BackingField = value;
		}
	}

	public bool MLGJEOAOKBD
	{
		[CompilerGenerated]
		get
		{
			return DNEEEKCGHHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNEEEKCGHHC__BackingField = value;
		}
	}

	public Vector3 KJAICMGBEOB
	{
		[CompilerGenerated]
		get
		{
			return GNLNMNIBANG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNLNMNIBANG__BackingField = value;
		}
	}

	public Rigidbody JEOBKKJDPFE
	{
		[CompilerGenerated]
		get
		{
			return LOHKEGLANFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOHKEGLANFP__BackingField = value;
		}
	}

	private void FixedUpdate()
	{
		NGKOODNEALI = true;
		if (!JEOBKKJDPFE.IsSleeping())
		{
			MIHHAEEDEGI = Vector3.zero;
			CCFNJIAIHMB = 0;
		}
	}

	private void OnCollisionExit(Collision EPCMFJADIGC)
	{
		MLGJEOAOKBD = false;
	}

	private void OnCollisionStay(Collision EPCMFJADIGC)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= -93)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void Awake()
	{
		JEOBKKJDPFE = GetComponent<Rigidbody>();
		OEKBDIEELED = transform.position;
	}

	private void OnDrawGizmos()
	{
		if (visualize)
		{
			Gizmos.DrawSphere(OEKBDIEELED, 0.1f);
		}
	}

	private void OnCollisionEnter(Collision EPCMFJADIGC)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= -93)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void LateUpdate()
	{
		if (NGKOODNEALI)
		{
			if (CCFNJIAIHMB > 0)
			{
				OEKBDIEELED = MIHHAEEDEGI / CCFNJIAIHMB;
			}
			NGKOODNEALI = false;
		}
	}

	private void NIDJHOIDHHD(Collision EPCMFJADIGC)
	{
		if (PEMJKOEHKGK.IFJABGMAMOB(layers, EPCMFJADIGC.gameObject.layer))
		{
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < EPCMFJADIGC.contacts.Length; i++)
			{
				zero += EPCMFJADIGC.contacts[i].point;
			}
			zero /= (float)EPCMFJADIGC.contacts.Length;
			MIHHAEEDEGI += zero;
			CCFNJIAIHMB++;
			MLGJEOAOKBD = true;
		}
	}
}
