using System.Collections.Generic;
using GF.DarKov.FogOfWar.SDF;
using UnityEngine;

public sealed class GPGCCNAJCIN : JJLHGCCHEDD
{
	private readonly List<ECNONOAFDDL> IHHLFEFLNHK = new List<ECNONOAFDDL>(128);

	private readonly Dictionary<ECNONOAFDDL, int> GBFDGLCHEBG = new Dictionary<ECNONOAFDDL, int>(128);

	private readonly DNKPGHODBLK BFALFNLKLDL = new DNKPGHODBLK();

	private VisionOcclusionSystem NMFGNICEELJ;

	private VisionOcclusionPlayerDriver EEIJDFMGJIC;

	private Transform HIFGGCNLOJH;

	private bool APIGPEMABDD;

	private bool PMAJIODKONA;

	private FEBAGDKOGAO MJLBHOOMBGH = DIBEFILPODD.IMEHFOJFKKB;

	public bool JMPMDLNJKKJ => APIGPEMABDD;

	public override void GCOIBHGFMOC()
	{
		KDJGOAOGOLM();
		IHHLFEFLNHK.Clear();
		GBFDGLCHEBG.Clear();
	}

	public override void LPGHBBNLIFA()
	{
	}

	public void KDJGOAOGOLM()
	{
		APIGPEMABDD = false;
		PMAJIODKONA = true;
		BFALFNLKLDL.DJPMEMADABH = null;
		NMFGNICEELJ = null;
		EEIJDFMGJIC = null;
		HIFGGCNLOJH = null;
		for (int i = 0; i < IHHLFEFLNHK.Count; i++)
		{
			IHHLFEFLNHK.get_Item(i)?.FHMIMJJLBMI(KGLHBNLBMMA: true);
		}
	}

	public override void DNGOOEBKGBL(DMIHKOCAINA HOLGLJJKALN)
	{
		MJLBHOOMBGH = HOLGLJJKALN.HIAOJFFNJJP;
	}

	public override void PAKCEIGMFDA()
	{
	}

	public void HBADCEFODGB(ECNONOAFDDL IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && !GBFDGLCHEBG.ContainsKey(IEELGIJIDAL))
		{
			GBFDGLCHEBG.Add(IEELGIJIDAL, IHHLFEFLNHK.Count);
			IHHLFEFLNHK.Add(IEELGIJIDAL);
			if (PMAJIODKONA)
			{
				IEELGIJIDAL.FHMIMJJLBMI(KGLHBNLBMMA: true);
			}
		}
	}

	public override void NHLCAJHFPLF()
	{
	}

	public void OKKCCPOEPCF(VisionOcclusionSystem AKMFMLFOKCD, VisionOcclusionPlayerDriver OBPEBNBOJPJ, Transform OEECMDMNPMA)
	{
		PMAJIODKONA = false;
		NMFGNICEELJ = AKMFMLFOKCD;
		EEIJDFMGJIC = OBPEBNBOJPJ;
		HIFGGCNLOJH = OEECMDMNPMA;
		APIGPEMABDD = NMFGNICEELJ != null && EEIJDFMGJIC != null && HIFGGCNLOJH != null;
		BFALFNLKLDL.DJPMEMADABH = (APIGPEMABDD ? NMFGNICEELJ : null);
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		if (APIGPEMABDD && IHHLFEFLNHK.Count != 0 && !(HIFGGCNLOJH == null) && !(EEIJDFMGJIC == null) && !(NMFGNICEELJ == null))
		{
			BFALFNLKLDL.KCLIJAAMAGB = HIFGGCNLOJH.position;
			BFALFNLKLDL.IPGPDBMCGHN = HIFGGCNLOJH.forward;
			BFALFNLKLDL.FPDIAICBIPN = Mathf.Max(0f, EEIJDFMGJIC.FKJEGBFOGGG());
			BFALFNLKLDL.OMHELDEEMOD = Mathf.Max(0f, EEIJDFMGJIC.PGDGABEHHCK());
			float spotAngleDeg = EEIJDFMGJIC.SpotAngleDeg;
			BFALFNLKLDL.LJKIKIIAGFJ = ((float.IsNaN(spotAngleDeg) || float.IsInfinity(spotAngleDeg)) ? 0f : Mathf.Clamp(spotAngleDeg, 0f, 360f));
			BFALFNLKLDL.GCFFHIJGGKN(NMFGNICEELJ);
			MJLBHOOMBGH.OLHNALEBCEP(CNCLAMOPIFB.FogTargets, IHHLFEFLNHK.Count);
			MJLBHOOMBGH.OLHNALEBCEP(CNCLAMOPIFB.FogTriangles, BFALFNLKLDL.DJKLOHIBPHB);
			for (int i = 0; i < IHHLFEFLNHK.Count; i++)
			{
				IHHLFEFLNHK.get_Item(i).ILMPHBEMLNN(BFALFNLKLDL);
			}
		}
	}

	public void GNCHLMIOCBK(ECNONOAFDDL IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && GBFDGLCHEBG.TryGetValue(IEELGIJIDAL, out var value))
		{
			int num = IHHLFEFLNHK.Count - 1;
			if (value != num)
			{
				ECNONOAFDDL eCNONOAFDDL = IHHLFEFLNHK.get_Item(num);
				IHHLFEFLNHK.set_Item(value, eCNONOAFDDL);
				GBFDGLCHEBG.set_Item(eCNONOAFDDL, value);
			}
			IHHLFEFLNHK.RemoveAt(num);
			GBFDGLCHEBG.Remove(IEELGIJIDAL);
		}
	}
}
