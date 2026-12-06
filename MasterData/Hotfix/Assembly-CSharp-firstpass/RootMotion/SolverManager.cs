using UnityEngine;

namespace RootMotion;

public class SolverManager : MonoBehaviour
{
	[Tooltip("If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers.")]
	public bool fixTransforms = true;

	private Animator JODIKCJCEIP;

	private Animation LGELKGHDMLN;

	private bool LAEKKIKOALB;

	private bool EAGAAINGDIA;

	private bool CPBCBIHGCKE;

	private bool DEBMMLPHKPF
	{
		get
		{
			if (JODIKCJCEIP != null)
			{
				return JODIKCJCEIP.updateMode == AnimatorUpdateMode.AnimatePhysics;
			}
			if (LGELKGHDMLN != null)
			{
				return LGELKGHDMLN.animatePhysics;
			}
			return false;
		}
	}

	private bool KACPLHOONIB
	{
		get
		{
			if (!(JODIKCJCEIP != null))
			{
				return LGELKGHDMLN != null;
			}
			return true;
		}
	}

	private void Start()
	{
		DIJEBFFMCGA();
	}

	private void Update()
	{
		if (!CPBCBIHGCKE && !DEBMMLPHKPF && fixTransforms)
		{
			KGADBPEOJDC();
		}
	}

	protected virtual void PEDJIJHHONO()
	{
	}

	protected virtual void KGADBPEOJDC()
	{
	}

	public void AAOMNENONNM()
	{
		if (enabled)
		{
			CPBCBIHGCKE = true;
			PEDJIJHHONO();
		}
	}

	private void FixedUpdate()
	{
		if (CPBCBIHGCKE)
		{
			CPBCBIHGCKE = false;
		}
		LAEKKIKOALB = true;
		if (DEBMMLPHKPF && fixTransforms)
		{
			KGADBPEOJDC();
		}
	}

	private void KLKLNGANJIN(Transform GIANBBJADPH, bool OMBFKNINAKI)
	{
		if (KACPLHOONIB)
		{
			return;
		}
		JODIKCJCEIP = GIANBBJADPH.GetComponent<Animator>();
		LGELKGHDMLN = GIANBBJADPH.GetComponent<Animation>();
		if (!KACPLHOONIB)
		{
			if ((JODIKCJCEIP == null) & OMBFKNINAKI)
			{
				JODIKCJCEIP = GIANBBJADPH.GetComponentInChildren<Animator>();
			}
			if ((LGELKGHDMLN == null) & OMBFKNINAKI)
			{
				LGELKGHDMLN = GIANBBJADPH.GetComponentInChildren<Animation>();
			}
			if (!KACPLHOONIB && GIANBBJADPH.parent != null)
			{
				KLKLNGANJIN(GIANBBJADPH.parent, OMBFKNINAKI: false);
			}
		}
	}

	public void ILLIIPANEOH()
	{
		Debug.Log("IK.Disable() is deprecated. Use enabled = false instead", transform);
		enabled = false;
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			DIJEBFFMCGA();
		}
	}

	private void DIJEBFFMCGA()
	{
		if (!EAGAAINGDIA)
		{
			KLKLNGANJIN(transform, OMBFKNINAKI: true);
			MDOINGLALGO();
			EAGAAINGDIA = true;
		}
	}

	private void LateUpdate()
	{
		if (!CPBCBIHGCKE)
		{
			if (!DEBMMLPHKPF)
			{
				LAEKKIKOALB = true;
			}
			if (LAEKKIKOALB)
			{
				LAEKKIKOALB = false;
				PEDJIJHHONO();
			}
		}
	}

	protected virtual void MDOINGLALGO()
	{
	}
}
