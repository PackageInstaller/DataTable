using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKEPKGECFJH
{
	public enum NBDAOFAIOJN
	{
		Normal,
		Lobby
	}

	public class EMBNGMEBMNF
	{
		public uint KEMMIJMOFMM;

		public PAKFDMOIIFN CCPAAIOJCBA;

		public bool IGEOKNILOCF;

		public ReplaceableModel.NCAMMDGGFNF KLFLCLAAAAC;

		public ReplaceableModel.JGNODIPFEKB EIHOCEJEELD;

		public uint ANCFIOPEELC;

		public OOEDOMCFFAM HNGFJEBBPGP;

		public NBDAOFAIOJN HMHGOMBBOCC;

		public EMBNGMEBMNF(uint GIGHFGPKOEH, PAKFDMOIIFN FLBLNKGKFKE, bool MLAEJJNBIAI, ReplaceableModel.NCAMMDGGFNF IHPGBEIMPGG, ReplaceableModel.JGNODIPFEKB KPMFPNLNHME, uint CGFEEPKJELK, OOEDOMCFFAM OKOHJMONMDH, NBDAOFAIOJN NHPHBACBDBB = NBDAOFAIOJN.Normal)
		{
			KEMMIJMOFMM = GIGHFGPKOEH;
			CCPAAIOJCBA = FLBLNKGKFKE;
			IGEOKNILOCF = MLAEJJNBIAI;
			KLFLCLAAAAC = IHPGBEIMPGG;
			EIHOCEJEELD = KPMFPNLNHME;
			ANCFIOPEELC = CGFEEPKJELK;
			HNGFJEBBPGP = OKOHJMONMDH;
			HMHGOMBBOCC = NHPHBACBDBB;
		}
	}

	private EMBNGMEBMNF KIGIJFLEFDB;

	private PAKFDMOIIFN HFCOKKOADIJ;

	private bool EDAEKBMDGFP;

	private bool BAHLBFFAHKC;

	private NBDAOFAIOJN HNFCIPPKFFM;

	private uint CECCBGOLOPO;

	private ReplaceableModel.NCAMMDGGFNF FCLPMEDGOKP;

	private ReplaceableModel.JGNODIPFEKB PNOBDOAOBKP;

	private uint CGFEEPKJELK;

	private uint CBAAHCNKCIL;

	private BEKIHEFNAOA LGEOFKOFHFE;

	private OOEDOMCFFAM OCECPOGDBJC;

	private List<uint> KFDMIIOKFOE = new List<uint>();

	private List<PBGIJBFDCGF> NDDKADLIIHM = new List<PBGIJBFDCGF>();

	private Dictionary<uint, PBGIJBFDCGF> FFOGBHBNAJL = new Dictionary<uint, PBGIJBFDCGF>();

	private Action<DKEPKGECFJH> PLCGFDNJJPI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild ILFJMIBAGAF;

	private Button CLGCPGOHAND;

	public uint KEMMIJMOFMM => CECCBGOLOPO;

	public ReplaceableModel.NCAMMDGGFNF KLFLCLAAAAC => FCLPMEDGOKP;

	public uint ANCFIOPEELC => CGFEEPKJELK;

	public uint KICKMLOIBBM => CBAAHCNKCIL;

	private void CELGBLGCDJI(uint DONIJOKCEHD)
	{
		CBAAHCNKCIL = DONIJOKCEHD;
		HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(CBAAHCNKCIL);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
		if (dataById2 != null && Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) != 0)
		{
			Singleton<KDNAIFILDIH>.Instance.HCHIGKHMPAI(OCECPOGDBJC.BJHIGAPDGBP, dataById.HFECNFHCGGM);
		}
		if (HFCOKKOADIJ != null)
		{
			ReplaceableModel component = HFCOKKOADIJ.LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
			if (component != null)
			{
				component.JJOOIEPLCCH(KIGIJFLEFDB.KEMMIJMOFMM, CBAAHCNKCIL);
				component.BDOHFNHGIAF();
			}
			else
			{
				LoggerHelper.Error("UIStoreAppearancePartChangeItem OnClickItem ReplaceableModel == null.");
			}
		}
		ACHFFKKMFJF();
		NBHDKLKGGIJ();
		PLCGFDNJJPI(this);
	}

	private void CCJBBKKOEFF(GameObject PJIBLJBPEAO)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void ACHFFKKMFJF()
	{
		foreach (KeyValuePair<uint, PBGIJBFDCGF> item in FFOGBHBNAJL)
		{
			uint key = item.Key;
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key) != null)
			{
				PBGIJBFDCGF value = item.Value;
				value.NKKEJDKGIKJ(GFDABLKFBKG: false);
				value.KAEKFEPMOGF(JMIBAFKJDJF: false);
				if (CBAAHCNKCIL == key)
				{
					value.NKKEJDKGIKJ(GFDABLKFBKG: true);
					value.KAEKFEPMOGF(JMIBAFKJDJF: true);
				}
			}
		}
	}

	public void OJCEFIDPFID(uint DONIJOKCEHD)
	{
		CBAAHCNKCIL = DONIJOKCEHD;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ILFJMIBAGAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentPart");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void BIAOPJMJOEO(Action<DKEPKGECFJH> JJKNCOLEFOO)
	{
		PLCGFDNJJPI = JJKNCOLEFOO;
	}

	public DKEPKGECFJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LPLBCCPPDCB(Dictionary<uint, uint> MJDKIGLPFCL)
	{
		CGFEEPKJELK = MJDKIGLPFCL.get_Item(CECCBGOLOPO);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < NDDKADLIIHM.Count; i++)
		{
			NDDKADLIIHM.get_Item(i).GCOIBHGFMOC();
		}
		if (NDDKADLIIHM.Count > 0)
		{
			LHNGKALMHLN.FEGOPPKBHKH(ILFJMIBAGAF.transform);
		}
		NDDKADLIIHM.Clear();
	}

	public void NBHDKLKGGIJ(PBGIJBFDCGF KMKFPLPEBII = null)
	{
		foreach (KeyValuePair<uint, PBGIJBFDCGF> item in FFOGBHBNAJL)
		{
			uint key = item.Key;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			if (dataById == null)
			{
				continue;
			}
			PBGIJBFDCGF value = item.Value;
			HPFJCIFGOAF dataById2 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(key);
			value.NKKEJDKGIKJ(GFDABLKFBKG: false);
			value.NEKENOLFAJM(OLNJLCGMCGL: false);
			value.LIECKMJFODD(Singleton<KDNAIFILDIH>.Instance.LHEGEODNNOJ(OCECPOGDBJC.BJHIGAPDGBP, key, dataById2.NLAPNGKEJNJ));
			if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById.PAPJDGEPNMB, key) == 0)
			{
				value.NEKENOLFAJM(OLNJLCGMCGL: true);
			}
			if (HNFCIPPKFFM == NBDAOFAIOJN.Lobby)
			{
				if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById.PAPJDGEPNMB, CBAAHCNKCIL) > 0)
				{
					if (CBAAHCNKCIL == key)
					{
						value.NKKEJDKGIKJ(GFDABLKFBKG: true);
					}
				}
				else if (CGFEEPKJELK == key)
				{
					value.NKKEJDKGIKJ(GFDABLKFBKG: true);
				}
			}
			else if (CGFEEPKJELK == 0 && dataById2.HPIFEMHEEMJ == 1)
			{
				value.NKKEJDKGIKJ(GFDABLKFBKG: true);
			}
			else if (CGFEEPKJELK == key)
			{
				value.NKKEJDKGIKJ(GFDABLKFBKG: true);
			}
			value.DABKGNIFEIJ(dataById2.HPCJHAGGGNI == 1 && PNOBDOAOBKP == ReplaceableModel.JGNODIPFEKB.Lounge);
		}
	}

	public void PKBKGFGNFBL(EMBNGMEBMNF IDFKEIHHIAN, bool JPIFNDOCIFA = false)
	{
		if (IDFKEIHHIAN == null)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		FFOGBHBNAJL.Clear();
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		KIGIJFLEFDB = IDFKEIHHIAN;
		CECCBGOLOPO = IDFKEIHHIAN.KEMMIJMOFMM;
		HFCOKKOADIJ = IDFKEIHHIAN.CCPAAIOJCBA;
		EDAEKBMDGFP = IDFKEIHHIAN.IGEOKNILOCF;
		FCLPMEDGOKP = IDFKEIHHIAN.KLFLCLAAAAC;
		PNOBDOAOBKP = IDFKEIHHIAN.EIHOCEJEELD;
		CGFEEPKJELK = IDFKEIHHIAN.ANCFIOPEELC;
		CBAAHCNKCIL = IDFKEIHHIAN.ANCFIOPEELC;
		OCECPOGDBJC = IDFKEIHHIAN.HNGFJEBBPGP;
		BAHLBFFAHKC = JPIFNDOCIFA;
		HNFCIPPKFFM = IDFKEIHHIAN.HMHGOMBBOCC;
		LGEOFKOFHFE = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(KIGIJFLEFDB.KEMMIJMOFMM);
		DCLHIBHKHKB.text = LGEOFKOFHFE.OLEONHEBKMF.EFBNCCHMFCE;
		CLGCPGOHAND.transform.parent.KJKHOEOBEPE(LGEOFKOFHFE.NDLKFOIFFAM);
		CLGCPGOHAND.HNHNMLLJGOI(CCJBBKKOEFF);
		EBAKINCPHMN();
		CCEOOCADION();
	}

	public void CCEOOCADION()
	{
		Transform transform = ILFJMIBAGAF.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (uint item in KFDMIIOKFOE)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? ILFJMIBAGAF.GHHMGPGKEBD() : transform.GetChild(num));
			PBGIJBFDCGF pBGIJBFDCGF = null;
			if (num < NDDKADLIIHM.Count)
			{
				pBGIJBFDCGF = NDDKADLIIHM.get_Item(num);
			}
			else
			{
				pBGIJBFDCGF = new PBGIJBFDCGF(transform2);
				NDDKADLIIHM.Add(pBGIJBFDCGF);
			}
			pBGIJBFDCGF.PKBKGFGNFBL(item, BAHLBFFAHKC);
			HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item);
			pBGIJBFDCGF.LIECKMJFODD(Singleton<KDNAIFILDIH>.Instance.LHEGEODNNOJ(OCECPOGDBJC.BJHIGAPDGBP, dataById.HFECNFHCGGM, dataById.FEFAFNNJBJD));
			pBGIJBFDCGF.DABKGNIFEIJ(dataById.HPCJHAGGGNI == 1 && PNOBDOAOBKP == ReplaceableModel.JGNODIPFEKB.Lounge);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.HFECNFHCGGM);
			if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)dataById2.PAPJDGEPNMB, dataById.HFECNFHCGGM) == 0)
			{
				pBGIJBFDCGF.NEKENOLFAJM(OLNJLCGMCGL: true);
			}
			else
			{
				pBGIJBFDCGF.NEKENOLFAJM(OLNJLCGMCGL: false);
			}
			if ((CGFEEPKJELK == 0 && dataById.HPIFEMHEEMJ == 1) || CGFEEPKJELK == item)
			{
				pBGIJBFDCGF.NKKEJDKGIKJ(GFDABLKFBKG: true);
				pBGIJBFDCGF.KAEKFEPMOGF(JMIBAFKJDJF: true);
			}
			else
			{
				pBGIJBFDCGF.NKKEJDKGIKJ(GFDABLKFBKG: false);
				pBGIJBFDCGF.KAEKFEPMOGF(JMIBAFKJDJF: false);
			}
			pBGIJBFDCGF.BIAOPJMJOEO(CELGBLGCDJI);
			FFOGBHBNAJL.set_Item(item, pBGIJBFDCGF);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	private unsafe void EBAKINCPHMN()
	{
		KFDMIIOKFOE = new List<uint>(LGEOFKOFHFE.OFHDNCKBNJE);
		KFDMIIOKFOE.Sort((uint a, uint b) =>
		{
			//IL_0007: Invalid comparison between I and F4
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Invalid comparison between Unknown and I8
			//IL_000a: Invalid comparison between Unknown and I4
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected Obj, but got Unknown
			//IL_0052: Invalid comparison between I and Unknown
			//IL_005a: Expected F8, but got I4
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Invalid comparison between Unknown and I8
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048->IL0081: Incompatible stack heights: 0 vs 1
			_003F val;
			if (6f != 8.252176E+17f)
			{
				if ((int)/*Error near IL_000c: Stack underflow*/ != (int)checked((uint)/*Error near IL_000a: Stack underflow*/))
				{
					if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
					{
						goto IL_004c;
					}
					if ((int)/*Error near IL_0012: Stack underflow*/ >= 111)
					{
						if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0017: Invalid branch target*/;
					}
				}
				else
				{
					OIJFLKHENML oIJFLKHENML = (OIJFLKHENML)checked((uint)/*Error near IL_0045: Stack underflow*/);
					if (/*Error near IL_0048: Stack underflow*/ >= /*Error near IL_0048: Stack underflow*/)
					{
						goto IL_0081;
					}
				}
				if (/*Error near IL_004a: Stack underflow*/ >= /*Error near IL_004a: Stack underflow*/)
				{
					if ((int)/*Error near IL_005a: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_005d: Stack underflow*/ < ~/*Error near IL_005b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0062: Stack underflow*/ <= /*Error near IL_0062: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0062: Invalid branch target*/;
				}
				if (/*Error near IL_004c: Stack underflow*/ >= /*Error near IL_004c: Stack underflow*/)
				{
					goto IL_004c;
				}
				if ((long)/*Error near IL_007d: Stack underflow*/ > (long)(/*Error near IL_007a: Stack underflow*/ - /*Error near IL_007a: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_007f: Stack underflow*/ != /*Error near IL_007f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0080: Stack underflow*/ = /*Error near IL_0080: Stack underflow*/;
				val = ~/*Error near IL_0081: Stack underflow*/;
			}
			else
			{
				if ((long)/*Error near IL_0063: Stack underflow*/ > (long)(/*Error near IL_0060: Stack underflow*/ - /*Error near IL_0060: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0065: Stack underflow*/ == /*Error near IL_0065: Stack underflow*/)
				{
					return (int)/*Error near IL_0066: Stack underflow*/;
				}
				if (/*Error near IL_0070: Stack underflow*/ == /*Error near IL_0070: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0075: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (8u > 1784231454u)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_007f: Stack underflow*/ != /*Error near IL_007f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0080: Stack underflow*/ = /*Error near IL_0080: Stack underflow*/;
				val = ~/*Error near IL_0081: Stack underflow*/;
			}
			goto IL_0081;
			IL_004c:
			if ((nint)((Array)(/*Error near IL_004f: Stack underflow*/ / /*Error near IL_004c: ldloca 48 (out-of-bounds)*/)).LongLength >= (nint)/*Error near IL_0050: ldarga 49 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(double*)(nint)/*Error near IL_005a: Stack underflow*/ = 63.0;
			if (/*Error near IL_005d: Stack underflow*/ < ~/*Error near IL_005b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0062: Stack underflow*/ <= /*Error near IL_0062: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0062: Invalid branch target*/;
			IL_0081:
			if (/*Error near IL_0086: Stack underflow*/ <= val)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0086: Read out of bounds.*/;
		});
	}
}
