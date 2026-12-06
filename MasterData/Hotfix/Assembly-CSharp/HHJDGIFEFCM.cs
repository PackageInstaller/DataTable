using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class HHJDGIFEFCM
{
	private ANKIKEGEIBL BJKKGJNDIGM;

	private LMAIIFAKIDH.HCOCHLLPMMM LJCAPBMLJOC = LMAIIFAKIDH.HCOCHLLPMMM.SpotOne;

	private MGEBOGFNPFB FNKJALNJOCP;

	private bool KPCEJLCABCI;

	private bool ICIMEGEECII;

	private Camera LBIENJNLDJC;

	private GameObject AAFLPOEJELP;

	private Transform JMEKFDBFBDE;

	private Transform IPAJGAFJMOD;

	public MGEBOGFNPFB DGGOMGGPFOH => FNKJALNJOCP;

	private void CPEILANIBLM(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ == null)
		{
			Debug.LogError("加载" + LJOKKHADJFE + "失败");
			return;
		}
		AAFLPOEJELP = BPNAMLNEDMJ as GameObject;
		if (AAFLPOEJELP == null)
		{
			Debug.LogError("加载" + LJOKKHADJFE + "失败");
			return;
		}
		if (JMEKFDBFBDE == null)
		{
			Debug.LogError("加载" + LJOKKHADJFE + "失败,父节点不存在");
			return;
		}
		AAFLPOEJELP.transform.SetParent(JMEKFDBFBDE, worldPositionStays: false);
		IPAJGAFJMOD = AAFLPOEJELP.GetComponent<Transform>();
		IPAJGAFJMOD.SetAsLastSibling();
		AAFLPOEJELP.EOKOHGMAPGK(KBEBLHEANKM.EKCHDEJJGGA);
		ABDJHMBFMBN(ICIMEGEECII);
		KPCEJLCABCI = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnItemSpineLoaded, LJCAPBMLJOC, null);
	}

	private string INPCDELNIBI()
	{
		if (FNKJALNJOCP.HFECNFHCGGM == 0 || FNKJALNJOCP.IOEKNJMJJPD == null)
		{
			return string.Empty;
		}
		return FNKJALNJOCP.IOEKNJMJJPD.FOCPACOEFBM;
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		ICIMEGEECII = NMBFAHLNFFF;
		if (IPAJGAFJMOD != null)
		{
			IPAJGAFJMOD.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public void BLKEKEBECPI()
	{
		Vector3 vector = Singleton<LMAIIFAKIDH>.Instance.DNAPMHGODMK();
		IKFEKJOELCN(vector);
	}

	public void CDGBJPIFIIN(Transform NMMILDIJDLE)
	{
		if (!(NMMILDIJDLE == null))
		{
			JMEKFDBFBDE = NMMILDIJDLE;
			if (!(IPAJGAFJMOD == null))
			{
				IPAJGAFJMOD.SetParent(NMMILDIJDLE, worldPositionStays: false);
			}
		}
	}

	public void IKFEKJOELCN(Vector2 HIBJHKBGELE)
	{
		if (!(IPAJGAFJMOD == null))
		{
			IPAJGAFJMOD.position = HIBJHKBGELE;
		}
	}

	public HHJDGIFEFCM(ANKIKEGEIBL GOJLNCKEACJ, LMAIIFAKIDH.HCOCHLLPMMM FKAHGMJKKGE, MGEBOGFNPFB DCBCAKNOHJF, Transform NMMILDIJDLE = null)
	{
		BJKKGJNDIGM = GOJLNCKEACJ;
		LJCAPBMLJOC = FKAHGMJKKGE;
		FNKJALNJOCP = DCBCAKNOHJF;
		JMEKFDBFBDE = NMMILDIJDLE;
		LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.Default);
		KPCEJLCABCI = false;
		ABDJHMBFMBN(NMBFAHLNFFF: false);
	}

	public void GCOIBHGFMOC()
	{
		if (AAFLPOEJELP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AAFLPOEJELP);
			AAFLPOEJELP = null;
		}
		KPCEJLCABCI = false;
	}

	public bool MMLKGEJFGGL()
	{
		if (KPCEJLCABCI)
		{
			return true;
		}
		string text = INPCDELNIBI();
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		Singleton<JIHMNDGPNMF>.Instance.FAOLJCMFECE(text, CPEILANIBLM);
		return true;
	}
}
