using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class JEFCGIHHNED : GFPKAOMCCAD
{
	public const uint NDJODELPCEN = 1097u;

	private HDPNPLCJOLL BKAAJALFCPE;

	private Texture HJANMMINPGN;

	private AJKNCHEJGEA IGGJIGCDGHA;

	public override void HLJJBFMFKNL(NOIBENINIII DKCCIKDMMLJ, NOIBENINIII OLIOHPIGCIM)
	{
		if (!BKAAJALFCPE.AFFJPPPMDLD())
		{
			OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(1097u);
			eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
			eFKLPICPEEE.OPADFCOKLIM = DKCCIKDMMLJ.DIMLPEDMIBI.FMFKPIGFEJD.position;
			eFKLPICPEEE.LLKOLAIIBDB = Quaternion.Euler(new Vector3(0f, 45f, 0f));
			BKAAJALFCPE = DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
			if (BKAAJALFCPE.AFFJPPPMDLD())
			{
				Material material = BKAAJALFCPE.OJBADDCFKGM.EDPOGPNNNLI.transform.Find("sum (2)/Mod_X")?.GetComponent<MeshRenderer>()?.material;
				if (material != null)
				{
					material.SetTexture("_MainTex", HJANMMINPGN);
				}
			}
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.CMDIPCEEPHO();
			Animator animator = BKAAJALFCPE.OJBADDCFKGM.EDPOGPNNNLI?.GetComponent<Animator>();
			if (animator != null)
			{
				animator.Play("Loop", 0);
			}
			IGGJIGCDGHA = null;
		}
	}

	[CompilerGenerated]
	private void GEAJMLBGIOA(object BPNAMLNEDMJ)
	{
		DMAIBPDOCDD.DFEEPCCOFGG?.OFCHJEBIIKP(BKAAJALFCPE.BJHIGAPDGBP);
		BKAAJALFCPE = default;
		IGGJIGCDGHA = null;
	}

	public override void FIGBNJFFPAI(NOIBENINIII DKCCIKDMMLJ, NOIBENINIII OLIOHPIGCIM)
	{
		if (BKAAJALFCPE.AFFJPPPMDLD())
		{
			Animator component = BKAAJALFCPE.OJBADDCFKGM.EDPOGPNNNLI.GetComponent<Animator>();
			if (component != null)
			{
				component.Play("End", 0);
			}
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.47f, (object BPNAMLNEDMJ) =>
			{
				DMAIBPDOCDD.DFEEPCCOFGG?.OFCHJEBIIKP(BKAAJALFCPE.BJHIGAPDGBP);
				BKAAJALFCPE = default;
				IGGJIGCDGHA = null;
			});
		}
	}

	public void PECLNHPENHM(string LJOKKHADJFE)
	{
		HJANMMINPGN = CKABOMNFOLJ.EOOJPPCBNLE<Texture>(LJOKKHADJFE);
	}
}
