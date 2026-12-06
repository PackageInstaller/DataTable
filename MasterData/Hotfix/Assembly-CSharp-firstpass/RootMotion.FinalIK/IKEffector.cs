using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKEffector
{
	public Transform bone;

	public Transform target;

	[Range(0f, 1f)]
	public float positionWeight;

	[Range(0f, 1f)]
	public float rotationWeight;

	public Vector3 position = Vector3.zero;

	public Quaternion rotation = Quaternion.identity;

	public Vector3 positionOffset;

	public bool effectChildNodes = true;

	[Range(0f, 1f)]
	public float maintainRelativePositionWeight;

	public Transform[] childBones = new Transform[0];

	public Transform planeBone1;

	public Transform planeBone2;

	public Transform planeBone3;

	public Quaternion planeRotationOffset = Quaternion.identity;

	private float posW;

	private float rotW;

	private Vector3[] localPositions = new Vector3[0];

	private bool usePlaneNodes;

	private Quaternion animatedPlaneRotation = Quaternion.identity;

	private Vector3 animatedPosition;

	private bool firstUpdate;

	private int chainIndex = -1;

	private int nodeIndex = -1;

	private int plane1ChainIndex;

	private int plane1NodeIndex = -1;

	private int plane2ChainIndex = -1;

	private int plane2NodeIndex = -1;

	private int plane3ChainIndex = -1;

	private int plane3NodeIndex = -1;

	private int[] childChainIndexes = new int[0];

	private int[] childNodeIndexes = new int[0];

	public bool isEndEffector { get; private set; }

	public void FLBAPEFKBJC(float EHHLDMIAAIA, float CALIMNGJKGC)
	{
		position = bone.position;
		positionWeight = Mathf.Clamp(EHHLDMIAAIA, 0f, 1f);
		rotation = bone.rotation;
		rotationWeight = Mathf.Clamp(CALIMNGJKGC, 0f, 1f);
	}

	private Quaternion LBLAGEONMOF(IKSolverFullBody NJJAAKBPFPF)
	{
		Vector3 solverPosition = NJJAAKBPFPF.HBHPEJABANN(plane1ChainIndex, plane1NodeIndex).solverPosition;
		Vector3 solverPosition2 = NJJAAKBPFPF.HBHPEJABANN(plane2ChainIndex, plane2NodeIndex).solverPosition;
		Vector3 solverPosition3 = NJJAAKBPFPF.HBHPEJABANN(plane3ChainIndex, plane3NodeIndex).solverPosition;
		Vector3 vector = solverPosition2 - solverPosition;
		Vector3 upwards = solverPosition3 - solverPosition;
		if (vector == Vector3.zero)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("Make sure you are not placing 2 or more FBBIK effectors of the same chain to exactly the same position.", bone);
			return Quaternion.identity;
		}
		return Quaternion.LookRotation(vector, upwards);
	}

	public IKEffector()
	{
	}

	public void JIGMAHGCBPJ()
	{
		positionOffset = Vector3.zero;
	}

	public IKEffector(Transform AJLOLMHNIPN, Transform[] DJCCKDBMDGN)
	{
		bone = AJLOLMHNIPN;
		childBones = DJCCKDBMDGN;
	}

	public void DIJEBFFMCGA(IKSolverFullBody NJJAAKBPFPF)
	{
		position = bone.position;
		rotation = bone.rotation;
		animatedPlaneRotation = Quaternion.identity;
		NJJAAKBPFPF.JPGADFPFHHD(bone, out chainIndex, out nodeIndex);
		childChainIndexes = new int[childBones.Length];
		childNodeIndexes = new int[childBones.Length];
		for (int i = 0; i < childBones.Length; i++)
		{
			NJJAAKBPFPF.JPGADFPFHHD(childBones[i], out childChainIndexes[i], out childNodeIndexes[i]);
		}
		localPositions = new Vector3[childBones.Length];
		usePlaneNodes = false;
		if (planeBone1 != null)
		{
			NJJAAKBPFPF.JPGADFPFHHD(planeBone1, out plane1ChainIndex, out plane1NodeIndex);
			if (planeBone2 != null)
			{
				NJJAAKBPFPF.JPGADFPFHHD(planeBone2, out plane2ChainIndex, out plane2NodeIndex);
				if (planeBone3 != null)
				{
					NJJAAKBPFPF.JPGADFPFHHD(planeBone3, out plane3ChainIndex, out plane3NodeIndex);
					usePlaneNodes = true;
				}
			}
			isEndEffector = true;
		}
		else
		{
			isEndEffector = false;
		}
	}

	public bool AFFJPPPMDLD(IKSolver NJJAAKBPFPF, ref string DKMPBDOFJNA)
	{
		if (bone == null)
		{
			DKMPBDOFJNA = "IK Effector bone is null.";
			return false;
		}
		if (NJJAAKBPFPF.GNGLOGNENCG(bone) == null)
		{
			DKMPBDOFJNA = "IK Effector is referencing to a bone '" + bone.name + "' that does not excist in the Node Chain.";
			return false;
		}
		Transform[] array = childBones;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == null)
			{
				DKMPBDOFJNA = "IK Effector contains a null reference.";
				return false;
			}
		}
		array = childBones;
		foreach (Transform transform in array)
		{
			if (NJJAAKBPFPF.GNGLOGNENCG(transform) == null)
			{
				DKMPBDOFJNA = "IK Effector is referencing to a bone '" + transform.name + "' that does not excist in the Node Chain.";
				return false;
			}
		}
		if (planeBone1 != null && NJJAAKBPFPF.GNGLOGNENCG(planeBone1) == null)
		{
			DKMPBDOFJNA = "IK Effector is referencing to a bone '" + planeBone1.name + "' that does not excist in the Node Chain.";
			return false;
		}
		if (planeBone2 != null && NJJAAKBPFPF.GNGLOGNENCG(planeBone2) == null)
		{
			DKMPBDOFJNA = "IK Effector is referencing to a bone '" + planeBone2.name + "' that does not excist in the Node Chain.";
			return false;
		}
		if (planeBone3 != null && NJJAAKBPFPF.GNGLOGNENCG(planeBone3) == null)
		{
			DKMPBDOFJNA = "IK Effector is referencing to a bone '" + planeBone3.name + "' that does not excist in the Node Chain.";
			return false;
		}
		return true;
	}

	public IKSolver.Node HBHPEJABANN(IKSolverFullBody NJJAAKBPFPF)
	{
		return NJJAAKBPFPF.chain[chainIndex].nodes[nodeIndex];
	}

	public void DNFIHBMBEFE()
	{
		if (!(target == null))
		{
			position = target.position;
			rotation = target.rotation;
		}
	}

	public void CLHDFAJKKFA(IKSolverFullBody NJJAAKBPFPF)
	{
		positionWeight = Mathf.Clamp(positionWeight, 0f, 1f);
		rotationWeight = Mathf.Clamp(rotationWeight, 0f, 1f);
		maintainRelativePositionWeight = Mathf.Clamp(maintainRelativePositionWeight, 0f, 1f);
		posW = positionWeight * NJJAAKBPFPF.IKPositionWeight;
		rotW = rotationWeight * NJJAAKBPFPF.IKPositionWeight;
		NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).effectorPositionWeight = posW;
		NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).effectorRotationWeight = rotW;
		NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).solverRotation = rotation;
		if (float.IsInfinity(positionOffset.x) || float.IsInfinity(positionOffset.y) || float.IsInfinity(positionOffset.z))
		{
			Debug.LogError("Invalid IKEffector.positionOffset (contains Infinity)! Please make sure not to set IKEffector.positionOffset to infinite values.", bone);
		}
		if (float.IsNaN(positionOffset.x) || float.IsNaN(positionOffset.y) || float.IsNaN(positionOffset.z))
		{
			Debug.LogError("Invalid IKEffector.positionOffset (contains NaN)! Please make sure not to set IKEffector.positionOffset to NaN values.", bone);
		}
		if (positionOffset.sqrMagnitude > 1E+10f)
		{
			Debug.LogError("Additive effector positionOffset detected in Full Body IK (extremely large value). Make sure you are not circularily adding to effector positionOffset each frame.", bone);
		}
		if (float.IsInfinity(position.x) || float.IsInfinity(position.y) || float.IsInfinity(position.z))
		{
			Debug.LogError("Invalid IKEffector.position (contains Infinity)!");
		}
		NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).offset += positionOffset * NJJAAKBPFPF.IKPositionWeight;
		if (effectChildNodes && NJJAAKBPFPF.iterations > 0)
		{
			for (int i = 0; i < childBones.Length; i++)
			{
				localPositions[i] = childBones[i].transform.position - bone.transform.position;
				NJJAAKBPFPF.HBHPEJABANN(childChainIndexes[i], childNodeIndexes[i]).offset += positionOffset * NJJAAKBPFPF.IKPositionWeight;
			}
		}
		if (usePlaneNodes && maintainRelativePositionWeight > 0f)
		{
			animatedPlaneRotation = Quaternion.LookRotation(planeBone2.position - planeBone1.position, planeBone3.position - planeBone1.position);
		}
		firstUpdate = true;
	}

	private Vector3 DIGBPALPCIE(IKSolverFullBody NJJAAKBPFPF, out Quaternion PHICPDICIBJ)
	{
		PHICPDICIBJ = Quaternion.identity;
		if (!isEndEffector)
		{
			return NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).solverPosition;
		}
		if (maintainRelativePositionWeight <= 0f)
		{
			return animatedPosition;
		}
		Vector3 vector = bone.position;
		Vector3 vector2 = vector - planeBone1.position;
		PHICPDICIBJ = LBLAGEONMOF(NJJAAKBPFPF) * Quaternion.Inverse(animatedPlaneRotation);
		vector = NJJAAKBPFPF.HBHPEJABANN(plane1ChainIndex, plane1NodeIndex).solverPosition + PHICPDICIBJ * vector2;
		PHICPDICIBJ = Quaternion.Lerp(Quaternion.identity, PHICPDICIBJ, maintainRelativePositionWeight);
		return Vector3.Lerp(animatedPosition, vector + NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).offset, maintainRelativePositionWeight);
	}

	public void Update(IKSolverFullBody NJJAAKBPFPF)
	{
		if (firstUpdate)
		{
			animatedPosition = bone.position + NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).offset;
			firstUpdate = false;
		}
		NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).solverPosition = Vector3.Lerp(DIGBPALPCIE(NJJAAKBPFPF, out planeRotationOffset), position, posW);
		if (effectChildNodes)
		{
			for (int i = 0; i < childBones.Length; i++)
			{
				NJJAAKBPFPF.HBHPEJABANN(childChainIndexes[i], childNodeIndexes[i]).solverPosition = Vector3.Lerp(NJJAAKBPFPF.HBHPEJABANN(childChainIndexes[i], childNodeIndexes[i]).solverPosition, NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).solverPosition + localPositions[i], posW);
			}
		}
	}

	public void AHFAENFHNIM(IKSolverFullBody NJJAAKBPFPF)
	{
		NJJAAKBPFPF.HBHPEJABANN(chainIndex, nodeIndex).offset = Vector3.zero;
		for (int i = 0; i < childChainIndexes.Length; i++)
		{
			NJJAAKBPFPF.HBHPEJABANN(childChainIndexes[i], childNodeIndexes[i]).offset = Vector3.zero;
		}
	}
}
