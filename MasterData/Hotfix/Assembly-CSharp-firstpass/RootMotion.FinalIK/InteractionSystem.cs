using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction System")]
[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
public class InteractionSystem : MonoBehaviour
{
	public delegate void KOHCGGALAHG(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP);

	public delegate void HAOFIMMKBFH(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP, InteractionObject.InteractionEvent AAJDCPIBJMG);

	[Tooltip("If not empty, only the targets with the specified tag will be used by this Interaction System.")]
	public string targetTag = "";

	[Tooltip("The fade in time of the interaction.")]
	public float fadeInTime = 0.3f;

	[Tooltip("The master speed for all interactions.")]
	public float speed = 1f;

	[Tooltip("If > 0, lerps all the FBBIK channels used by the Interaction System back to their default or initial values when not in interaction.")]
	public float resetToDefaultsSpeed = 1f;

	[Header("Triggering")]
	[Tooltip("The collider that registers OnTriggerEnter and OnTriggerExit events with InteractionTriggers.")]
	[FormerlySerializedAs("collider")]
	public Collider characterCollider;

	[FormerlySerializedAs("camera")]
	[Tooltip("Will be used by Interaction Triggers that need the camera's position. Assign the first person view character camera.")]
	public Transform FPSCamera;

	[Tooltip("The layers that will be raycasted from the camera (along camera.forward). All InteractionTrigger look at target colliders should be included.")]
	public LayerMask camRaycastLayers;

	[Tooltip("Max distance of raycasting from the camera.")]
	public float camRaycastDistance = 1f;

	[CompilerGenerated]
	private List<InteractionTrigger> KDAOODOHCOO__BackingField;

	private List<InteractionTrigger> MLGJEOAOKBD = new List<InteractionTrigger>();

	private List<int> GCKIEELJEEC = new List<int>();

	public KOHCGGALAHG OnInteractionStart;

	public KOHCGGALAHG OnInteractionPause;

	public KOHCGGALAHG OnInteractionPickUp;

	public KOHCGGALAHG OnInteractionResume;

	public KOHCGGALAHG OnInteractionStop;

	public HAOFIMMKBFH OnInteractionEvent;

	public RaycastHit raycastHit;

	[SerializeField]
	[Tooltip("Reference to the FBBIK component.")]
	[Space(10f)]
	private FullBodyBipedIK fullBody;

	[Tooltip("Handles looking at the interactions.")]
	public InteractionLookAt lookAt = new InteractionLookAt();

	private InteractionEffector[] GKILFHGNIPB = new InteractionEffector[9]
	{
		new InteractionEffector(FullBodyBipedEffector.Body),
		new InteractionEffector(FullBodyBipedEffector.LeftFoot),
		new InteractionEffector(FullBodyBipedEffector.LeftHand),
		new InteractionEffector(FullBodyBipedEffector.LeftShoulder),
		new InteractionEffector(FullBodyBipedEffector.LeftThigh),
		new InteractionEffector(FullBodyBipedEffector.RightFoot),
		new InteractionEffector(FullBodyBipedEffector.RightHand),
		new InteractionEffector(FullBodyBipedEffector.RightShoulder),
		new InteractionEffector(FullBodyBipedEffector.RightThigh)
	};

	[CompilerGenerated]
	private bool NCDLAPELBFD__BackingField;

	private Collider BGAHEEGMKIC;

	private Collider EPCMFJADIGC;

	public bool BMJMCCJLAJP
	{
		get
		{
			if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
			{
				return false;
			}
			for (int i = 0; i < GKILFHGNIPB.Length; i++)
			{
				if (GKILFHGNIPB[i].inInteraction && !GKILFHGNIPB[i].isPaused)
				{
					return true;
				}
			}
			return false;
		}
	}

	public FullBodyBipedIK PLCPKFDFEGJ
	{
		get
		{
			return fullBody;
		}
		set
		{
			fullBody = value;
		}
	}

	public List<InteractionTrigger> GAECNJGBGHM
	{
		[CompilerGenerated]
		get
		{
			return KDAOODOHCOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDAOODOHCOO__BackingField = value;
		}
	}

	public bool JOHCLJKEGLP
	{
		[CompilerGenerated]
		get
		{
			return NCDLAPELBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCDLAPELBFD__BackingField = value;
		}
	}

	public InteractionTrigger.Range LBFJEOKMFJN()
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return null;
		}
		int num = MNDIIJHEODH();
		if (num < 0 || num >= GAECNJGBGHM.Count)
		{
			return null;
		}
		return GAECNJGBGHM.get_Item(num).ranges[GCKIEELJEEC.get_Item(num)];
	}

	public bool GABIINNFGKN()
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].inInteraction && GKILFHGNIPB[i].isPaused)
			{
				return true;
			}
		}
		return false;
	}

	public bool DAFGPGLHBPE(int JFDBEBMJNEE)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		if (!CHJPDBJJOAK(JFDBEBMJNEE))
		{
			return false;
		}
		for (int i = 0; i < GAECNJGBGHM.get_Item(JFDBEBMJNEE).ranges.Length; i++)
		{
			InteractionTrigger.Range range = GAECNJGBGHM.get_Item(JFDBEBMJNEE).ranges[i];
			for (int j = 0; j < range.interactions.Length; j++)
			{
				for (int k = 0; k < range.interactions[j].effectors.Length; k++)
				{
					if (NMAPMHOBNLF(range.interactions[j].effectors[k]))
					{
						return false;
					}
				}
			}
			for (int l = 0; l < range.interactions.Length; l++)
			{
				for (int m = 0; m < range.interactions[l].effectors.Length; m++)
				{
					if (!GABIINNFGKN(range.interactions[l].effectors[m]))
					{
						continue;
					}
					for (int n = 0; n < range.interactions[l].effectors.Length; n++)
					{
						if (n != m && !GABIINNFGKN(range.interactions[l].effectors[n]))
						{
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	private void HGMJLKIPJEB()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private bool HDOLPNBDHPA(int JFDBEBMJNEE, out int CDPOJFFCMJF)
	{
		CDPOJFFCMJF = -1;
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= MLGJEOAOKBD.Count)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("Index out of range.", transform);
			return false;
		}
		if (MLGJEOAOKBD.get_Item(JFDBEBMJNEE) == null)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("The InteractionTrigger in the list 'inContact' has been destroyed", transform);
			return false;
		}
		CDPOJFFCMJF = MLGJEOAOKBD.get_Item(JFDBEBMJNEE).CEICGJFFOKF(transform, FPSCamera, raycastHit);
		if (CDPOJFFCMJF == -1)
		{
			return false;
		}
		return true;
	}

	private void IAJOOEPBCPK()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public float OIKKCBJGPPP(FullBodyBipedEffector HPPGPPIBCAA)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return 0f;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				return GKILFHGNIPB[i].progress;
			}
		}
		return 0f;
	}

	private void IGPADECEPFN(FullBodyBipedEffector EFOLGKFBGPC, InteractionObject BJIKAOBMKOP)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public InteractionObject OHGONLDCPDL(FullBodyBipedEffector HPPGPPIBCAA)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return null;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				return GKILFHGNIPB[i].interactionObject;
			}
		}
		return null;
	}

	public void HNCPBCJFBKI()
	{
		if (AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			for (int i = 0; i < GKILFHGNIPB.Length; i++)
			{
				GKILFHGNIPB[i].FANBMNGPLKC();
			}
		}
	}

	public InteractionTarget[] ODJNMKGKELD()
	{
		InteractionTrigger.Range range = LBFJEOKMFJN();
		if (range == null)
		{
			return new InteractionTarget[0];
		}
		List<InteractionTarget> list = new List<InteractionTarget>();
		InteractionTrigger.Range.Interaction[] interactions = range.interactions;
		foreach (InteractionTrigger.Range.Interaction interaction in interactions)
		{
			FullBodyBipedEffector[] effectors = interaction.effectors;
			foreach (FullBodyBipedEffector hPPGPPIBCAA in effectors)
			{
				list.Add(interaction.interactionObject.JOIDHDMLHHC(hPPGPPIBCAA, this));
			}
		}
		return list.ToArray();
	}

	public bool ELEADFNHLHE(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP, bool HLJOCLGBCMH)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		if (BJIKAOBMKOP == null)
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				return GKILFHGNIPB[i].Start(BJIKAOBMKOP, targetTag, fadeInTime, HLJOCLGBCMH);
			}
		}
		return false;
	}

	public InteractionObject[] NKAAHLADKMD()
	{
		InteractionTrigger.Range range = LBFJEOKMFJN();
		if (range == null)
		{
			return new InteractionObject[0];
		}
		InteractionObject[] array = new InteractionObject[range.interactions.Length];
		for (int i = 0; i < range.interactions.Length; i++)
		{
			array[i] = range.interactions[i].interactionObject;
		}
		return array;
	}

	private void ENAIAKHJLIP()
	{
		if (!(fullBody == null))
		{
			lookAt.GBPPNNLMHFK();
			NKOPPMOGMOK();
		}
	}

	private void LPINDCJHFFH(FullBodyBipedEffector EFOLGKFBGPC, InteractionObject BJIKAOBMKOP)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public bool PKBCKJJBJNI(FullBodyBipedEffector HPPGPPIBCAA)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				return GKILFHGNIPB[i].EKELMLFAEFL();
			}
		}
		return false;
	}

	public void OnTriggerExit(Collider EPCMFJADIGC)
	{
		if (!(fullBody == null))
		{
			InteractionTrigger component = EPCMFJADIGC.GetComponent<InteractionTrigger>();
			if (!(component == null))
			{
				MLGJEOAOKBD.Remove(component);
			}
		}
	}

	public bool CLDMDHCNGBP(int JFDBEBMJNEE, bool HLJOCLGBCMH, out InteractionObject BJIKAOBMKOP)
	{
		BJIKAOBMKOP = null;
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		if (!CHJPDBJJOAK(JFDBEBMJNEE))
		{
			return false;
		}
		bool result = true;
		InteractionTrigger.Range range = GAECNJGBGHM.get_Item(JFDBEBMJNEE).ranges[GCKIEELJEEC.get_Item(JFDBEBMJNEE)];
		for (int i = 0; i < range.interactions.Length; i++)
		{
			for (int j = 0; j < range.interactions[i].effectors.Length; j++)
			{
				BJIKAOBMKOP = range.interactions[i].interactionObject;
				if (!ELEADFNHLHE(range.interactions[i].effectors[j], BJIKAOBMKOP, HLJOCLGBCMH))
				{
					result = false;
				}
			}
		}
		return result;
	}

	public bool BDDNBFDINKE()
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (!GKILFHGNIPB[i].isPaused)
			{
				continue;
			}
			for (int j = 0; j < GKILFHGNIPB.Length; j++)
			{
				if (j != i && GKILFHGNIPB[j].inInteraction && !GKILFHGNIPB[j].isPaused)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void MHLDOJEEPEP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void LHIBGANIPFO(FullBodyBipedEffector EFOLGKFBGPC, InteractionObject BJIKAOBMKOP)
	{
		lookAt.isPaused = true;
	}

	public InteractionObject GFHLGPBNECD()
	{
		InteractionTrigger.Range range = LBFJEOKMFJN();
		if (range == null)
		{
			return null;
		}
		return range.interactions[0].interactionObject;
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_system.html");
	}

	private void MHNBAGFBICG()
	{
		lookAt.MHNBAGFBICG();
	}

	private void AKOCGPOFNOJ()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
	}

	public InteractionTarget OCDOBFDAFBF()
	{
		InteractionTrigger.Range range = LBFJEOKMFJN();
		if (range == null)
		{
			return null;
		}
		return range.interactions[0].interactionObject.JOIDHDMLHHC(range.interactions[0].effectors[0], this);
	}

	private void MDNCLFHHLMF()
	{
		if (!(fullBody == null))
		{
			for (int i = 0; i < GKILFHGNIPB.Length; i++)
			{
				GKILFHGNIPB[i].MDNCLFHHLMF();
			}
			lookAt.KKEHKEPCMPO();
		}
	}

	public void PFKIDBMGDED()
	{
		if (AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			for (int i = 0; i < GKILFHGNIPB.Length; i++)
			{
				GKILFHGNIPB[i].EKELMLFAEFL();
			}
		}
	}

	public void HHBIKEHCDKD()
	{
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			GKILFHGNIPB[i].OFCHJEBIIKP();
		}
	}

	public bool CLDMDHCNGBP(int JFDBEBMJNEE, bool HLJOCLGBCMH, out InteractionTarget MOKPNNNAIBK)
	{
		MOKPNNNAIBK = null;
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		if (!CHJPDBJJOAK(JFDBEBMJNEE))
		{
			return false;
		}
		bool result = true;
		InteractionTrigger.Range range = GAECNJGBGHM.get_Item(JFDBEBMJNEE).ranges[GCKIEELJEEC.get_Item(JFDBEBMJNEE)];
		for (int i = 0; i < range.interactions.Length; i++)
		{
			for (int j = 0; j < range.interactions[i].effectors.Length; j++)
			{
				InteractionObject interactionObject = range.interactions[i].interactionObject;
				Transform transform = interactionObject.JOIDHDMLHHC(range.interactions[i].effectors[j], tag);
				if (transform != null)
				{
					MOKPNNNAIBK = transform.GetComponent<InteractionTarget>();
				}
				if (!ELEADFNHLHE(range.interactions[i].effectors[j], interactionObject, HLJOCLGBCMH))
				{
					result = false;
				}
			}
		}
		return result;
	}

	private bool CHJPDBJJOAK(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= GAECNJGBGHM.Count)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("Index out of range.", transform);
			return false;
		}
		if (GAECNJGBGHM.get_Item(JFDBEBMJNEE) == null)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("The InteractionTrigger in the list 'inContact' has been destroyed", transform);
			return false;
		}
		return true;
	}

	private void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying)
		{
			if (fullBody == null)
			{
				fullBody = GetComponent<FullBodyBipedIK>();
			}
			if (characterCollider == null)
			{
				characterCollider = GetComponent<Collider>();
			}
		}
	}

	public void Start()
	{
		if (fullBody == null)
		{
			fullBody = GetComponent<FullBodyBipedIK>();
		}
		if (fullBody == null)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("InteractionSystem can not find a FullBodyBipedIK component", transform);
			return;
		}
		IKSolverFullBodyBiped solver = fullBody.solver;
		solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(ENAIAKHJLIP));
		IKSolverFullBodyBiped solver2 = fullBody.solver;
		solver2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MDNCLFHHLMF));
		IKSolverFullBodyBiped solver3 = fullBody.solver;
		solver3.OnFixTransforms = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver3.OnFixTransforms, new IKSolver.BAOKIKPBPCC(MHNBAGFBICG));
		OnInteractionStart = (KOHCGGALAHG)Delegate.Combine(OnInteractionStart, new KOHCGGALAHG(KGJNGAGLCKA));
		OnInteractionPause = (KOHCGGALAHG)Delegate.Combine(OnInteractionPause, new KOHCGGALAHG(LHIBGANIPFO));
		OnInteractionResume = (KOHCGGALAHG)Delegate.Combine(OnInteractionResume, new KOHCGGALAHG(LPINDCJHFFH));
		OnInteractionStop = (KOHCGGALAHG)Delegate.Combine(OnInteractionStop, new KOHCGGALAHG(IGPADECEPFN));
		InteractionEffector[] gKILFHGNIPB = GKILFHGNIPB;
		for (int i = 0; i < gKILFHGNIPB.Length; i++)
		{
			gKILFHGNIPB[i].DIJEBFFMCGA(this);
		}
		GAECNJGBGHM = new List<InteractionTrigger>();
		EPCMFJADIGC = GetComponent<Collider>();
		IOPFNJGJAMJ();
		JOHCLJKEGLP = true;
	}

	private void CMNBNOJLENB()
	{
		if ((int)camRaycastLayers != -1 && !(FPSCamera == null))
		{
			Physics.Raycast(FPSCamera.position, FPSCamera.forward, out raycastHit, camRaycastDistance, camRaycastLayers);
		}
	}

	private void NGIJNJMLNGK()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
	}

	public void Update()
	{
		if (fullBody == null)
		{
			return;
		}
		IOPFNJGJAMJ();
		CMNBNOJLENB();
		GAECNJGBGHM.Clear();
		GCKIEELJEEC.Clear();
		for (int i = 0; i < MLGJEOAOKBD.Count; i++)
		{
			int CDPOJFFCMJF = -1;
			if (MLGJEOAOKBD.get_Item(i) != null && MLGJEOAOKBD.get_Item(i).gameObject.activeInHierarchy && HDOLPNBDHPA(i, out CDPOJFFCMJF))
			{
				GAECNJGBGHM.Add(MLGJEOAOKBD.get_Item(i));
				GCKIEELJEEC.Add(CDPOJFFCMJF);
			}
		}
		lookAt.Update();
	}

	private void NKOPPMOGMOK()
	{
		if (!(fullBody == null))
		{
			for (int i = 0; i < GKILFHGNIPB.Length; i++)
			{
				GKILFHGNIPB[i].Update(transform, speed);
			}
			for (int j = 0; j < GKILFHGNIPB.Length; j++)
			{
				GKILFHGNIPB[j].POHKNBMIBCE(resetToDefaultsSpeed * speed);
			}
		}
	}

	private void IOPFNJGJAMJ()
	{
		if (characterCollider == null)
		{
			characterCollider = EPCMFJADIGC;
		}
		if (characterCollider != null && characterCollider != EPCMFJADIGC)
		{
			if (characterCollider.GetComponent<TriggerEventBroadcaster>() == null)
			{
				characterCollider.gameObject.AddComponent<TriggerEventBroadcaster>().target = gameObject;
			}
			if (BGAHEEGMKIC != null && BGAHEEGMKIC != EPCMFJADIGC && BGAHEEGMKIC != characterCollider)
			{
				TriggerEventBroadcaster component = BGAHEEGMKIC.GetComponent<TriggerEventBroadcaster>();
				if (component != null)
				{
					UnityEngine.Object.Destroy(component);
				}
			}
		}
		BGAHEEGMKIC = characterCollider;
	}

	private void OnDestroy()
	{
		if (!(fullBody == null))
		{
			IKSolverFullBodyBiped solver = fullBody.solver;
			solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(ENAIAKHJLIP));
			IKSolverFullBodyBiped solver2 = fullBody.solver;
			solver2.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.BAOKIKPBPCC(MDNCLFHHLMF));
			IKSolverFullBodyBiped solver3 = fullBody.solver;
			solver3.OnFixTransforms = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver3.OnFixTransforms, new IKSolver.BAOKIKPBPCC(MHNBAGFBICG));
			OnInteractionStart = (KOHCGGALAHG)Delegate.Remove(OnInteractionStart, new KOHCGGALAHG(KGJNGAGLCKA));
			OnInteractionPause = (KOHCGGALAHG)Delegate.Remove(OnInteractionPause, new KOHCGGALAHG(LHIBGANIPFO));
			OnInteractionResume = (KOHCGGALAHG)Delegate.Remove(OnInteractionResume, new KOHCGGALAHG(LPINDCJHFFH));
			OnInteractionStop = (KOHCGGALAHG)Delegate.Remove(OnInteractionStop, new KOHCGGALAHG(IGPADECEPFN));
		}
	}

	private bool AFFJPPPMDLD(bool GFNKLLBLKLK)
	{
		if (fullBody == null)
		{
			if (GFNKLLBLKLK)
			{
				FBGGNGGLJNB.CMHFCBLMKEL("FBBIK is null. Will not update the InteractionSystem", transform);
			}
			return false;
		}
		if (!JOHCLJKEGLP)
		{
			if (GFNKLLBLKLK)
			{
				FBGGNGGLJNB.CMHFCBLMKEL("The InteractionSystem has not been initiated yet.", transform);
			}
			return false;
		}
		return true;
	}

	public int MNDIIJHEODH()
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return -1;
		}
		if (GAECNJGBGHM.Count == 0)
		{
			return -1;
		}
		if (GAECNJGBGHM.Count == 1)
		{
			return 0;
		}
		int result = -1;
		float num = float.PositiveInfinity;
		for (int i = 0; i < GAECNJGBGHM.Count; i++)
		{
			if (GAECNJGBGHM.get_Item(i) != null)
			{
				float num2 = Vector3.SqrMagnitude(GAECNJGBGHM.get_Item(i).transform.position - transform.position);
				if (num2 < num)
				{
					result = i;
					num = num2;
				}
			}
		}
		return result;
	}

	public bool CLDMDHCNGBP(int JFDBEBMJNEE, bool HLJOCLGBCMH)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		if (!CHJPDBJJOAK(JFDBEBMJNEE))
		{
			return false;
		}
		bool result = true;
		InteractionTrigger.Range range = GAECNJGBGHM.get_Item(JFDBEBMJNEE).ranges[GCKIEELJEEC.get_Item(JFDBEBMJNEE)];
		for (int i = 0; i < range.interactions.Length; i++)
		{
			for (int j = 0; j < range.interactions[i].effectors.Length; j++)
			{
				if (!ELEADFNHLHE(range.interactions[i].effectors[j], range.interactions[i].interactionObject, HLJOCLGBCMH))
				{
					result = false;
				}
			}
		}
		return result;
	}

	private void KGJNGAGLCKA(FullBodyBipedEffector EFOLGKFBGPC, InteractionObject BJIKAOBMKOP)
	{
		lookAt.OAAJJKFPAJA(BJIKAOBMKOP.CFGDGCENDIO, Time.time + BJIKAOBMKOP.JKGKBGCPPDN * 0.5f);
	}

	public bool HELIOOGDPCI(FullBodyBipedEffector HPPGPPIBCAA)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				return GKILFHGNIPB[i].FANBMNGPLKC();
			}
		}
		return false;
	}

	public float LEKCMEPFDOM()
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return 0f;
		}
		float num = 1f;
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].inInteraction)
			{
				float progress = GKILFHGNIPB[i].progress;
				if (progress > 0f && progress < num)
				{
					num = progress;
				}
			}
		}
		return num;
	}

	public InteractionTrigger.Range FBOGEBJAGII(int JFDBEBMJNEE)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return null;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= GCKIEELJEEC.Count)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("Index out of range.", transform);
			return null;
		}
		return GAECNJGBGHM.get_Item(JFDBEBMJNEE).ranges[GCKIEELJEEC.get_Item(JFDBEBMJNEE)];
	}

	public void OnTriggerEnter(Collider EPCMFJADIGC)
	{
		if (!(fullBody == null))
		{
			InteractionTrigger component = EPCMFJADIGC.GetComponent<InteractionTrigger>();
			if (!(component == null) && !MLGJEOAOKBD.Contains(component))
			{
				MLGJEOAOKBD.Add(component);
			}
		}
	}

	private void FMFIBHAFAHF()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public bool ADBEDPHHIAH(FullBodyBipedEffector HPPGPPIBCAA)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				return GKILFHGNIPB[i].OFCHJEBIIKP();
			}
		}
		return false;
	}

	private void GKCENPBOLHC()
	{
		Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
	}

	public bool NMAPMHOBNLF(FullBodyBipedEffector HPPGPPIBCAA)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				if (GKILFHGNIPB[i].inInteraction)
				{
					return !GKILFHGNIPB[i].isPaused;
				}
				return false;
			}
		}
		return false;
	}

	public bool GABIINNFGKN(FullBodyBipedEffector HPPGPPIBCAA)
	{
		if (!AFFJPPPMDLD(GFNKLLBLKLK: true))
		{
			return false;
		}
		for (int i = 0; i < GKILFHGNIPB.Length; i++)
		{
			if (GKILFHGNIPB[i].effectorType == HPPGPPIBCAA)
			{
				if (GKILFHGNIPB[i].inInteraction)
				{
					return GKILFHGNIPB[i].isPaused;
				}
				return false;
			}
		}
		return false;
	}
}
