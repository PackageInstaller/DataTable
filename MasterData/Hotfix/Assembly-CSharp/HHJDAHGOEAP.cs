using RootMotion.FinalIK;
using UnityEngine;

public class HHJDAHGOEAP : DCKLMGPOEDG
{
	private IKSolverHeuristic KMHDDMMIADK;

	protected override string ILLBNIMAJIA => "AimIKTarget";

	public void JMGMLGCOFKL(Vector3 OLFDNCCMMIL)
	{
		if (DCONOFIJECJ != null)
		{
			DCONOFIJECJ.JMGMLGCOFKL(OLFDNCCMMIL);
		}
	}

	public HHJDAHGOEAP(Transform FPGEFLMBLHH, AnimConfig KJLDMPIDMEC)
		: base(FPGEFLMBLHH, KJLDMPIDMEC)
	{
		BuffSelectorAimIK componentInChildren = FPGEFLMBLHH.GetComponentInChildren<BuffSelectorAimIK>();
		if (componentInChildren != null)
		{
			DCONOFIJECJ = new GLCOBOHPBGP(componentInChildren);
			return;
		}
		MultiAimIK componentInChildren2 = FPGEFLMBLHH.GetComponentInChildren<MultiAimIK>();
		if (componentInChildren2 != null)
		{
			DCONOFIJECJ = new IIGFJDJCDBM(componentInChildren2);
			return;
		}
		IK componentInChildren3 = FPGEFLMBLHH.GetComponentInChildren<GFAimIK>();
		if (componentInChildren3 == null)
		{
			componentInChildren3 = FPGEFLMBLHH.GetComponentInChildren<FABRIK>();
			if (componentInChildren3 == null)
			{
				componentInChildren3 = FPGEFLMBLHH.GetComponentInChildren<AimIK>();
			}
		}
		if (!(componentInChildren3 == null))
		{
			DCONOFIJECJ = new NOAMDGLJPDP(componentInChildren3);
			_ = DCONOFIJECJ.AFFJPPPMDLD;
		}
	}

	public void OPGDMBHHOMF(int JDIOPLGDMBD, bool IHEKCGGONFF)
	{
		if (DCONOFIJECJ is GLCOBOHPBGP gLCOBOHPBGP)
		{
			gLCOBOHPBGP.OPGDMBHHOMF(JDIOPLGDMBD, IHEKCGGONFF);
		}
	}

	protected override float MHBBPBNNDHF(Vector3 ACCPPFCJFKG)
	{
		float num = GLOHNDDICHG.OEOEOIIONHD(KMBDIALLCAC.forward, ACCPPFCJFKG);
		float num2 = DCONOFIJECJ.AFPJDOKPJKH();
		if (KHEOJPKDDPJ.IsFreeAimIk)
		{
			return num + num2;
		}
		return Mathf.Clamp(num, 0f - KHEOJPKDDPJ.IKRotateAngleLimit + num2, KHEOJPKDDPJ.IKRotateAngleLimit + num2);
	}
}
