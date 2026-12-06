using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class FBBIKHeadEffector : MonoBehaviour
{
	[Serializable]
	public class BendBone
	{
		[Tooltip("Assign spine and/or neck bones.")]
		public Transform transform;

		[Tooltip("The weight of rotating this bone.")]
		[Range(0f, 1f)]
		public float weight = 0.5f;

		private Quaternion defaultLocalRotation = Quaternion.identity;

		public void JFNAPJILEAK()
		{
			defaultLocalRotation = transform.localRotation;
		}

		public BendBone()
		{
		}

		public void KGADBPEOJDC()
		{
			transform.localRotation = defaultLocalRotation;
		}

		public BendBone(Transform PPJGFEAOAKE, float HKBKMKOIBMD)
		{
			transform = PPJGFEAOAKE;
			weight = HKBKMKOIBMD;
		}
	}

	[Tooltip("Reference to the FBBIK component.")]
	public FullBodyBipedIK ik;

	[PCJDMNDKGFL("Position")]
	[Range(0f, 1f)]
	[Tooltip("Master weight for positioning the head.")]
	public float positionWeight = 1f;

	[Range(0f, 1f)]
	[Tooltip("The weight of moving the body along with the head")]
	public float bodyWeight = 0.8f;

	[Range(0f, 1f)]
	[Tooltip("The weight of moving the thighs along with the head")]
	public float thighWeight = 0.8f;

	[Tooltip("If false, hands will not pull the head away if they are too far. Disabling this will improve performance significantly.")]
	public bool handsPullBody = true;

	[Tooltip("The weight of rotating the head bone after solving")]
	[Range(0f, 1f)]
	[PCJDMNDKGFL("Rotation")]
	public float rotationWeight;

	[Range(0f, 1f)]
	[Tooltip("Clamping the rotation of the body")]
	public float bodyClampWeight = 0.5f;

	[Range(0f, 1f)]
	[Tooltip("Clamping the rotation of the head")]
	public float headClampWeight = 0.5f;

	[Range(0f, 1f)]
	[Tooltip("The master weight of bending/twisting the spine to the rotation of the head effector. This is similar to CCD, but uses the rotation of the head effector not the position.")]
	public float bendWeight = 1f;

	[Tooltip("The bones to use for bending.")]
	public BendBone[] bendBones = new BendBone[0];

	[PCJDMNDKGFL("CCD")]
	[Tooltip("Optional. The master weight of the CCD (Cyclic Coordinate Descent) IK effect that bends the spine towards the head effector before FBBIK solves.")]
	[Range(0f, 1f)]
	public float CCDWeight = 1f;

	[Tooltip("The weight of rolling the bones in towards the target")]
	[Range(0f, 1f)]
	public float roll;

	[Range(0f, 1000f)]
	[Tooltip("Smoothing the CCD effect.")]
	public float damper = 500f;

	[Tooltip("Bones to use for the CCD pass. Assign spine and/or neck bones.")]
	public Transform[] CCDBones = new Transform[0];

	[PCJDMNDKGFL("Stretching")]
	[Tooltip("Stretching the spine/neck to help reach the target. This is useful for making sure the head stays locked relative to the VR headset. NB! Stretching is done after FBBIK has solved so if you have the hand effectors pinned and spine bones included in the 'Stretch Bones', the hands might become offset from their target positions.")]
	[Range(0f, 1f)]
	public float postStretchWeight = 1f;

	[Tooltip("Stretch magnitude limit.")]
	public float maxStretch = 0.1f;

	[Tooltip("If > 0, dampers the stretching effect.")]
	public float stretchDamper;

	[Tooltip("If true, will fix head position to this Transform no matter what. Good for making sure the head will not budge away from the VR headset")]
	public bool fixHead;

	[Tooltip("Bones to use for stretching. The more bones you add, the less noticable the effect.")]
	public Transform[] stretchBones = new Transform[0];

	[PCJDMNDKGFL("Chest Direction")]
	public Vector3 chestDirection = Vector3.forward;

	[Range(0f, 1f)]
	public float chestDirectionWeight = 1f;

	public Transform[] chestBones = new Transform[0];

	public IKSolver.BAOKIKPBPCC OnPostHeadEffectorFK;

	private Vector3 MKEMAJFGGCH;

	private Vector3 LDIELECIPGK;

	private Vector3 DCGNJIHNIFL;

	private Vector3 MJMCAIKMCCM;

	private Vector3 CNHDCPCHBMO;

	private Vector3 DKOJPFPPBBN;

	private Vector3 OLIPHFALAGG;

	private float IAPALBENIBB;

	private float JLLNOEDMNCJ;

	private float LNLNFOBOLOD;

	private Quaternion FMLMCOLMOEC;

	private Quaternion NDDPPIDOFHJ;

	private Quaternion[] MDBNHEOLPDI = new Quaternion[0];

	private Vector3 NIEJDHNJLCD;

	private Quaternion GLNIOEOPEFG;

	private Vector3[] EAOJBEPCKGH = new Vector3[0];

	private Quaternion[] NCIAEALOHPJ = new Quaternion[0];

	private Vector3[] KDOBLIFHNGD = new Vector3[0];

	private Quaternion[] AKGBIANLOHO = new Quaternion[0];

	private int MMJOIBEGCCE;

	private int FEHKGGDNHNH;

	private int BNKIIBDLDFE;

	private int FOFHDAHHIGI;

	private void OnDestroy()
	{
		if (ik != null)
		{
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPreRead = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPreRead, new IKSolver.BAOKIKPBPCC(PAAGMGMOHMH));
			IKSolverFullBodyBiped solver2 = ik.solver;
			solver2.OnPreIteration = (IKSolver.CBCHOOEKOCG)Delegate.Remove(solver2.OnPreIteration, new IKSolver.CBCHOOEKOCG(KNCGBJLFFOL));
			IKSolverFullBodyBiped solver3 = ik.solver;
			solver3.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver3.OnPostUpdate, new IKSolver.BAOKIKPBPCC(BCOLJDDDBOE));
			IKSolverFullBodyBiped solver4 = ik.solver;
			solver4.OnStoreDefaultLocalState = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver4.OnStoreDefaultLocalState, new IKSolver.BAOKIKPBPCC(DAIPNCIPEIO));
			IKSolverFullBodyBiped solver5 = ik.solver;
			solver5.OnFixTransforms = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver5.OnFixTransforms, new IKSolver.BAOKIKPBPCC(MHNBAGFBICG));
		}
	}

	private void KNCGBJLFFOL(int INAMPPGDMNH)
	{
		if (enabled && gameObject.activeInHierarchy && ik.solver.iterations != 0)
		{
			DKOJPFPPBBN = transform.position + (DKOJPFPPBBN - transform.position).normalized * JLLNOEDMNCJ;
			OLIPHFALAGG = transform.position + (OLIPHFALAGG - transform.position).normalized * LNLNFOBOLOD;
			JBAIHBCCAKG(ref DKOJPFPPBBN, ref OLIPHFALAGG, IAPALBENIBB);
			PKBEELJFKHJ(ik.solver.leftShoulderEffector, DKOJPFPPBBN, positionWeight * ik.solver.IKPositionWeight, ik.solver.leftShoulderEffector.positionOffset);
			PKBEELJFKHJ(ik.solver.rightShoulderEffector, OLIPHFALAGG, positionWeight * ik.solver.IKPositionWeight, ik.solver.rightShoulderEffector.positionOffset);
			Quaternion bHPNAHLMIHE = Quaternion.LookRotation(transform.position - DKOJPFPPBBN, OLIPHFALAGG - DKOJPFPPBBN);
			Quaternion quaternion = KHMMPHLJJLJ.BOBLJGPKCMG(FMLMCOLMOEC, bHPNAHLMIHE);
			Vector3 vector = quaternion * LDIELECIPGK;
			PKBEELJFKHJ(ik.solver.bodyEffector, transform.position + vector, positionWeight * ik.solver.IKPositionWeight, ik.solver.bodyEffector.positionOffset - ik.solver.pullBodyOffset);
			Quaternion quaternion2 = Quaternion.Lerp(Quaternion.identity, quaternion, thighWeight);
			Vector3 vector2 = quaternion2 * MJMCAIKMCCM;
			Vector3 vector3 = quaternion2 * CNHDCPCHBMO;
			PKBEELJFKHJ(ik.solver.leftThighEffector, transform.position + vector2, positionWeight * ik.solver.IKPositionWeight, ik.solver.bodyEffector.positionOffset - ik.solver.pullBodyOffset + ik.solver.leftThighEffector.positionOffset);
			PKBEELJFKHJ(ik.solver.rightThighEffector, transform.position + vector3, positionWeight * ik.solver.IKPositionWeight, ik.solver.bodyEffector.positionOffset - ik.solver.pullBodyOffset + ik.solver.rightThighEffector.positionOffset);
		}
	}

	private void Start()
	{
		IKSolverFullBodyBiped solver = ik.solver;
		solver.OnPreRead = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPreRead, new IKSolver.BAOKIKPBPCC(PAAGMGMOHMH));
		IKSolverFullBodyBiped solver2 = ik.solver;
		solver2.OnPreIteration = (IKSolver.CBCHOOEKOCG)Delegate.Combine(solver2.OnPreIteration, new IKSolver.CBCHOOEKOCG(KNCGBJLFFOL));
		IKSolverFullBodyBiped solver3 = ik.solver;
		solver3.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver3.OnPostUpdate, new IKSolver.BAOKIKPBPCC(BCOLJDDDBOE));
		IKSolverFullBodyBiped solver4 = ik.solver;
		solver4.OnStoreDefaultLocalState = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver4.OnStoreDefaultLocalState, new IKSolver.BAOKIKPBPCC(DAIPNCIPEIO));
		IKSolverFullBodyBiped solver5 = ik.solver;
		solver5.OnFixTransforms = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver5.OnFixTransforms, new IKSolver.BAOKIKPBPCC(MHNBAGFBICG));
		DAIPNCIPEIO();
		NDDPPIDOFHJ = Quaternion.Inverse(ik.references.root.rotation) * ik.references.head.rotation;
	}

	private void MHNBAGFBICG()
	{
		if (!enabled)
		{
			return;
		}
		BendBone[] array = bendBones;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.KGADBPEOJDC();
		}
		for (int j = 0; j < CCDBones.Length; j++)
		{
			if (CCDBones[j] != null)
			{
				CCDBones[j].localRotation = MDBNHEOLPDI[j];
			}
		}
		ik.references.head.localPosition = NIEJDHNJLCD;
		ik.references.head.localRotation = GLNIOEOPEFG;
		for (int k = 0; k < stretchBones.Length; k++)
		{
			if (stretchBones[k] != null)
			{
				stretchBones[k].localPosition = EAOJBEPCKGH[k];
				stretchBones[k].localRotation = NCIAEALOHPJ[k];
			}
		}
		for (int l = 0; l < chestBones.Length; l++)
		{
			if (chestBones[l] != null)
			{
				chestBones[l].localPosition = KDOBLIFHNGD[l];
				chestBones[l].localRotation = AKGBIANLOHO[l];
			}
		}
	}

	private void BCOLJDDDBOE()
	{
		if (enabled && gameObject.activeInHierarchy)
		{
			HHENJEHDPIL();
			Quaternion lLKOLAIIBDB = KHMMPHLJJLJ.BOBLJGPKCMG(ik.references.head.rotation, transform.rotation);
			lLKOLAIIBDB = KHMMPHLJJLJ.ECOOKIMEMOB(lLKOLAIIBDB, headClampWeight, 2);
			ik.references.head.rotation = Quaternion.Lerp(Quaternion.identity, lLKOLAIIBDB, rotationWeight * ik.solver.IKPositionWeight) * ik.references.head.rotation;
		}
	}

	private void MKEGPAHBPKP()
	{
		float num = chestDirectionWeight * ik.solver.IKPositionWeight;
		if (num <= 0f)
		{
			return;
		}
		bool HGLHDPELNPL = false;
		chestDirection = GABLKEBLHNF.JKNEANIFOHE(chestDirection, ik.references.root.forward, 0.45f, 2, out HGLHDPELNPL);
		if (!(chestDirection == Vector3.zero))
		{
			Quaternion b = Quaternion.FromToRotation(ik.references.root.forward, chestDirection);
			b = Quaternion.Lerp(Quaternion.identity, b, num * (1f / (float)chestBones.Length));
			Transform[] array = chestBones;
			foreach (Transform transform in array)
			{
				transform.rotation = b * transform.rotation;
			}
		}
	}

	private void PKBEELJFKHJ(IKEffector EFOLGKFBGPC, Vector3 OPADFCOKLIM, float HKBKMKOIBMD, Vector3 MKEMAJFGGCH)
	{
		EFOLGKFBGPC.HBHPEJABANN(ik.solver).solverPosition = Vector3.Lerp(EFOLGKFBGPC.HBHPEJABANN(ik.solver).solverPosition, OPADFCOKLIM + MKEMAJFGGCH, HKBKMKOIBMD);
	}

	private void JBAIHBCCAKG(ref Vector3 IFGBNJHLALG, ref Vector3 PDGHBPFFIJB, float GCGPLHDALHM)
	{
		Vector3 vector = PDGHBPFFIJB - IFGBNJHLALG;
		float magnitude = vector.magnitude;
		if (magnitude != GCGPLHDALHM && magnitude != 0f)
		{
			float num = 1f;
			num *= 1f - GCGPLHDALHM / magnitude;
			Vector3 vector2 = vector * num * 0.5f;
			IFGBNJHLALG += vector2;
			PDGHBPFFIJB -= vector2;
		}
	}

	private void DAIPNCIPEIO()
	{
		BendBone[] array = bendBones;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.JFNAPJILEAK();
		}
		MDBNHEOLPDI = new Quaternion[CCDBones.Length];
		for (int j = 0; j < CCDBones.Length; j++)
		{
			if (CCDBones[j] != null)
			{
				MDBNHEOLPDI[j] = CCDBones[j].localRotation;
			}
		}
		NIEJDHNJLCD = ik.references.head.localPosition;
		GLNIOEOPEFG = ik.references.head.localRotation;
		EAOJBEPCKGH = new Vector3[stretchBones.Length];
		NCIAEALOHPJ = new Quaternion[stretchBones.Length];
		for (int k = 0; k < stretchBones.Length; k++)
		{
			if (stretchBones[k] != null)
			{
				EAOJBEPCKGH[k] = stretchBones[k].localPosition;
				NCIAEALOHPJ[k] = stretchBones[k].localRotation;
			}
		}
		KDOBLIFHNGD = new Vector3[chestBones.Length];
		AKGBIANLOHO = new Quaternion[chestBones.Length];
		for (int l = 0; l < chestBones.Length; l++)
		{
			if (chestBones[l] != null)
			{
				KDOBLIFHNGD[l] = chestBones[l].localPosition;
				AKGBIANLOHO[l] = chestBones[l].localRotation;
			}
		}
		MMJOIBEGCCE = bendBones.Length;
		FEHKGGDNHNH = CCDBones.Length;
		BNKIIBDLDFE = stretchBones.Length;
		FOFHDAHHIGI = chestBones.Length;
	}

	private void AFGEDAPLCBI()
	{
		float num = bendWeight * ik.solver.IKPositionWeight;
		if (num <= 0f || bendBones.Length == 0)
		{
			return;
		}
		Quaternion lLKOLAIIBDB = transform.rotation * Quaternion.Inverse(ik.references.root.rotation * NDDPPIDOFHJ);
		lLKOLAIIBDB = KHMMPHLJJLJ.ECOOKIMEMOB(lLKOLAIIBDB, bodyClampWeight, 2);
		float num2 = 1f / (float)bendBones.Length;
		for (int i = 0; i < bendBones.Length; i++)
		{
			if (bendBones[i].transform != null)
			{
				bendBones[i].transform.rotation = Quaternion.Lerp(Quaternion.identity, lLKOLAIIBDB, num2 * bendBones[i].weight * num) * bendBones[i].transform.rotation;
			}
		}
	}

	private void PAAGMGMOHMH()
	{
		if (enabled && gameObject.activeInHierarchy && ik.solver.iterations != 0)
		{
			ik.solver.FABRIKPass = handsPullBody;
			if (MMJOIBEGCCE != bendBones.Length || FEHKGGDNHNH != CCDBones.Length || BNKIIBDLDFE != stretchBones.Length || FOFHDAHHIGI != chestBones.Length)
			{
				DAIPNCIPEIO();
			}
			MKEGPAHBPKP();
			AFGEDAPLCBI();
			MOAHFAKOOHM();
			MKEMAJFGGCH = transform.position - ik.references.head.position;
			IAPALBENIBB = Vector3.Distance(ik.references.leftUpperArm.position, ik.references.rightUpperArm.position);
			JLLNOEDMNCJ = Vector3.Distance(ik.references.head.position, ik.references.leftUpperArm.position);
			LNLNFOBOLOD = Vector3.Distance(ik.references.head.position, ik.references.rightUpperArm.position);
			LDIELECIPGK = ik.solver.rootNode.position - ik.references.head.position;
			MJMCAIKMCCM = ik.references.leftThigh.position - ik.references.head.position;
			CNHDCPCHBMO = ik.references.rightThigh.position - ik.references.head.position;
			DKOJPFPPBBN = ik.references.leftUpperArm.position + MKEMAJFGGCH * bodyWeight;
			OLIPHFALAGG = ik.references.rightUpperArm.position + MKEMAJFGGCH * bodyWeight;
			FMLMCOLMOEC = Quaternion.LookRotation(ik.references.head.position - ik.references.leftUpperArm.position, ik.references.rightUpperArm.position - ik.references.leftUpperArm.position);
			if (OnPostHeadEffectorFK != null)
			{
				OnPostHeadEffectorFK();
			}
		}
	}

	private void MOAHFAKOOHM()
	{
		float num = CCDWeight * ik.solver.IKPositionWeight;
		if (!(num <= 0f))
		{
			for (int num2 = CCDBones.Length - 1; num2 > -1; num2--)
			{
				Quaternion quaternion = Quaternion.FromToRotation(ik.references.head.position - CCDBones[num2].position, transform.position - CCDBones[num2].position) * CCDBones[num2].rotation;
				float num3 = Mathf.Lerp((CCDBones.Length - num2) / CCDBones.Length, 1f, roll);
				float num4 = Quaternion.Angle(Quaternion.identity, quaternion);
				num4 = Mathf.Lerp(0f, num4, (damper - num4) / damper);
				CCDBones[num2].rotation = Quaternion.RotateTowards(CCDBones[num2].rotation, quaternion, num4 * num * num3);
			}
		}
	}

	private void HHENJEHDPIL()
	{
		float num = postStretchWeight * ik.solver.IKPositionWeight;
		if (num > 0f)
		{
			Vector3 vector = Vector3.ClampMagnitude(transform.position - ik.references.head.position, maxStretch);
			vector *= num;
			stretchDamper = Mathf.Max(stretchDamper, 0f);
			if (stretchDamper > 0f)
			{
				vector /= (1f + vector.magnitude) * (1f + stretchDamper);
			}
			for (int i = 0; i < stretchBones.Length; i++)
			{
				if (stretchBones[i] != null)
				{
					stretchBones[i].position += vector / stretchBones.Length;
				}
			}
		}
		if (fixHead && ik.solver.IKPositionWeight > 0f)
		{
			ik.references.head.position = transform.position;
		}
	}
}
