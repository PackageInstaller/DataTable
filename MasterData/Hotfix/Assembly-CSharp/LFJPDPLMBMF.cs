using System.Collections.Generic;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LFJPDPLMBMF
{
	private Image LCPFKLLKGPE;

	private Text HEKKHOILICA;

	private UIRichText ODPNIBIIEKI;

	private ScrollListChild CMHFKLBHCLA;

	private List<GameObject> JBECHOJAPBC = new List<GameObject>();

	private List<GameObject> NOBBCNFAJCN = new List<GameObject>();

	private Transform KPPDINJABFD;

	private ScrollListChild HENIPEAPLJG;

	private List<int> POICAPMDLCP;

	public const string IANNDNMFIHE = "UIRes/Sprites/GeneralUI/Icon_CD";

	public const string DKIENCHCLDM = "Icon_Hit_64";

	private Transform FNCPBKOGAHI;

	private Text JJNFIEANLCG;

	private Transform BNAFIIDLOOF;

	private Text LDBIGCHPHMD;

	private ScrollListChild MJDKMOCGBAC;

	private BAMOOJFIEEF.HMAFIOMEOKP JFPJDIHLJDO;

	public LFJPDPLMBMF(Transform PPJGFEAOAKE)
	{
		LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
		LCPFKLLKGPE = component.GMBACJEEACH<Image>("mIconSkill");
		HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
		ODPNIBIIEKI = component.GMBACJEEACH<UIRichText>("mTextDes");
		CMHFKLBHCLA = component.GMBACJEEACH<ScrollListChild>("mGrpSkillCD");
		KPPDINJABFD = component.GMBACJEEACH<Transform>("mTransSpecail");
		HENIPEAPLJG = component.GMBACJEEACH<ScrollListChild>("mGrpSpecail");
		FNCPBKOGAHI = component.GMBACJEEACH<Transform>("mTranActive");
		JJNFIEANLCG = component.GMBACJEEACH<Text>("mTextActive");
		BNAFIIDLOOF = component.GMBACJEEACH<Transform>("mTranPassive");
		LDBIGCHPHMD = component.GMBACJEEACH<Text>("mTextPassive");
		MJDKMOCGBAC = component.GMBACJEEACH<ScrollListChild>("mGrpChip");
	}

	public void GCOIBHGFMOC()
	{
		foreach (GameObject item in JBECHOJAPBC)
		{
			Object.Destroy(item);
		}
		JBECHOJAPBC.Clear();
		foreach (GameObject item2 in NOBBCNFAJCN)
		{
			Object.Destroy(item2);
		}
		NOBBCNFAJCN.Clear();
	}

	public void PKBKGFGNFBL(BHFJJNGJIPC PAGDMLAIPCM, List<int> DMNNJOHAJNA)
	{
		POICAPMDLCP = DMNNJOHAJNA;
		uint aNPBEKLNDJJ = PAGDMLAIPCM.ANPBEKLNDJJ;
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(aNPBEKLNDJJ, ignoreEmpty: true);
		BGEEAGJOFJG dataById2 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(PAGDMLAIPCM.APKDMNOIPMM, ignoreEmpty: true);
		JGBCBIELGPC dataById3 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(PAGDMLAIPCM.HMLOCELPAKD, ignoreEmpty: true);
		CMHFKLBHCLA.KJKHOEOBEPE(JLDANEKNAAH: false);
		CMHFKLBHCLA.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (GameObject item in JBECHOJAPBC)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = 0u;
		int num2 = 0;
		bool flag = POICAPMDLCP != null && POICAPMDLCP.Count > 0 && PAGDMLAIPCM.ANPBEKLNDJJ == 0;
		if (dataById2 != null && dataById3 != null)
		{
			aNPBEKLNDJJ = dataById2.CIELNHAOMNP;
			num = dataById2.OBOANGJFEJP;
			dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(aNPBEKLNDJJ);
			if (dataById2.KJPJCLPDAMB != 0)
			{
				Transform transform = null;
				if (JBECHOJAPBC.Count > num2)
				{
					transform = JBECHOJAPBC.get_Item(num2).transform;
				}
				else
				{
					transform = CMHFKLBHCLA.GHHMGPGKEBD(CMHFKLBHCLA.transform);
					JBECHOJAPBC.Add(transform.gameObject);
				}
				transform.Find("Text_Num").GetComponent<Text>().text = dataById2.KJPJCLPDAMB.ToString();
				transform.Find("Icon_Cd").GetComponent<Image>().NOKAKOLECDM(APCFNMEIDEM.LJKFCBPIPDA("Icon_Hit_64"));
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				CMHFKLBHCLA.KJKHOEOBEPE(JLDANEKNAAH: true);
				num2++;
			}
			KPPDINJABFD.KJKHOEOBEPE(flag);
			if (flag)
			{
				HENIPEAPLJG.transform.GetChild(0).KJKHOEOBEPE(JLDANEKNAAH: false);
				for (int i = 0; i < POICAPMDLCP.Count; i++)
				{
					if (LKPKEOCIFAI.NOOIBMODHPA.GetDataById(POICAPMDLCP.get_Item(i)) != null)
					{
						Transform transform2 = null;
						if (NOBBCNFAJCN.Count > i)
						{
							transform2 = NOBBCNFAJCN.get_Item(i).transform;
						}
						else
						{
							transform2 = HENIPEAPLJG.GHHMGPGKEBD(HENIPEAPLJG.transform);
							NOBBCNFAJCN.Add(transform2.gameObject);
						}
						transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
						LuaBindingNew component = transform2.GetComponent<LuaBindingNew>();
						Transform aAKDAINNPBB = component.GMBACJEEACH<Transform>("mNone");
						Transform aAKDAINNPBB2 = component.GMBACJEEACH<Transform>("mStrong");
						Transform aAKDAINNPBB3 = component.GMBACJEEACH<Transform>("mWeak");
						int num3 = FOPLKIKKCGG.MCGDCHDFKCB(dataById3.AGOJPOMBPDK, POICAPMDLCP);
						aAKDAINNPBB.KJKHOEOBEPE(num3 == 0);
						aAKDAINNPBB2.KJKHOEOBEPE(num3 == 2);
						aAKDAINNPBB3.KJKHOEOBEPE(num3 == 1);
					}
				}
			}
		}
		if (dataById != null)
		{
			if (PAGDMLAIPCM.ANPBEKLNDJJ != 0)
			{
				num = PAGDMLAIPCM.PNMOFIJNKME;
				LCPFKLLKGPE.sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById.GPCAEFFCAME);
			}
			else
			{
				LCPFKLLKGPE.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.GPCAEFFCAME);
			}
			if (num != 0)
			{
				HEKKHOILICA.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE + " " + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), num.ToString());
			}
			else
			{
				HEKKHOILICA.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(dataById.BJHIGAPDGBP, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false);
			ODPNIBIIEKI.text = EOICOPLMKAL.JGDNDCLHBNO(dataById.BJHIGAPDGBP, aHNGDJFGGCL);
			ODPNIBIIEKI.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			KPPDINJABFD.KJKHOEOBEPE(flag);
			if (dataById.LMFMNLLOOPJ != 0)
			{
				Transform transform3 = null;
				if (JBECHOJAPBC.Count > num2)
				{
					transform3 = JBECHOJAPBC.get_Item(num2).transform;
				}
				else
				{
					transform3 = CMHFKLBHCLA.GHHMGPGKEBD(CMHFKLBHCLA.transform);
					JBECHOJAPBC.Add(transform3.gameObject);
				}
				num2++;
				transform3.Find("Text_Num").GetComponent<Text>().text = dataById.LMFMNLLOOPJ.ToString();
				transform3.Find("Icon_Cd").GetComponent<Image>().NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/GeneralUI/Icon_CD"));
				CMHFKLBHCLA.KJKHOEOBEPE(JLDANEKNAAH: true);
				transform3.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		FNCPBKOGAHI.KJKHOEOBEPE(PAGDMLAIPCM.FMKFMEAFALO == 0 && PAGDMLAIPCM.DMNFLGOJGPC == 1);
		BNAFIIDLOOF.KJKHOEOBEPE(PAGDMLAIPCM.FMKFMEAFALO == 0 && PAGDMLAIPCM.DMNFLGOJGPC > 1);
		MJDKMOCGBAC.KJKHOEOBEPE(PAGDMLAIPCM.FMKFMEAFALO != 0);
		if (PAGDMLAIPCM.FMKFMEAFALO != 0)
		{
			if (JFPJDIHLJDO == null)
			{
				JFPJDIHLJDO = new BAMOOJFIEEF.HMAFIOMEOKP(MJDKMOCGBAC.GHHMGPGKEBD(MJDKMOCGBAC.transform));
			}
			JFPJDIHLJDO.PKBKGFGNFBL(PAGDMLAIPCM.FMKFMEAFALO, NICMJKNHLGO: true);
			return;
		}
		if (PAGDMLAIPCM.DMNFLGOJGPC == 1)
		{
			JJNFIEANLCG.text = LKPKEOCIFAI.FJHELPGOLFH(6065).NHIJNFCHPLL.EFBNCCHMFCE;
		}
		if (PAGDMLAIPCM.DMNFLGOJGPC == 2)
		{
			LDBIGCHPHMD.text = LKPKEOCIFAI.FJHELPGOLFH(6066).NHIJNFCHPLL.EFBNCCHMFCE;
		}
		if (PAGDMLAIPCM.DMNFLGOJGPC == 3)
		{
			LDBIGCHPHMD.text = LKPKEOCIFAI.FJHELPGOLFH(6067).NHIJNFCHPLL.EFBNCCHMFCE;
		}
	}
}
