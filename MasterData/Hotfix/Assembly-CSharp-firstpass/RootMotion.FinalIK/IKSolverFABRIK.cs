using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverFABRIK : IKSolverHeuristic
{
	public CBCHOOEKOCG OnPreIteration;

	private bool[] limitedBones = new bool[0];

	private Vector3[] solverLocalPositions = new Vector3[0];

	protected override bool boneLengthCanBeZero => false;

	private void IIOOBCBDDNP(Vector3 OPADFCOKLIM)
	{
		if (useRotationLimits)
		{
			KCDAIJCKBFK(OPADFCOKLIM);
		}
		else
		{
			ANLFIDBLHCO(OPADFCOKLIM);
		}
	}

	public void PPFJJCPJMJK(Vector3 OPADFCOKLIM)
	{
		if (!initiated)
		{
			if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				HAJCHPBDPMN("Trying to solve uninitiated FABRIK chain.");
			}
		}
		else
		{
			CLHDFAJKKFA();
			IJOPIOHFDJN(OPADFCOKLIM);
		}
	}

	public override Vector3 JEIECADFLNO()
	{
		if (target != null)
		{
			return target.position;
		}
		return IKPosition;
	}

	private void KCDAIJCKBFK(Vector3 OPADFCOKLIM)
	{
		bones[0].solverPosition = OPADFCOKLIM;
		for (int i = 0; i < bones.Length - 1; i++)
		{
			Vector3 vector = MAJDLJNBKOH(bones[i + 1].solverPosition, bones[i].solverPosition, bones[i].length);
			Quaternion quaternion = Quaternion.FromToRotation(bones[i].solverRotation * bones[i].axis, vector - bones[i].solverPosition) * bones[i].solverRotation;
			if (bones[i].rotationLimit != null)
			{
				bool HGLHDPELNPL = false;
				quaternion = JMHKIGNBHPL(i, quaternion, out HGLHDPELNPL);
			}
			Quaternion lLKOLAIIBDB = KHMMPHLJJLJ.BOBLJGPKCMG(bones[i].solverRotation, quaternion);
			bones[i].solverRotation = quaternion;
			HGFLGJLIDLH(i, lLKOLAIIBDB);
			bones[i + 1].solverPosition = bones[i].solverPosition + bones[i].solverRotation * solverLocalPositions[i + 1];
		}
		for (int j = 0; j < bones.Length; j++)
		{
			bones[j].solverRotation = Quaternion.LookRotation(bones[j].solverRotation * Vector3.forward, bones[j].solverRotation * Vector3.up);
		}
	}

	private void NICILBKGCAG()
	{
		if (!useRotationLimits)
		{
			MMBALBEBPED();
		}
		else
		{
			FODEOACNLFL();
		}
		lastLocalDirection = localDirection;
	}

	private void MMBALBEBPED()
	{
		bones[0].transform.position = bones[0].solverPosition;
		for (int i = 0; i < bones.Length - 1; i++)
		{
			if (XY)
			{
				bones[i].FGLCJDDJMDO(bones[i + 1].solverPosition);
			}
			else
			{
				bones[i].LPGMPBBPICE(bones[i + 1].solverPosition);
			}
		}
	}

	public void BOGFPIIOCLN(Vector3 OPADFCOKLIM)
	{
		if (!initiated)
		{
			if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				HAJCHPBDPMN("Trying to solve uninitiated FABRIK chain.");
			}
		}
		else
		{
			IIOOBCBDDNP(OPADFCOKLIM);
			NICILBKGCAG();
		}
	}

	private void CLHDFAJKKFA()
	{
		chainLength = 0f;
		for (int i = 0; i < bones.Length; i++)
		{
			bones[i].solverPosition = bones[i].transform.position;
			bones[i].solverRotation = bones[i].transform.rotation;
			if (i < bones.Length - 1)
			{
				bones[i].length = (bones[i].transform.position - bones[i + 1].transform.position).magnitude;
				bones[i].axis = Quaternion.Inverse(bones[i].transform.rotation) * (bones[i + 1].transform.position - bones[i].transform.position);
				chainLength += bones[i].length;
			}
			if (useRotationLimits)
			{
				solverLocalPositions[i] = Quaternion.Inverse(MGDPNCIBJEL(i)) * (bones[i].transform.position - FCKOOBAALBN(i));
			}
		}
	}

	private void JBAIHBCCAKG(Vector3 AIKBEILBMJH)
	{
		IJOPIOHFDJN(AIKBEILBMJH);
		IIOOBCBDDNP(bones[0].transform.position);
	}

	private void KECBEJEHJEB(int KCBDMCFOJAC, int DMJGPKHLKED)
	{
		if (!useRotationLimits || bones[DMJGPKHLKED].rotationLimit == null)
		{
			return;
		}
		Vector3 solverPosition = bones[bones.Length - 1].solverPosition;
		for (int i = KCBDMCFOJAC; i < bones.Length - 1 && !limitedBones[i]; i++)
		{
			Quaternion lLKOLAIIBDB = Quaternion.FromToRotation(bones[i].solverRotation * bones[i].axis, bones[i + 1].solverPosition - bones[i].solverPosition);
			LJCPAJDDKGN(i, lLKOLAIIBDB, IEOCOKEJLHI: false);
		}
		bool HGLHDPELNPL = false;
		Quaternion quaternion = JMHKIGNBHPL(DMJGPKHLKED, bones[DMJGPKHLKED].solverRotation, out HGLHDPELNPL);
		if (HGLHDPELNPL)
		{
			if (DMJGPKHLKED < bones.Length - 1)
			{
				Quaternion lLKOLAIIBDB2 = KHMMPHLJJLJ.BOBLJGPKCMG(bones[DMJGPKHLKED].solverRotation, quaternion);
				bones[DMJGPKHLKED].solverRotation = quaternion;
				HGFLGJLIDLH(DMJGPKHLKED, lLKOLAIIBDB2);
				EIOJPFKDHPF(DMJGPKHLKED, lLKOLAIIBDB2);
				Quaternion lLKOLAIIBDB3 = Quaternion.FromToRotation(bones[bones.Length - 1].solverPosition - bones[KCBDMCFOJAC].solverPosition, solverPosition - bones[KCBDMCFOJAC].solverPosition);
				LJCPAJDDKGN(KCBDMCFOJAC, lLKOLAIIBDB3, IEOCOKEJLHI: true);
				EIOJPFKDHPF(KCBDMCFOJAC, lLKOLAIIBDB3);
				IAMJAJNFELB(KCBDMCFOJAC, solverPosition - bones[bones.Length - 1].solverPosition);
			}
			else
			{
				bones[DMJGPKHLKED].solverRotation = quaternion;
			}
		}
		limitedBones[DMJGPKHLKED] = true;
	}

	private void HGFLGJLIDLH(int JFDBEBMJNEE, Quaternion LLKOLAIIBDB)
	{
		for (int i = JFDBEBMJNEE + 1; i < bones.Length; i++)
		{
			bones[i].solverRotation = LLKOLAIIBDB * bones[i].solverRotation;
		}
	}

	private Quaternion JMHKIGNBHPL(int JFDBEBMJNEE, Quaternion HFPNIAIPPMH, out bool HGLHDPELNPL)
	{
		HGLHDPELNPL = false;
		Quaternion quaternion = MGDPNCIBJEL(JFDBEBMJNEE);
		Quaternion gOKLEPHMCJB = Quaternion.Inverse(quaternion) * HFPNIAIPPMH;
		Quaternion quaternion2 = bones[JFDBEBMJNEE].rotationLimit.CIMMHIMHKGO(gOKLEPHMCJB, out HGLHDPELNPL);
		if (!HGLHDPELNPL)
		{
			return HFPNIAIPPMH;
		}
		return quaternion * quaternion2;
	}

	private void IJOPIOHFDJN(Vector3 OPADFCOKLIM)
	{
		bones[bones.Length - 1].solverPosition = Vector3.Lerp(bones[bones.Length - 1].solverPosition, OPADFCOKLIM, IKPositionWeight);
		for (int i = 0; i < limitedBones.Length; i++)
		{
			limitedBones[i] = false;
		}
		for (int num = bones.Length - 2; num > -1; num--)
		{
			bones[num].solverPosition = MAJDLJNBKOH(bones[num].solverPosition, bones[num + 1].solverPosition, bones[num].length);
			KECBEJEHJEB(num, num + 1);
		}
		KECBEJEHJEB(0, 0);
	}

	private void ANLFIDBLHCO(Vector3 OPADFCOKLIM)
	{
		bones[0].solverPosition = OPADFCOKLIM;
		for (int i = 1; i < bones.Length; i++)
		{
			bones[i].solverPosition = MAJDLJNBKOH(bones[i].solverPosition, bones[i - 1].solverPosition, bones[i - 1].length);
		}
	}

	private Vector3 MAJDLJNBKOH(Vector3 IFGBNJHLALG, Vector3 PDGHBPFFIJB, float JKGKBGCPPDN)
	{
		if (XY)
		{
			IFGBNJHLALG.z = PDGHBPFFIJB.z;
		}
		return PDGHBPFFIJB + (IFGBNJHLALG - PDGHBPFFIJB).normalized * JKGKBGCPPDN;
	}

	protected override void DFFODAOPDON()
	{
		if (firstInitiation || !Application.isPlaying)
		{
			IKPosition = bones[bones.Length - 1].transform.position;
		}
		for (int i = 0; i < bones.Length; i++)
		{
			bones[i].solverPosition = bones[i].transform.position;
			bones[i].solverRotation = bones[i].transform.rotation;
		}
		limitedBones = new bool[bones.Length];
		solverLocalPositions = new Vector3[bones.Length];
		OJFPGNEBPIB();
		for (int j = 0; j < bones.Length; j++)
		{
			solverLocalPositions[j] = Quaternion.Inverse(MGDPNCIBJEL(j)) * (bones[j].transform.position - FCKOOBAALBN(j));
		}
	}

	private void EIOJPFKDHPF(int JFDBEBMJNEE, Quaternion LLKOLAIIBDB)
	{
		for (int i = JFDBEBMJNEE + 1; i < bones.Length; i++)
		{
			Vector3 vector = bones[i].solverPosition - bones[JFDBEBMJNEE].solverPosition;
			bones[i].solverPosition = bones[JFDBEBMJNEE].solverPosition + LLKOLAIIBDB * vector;
		}
	}

	private Vector3 FCKOOBAALBN(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE > 0)
		{
			return bones[JFDBEBMJNEE - 1].solverPosition;
		}
		if (bones[0].transform.parent == null)
		{
			return Vector3.zero;
		}
		return bones[0].transform.parent.position;
	}

	private void FODEOACNLFL()
	{
		bones[0].transform.position = bones[0].solverPosition;
		for (int i = 0; i < bones.Length; i++)
		{
			if (i < bones.Length - 1)
			{
				bones[i].transform.rotation = bones[i].solverRotation;
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		if (IKPositionWeight <= 0f)
		{
			return;
		}
		IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
		CLHDFAJKKFA();
		if (target != null)
		{
			IKPosition = target.position;
		}
		if (XY)
		{
			IKPosition.z = bones[0].transform.position.z;
		}
		Vector3 vector = ((maxIterations > 1) ? CBMJCPGPBPI() : Vector3.zero);
		for (int i = 0; i < maxIterations && (!(vector == Vector3.zero) || i < 1 || !(tolerance > 0f) || !(positionOffset < tolerance * tolerance)); i++)
		{
			lastLocalDirection = localDirection;
			if (OnPreIteration != null)
			{
				OnPreIteration(i);
			}
			JBAIHBCCAKG(IKPosition + ((i == 0) ? vector : Vector3.zero));
		}
		NICILBKGCAG();
	}

	private Quaternion MGDPNCIBJEL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE > 0)
		{
			return bones[JFDBEBMJNEE - 1].solverRotation;
		}
		if (bones[0].transform.parent == null)
		{
			return Quaternion.identity;
		}
		return bones[0].transform.parent.rotation;
	}

	private void IAMJAJNFELB(int JFDBEBMJNEE, Vector3 MKEMAJFGGCH)
	{
		for (int i = JFDBEBMJNEE; i < bones.Length; i++)
		{
			bones[i].solverPosition += MKEMAJFGGCH;
		}
	}

	private void LJCPAJDDKGN(int JFDBEBMJNEE, Quaternion LLKOLAIIBDB, bool IEOCOKEJLHI)
	{
		for (int i = JFDBEBMJNEE; i < bones.Length; i++)
		{
			bones[i].solverRotation = LLKOLAIIBDB * bones[i].solverRotation;
			if (!IEOCOKEJLHI)
			{
				break;
			}
		}
	}
}
