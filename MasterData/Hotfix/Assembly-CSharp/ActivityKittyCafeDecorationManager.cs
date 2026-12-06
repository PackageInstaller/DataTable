using System.Collections.Generic;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class ActivityKittyCafeDecorationManager : ActivityKittyCafeManagerBase
{
	private const uint LGPHAHLAKFI = 3u;

	private const uint OMJALDHLCPA = 3u;

	private bool HEBOKCEDJFC;

	private bool GIPIEKABMIK;

	private GameObject MKNEBOECPAG;

	private Transform LMECABOCLOH;

	private Transform OCEAHDACGBJ;

	private CLOCNNANHPN PCHGLMIABPK;

	private List<ELFHGMIKNKC> HAOILLLCJAA = new List<ELFHGMIKNKC>();

	private LMAIIFAKIDH MGHKFFLHNBJ;

	private Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, HHJDGIFEFCM> AEPOAJMCEMI = new Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, HHJDGIFEFCM>();

	private Dictionary<string, LMAIIFAKIDH.HCOCHLLPMMM> DAKBEDBFCJI = new Dictionary<string, LMAIIFAKIDH.HCOCHLLPMMM>
	{
		{
			"Activity_KittyCafe_1",
			LMAIIFAKIDH.HCOCHLLPMMM.SpotOne
		},
		{
			"Activity_KittyCafe_2",
			LMAIIFAKIDH.HCOCHLLPMMM.SpotTwo
		},
		{
			"Activity_KittyCafe_3",
			LMAIIFAKIDH.HCOCHLLPMMM.SpotThree
		}
	};

	private Dictionary<uint, string> AOLDBPFIOHK = new Dictionary<uint, string>
	{
		{ 1u, "activity_cafe_kittycatch_01" },
		{ 2u, "activity_cafe_kittycatch_02" },
		{ 3u, "activity_cafe_kittycatch_03" }
	};

	private Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, Transform> IALMJOIBJLL = new Dictionary<LMAIIFAKIDH.HCOCHLLPMMM, Transform>();

	private ActivityKittycafe2ArticleModel LODPFOFOCJD;

	private bool NBLJFDHPMIF;

	private static uint AHNLCBDPICH => NLAEDIPELKB.AHNLCBDPICH();

	public void BDFLGNPDBEC(bool MGAENHIMKNK)
	{
		if (PCHGLMIABPK != null)
		{
			PCHGLMIABPK.BDFLGNPDBEC(MGAENHIMKNK);
		}
	}

	public void NNGNKBKJBEJ(AODFIJKINIM ONPKOMKEIDC)
	{
		if (ONPKOMKEIDC != null && !(OCEAHDACGBJ == null))
		{
			NNGNKBKJBEJ(ONPKOMKEIDC.ODOOGKNMLHD);
		}
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
	}

	public void DNCLGOMHABB(bool JLDANEKNAAH)
	{
		if (!(OCEAHDACGBJ == null))
		{
			OCEAHDACGBJ.KJKHOEOBEPE(JLDANEKNAAH);
		}
	}

	private void LFDBMNMPHFN()
	{
		foreach (KeyValuePair<LMAIIFAKIDH.HCOCHLLPMMM, HHJDGIFEFCM> item in AEPOAJMCEMI)
		{
			item.Value.GCOIBHGFMOC();
		}
		AEPOAJMCEMI.Clear();
	}

	private void AAIBBMNPFKM()
	{
		IALMJOIBJLL.Clear();
		LFDBMNMPHFN();
		CBOAIJBBDEC();
		LODPFOFOCJD = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FDNIBPPDOOK(AHNLCBDPICH);
		if (LODPFOFOCJD == null || LODPFOFOCJD.PKCMHEJCJNC.GPDDACIFEMK != 3)
		{
			return;
		}
		string text = "";
		foreach (KeyValuePair<uint, string> item in AOLDBPFIOHK)
		{
			if (Singleton<LMAIIFAKIDH>.Instance.MHHFMANHECB >= item.Key)
			{
				text = item.Value;
			}
		}
		if (text == "")
		{
			return;
		}
		Transform iIHMKDNGOAA = MMJCJHGDHGJ.ELKJBCBJPNG(LODPFOFOCJD.AKDDMOLDNOI().GBNCDMBLKMC().transform, text);
		OCEAHDACGBJ = MMJCJHGDHGJ.ELKJBCBJPNG(iIHMKDNGOAA, "Cat");
		foreach (KeyValuePair<string, LMAIIFAKIDH.HCOCHLLPMMM> item2 in DAKBEDBFCJI)
		{
			Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(iIHMKDNGOAA, item2.Key);
			if (transform != null)
			{
				LMAIIFAKIDH.HCOCHLLPMMM key = DAKBEDBFCJI.get_Item(item2.Key);
				IALMJOIBJLL.set_Item(key, transform.transform);
			}
		}
		if (!HEBOKCEDJFC)
		{
			HEBOKCEDJFC = true;
			HENHOBPMFMJ();
		}
	}

	public override void CNPBKPOBKKB()
	{
	}

	public void LJJAJMIBOAI()
	{
		LFDBMNMPHFN();
		HENHOBPMFMJ();
	}

	public override void HIMGLOBHPPI()
	{
	}

	public override void HDHBPLBCFEH()
	{
		base.HDHBPLBCFEH();
		MGHKFFLHNBJ = Singleton<LMAIIFAKIDH>.Instance;
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.AllArticleLoadEnd, PMDLIGKNIGD);
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnArticleUpgraded, JIHGNECDMHA);
		}
	}

	public override void OCHEEHEMFOP(bool DOPNDNCHIAB)
	{
	}

	public override void PIAIIPACHOK()
	{
	}

	private void PMDLIGKNIGD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public override void BLKFLKMDMDO()
	{
	}

	public override void OPHOBEECLBC()
	{
	}

	public override void EFMIHFBCBBP()
	{
		base.EFMIHFBCBBP();
		PIAIIPACHOK();
	}

	public void JMLGINOHNMJ(bool MGAENHIMKNK)
	{
		if (PCHGLMIABPK != null)
		{
			PCHGLMIABPK.FNJBELJGJFD(MGAENHIMKNK);
		}
	}

	public void CPNGMNCIJNK(bool EECHJBEKAJE = false)
	{
		if (LODPFOFOCJD == null)
		{
			LODPFOFOCJD = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FDNIBPPDOOK(AHNLCBDPICH);
		}
		if (!(LODPFOFOCJD == null) && LODPFOFOCJD.PKCMHEJCJNC.GPDDACIFEMK == 3)
		{
			LODPFOFOCJD.AKDDMOLDNOI().GBNCDMBLKMC().EOKOHGMAPGK(KBEBLHEANKM.EKCHDEJJGGA);
			LODPFOFOCJD.AKDDMOLDNOI().GBNCDMBLKMC().layer = KBEBLHEANKM.JMFLNCCFENO;
		}
	}

	private void JIHGNECDMHA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void HENHOBPMFMJ()
	{
		foreach (KeyValuePair<LMAIIFAKIDH.HCOCHLLPMMM, EKLGPJFIFEA> item in MGHKFFLHNBJ.AMGAEAOMKOD)
		{
			Transform transform = null;
			if (IALMJOIBJLL.ContainsKey(item.Key))
			{
				transform = IALMJOIBJLL.get_Item(item.Key);
			}
			if (!(transform == null))
			{
				HHJDGIFEFCM hHJDGIFEFCM = new HHJDGIFEFCM(this, item.Key, item.Value.KLKCBNIDKIC, transform);
				hHJDGIFEFCM.MMLKGEJFGGL();
				hHJDGIFEFCM.ABDJHMBFMBN(NMBFAHLNFFF: true);
				AEPOAJMCEMI.set_Item(item.Key, hHJDGIFEFCM);
			}
		}
		HEBOKCEDJFC = false;
	}

	public void NNGNKBKJBEJ(uint JNMMLBGMDJB)
	{
		uint num = 0u;
		if (PCHGLMIABPK != null)
		{
			num = PCHGLMIABPK.LIBHHKGMPDG;
			PCHGLMIABPK.GCOIBHGFMOC();
		}
		PCHGLMIABPK = null;
		PCHGLMIABPK = new CLOCNNANHPN(JNMMLBGMDJB, OCEAHDACGBJ);
		PCHGLMIABPK.MMLKGEJFGGL();
		PCHGLMIABPK.IBHLNCGFODE(KBEBLHEANKM.EKCHDEJJGGA);
		PCHGLMIABPK.ABDJHMBFMBN(NMBFAHLNFFF: true);
		PCHGLMIABPK.PBEDHJLFBHF(JNMMLBGMDJB);
		PCHGLMIABPK.HIMPGBGDHKP("idle");
		NBLJFDHPMIF = false;
		if (num != JNMMLBGMDJB)
		{
			NBLJFDHPMIF = true;
		}
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		JEOHPOOHDIA();
		LFDBMNMPHFN();
		IALMJOIBJLL.Clear();
		HEBOKCEDJFC = false;
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			LODPFOFOCJD = null;
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.AllArticleLoadEnd, PMDLIGKNIGD);
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnArticleUpgraded, JIHGNECDMHA);
		}
	}

	public override void HDEEKGGDAHK()
	{
	}

	public void CBOAIJBBDEC()
	{
		if (PCHGLMIABPK != null)
		{
			PCHGLMIABPK.GCOIBHGFMOC();
		}
		PCHGLMIABPK = null;
	}

	public void JJGNOFILHPN(LMAIIFAKIDH.HCOCHLLPMMM HCJBIKADEKJ, MGEBOGFNPFB NCPOJCFFKPN)
	{
		if (NCPOJCFFKPN == null || !AEPOAJMCEMI.ContainsKey(HCJBIKADEKJ))
		{
			return;
		}
		HHJDGIFEFCM hHJDGIFEFCM = AEPOAJMCEMI.get_Item(HCJBIKADEKJ);
		if (hHJDGIFEFCM.DGGOMGGPFOH.HFECNFHCGGM != NCPOJCFFKPN.HFECNFHCGGM)
		{
			hHJDGIFEFCM.GCOIBHGFMOC();
			Transform nMMILDIJDLE = null;
			if (IALMJOIBJLL.ContainsKey(HCJBIKADEKJ))
			{
				nMMILDIJDLE = IALMJOIBJLL.get_Item(HCJBIKADEKJ);
			}
			HHJDGIFEFCM hHJDGIFEFCM2 = new HHJDGIFEFCM(this, HCJBIKADEKJ, NCPOJCFFKPN, nMMILDIJDLE);
			hHJDGIFEFCM2.MMLKGEJFGGL();
			hHJDGIFEFCM2.ABDJHMBFMBN(NMBFAHLNFFF: true);
			AEPOAJMCEMI.set_Item(HCJBIKADEKJ, hHJDGIFEFCM2);
		}
	}

	private void JEOHPOOHDIA()
	{
		if (HAOILLLCJAA == null || HAOILLLCJAA.Count <= 0)
		{
			return;
		}
		foreach (ELFHGMIKNKC item in HAOILLLCJAA)
		{
			item.OFCHJEBIIKP();
		}
	}
}
