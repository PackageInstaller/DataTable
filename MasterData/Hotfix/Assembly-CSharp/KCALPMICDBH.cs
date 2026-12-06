using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCALPMICDBH : global::ONKMKGKDLOA<ECAJEDEBNIP>
{
	private uint CILOLBFHGEB;

	private bool JAJKDPCKKFN;

	private bool DNJKHODJANO;

	private List<LOFICFMMPPC> MOLLBAIAKEA = new List<LOFICFMMPPC>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild GOJGABBHIIA;

	private ScrollListChild OFKCGMKJDBJ;

	private ScrollListChild JJKCMBNOOEI;

	private ScrollListChild ACPPLOFLIOC;

	private ScrollRect HBABCJJNPPC;

	private ScrollListChild IPCCIAIAGJO;

	private void CEPPPPGCPDB()
	{
		MEDPEMPNOME();
	}

	protected override void IBFLLHDMMKE()
	{
		base.IBFLLHDMMKE();
		foreach (LOFICFMMPPC item in MOLLBAIAKEA)
		{
			item.MHEEICBDOEE();
		}
		MOLLBAIAKEA.Clear();
	}

	protected override void MOMDEMJBBCE(bool JPPCPLHNDAK, bool IFBAPAGJAPD)
	{
		if (IFBAPAGJAPD)
		{
			OOBMAFNFHCM();
		}
		IIOABMACGMK.KJKHOEOBEPE(IFBAPAGJAPD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GOJGABBHIIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPower");
		OFKCGMKJDBJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCharacters");
		JJKCMBNOOEI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpGeography");
		ACPPLOFLIOC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCollection");
		HBABCJJNPPC = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpIntelligenceList");
		IPCCIAIAGJO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTeam");
	}

	public KCALPMICDBH(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null, uint OAENJCJJELG = 0u, bool ECPOKAPOICN = false)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CILOLBFHGEB = OAENJCJJELG;
		DNJKHODJANO = ECPOKAPOICN;
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void MEDPEMPNOME()
	{
		ALKDEBFOGJD dataById = LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(CILOLBFHGEB);
		if (dataById == null)
		{
			return;
		}
		PBADHGPIJBE dataById2 = LKPKEOCIFAI.IJGNJIGFOIB.GetDataById(dataById.ABMCOOHGEAA);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			NMACGCLCIBL dataById3 = LKPKEOCIFAI.HIDKGKDLDKL.GetDataById(item);
			LOFICFMMPPC lOFICFMMPPC = null;
			switch ((DJPFBGFCPHG.MHPDHOEOGKF)dataById3.PAPJDGEPNMB)
			{
			case DJPFBGFCPHG.MHPDHOEOGKF.Force:
				lOFICFMMPPC = new DKCCDCPDPNE(GOJGABBHIIA.GHHMGPGKEBD(), DNJKHODJANO);
				break;
			case DJPFBGFCPHG.MHPDHOEOGKF.Character:
				lOFICFMMPPC = new CIAOHJLMGKC(OFKCGMKJDBJ.GHHMGPGKEBD(), DNJKHODJANO);
				break;
			case DJPFBGFCPHG.MHPDHOEOGKF.SupportTeam:
				lOFICFMMPPC = new IHGPGJPJFIO(IPCCIAIAGJO.GHHMGPGKEBD(), DNJKHODJANO);
				break;
			case DJPFBGFCPHG.MHPDHOEOGKF.Geography:
				lOFICFMMPPC = new ONLHGHBOKKJ(JJKCMBNOOEI.GHHMGPGKEBD(), DNJKHODJANO);
				break;
			case DJPFBGFCPHG.MHPDHOEOGKF.Collection:
				lOFICFMMPPC = new PCCMAHIDAAN(ACPPLOFLIOC.GHHMGPGKEBD(), DNJKHODJANO);
				break;
			}
			lOFICFMMPPC?.IMNHKABDJKH(dataById3.IHCHOJFOAAJ);
			lOFICFMMPPC?.HACMGHNIMIE(dataById3.HJANMMINPGN);
			lOFICFMMPPC?.MHCBHMHCEJC(dataById3.LOFOELMBDBM.EFBNCCHMFCE);
			lOFICFMMPPC?.CBHNBBGNINH(0);
			if (lOFICFMMPPC != null)
			{
				MOLLBAIAKEA.Add(lOFICFMMPPC);
			}
		}
	}

	private void JJAHNLCOELN()
	{
		foreach (LOFICFMMPPC item in MOLLBAIAKEA)
		{
			uint dONIJOKCEHD = item.CIILIDMFNII();
			int mBJFDNPFFDM = Singleton<DJPFBGFCPHG>.Instance.JOGLPMKOBID(dONIJOKCEHD);
			item.CBHNBBGNINH(mBJFDNPFFDM);
			item.MKHOMKGKKHK(Singleton<DJPFBGFCPHG>.Instance.CEIHJCPINOI(dONIJOKCEHD));
		}
	}

	public override void OOBMAFNFHCM()
	{
		if (!JAJKDPCKKFN)
		{
			JAJKDPCKKFN = true;
			CEPPPPGCPDB();
		}
		JJAHNLCOELN();
	}
}
