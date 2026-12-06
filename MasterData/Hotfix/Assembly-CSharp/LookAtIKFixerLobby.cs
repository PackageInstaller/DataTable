using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class LookAtIKFixerLobby : MonoBehaviour
{
	private GPDCPOHFKPD GAHAKGEJNBO;

	public float transitionFadeTime = 0.3f;

	private bool BGHODADDIBB;

	private bool LENKKEIGNGP;

	[CompilerGenerated]
	private bool PEICBIKEPAM__BackingField = true;

	private LookAtIK PAFJKMAEENJ;

	private float JGAGCLLNMPE;

	public bool MEPKDJMPKCO
	{
		get
		{
			return BGHODADDIBB;
		}
		set
		{
			BGHODADDIBB = value;
		}
	}

	public bool ADNGDECPLIP
	{
		get
		{
			return LENKKEIGNGP;
		}
		set
		{
			LENKKEIGNGP = value;
		}
	}

	public bool AFMOMHOKFHJ
	{
		[CompilerGenerated]
		get
		{
			return PEICBIKEPAM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PEICBIKEPAM__BackingField = value;
		}
	}

	private void Update()
	{
		if (!AFMOMHOKFHJ || PAFJKMAEENJ == null)
		{
			return;
		}
		if (MEPKDJMPKCO)
		{
			float num = ((GAHAKGEJNBO != null) ? GAHAKGEJNBO.BECGJNCIMJP() : 1f);
			PAFJKMAEENJ.solver.IKPositionWeight = Mathf.SmoothDamp(PAFJKMAEENJ.solver.IKPositionWeight, num, ref JGAGCLLNMPE, transitionFadeTime);
			if (PAFJKMAEENJ.solver.IKPositionWeight > num - 0.01f)
			{
				PAFJKMAEENJ.solver.IKPositionWeight = num;
				JGAGCLLNMPE = 0f;
			}
		}
		else
		{
			PAFJKMAEENJ.solver.IKPositionWeight = Mathf.SmoothDamp(PAFJKMAEENJ.solver.IKPositionWeight, 0f, ref JGAGCLLNMPE, transitionFadeTime);
			if (PAFJKMAEENJ.solver.IKPositionWeight < 0.01f)
			{
				PAFJKMAEENJ.solver.IKPositionWeight = 0f;
				JGAGCLLNMPE = 0f;
			}
		}
	}

	private void OnDisable()
	{
	}

	private void LateUpdate()
	{
	}

	public void LPGHBBNLIFA(GPDCPOHFKPD GAHAKGEJNBO)
	{
		this.GAHAKGEJNBO = GAHAKGEJNBO;
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
		PAFJKMAEENJ = GetComponent<LookAtIK>();
	}
}
