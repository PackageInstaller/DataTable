using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class HIMPPEIHIFL : global::AHAAAPDFHHJ<GBLLJNDDJNO>
{
	private ONMBEBEAMOO HLDEGFOCOKP;

	private List<GameObject> OBFALAFHIHD = new List<GameObject>();

	private GameObject NIJENEBDCPP;

	private AJKNCHEJGEA DEPDHNIBCJB;

	private float HANPKNHMLMP = 1.5f;

	private float MLLPLBFPLBP = 0.8f;

	private float PPAHOLBFFII = 0.3f;

	private float JHJANLNHMDE = 0.6f;

	private float PKPIGCMGMPJ = 0.9f;

	private float BNDALNOBEND = 0.1f;

	private float PHHJEDHMEDK = 0.4f;

	private float AEOFELOLNMN = 0.6f;

	private float KMHNHGDOMKE = 0.25f;

	public void IKKBKLNDHPD()
	{
		if (HLDEGFOCOKP != null && NIJENEBDCPP == null && HLDEGFOCOKP.BHHDFGNPJGE.BEKHOLNEJPB)
		{
			NIJENEBDCPP = JLKACOMDNID(HLDEGFOCOKP.NGOLFGNHBJE(1), (GameObject)HLDEGFOCOKP.AEMIODFJKKJ.JLJJLHALGAD, JJGCJDLBELD: false, ONMBEBEAMOO.MGADKPCIFKI((HLMAJGIONKJ)IAMNDCLKDIB.NLNIOFKGBOH));
		}
	}

	[CompilerGenerated]
	private void IJABFCEMEKP(object BPHHALPPCME)
	{
		IHOFMFCGIGH();
	}

	public GameObject JLKACOMDNID(string OEGJLBAHNMI, GameObject FPGEFLMBLHH, bool JJGCJDLBELD, int ACCPPFCJFKG)
	{
		if (string.IsNullOrEmpty(OEGJLBAHNMI))
		{
			return null;
		}
		Transform transform = FPGEFLMBLHH.transform;
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(OEGJLBAHNMI);
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
		gameObject.transform.localScale = Vector3.one;
		if (JJGCJDLBELD)
		{
			gameObject.transform.position = new Vector3(transform.position.x, 0.01f, transform.position.z);
		}
		else
		{
			gameObject.transform.position = transform.position;
		}
		gameObject.transform.eulerAngles = new Vector3(0f, ACCPPFCJFKG, 0f);
		return gameObject;
	}

	protected override void HPEMFOAJBLD()
	{
		HANPKNHMLMP = PKPIGCMGMPJ;
		HLDEGFOCOKP = PEIMNEINELE.GIBOGLIBHNJ.BNDHOGCGPEB(IAMNDCLKDIB.LMFLKLGDPKG) as ONMBEBEAMOO;
		if (HLDEGFOCOKP != null)
		{
			if (HLDEGFOCOKP != null)
			{
				if (HLDEGFOCOKP.BHHDFGNPJGE.BEKHOLNEJPB)
				{
					JHJANLNHMDE = KMHNHGDOMKE;
					PPAHOLBFFII = PHHJEDHMEDK;
					MLLPLBFPLBP = KMHNHGDOMKE;
				}
				else
				{
					JHJANLNHMDE = AEOFELOLNMN;
					PPAHOLBFFII = BNDALNOBEND;
				}
			}
			HLDEGFOCOKP.APIAKGIDDND((HLMAJGIONKJ)IAMNDCLKDIB.NLNIOFKGBOH);
		}
		if (HLDEGFOCOKP != null)
		{
			HLDEGFOCOKP.FMPJKDLGEFN = true;
		}
	}

	public int HLGGFMBCIHM(HLMAJGIONKJ ACCPPFCJFKG)
	{
		return ACCPPFCJFKG switch
		{
			HLMAJGIONKJ.XPositive => 0, 
			HLMAJGIONKJ.XNegative => 180, 
			HLMAJGIONKJ.ZPositive => 270, 
			HLMAJGIONKJ.ZNegative => 90, 
			_ => 0, 
		};
	}

	public HIMPPEIHIFL(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	public void OCMKMMFMIAG()
	{
		if (HLDEGFOCOKP != null)
		{
			HLDEGFOCOKP.FCHGPGONDMM(HLDEGFOCOKP.AFFJPPPMDLD);
		}
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			IHOFMFCGIGH();
		});
		KIKIGOOBEJP();
	}

	protected override void LKOLLIOIEBI()
	{
		HANPKNHMLMP -= Time.deltaTime;
		PPAHOLBFFII -= Time.deltaTime;
		JHJANLNHMDE -= Time.deltaTime;
		MLLPLBFPLBP -= Time.deltaTime;
		if (JHJANLNHMDE <= 0f)
		{
			GLKMMCDLBND();
		}
		if (PPAHOLBFFII <= 0f)
		{
			ALKPHMHCNPG();
		}
		if (MLLPLBFPLBP <= 0f)
		{
			IKKBKLNDHPD();
		}
		if (HANPKNHMLMP <= 0f)
		{
			OCMKMMFMIAG();
		}
	}

	public override void GCOIBHGFMOC()
	{
		IHOFMFCGIGH();
		base.GCOIBHGFMOC();
	}

	public void GLKMMCDLBND()
	{
		if (HLDEGFOCOKP != null)
		{
			HLDEGFOCOKP.MPIMNEAIDHL(HLDEGFOCOKP.AFFJPPPMDLD);
		}
	}

	public void ALKPHMHCNPG()
	{
		if (HLDEGFOCOKP == null || OBFALAFHIHD.Count != 0)
		{
			return;
		}
		if (HLDEGFOCOKP.BHHDFGNPJGE.BEKHOLNEJPB)
		{
			OBFALAFHIHD.Add(JLKACOMDNID(HLDEGFOCOKP.NGOLFGNHBJE(0), (GameObject)HLDEGFOCOKP.AEMIODFJKKJ.JLJJLHALGAD, JJGCJDLBELD: false, ONMBEBEAMOO.MGADKPCIFKI((HLMAJGIONKJ)IAMNDCLKDIB.NLNIOFKGBOH)));
			bool flag = false;
			PJMCJFAEDFP pJMCJFAEDFP = null;
			foreach (uint item in IAMNDCLKDIB.CLBEPHNHPGJ)
			{
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(item);
				}
				if (!pJMCJFAEDFP.EFNOKNLJFLE(item).BEKHOLNEJPB)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				OBFALAFHIHD.Add(JLKACOMDNID(HLDEGFOCOKP.NGOLFGNHBJE(0), (GameObject)HLDEGFOCOKP.AEMIODFJKKJ.JLJJLHALGAD, HLDEGFOCOKP.BHHDFGNPJGE.BEKHOLNEJPB, ONMBEBEAMOO.MGADKPCIFKI((HLMAJGIONKJ)IAMNDCLKDIB.NLNIOFKGBOH)));
			}
		}
		else
		{
			OBFALAFHIHD.Add(JLKACOMDNID(HLDEGFOCOKP.NGOLFGNHBJE(0), (GameObject)HLDEGFOCOKP.AEMIODFJKKJ.JLJJLHALGAD, HLDEGFOCOKP.BHHDFGNPJGE.BEKHOLNEJPB, ONMBEBEAMOO.MGADKPCIFKI((HLMAJGIONKJ)IAMNDCLKDIB.NLNIOFKGBOH)));
		}
	}

	public void IHOFMFCGIGH()
	{
		foreach (GameObject item in OBFALAFHIHD)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		if (NIJENEBDCPP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NIJENEBDCPP);
		}
		OBFALAFHIHD.Clear();
		NIJENEBDCPP = null;
		DEPDHNIBCJB = null;
	}

	public override void LPGHBBNLIFA(COGIONIMADL HNOBBGPDBPK, GBLLJNDDJNO IHIJNGMLPPK, GAPFLBNHGHO PADGDNLDBBF)
	{
		base.LPGHBBNLIFA(HNOBBGPDBPK, IHIJNGMLPPK, PADGDNLDBBF);
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
			IHOFMFCGIGH();
		}
	}
}
