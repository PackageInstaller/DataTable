using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class OOHHFFHACLB : DGMOGBPNPHL
{
	private Dictionary<int, (string, GameObject)> HODLKPHBIJH = new Dictionary<int, (string, GameObject)>();

	private bool DMPJHDGJCIG(GameObject FPGEFLMBLHH)
	{
		int instanceID = FPGEFLMBLHH.GetInstanceID();
		return HODLKPHBIJH.ContainsKey(instanceID);
	}

	public bool EPHPFGLFHHL(HGDAPNHKOBM FMMAKAFCODO, out uint PAPJDGEPNMB)
	{
		PAPJDGEPNMB = FMMAKAFCODO.HGNEHDNOFMH;
		uint num = PAPJDGEPNMB;
		if (num - 1 <= 2)
		{
			return true;
		}
		return false;
	}

	private bool MDDKGPNHGCK(string LJOKKHADJFE, out GameObject FPGEFLMBLHH)
	{
		if (DMAIBPDOCDD.IDGNLGOPFCO.MOFKBPKKLMC(LJOKKHADJFE, out FPGEFLMBLHH))
		{
			int instanceID = FPGEFLMBLHH.GetInstanceID();
			if (HODLKPHBIJH.TryGetValue(instanceID, out var _))
			{
				LoggerHelper.Error($"重复获取资源{LJOKKHADJFE}，InstanceId：{instanceID}");
			}
			else
			{
				HODLKPHBIJH.Add(instanceID, (LJOKKHADJFE, FPGEFLMBLHH));
			}
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				FPGEFLMBLHH.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BOANEGHBOGO);
			}
			return true;
		}
		FPGEFLMBLHH = null;
		return false;
	}

	private bool CCEDDMEILKB(HGMCBKNLAEM FMMAKAFCODO, out string LJOKKHADJFE)
	{
		LJOKKHADJFE = ONKBFMIIJCA.NAFMHKIJNHO(FMMAKAFCODO);
		NNIHACENKBK nNIHACENKBK = DMAIBPDOCDD.GJAFHCNKCGF;
		if (nNIHACENKBK != null && nNIHACENKBK.CCEDDMEILKB(LJOKKHADJFE))
		{
			return true;
		}
		return false;
	}

	private bool CCEDDMEILKB(HGDAPNHKOBM FMMAKAFCODO, uint MFEDIPDEJIO, out string LJOKKHADJFE)
	{
		LJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(FMMAKAFCODO, MFEDIPDEJIO);
		NNIHACENKBK nNIHACENKBK = DMAIBPDOCDD.GJAFHCNKCGF;
		if (nNIHACENKBK != null && nNIHACENKBK.CCEDDMEILKB(LJOKKHADJFE))
		{
			return true;
		}
		return false;
	}

	public override GameObject LBKJEONKPPA(HGDAPNHKOBM FMMAKAFCODO, HGMCBKNLAEM BIHKLBCJIJH, GameObject KKOOJIPIFGJ)
	{
		if (FMMAKAFCODO.DACFKFIJNDG == CODGBPCDCNP.Merge && BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			GameObject gameObject = OPICOFPMEHC(BIHKLBCJIJH);
			if (null == gameObject)
			{
				return null;
			}
			CMHOPOPCEID cMHOPOPCEID = new CMHOPOPCEID(gameObject);
			cMHOPOPCEID.ENLBOFHCEDO(KKOOJIPIFGJ);
			KAABMGCLLBE.Add(KKOOJIPIFGJ, cMHOPOPCEID);
			gameObject.SetActive(value: false);
			return gameObject;
		}
		return null;
	}

	public override GameObject MGHBIHNFAHG(OHMJJOBIMHE KJLDMPIDMEC, bool MAIMINDFNBD = true)
	{
		if (MNIKLKDLHDN(KJLDMPIDMEC, out var BPNAMLNEDMJ))
		{
			return BPNAMLNEDMJ;
		}
		return base.MGHBIHNFAHG(KJLDMPIDMEC, MAIMINDFNBD);
	}

	public override void ILNCDBKKCJG(OHMJJOBIMHE KJLDMPIDMEC, GameObject FPGEFLMBLHH, int NGCGOAEMBAC = 0)
	{
		if (DMPJHDGJCIG(FPGEFLMBLHH))
		{
			if (KAABMGCLLBE.TryGetValue(FPGEFLMBLHH, out var value))
			{
				MHKGEBCFAKA(KJLDMPIDMEC.KAALBFPOOKC, value);
			}
			EBEHNOODINK(FPGEFLMBLHH);
		}
		else
		{
			base.ILNCDBKKCJG(KJLDMPIDMEC, FPGEFLMBLHH, NGCGOAEMBAC);
		}
	}

	public override GameObject OPICOFPMEHC(HGMCBKNLAEM BIHKLBCJIJH, bool KKEDOCFPANC = false)
	{
		if (BIHKLBCJIJH == null)
		{
			return null;
		}
		if (BIHKLBCJIJH.HOHEFNPLCLH == 0)
		{
			return null;
		}
		if (!CCEDDMEILKB(BIHKLBCJIJH, out var LJOKKHADJFE))
		{
			return base.OPICOFPMEHC(BIHKLBCJIJH);
		}
		if (!MDDKGPNHGCK(LJOKKHADJFE, out var FPGEFLMBLHH))
		{
			return base.OPICOFPMEHC(BIHKLBCJIJH);
		}
		ILPCJPLBPJG(FPGEFLMBLHH, BIHKLBCJIJH);
		return FPGEFLMBLHH;
	}

	public override bool MNIKLKDLHDN(OHMJJOBIMHE KJLDMPIDMEC, out GameObject BPNAMLNEDMJ)
	{
		if (base.MNIKLKDLHDN(KJLDMPIDMEC, out BPNAMLNEDMJ))
		{
			return true;
		}
		if (!CCEDDMEILKB(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC, out var LJOKKHADJFE))
		{
			return false;
		}
		if (!MDDKGPNHGCK(LJOKKHADJFE, out BPNAMLNEDMJ))
		{
			return false;
		}
		if (EPHPFGLFHHL(KJLDMPIDMEC.CIENNEBFEHB, out var PAPJDGEPNMB))
		{
			switch (PAPJDGEPNMB)
			{
			case 1u:
				ONKBFMIIJCA.KNONLODNFHA(BPNAMLNEDMJ, KJLDMPIDMEC.CIENNEBFEHB);
				LBKJEONKPPA(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC, BPNAMLNEDMJ);
				break;
			case 2u:
			case 3u:
				ONKBFMIIJCA.KOKOCHKJFLL(BPNAMLNEDMJ, KJLDMPIDMEC.CIENNEBFEHB);
				LBKJEONKPPA(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC, BPNAMLNEDMJ);
				break;
			}
			return true;
		}
		return false;
	}

	public override void Release()
	{
		base.Release();
		if (HODLKPHBIJH.Count > 0)
		{
			(string, GameObject)[] array = HODLKPHBIJH.Values.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				(string, GameObject) tuple = array[i];
				EBEHNOODINK(tuple.Item2);
			}
			HODLKPHBIJH.Clear();
		}
	}

	public override void MHKGEBCFAKA(HGMCBKNLAEM OHOBGIGFMNL, CMHOPOPCEID GIJKGHICFIC)
	{
		if (DMPJHDGJCIG(GIJKGHICFIC.HHCCPINIOMA))
		{
			KAABMGCLLBE.Remove(GIJKGHICFIC.AEMIODFJKKJ);
			GIJKGHICFIC.GGMBBFPLMHH();
			EBEHNOODINK(GIJKGHICFIC.HHCCPINIOMA);
		}
		else
		{
			base.MHKGEBCFAKA(OHOBGIGFMNL, GIJKGHICFIC);
		}
	}

	private bool EBEHNOODINK(GameObject FPGEFLMBLHH)
	{
		int instanceID = FPGEFLMBLHH.GetInstanceID();
		if (HODLKPHBIJH.TryGetValue(instanceID, out var value))
		{
			DMAIBPDOCDD.IDGNLGOPFCO?.HDELDOOIKHG(FPGEFLMBLHH, value.Item1);
			HODLKPHBIJH.Remove(instanceID);
			return true;
		}
		return false;
	}

	public override void GENJAPLEAPK(OHMJJOBIMHE KJLDMPIDMEC, GameObject LLJMDMEOLKJ, DPAAPGDMIKK DPCBLCEADPL)
	{
		if (DMPJHDGJCIG(LLJMDMEOLKJ))
		{
			if (EPHPFGLFHHL(KJLDMPIDMEC.CIENNEBFEHB, out var PAPJDGEPNMB))
			{
				switch (PAPJDGEPNMB)
				{
				case 1u:
					ONKBFMIIJCA.DAFOMHPBPEJ(LLJMDMEOLKJ, KJLDMPIDMEC, DPCBLCEADPL);
					break;
				case 2u:
				case 3u:
					ONKBFMIIJCA.OGBBCAMDDPF(LLJMDMEOLKJ, KJLDMPIDMEC);
					break;
				}
			}
			EBEHNOODINK(LLJMDMEOLKJ);
			return;
		}
		if (KJLDMPIDMEC.CIENNEBFEHB != null)
		{
			if (KJLDMPIDMEC.CIENNEBFEHB.DACFKFIJNDG != CODGBPCDCNP.eNone)
			{
				Animator component = LLJMDMEOLKJ.GetComponent<Animator>();
				RuntimeAnimatorController pDPDNNHGBML = ((component != null) ? component.runtimeAnimatorController : null);
				bool flag = DMAIBPDOCDD.GJAFHCNKCGF?.ADMOLIAFHJI(pDPDNNHGBML) ?? false;
				if (null != component && !flag)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(component.runtimeAnimatorController);
				}
			}
			if (KAABMGCLLBE.TryGetValue(LLJMDMEOLKJ, out var value))
			{
				MHKGEBCFAKA(KJLDMPIDMEC.KAALBFPOOKC, value);
			}
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
	}

	public override void HOODHODJBCO(HGMCBKNLAEM BIHKLBCJIJH, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		GameObject FPGEFLMBLHH;
		if (!CCEDDMEILKB(BIHKLBCJIJH, out var LJOKKHADJFE))
		{
			base.HOODHODJBCO(BIHKLBCJIJH, JJKNCOLEFOO);
		}
		else if (!MDDKGPNHGCK(LJOKKHADJFE, out FPGEFLMBLHH))
		{
			base.HOODHODJBCO(BIHKLBCJIJH, JJKNCOLEFOO);
		}
		else
		{
			JJKNCOLEFOO(LJOKKHADJFE, FPGEFLMBLHH, null);
		}
	}
}
