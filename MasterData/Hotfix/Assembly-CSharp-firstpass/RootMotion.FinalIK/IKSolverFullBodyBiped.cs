using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverFullBodyBiped : IKSolverFullBody
{
	public Transform rootNode;

	[Range(0f, 1f)]
	public float spineStiffness = 0.5f;

	[Range(-1f, 1f)]
	public float pullBodyVertical = 0.5f;

	[Range(-1f, 1f)]
	public float pullBodyHorizontal;

	private Vector3 offset;

	public IKEffector bodyEffector => MFLOGMKLINF(FullBodyBipedEffector.Body);

	public IKEffector leftShoulderEffector => MFLOGMKLINF(FullBodyBipedEffector.LeftShoulder);

	public IKEffector rightShoulderEffector => MFLOGMKLINF(FullBodyBipedEffector.RightShoulder);

	public IKEffector leftThighEffector => MFLOGMKLINF(FullBodyBipedEffector.LeftThigh);

	public IKEffector rightThighEffector => MFLOGMKLINF(FullBodyBipedEffector.RightThigh);

	public IKEffector leftHandEffector => MFLOGMKLINF(FullBodyBipedEffector.LeftHand);

	public IKEffector rightHandEffector => MFLOGMKLINF(FullBodyBipedEffector.RightHand);

	public IKEffector leftFootEffector => MFLOGMKLINF(FullBodyBipedEffector.LeftFoot);

	public IKEffector rightFootEffector => MFLOGMKLINF(FullBodyBipedEffector.RightFoot);

	public FBIKChain leftArmChain => chain[1];

	public FBIKChain rightArmChain => chain[2];

	public FBIKChain leftLegChain => chain[3];

	public FBIKChain rightLegChain => chain[4];

	public IKMappingLimb leftArmMapping => limbMappings[0];

	public IKMappingLimb rightArmMapping => limbMappings[1];

	public IKMappingLimb leftLegMapping => limbMappings[2];

	public IKMappingLimb rightLegMapping => limbMappings[3];

	public IKMappingBone headMapping
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xA8*/;
		}
	}

	public Vector3 pullBodyOffset { get; private set; }

	private static Transform OHOLFEKAIHO(BipedReferences OMAPICLAIFM)
	{
		if (OMAPICLAIFM.rightUpperArm == null)
		{
			return null;
		}
		if (!IFJABGMAMOB(OMAPICLAIFM.spine, OMAPICLAIFM.rightUpperArm.parent))
		{
			return OMAPICLAIFM.rightUpperArm.parent;
		}
		return null;
	}

	public void JHJFFPKMLCH(BipedLimbOrientations BPHHALPPCME)
	{
		HNGHAGEKLGD(FullBodyBipedChain.LeftArm, BPHHALPPCME.leftArm);
		HNGHAGEKLGD(FullBodyBipedChain.RightArm, BPHHALPPCME.rightArm);
		HNGHAGEKLGD(FullBodyBipedChain.LeftLeg, BPHHALPPCME.leftLeg);
		HNGHAGEKLGD(FullBodyBipedChain.RightLeg, BPHHALPPCME.rightLeg);
	}

	public void BFKEAAKHPGA(BipedReferences OMAPICLAIFM, Transform GCAAMNGALLL = null)
	{
		root = OMAPICLAIFM.root;
		if (GCAAMNGALLL == null)
		{
			GCAAMNGALLL = OGAEJHLJEKD(OMAPICLAIFM);
		}
		rootNode = GCAAMNGALLL;
		if (chain == null || chain.Length != 5)
		{
			chain = new FBIKChain[5];
		}
		for (int i = 0; i < chain.Length; i++)
		{
			if (chain[i] == null)
			{
				chain[i] = new FBIKChain();
			}
		}
		chain[0].pin = 0f;
		chain[0].ANLDEPCABGM(GCAAMNGALLL);
		chain[0].children = new int[4] { 1, 2, 3, 4 };
		chain[1].ANLDEPCABGM(OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.leftForearm, OMAPICLAIFM.leftHand);
		chain[2].ANLDEPCABGM(OMAPICLAIFM.rightUpperArm, OMAPICLAIFM.rightForearm, OMAPICLAIFM.rightHand);
		chain[3].ANLDEPCABGM(OMAPICLAIFM.leftThigh, OMAPICLAIFM.leftCalf, OMAPICLAIFM.leftFoot);
		chain[4].ANLDEPCABGM(OMAPICLAIFM.rightThigh, OMAPICLAIFM.rightCalf, OMAPICLAIFM.rightFoot);
		if (effectors.Length != 9)
		{
			effectors = new IKEffector[9]
			{
				new IKEffector(),
				new IKEffector(),
				new IKEffector(),
				new IKEffector(),
				new IKEffector(),
				new IKEffector(),
				new IKEffector(),
				new IKEffector(),
				new IKEffector()
			};
		}
		effectors[0].bone = GCAAMNGALLL;
		effectors[0].childBones = new Transform[2] { OMAPICLAIFM.leftThigh, OMAPICLAIFM.rightThigh };
		effectors[1].bone = OMAPICLAIFM.leftUpperArm;
		effectors[2].bone = OMAPICLAIFM.rightUpperArm;
		effectors[3].bone = OMAPICLAIFM.leftThigh;
		effectors[4].bone = OMAPICLAIFM.rightThigh;
		effectors[5].bone = OMAPICLAIFM.leftHand;
		effectors[6].bone = OMAPICLAIFM.rightHand;
		effectors[7].bone = OMAPICLAIFM.leftFoot;
		effectors[8].bone = OMAPICLAIFM.rightFoot;
		effectors[5].planeBone1 = OMAPICLAIFM.leftUpperArm;
		effectors[5].planeBone2 = OMAPICLAIFM.rightUpperArm;
		effectors[5].planeBone3 = GCAAMNGALLL;
		effectors[6].planeBone1 = OMAPICLAIFM.rightUpperArm;
		effectors[6].planeBone2 = OMAPICLAIFM.leftUpperArm;
		effectors[6].planeBone3 = GCAAMNGALLL;
		effectors[7].planeBone1 = OMAPICLAIFM.leftThigh;
		effectors[7].planeBone2 = OMAPICLAIFM.rightThigh;
		effectors[7].planeBone3 = GCAAMNGALLL;
		effectors[8].planeBone1 = OMAPICLAIFM.rightThigh;
		effectors[8].planeBone2 = OMAPICLAIFM.leftThigh;
		effectors[8].planeBone3 = GCAAMNGALLL;
		chain[0].childConstraints = new FBIKChain.ChildConstraint[4]
		{
			new FBIKChain.ChildConstraint(OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.rightThigh, 0f, 1f),
			new FBIKChain.ChildConstraint(OMAPICLAIFM.rightUpperArm, OMAPICLAIFM.leftThigh, 0f, 1f),
			new FBIKChain.ChildConstraint(OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.rightUpperArm),
			new FBIKChain.ChildConstraint(OMAPICLAIFM.leftThigh, OMAPICLAIFM.rightThigh)
		};
		Transform[] array = new Transform[OMAPICLAIFM.spine.Length + 1];
		array[0] = OMAPICLAIFM.pelvis;
		for (int j = 0; j < OMAPICLAIFM.spine.Length; j++)
		{
			array[j + 1] = OMAPICLAIFM.spine[j];
		}
		if (spineMapping == null)
		{
			spineMapping = new IKMappingSpine();
			spineMapping.iterations = 3;
		}
		spineMapping.MNIFFBEPLKJ(array, OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.rightUpperArm, OMAPICLAIFM.leftThigh, OMAPICLAIFM.rightThigh);
		int num = ((OMAPICLAIFM.head != null) ? 1 : 0);
		if (boneMappings.Length != num)
		{
			boneMappings = new IKMappingBone[num];
			for (int k = 0; k < boneMappings.Length; k++)
			{
				boneMappings[k] = new IKMappingBone();
			}
			if (num == 1)
			{
				boneMappings[0].maintainRotationWeight = 0f;
			}
		}
		if (boneMappings.Length != 0)
		{
			boneMappings[0].bone = OMAPICLAIFM.head;
		}
		if (limbMappings.Length != 4)
		{
			limbMappings = new IKMappingLimb[4]
			{
				new IKMappingLimb(),
				new IKMappingLimb(),
				new IKMappingLimb(),
				new IKMappingLimb()
			};
			limbMappings[2].maintainRotationWeight = 1f;
			limbMappings[3].maintainRotationWeight = 1f;
		}
		limbMappings[0].MNIFFBEPLKJ(OMAPICLAIFM.leftUpperArm, OMAPICLAIFM.leftForearm, OMAPICLAIFM.leftHand, PGGJOCEDKIN(OMAPICLAIFM));
		limbMappings[1].MNIFFBEPLKJ(OMAPICLAIFM.rightUpperArm, OMAPICLAIFM.rightForearm, OMAPICLAIFM.rightHand, OHOLFEKAIHO(OMAPICLAIFM));
		limbMappings[2].MNIFFBEPLKJ(OMAPICLAIFM.leftThigh, OMAPICLAIFM.leftCalf, OMAPICLAIFM.leftFoot);
		limbMappings[3].MNIFFBEPLKJ(OMAPICLAIFM.rightThigh, OMAPICLAIFM.rightCalf, OMAPICLAIFM.rightFoot);
		if (Application.isPlaying)
		{
			DIJEBFFMCGA(OMAPICLAIFM.root);
		}
	}

	public IKMappingSpine HLAOPLJGJHC()
	{
		return spineMapping;
	}

	private Vector3 DCGGHPONDEN()
	{
		Vector3 vector = Vector3.zero + ICIIIFMDEDM(leftHandEffector, leftArmChain, Vector3.zero) * Mathf.Clamp(leftHandEffector.positionWeight, 0f, 1f);
		return vector + ICIIIFMDEDM(rightHandEffector, rightArmChain, vector) * Mathf.Clamp(rightHandEffector.positionWeight, 0f, 1f);
	}

	public FBIKChain KGDIFAOBBJA(FullBodyBipedEffector EFOLGKFBGPC)
	{
		return EFOLGKFBGPC switch
		{
			FullBodyBipedEffector.Body => chain[0], 
			FullBodyBipedEffector.LeftShoulder => chain[1], 
			FullBodyBipedEffector.RightShoulder => chain[2], 
			FullBodyBipedEffector.LeftThigh => chain[3], 
			FullBodyBipedEffector.RightThigh => chain[4], 
			FullBodyBipedEffector.LeftHand => chain[1], 
			FullBodyBipedEffector.RightHand => chain[2], 
			FullBodyBipedEffector.LeftFoot => chain[3], 
			FullBodyBipedEffector.RightFoot => chain[4], 
			_ => null, 
		};
	}

	private void HNGHAGEKLGD(FullBodyBipedChain HIHEBIDDNAP, BipedLimbOrientations.LimbOrientation BODNBOMJLNE)
	{
		if (HIHEBIDDNAP == FullBodyBipedChain.LeftArm || HIHEBIDDNAP == FullBodyBipedChain.RightArm)
		{
			NCALEGBDMFE(HIHEBIDDNAP).HNGHAGEKLGD(-BODNBOMJLNE.upperBoneForwardAxis, -BODNBOMJLNE.lowerBoneForwardAxis, -BODNBOMJLNE.lastBoneLeftAxis);
			ADCJAMCMMKC(HIHEBIDDNAP).HNGHAGEKLGD(-BODNBOMJLNE.upperBoneForwardAxis, -BODNBOMJLNE.lowerBoneForwardAxis);
		}
		else
		{
			NCALEGBDMFE(HIHEBIDDNAP).HNGHAGEKLGD(BODNBOMJLNE.upperBoneForwardAxis, BODNBOMJLNE.lowerBoneForwardAxis, BODNBOMJLNE.lastBoneLeftAxis);
			ADCJAMCMMKC(HIHEBIDDNAP).HNGHAGEKLGD(BODNBOMJLNE.upperBoneForwardAxis, BODNBOMJLNE.lowerBoneForwardAxis);
		}
	}

	public IKMappingLimb ADCJAMCMMKC(FullBodyBipedEffector EFOLGKFBGPC)
	{
		return EFOLGKFBGPC switch
		{
			FullBodyBipedEffector.LeftShoulder => limbMappings[0], 
			FullBodyBipedEffector.RightShoulder => limbMappings[1], 
			FullBodyBipedEffector.LeftThigh => limbMappings[2], 
			FullBodyBipedEffector.RightThigh => limbMappings[3], 
			FullBodyBipedEffector.LeftHand => limbMappings[0], 
			FullBodyBipedEffector.RightHand => limbMappings[1], 
			FullBodyBipedEffector.LeftFoot => limbMappings[2], 
			FullBodyBipedEffector.RightFoot => limbMappings[3], 
			_ => null, 
		};
	}

	public static Transform OGAEJHLJEKD(BipedReferences OMAPICLAIFM)
	{
		if (!OMAPICLAIFM.isFilled)
		{
			return null;
		}
		if (OMAPICLAIFM.spine.Length < 1)
		{
			return null;
		}
		int num = OMAPICLAIFM.spine.Length;
		if (num == 1)
		{
			return OMAPICLAIFM.spine[0];
		}
		Vector3 vector = Vector3.Lerp(OMAPICLAIFM.leftThigh.position, OMAPICLAIFM.rightThigh.position, 0.5f);
		Vector3 onNormal = Vector3.Lerp(OMAPICLAIFM.leftUpperArm.position, OMAPICLAIFM.rightUpperArm.position, 0.5f) - vector;
		float magnitude = onNormal.magnitude;
		if (OMAPICLAIFM.spine.Length < 2)
		{
			return OMAPICLAIFM.spine[0];
		}
		int num2 = 0;
		for (int i = 1; i < num; i++)
		{
			Vector3 vector2 = Vector3.Project(OMAPICLAIFM.spine[i].position - vector, onNormal);
			if (Vector3.Dot(vector2.normalized, onNormal.normalized) > 0f && vector2.magnitude / magnitude < 0.5f)
			{
				num2 = i;
			}
		}
		return OMAPICLAIFM.spine[num2];
	}

	public FBIKChain KGDIFAOBBJA(FullBodyBipedChain EPCMFJADIGC)
	{
		return EPCMFJADIGC switch
		{
			FullBodyBipedChain.LeftArm => chain[1], 
			FullBodyBipedChain.RightArm => chain[2], 
			FullBodyBipedChain.LeftLeg => chain[3], 
			FullBodyBipedChain.RightLeg => chain[4], 
			_ => null, 
		};
	}

	public IKMappingLimb ADCJAMCMMKC(FullBodyBipedChain HIHEBIDDNAP)
	{
		return HIHEBIDDNAP switch
		{
			FullBodyBipedChain.LeftArm => limbMappings[0], 
			FullBodyBipedChain.RightArm => limbMappings[1], 
			FullBodyBipedChain.LeftLeg => limbMappings[2], 
			FullBodyBipedChain.RightLeg => limbMappings[3], 
			_ => null, 
		};
	}

	public IKEffector MFLOGMKLINF(FullBodyBipedEffector EFOLGKFBGPC)
	{
		return EFOLGKFBGPC switch
		{
			FullBodyBipedEffector.Body => effectors[0], 
			FullBodyBipedEffector.LeftShoulder => effectors[1], 
			FullBodyBipedEffector.RightShoulder => effectors[2], 
			FullBodyBipedEffector.LeftThigh => effectors[3], 
			FullBodyBipedEffector.RightThigh => effectors[4], 
			FullBodyBipedEffector.LeftHand => effectors[5], 
			FullBodyBipedEffector.RightHand => effectors[6], 
			FullBodyBipedEffector.LeftFoot => effectors[7], 
			FullBodyBipedEffector.RightFoot => effectors[8], 
			_ => null, 
		};
	}

	public IKEffector OMBGDBFDBAJ(FullBodyBipedChain EPCMFJADIGC)
	{
		return EPCMFJADIGC switch
		{
			FullBodyBipedChain.LeftArm => effectors[5], 
			FullBodyBipedChain.RightArm => effectors[6], 
			FullBodyBipedChain.LeftLeg => effectors[7], 
			FullBodyBipedChain.RightLeg => effectors[8], 
			_ => null, 
		};
	}

	public IKConstraintBend NCALEGBDMFE(FullBodyBipedChain LHIGPKBPGOM)
	{
		return LHIGPKBPGOM switch
		{
			FullBodyBipedChain.LeftArm => chain[1].bendConstraint, 
			FullBodyBipedChain.RightArm => chain[2].bendConstraint, 
			FullBodyBipedChain.LeftLeg => chain[3].bendConstraint, 
			FullBodyBipedChain.RightLeg => chain[4].bendConstraint, 
			_ => null, 
		};
	}

	public IKMappingBone FHIIAPAKJEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xA8*/;
	}

	private static Transform PGGJOCEDKIN(BipedReferences OMAPICLAIFM)
	{
		if (OMAPICLAIFM.leftUpperArm == null)
		{
			return null;
		}
		if (!IFJABGMAMOB(OMAPICLAIFM.spine, OMAPICLAIFM.leftUpperArm.parent))
		{
			return OMAPICLAIFM.leftUpperArm.parent;
		}
		return null;
	}

	private void KLKMJGGNPBM()
	{
		if (iterations >= 1 && (pullBodyVertical != 0f || pullBodyHorizontal != 0f))
		{
			Vector3 nECKPKCEBJM = DCGGHPONDEN();
			pullBodyOffset = GABLKEBLHNF.KGPBPOKPDNF(nECKPKCEBJM, root.up, pullBodyVertical) + GABLKEBLHNF.LJFPOOKIIOM(nECKPKCEBJM, root.up, pullBodyHorizontal);
			bodyEffector.positionOffset += pullBodyOffset;
		}
	}

	private Vector3 ICIIIFMDEDM(IKEffector EFOLGKFBGPC, FBIKChain PEMLGJCHDJH, Vector3 MKEMAJFGGCH)
	{
		Vector3 vector = EFOLGKFBGPC.position - (PEMLGJCHDJH.nodes[0].transform.position + MKEMAJFGGCH);
		float num = PEMLGJCHDJH.nodes[0].length + PEMLGJCHDJH.nodes[1].length;
		float magnitude = vector.magnitude;
		if (magnitude < num)
		{
			return Vector3.zero;
		}
		float num2 = magnitude - num;
		return vector / magnitude * num2;
	}

	private static bool IFJABGMAMOB(Transform[] GNCIPBELLEF, Transform PPJGFEAOAKE)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i] == PPJGFEAOAKE)
			{
				return true;
			}
		}
		return false;
	}

	protected override void APHLDNFAHJM()
	{
		for (int i = 0; i < effectors.Length; i++)
		{
			effectors[i].DNFIHBMBEFE();
		}
		KLKMJGGNPBM();
		float pushElasticity = Mathf.Clamp(1f - spineStiffness, 0f, 1f);
		chain[0].childConstraints[0].pushElasticity = pushElasticity;
		chain[0].childConstraints[1].pushElasticity = pushElasticity;
		base.APHLDNFAHJM();
	}

	protected override void OBGGBPIMNFA()
	{
		if (iterations > 0)
		{
			chain[1].bendConstraint.rotationOffset = leftHandEffector.planeRotationOffset;
			chain[2].bendConstraint.rotationOffset = rightHandEffector.planeRotationOffset;
			chain[3].bendConstraint.rotationOffset = leftFootEffector.planeRotationOffset;
			chain[4].bendConstraint.rotationOffset = rightFootEffector.planeRotationOffset;
		}
		else
		{
			offset = Vector3.Lerp(effectors[0].positionOffset, effectors[0].position - (effectors[0].bone.position + effectors[0].positionOffset), effectors[0].positionWeight);
			for (int i = 0; i < 5; i++)
			{
				effectors[i].HBHPEJABANN(this).solverPosition += offset;
			}
		}
		base.OBGGBPIMNFA();
	}

	protected override void AAOKGCFKMGK()
	{
		if (iterations == 0)
		{
			spineMapping.spineBones[0].position += offset;
		}
		base.AAOKGCFKMGK();
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (!base.AFFJPPPMDLD(ref DKMPBDOFJNA))
		{
			return false;
		}
		if (rootNode == null)
		{
			DKMPBDOFJNA = "Root Node bone is null. FBBIK will not initiate.";
			return false;
		}
		if (chain.Length != 5 || chain[0].nodes.Length != 1 || chain[1].nodes.Length != 3 || chain[2].nodes.Length != 3 || chain[3].nodes.Length != 3 || chain[4].nodes.Length != 3 || effectors.Length != 9 || limbMappings.Length != 4)
		{
			DKMPBDOFJNA = "Invalid FBBIK setup. Please right-click on the component header and select 'Reinitiate'.";
			return false;
		}
		return true;
	}

	public void OGBFNIHOIMC(FullBodyBipedEffector EFOLGKFBGPC, float EHHLDMIAAIA, float CALIMNGJKGC)
	{
		MFLOGMKLINF(EFOLGKFBGPC).positionWeight = Mathf.Clamp(EHHLDMIAAIA, 0f, 1f);
		MFLOGMKLINF(EFOLGKFBGPC).rotationWeight = Mathf.Clamp(CALIMNGJKGC, 0f, 1f);
	}

	public void JIPOMKIBIBI(FullBodyBipedChain EPCMFJADIGC, float EIMLKJLDPKF, float AKCEOOJOKNF = 0f)
	{
		KGDIFAOBBJA(EPCMFJADIGC).pull = EIMLKJLDPKF;
		KGDIFAOBBJA(EPCMFJADIGC).reach = AKCEOOJOKNF;
	}
}
