using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDEEDIDOHAP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private VirtualListEx LLGIODPMLMG;

	private ScrollListChild BPBNPJJHEKA;

	private Button GHDMDAPFCCB;

	private Text GJDCICPAIFF;

	private List<HNPPFPGFFLC> FNHNKMHAAAM;

	private void BAKJLBOOAIM(GameObject PJIBLJBPEAO)
	{
		Singleton<CNDEDCDMLAG>.Instance.PNNPDAAPELG((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				PMFPKGHKKNI(null);
			}
		});
	}

	private void BHBHDEGFAGI(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		MJHJCPICCOD obj = FDMMKGKDJHI.DMLAAAJAFLL as MJHJCPICCOD;
		HNPPFPGFFLC hNPPFPGFFLC = FNHNKMHAAAM.get_Item(JFDBEBMJNEE);
		obj.OEFDOBHINHI((uint)hNPPFPGFFLC.HFECNFHCGGM, hNPPFPGFFLC.MBDABOECGJH, 0L);
		obj.NEKENOLFAJM(OLNJLCGMCGL: true);
		obj.MMGENNMKPJJ();
		bool jMIBAFKJDJF = HOMJKCMHFCE.OMFPOKKFHHO(hNPPFPGFFLC.HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
		obj.EMEKLHGJJBL(jMIBAFKJDJF);
	}

	[CompilerGenerated]
	private void IDMOHNMJNLB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PMFPKGHKKNI(null);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		LLGIODPMLMG.ABEOKLHACPO = NMNFELNMNGL;
		LLGIODPMLMG.PLPAJEHLGFB = BHBHDEGFAGI;
		GGOCFLDOGHF();
		int iHCHOJFOAAJ = LKPKEOCIFAI.NFHGNKKDPII.OPGFIEKIKLK;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)iHCHOJFOAAJ);
		GJDCICPAIFF.text = lDLDDKKCPLH.NPAELKKBLIA();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = BAKJLBOOAIM;
	}

	private void GGOCFLDOGHF()
	{
		FNHNKMHAAAM = new List<HNPPFPGFFLC>();
		for (uint num = 1u; num <= Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.PCMMOEJPPCC; num++)
		{
			OKHABBCCACK dataById = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + num, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item in dataById.LCMNOPGILLF)
			{
				HOHIFCAPLGA(FNHNKMHAAAM, item.Key, item.Value);
			}
		}
		LLGIODPMLMG.NDHGHLJMJKB = FNHNKMHAAAM.Count;
		LLGIODPMLMG.OOBMAFNFHCM();
	}

	public IDEEDIDOHAP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = component.GMBACJEEACH<Button>("mBtn_CloseBg");
		LLGIODPMLMG = component.GMBACJEEACH<VirtualListEx>("mVirtualListAdvance");
		BPBNPJJHEKA = component.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		GHDMDAPFCCB = component.GMBACJEEACH<Button>("mBtn_Buy");
		GJDCICPAIFF = component.GMBACJEEACH<Text>("mText_Price");
	}

	private OONLPLPJHMF NMNFELNMNGL()
	{
		MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(BPBNPJJHEKA.GHHMGPGKEBD());
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = mJHJCPICCOD.IGPGPFPFPKL().gameObject,
			DMLAAAJAFLL = mJHJCPICCOD
		};
	}

	private void HOHIFCAPLGA(List<HNPPFPGFFLC> NMLMPFEBAHA, uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		int num = 0;
		for (int i = 0; i < NMLMPFEBAHA.Count; i++)
		{
			if (NMLMPFEBAHA.get_Item(i).HFECNFHCGGM == KOKKEMABOMA)
			{
				num = NMLMPFEBAHA.get_Item(i).MBDABOECGJH;
				NMLMPFEBAHA.get_Item(i).MBDABOECGJH = (int)(num + KKNJLNOCKJM);
			}
		}
		if (num == 0)
		{
			NMLMPFEBAHA.Add(new HNPPFPGFFLC
			{
				HFECNFHCGGM = (int)KOKKEMABOMA,
				MBDABOECGJH = (int)KKNJLNOCKJM
			});
		}
		NMLMPFEBAHA.Sort((HNPPFPGFFLC a, HNPPFPGFFLC b) =>
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(a.HFECNFHCGGM);
			return HOMJKCMHFCE.OMFPOKKFHHO(b.HFECNFHCGGM).IILPPJKCLIO - oIJFLKHENML.IILPPJKCLIO;
		});
	}
}
