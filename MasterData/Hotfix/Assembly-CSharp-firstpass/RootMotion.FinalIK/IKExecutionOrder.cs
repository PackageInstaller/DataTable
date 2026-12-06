using UnityEngine;

namespace RootMotion.FinalIK;

public class IKExecutionOrder : MonoBehaviour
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

	private void FixedUpdate()
	{
		NGKOODNEALI = true;
		if (DEBMMLPHKPF)
		{
			KGADBPEOJDC();
		}
	}

	private void LateUpdate()
	{
		if (!DEBMMLPHKPF || NGKOODNEALI)
		{
			for (int i = 0; i < IKComponents.Length; i++)
			{
				IKComponents[i].DHGJKKAFHDN().Update();
			}
			NGKOODNEALI = false;
		}
	}

	private void Start()
	{
		for (int i = 0; i < IKComponents.Length; i++)
		{
			IKComponents[i].enabled = false;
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

	private void Update()
	{
		if (!DEBMMLPHKPF)
		{
			KGADBPEOJDC();
		}
	}
}
