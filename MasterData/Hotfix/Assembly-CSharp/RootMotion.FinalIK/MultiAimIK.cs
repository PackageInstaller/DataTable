using UnityEngine;

namespace RootMotion.FinalIK;

public class MultiAimIK : MonoBehaviour
{
	[Tooltip("The IK components, assign in the order in which you wish to update them.")]
	public IK[] IKComponents;

	[Tooltip("Optional. Assign it if you are using 'Animate Physics' as the Update Mode.")]
	public Animator animator;

	private bool NGKOODNEALI;

	private bool DEBMMLPHKPF
	{
		get
		{
			if (animator == null)
			{
				return false;
			}
			return animator.updateMode == AnimatorUpdateMode.AnimatePhysics;
		}
	}

	private void Update()
	{
		if (!DEBMMLPHKPF)
		{
			KGADBPEOJDC();
		}
	}

	private void KGADBPEOJDC()
	{
		for (int i = 0; i < IKComponents.Length; i++)
		{
			if (IKComponents[i].fixTransforms)
			{
				IKComponents[i].DHGJKKAFHDN().KGADBPEOJDC();
			}
		}
	}

	private void LateUpdate()
	{
		if (DEBMMLPHKPF && !NGKOODNEALI)
		{
			return;
		}
		for (int i = 0; i < IKComponents.Length; i++)
		{
			IK iK = IKComponents[i];
			if (iK is GFAimIK gFAimIK)
			{
				gFAimIK.EJPDJBONGBO();
			}
			else
			{
				iK.DHGJKKAFHDN().Update();
			}
		}
		NGKOODNEALI = false;
	}

	private void Start()
	{
		for (int i = 0; i < IKComponents.Length; i++)
		{
			IKComponents[i].enabled = false;
		}
	}

	private void FixedUpdate()
	{
		NGKOODNEALI = true;
		if (DEBMMLPHKPF)
		{
			KGADBPEOJDC();
		}
	}

	public MultiAimIK()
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
