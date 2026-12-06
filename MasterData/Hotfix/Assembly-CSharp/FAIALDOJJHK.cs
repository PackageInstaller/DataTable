using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Darkov.Common;
using UnityEngine;
using UnityEngine.UI;

internal sealed class FAIALDOJJHK : IDisposable
{
	private enum JEFGAOFLCNM
	{
		Idle,
		FadingOut,
		FadingIn
	}

	[CompilerGenerated]
	private sealed class KBPJIFDAMHF
	{
		public uint id;

		internal bool NIGMMDIOCPD(GAOOFLGBMEG candidate)
		{
			return ((candidate.KNPNPCECFFF.HPJHGCMDJAB == BBPIJINCIDA.Death) ? 1879048192 : (0x70000000 | candidate.KNPNPCECFFF.IPJLIJJDJBC)) == id;
		}

		public KBPJIFDAMHF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class PNLLLKBOMKA
	{
		public AHLHMLDPFNL selection;

		public PNLLLKBOMKA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool NMDIOCGDJHP(GAOOFLGBMEG option)
		{
			return option.KNPNPCECFFF.Equals(selection);
		}
	}

	[CompilerGenerated]
	private sealed class BDGPAOEMIOI
	{
		public BKGIAHOFACG region;

		public FAIALDOJJHK _003C_003E4__this;

		internal bool LEEDJDIDMFM(GAOOFLGBMEG option)
		{
			if (_003C_003E4__this.MKEBDNFIBFA.FODBJDFHHJC(option))
			{
				return _003C_003E4__this.NKEOJKPBNPM(option, region);
			}
			return false;
		}

		public BDGPAOEMIOI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private static readonly int OMPEPJPLKIF = Animator.StringToHash("SwitchFadeOut");

	private static readonly int FILEAIPOCDO = Animator.StringToHash("SwitchFadeIn");

	private static readonly int JJGKHLNAJNO = Animator.StringToHash("Base Layer.SwitchFadeOut");

	private static readonly int DOAJOBOFHFE = Animator.StringToHash("Base Layer.SwitchFadeIn");

	private readonly AIKLLLOGGOI KNBFCIFPLDD;

	private readonly PJMHEMDCKDO HDBJHBOHDDL;

	private readonly HLIKEDGONHF MKEBDNFIBFA;

	private readonly BENFNENABOK HKIFEAOGDOM;

	private readonly MIFFDNKNBHJ DGMEEJKEBEH;

	private readonly FLMKADIIKNM JAOPKNCIPGP;

	private readonly FLMKADIIKNM OPGFNIBCECG;

	private readonly List<DLJAGMFGAOB> MPDKDKGDONF = new List<DLJAGMFGAOB>();

	private readonly List<BONDIMEEALO> DGPIBDONLHC = new List<BONDIMEEALO>();

	private readonly List<EKBHOIHCBHH> DLJCGPPDCMG = new List<EKBHOIHCBHH>();

	private readonly Dictionary<string, Sprite> NNALIEBGEGI = new Dictionary<string, Sprite>();

	private readonly List<GAOOFLGBMEG> DNENAEDCFEE = new List<GAOOFLGBMEG>();

	private List<GAOOFLGBMEG> POEEIJICKCL = new List<GAOOFLGBMEG>();

	private BKGIAHOFACG KLACBCEDCCH;

	private BKGIAHOFACG JCEKGAECDJO;

	private JEFGAOFLCNM NMNAFIBMHJE;

	private Vector2 JOJHEJCILNB;

	private readonly Action PFEHEFGFNIJ;

	private readonly Action<int> IHJNIFCLPNI = PDOCNHDPILG.LMNJKPJOPIG;

	public bool KABEBCLAION => NMNAFIBMHJE != JEFGAOFLCNM.Idle;

	private void KKPHLLNPCPC(bool HFLIAMGHFBJ, bool HLGJGDDPLFF = false)
	{
		GAOOFLGBMEG gAOOFLGBMEG = KPHLJIBOOHP.JICBBPKPFFC(POEEIJICKCL, MKEBDNFIBFA.MOMJPJODJGC);
		if (gAOOFLGBMEG == null || !gAOOFLGBMEG.IGPHADGBGBG)
		{
			return;
		}
		BKGIAHOFACG bKGIAHOFACG = HDBJHBOHDDL.PLJMIAOMFKL(HDBJHBOHDDL.IMPLPJJFJDB(gAOOFLGBMEG.BMPKMJAHGJB));
		if (bKGIAHOFACG == null || !bKGIAHOFACG.PCPFALMGEFF)
		{
			if (HFLIAMGHFBJ)
			{
				PDOCNHDPILG.DLPJCGHFIBL("尚未解锁该区域");
			}
			return;
		}
		bool flag = bKGIAHOFACG != KLACBCEDCCH;
		if (flag)
		{
			AMGEOBMKAMA(bKGIAHOFACG);
		}
		if (!HLGJGDDPLFF || flag || !HKIFEAOGDOM.IPLFACELEGI(gAOOFLGBMEG.BMPKMJAHGJB))
		{
			HKIFEAOGDOM.BHKOIFOOOLB(gAOOFLGBMEG.BMPKMJAHGJB);
		}
	}

	private bool NKEOJKPBNPM(GAOOFLGBMEG GMIPMGAEFIL, BKGIAHOFACG OFFJPDGKNDL)
	{
		if (OFFJPDGKNDL != null)
		{
			if (HDBJHBOHDDL.FHEKCGFFFOA.Count != 1 || OFFJPDGKNDL.DKFNAKMCHAF.regionId != 0)
			{
				if (GMIPMGAEFIL.IGPHADGBGBG && OFFJPDGKNDL.DKFNAKMCHAF.IFJABGMAMOB(GMIPMGAEFIL.BMPKMJAHGJB))
				{
					return HDBJHBOHDDL.IMPLPJJFJDB(GMIPMGAEFIL.BMPKMJAHGJB) == OFFJPDGKNDL.DKFNAKMCHAF.regionId;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void AKAACJFJBJA()
	{
		DNENAEDCFEE.Clear();
		if (KLACBCEDCCH != null)
		{
			foreach (GAOOFLGBMEG item in POEEIJICKCL)
			{
				if (NKEOJKPBNPM(item, KLACBCEDCCH))
				{
					DNENAEDCFEE.Add(item);
				}
			}
		}
		bool flag = DNENAEDCFEE.Count != MPDKDKGDONF.Count;
		if (!flag)
		{
			for (int i = 0; i < DNENAEDCFEE.Count; i++)
			{
				if (!MPDKDKGDONF.get_Item(i).KNPNPCECFFF.Equals(DNENAEDCFEE.get_Item(i).KNPNPCECFFF))
				{
					flag = true;
					break;
				}
			}
		}
		float verticalNormalizedPosition = KNBFCIFPLDD.OLPJEJCIIBM.verticalNormalizedPosition;
		if (flag)
		{
			foreach (DLJAGMFGAOB item2 in MPDKDKGDONF)
			{
				item2.Dispose();
			}
			MPDKDKGDONF.Clear();
			KNBFCIFPLDD.MHBABPIHAGI.PNIJEOPHBEE();
			foreach (GAOOFLGBMEG item3 in DNENAEDCFEE)
			{
				_ = item3;
				MPDKDKGDONF.Add(new DLJAGMFGAOB(KNBFCIFPLDD.MHBABPIHAGI.JBJILGPFMHJ(), PKNKELPGNKM));
			}
		}
		KNBFCIFPLDD.KCACOICILOO.gameObject.SetActive(DNENAEDCFEE.Count == 0);
		KNBFCIFPLDD.OLPJEJCIIBM.gameObject.SetActive(DNENAEDCFEE.Count != 0);
		OCNBCIADBHH();
		if (flag)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)KNBFCIFPLDD.MHBABPIHAGI.transform);
			KNBFCIFPLDD.OLPJEJCIIBM.verticalNormalizedPosition = verticalNormalizedPosition;
		}
	}

	private void HCDFMDCFFCL(uint IHCHOJFOAAJ)
	{
		KBPJIFDAMHF CS_0024_003C_003E8__locals2 = new KBPJIFDAMHF();
		CS_0024_003C_003E8__locals2.id = IHCHOJFOAAJ;
		int num = POEEIJICKCL.FindIndex((GAOOFLGBMEG candidate) => ((candidate.KNPNPCECFFF.HPJHGCMDJAB == BBPIJINCIDA.Death) ? 1879048192 : (0x70000000 | candidate.KNPNPCECFFF.IPJLIJJDJBC)) == CS_0024_003C_003E8__locals2.id);
		if (num >= 0)
		{
			GAOOFLGBMEG gAOOFLGBMEG = POEEIJICKCL.get_Item(num);
			PKNKELPGNKM(gAOOFLGBMEG);
			if (gAOOFLGBMEG.MJAMAPCOICO && MKEBDNFIBFA.MOMJPJODJGC.Equals(gAOOFLGBMEG.KNPNPCECFFF))
			{
				OKCJFLMKDHE(gAOOFLGBMEG.KNPNPCECFFF);
			}
		}
	}

	private void OBFLPDJMFCJ()
	{
		HKIFEAOGDOM.EGFFAEIHEPD(JOJHEJCILNB);
		NMNAFIBMHJE = JEFGAOFLCNM.Idle;
		HKIFEAOGDOM.EBKKGGGKCDH(KBMCMMKGLBK: false);
		BKGIAHOFACG jCEKGAECDJO = JCEKGAECDJO;
		JCEKGAECDJO = null;
		if (jCEKGAECDJO != null && jCEKGAECDJO.PCPFALMGEFF)
		{
			FCBAFMICCKC(jCEKGAECDJO);
		}
		else
		{
			DADMEGLBCPF();
		}
	}

	private void NFJGFMHPGCK(uint IHCHOJFOAAJ)
	{
		BKGIAHOFACG bKGIAHOFACG = HDBJHBOHDDL.PLJMIAOMFKL(IHCHOJFOAAJ);
		if (bKGIAHOFACG == null || !bKGIAHOFACG.PCPFALMGEFF)
		{
			PDOCNHDPILG.DLPJCGHFIBL("尚未解锁该区域");
		}
		else
		{
			FCBAFMICCKC(bKGIAHOFACG);
		}
	}

	private void NMJBENFMHEF(float NLEPJEHDPIN)
	{
		DGMEEJKEBEH?.FEENCLBGFPF(NLEPJEHDPIN);
		JAOPKNCIPGP?.FEENCLBGFPF(NLEPJEHDPIN);
		OPGFNIBCECG?.FEENCLBGFPF(NLEPJEHDPIN);
		JJJMFIPNNIP();
	}

	public void OOBMAFNFHCM(List<GAOOFLGBMEG> EGDBNFCGDDA, bool KAMOOMIPGHD = false, bool HGEKDHFNBJN = false)
	{
		POEEIJICKCL = EGDBNFCGDDA;
		AHLHMLDPFNL aHLHMLDPFNL = MKEBDNFIBFA.MOMJPJODJGC;
		MKEBDNFIBFA.FAJECFOEFHH(EGDBNFCGDDA);
		bool flag = !aHLHMLDPFNL.Equals(MKEBDNFIBFA.MOMJPJODJGC);
		BKGIAHOFACG kLACBCEDCCH = KLACBCEDCCH;
		if (KAMOOMIPGHD || KLACBCEDCCH == null || !KLACBCEDCCH.PCPFALMGEFF)
		{
			GAOOFLGBMEG gAOOFLGBMEG = KPHLJIBOOHP.JICBBPKPFFC(EGDBNFCGDDA, MKEBDNFIBFA.MOMJPJODJGC);
			BKGIAHOFACG bKGIAHOFACG = ((gAOOFLGBMEG != null && gAOOFLGBMEG.IGPHADGBGBG) ? HDBJHBOHDDL.PLJMIAOMFKL(HDBJHBOHDDL.IMPLPJJFJDB(gAOOFLGBMEG.BMPKMJAHGJB)) : null);
			AMGEOBMKAMA((bKGIAHOFACG != null && bKGIAHOFACG.PCPFALMGEFF) ? bKGIAHOFACG : HDBJHBOHDDL.IJGOIGAOIKK(), DEAHIPBBLNA: false);
		}
		AKAACJFJBJA();
		DADMEGLBCPF();
		PGFFGKMAPDP();
		if (KAMOOMIPGHD | flag)
		{
			Canvas.ForceUpdateCanvases();
			KKPHLLNPCPC(HGEKDHFNBJN | flag);
		}
		if ((KAMOOMIPGHD | flag) || kLACBCEDCCH != KLACBCEDCCH)
		{
			OBGNIIGNAMK();
		}
	}

	private void PKNKELPGNKM(GAOOFLGBMEG GMIPMGAEFIL)
	{
		if (KABEBCLAION)
		{
			return;
		}
		if (GMIPMGAEFIL != null && !GMIPMGAEFIL.PCPFALMGEFF)
		{
			string[] array = Singleton<MHJIIPMGNOD>.Instance.JNILJMMOFNG(GMIPMGAEFIL.KNPNPCECFFF.IPJLIJJDJBC)?.ALIEKLKFKJL?.Split(':');
			if (array != null && array.Length == 2 && array[0] == "12")
			{
				string[] array2 = array[1].Split('-');
				if (array2.Length == 2 && uint.TryParse(array2[0], out var result) && result != 0 && uint.TryParse(array2[1], out var _))
				{
					string text = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(result, ignoreEmpty: true)?.LOFOELMBDBM?.EFBNCCHMFCE;
					if (!string.IsNullOrWhiteSpace(text))
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2030005, text));
						return;
					}
				}
			}
			IHJNIFCLPNI(2020010);
			return;
		}
		if (GMIPMGAEFIL != null && GMIPMGAEFIL.KNPNPCECFFF.HPJHGCMDJAB == BBPIJINCIDA.Death && GMIPMGAEFIL.PCPFALMGEFF && !GMIPMGAEFIL.MJAMAPCOICO)
		{
			IHJNIFCLPNI(2020113);
			return;
		}
		AHLHMLDPFNL aHLHMLDPFNL = MKEBDNFIBFA.MOMJPJODJGC;
		if (MKEBDNFIBFA.PKNKELPGNKM(GMIPMGAEFIL))
		{
			OCNBCIADBHH();
			DADMEGLBCPF();
			if (!aHLHMLDPFNL.Equals(MKEBDNFIBFA.MOMJPJODJGC))
			{
				KKPHLLNPCPC(HFLIAMGHFBJ: true, HLGJGDDPLFF: true);
				PGFFGKMAPDP();
			}
		}
	}

	public void DHPOEPHCIEC()
	{
		Canvas.ForceUpdateCanvases();
		KKPHLLNPCPC(HFLIAMGHFBJ: true);
		OBGNIIGNAMK();
	}

	private void AMGEOBMKAMA(BKGIAHOFACG OFFJPDGKNDL, bool DEAHIPBBLNA = true)
	{
		KLACBCEDCCH = OFFJPDGKNDL;
		HKIFEAOGDOM.MCAMCPMBPID(OFFJPDGKNDL);
		JAOPKNCIPGP.NIJCKENBIHJ();
		OPGFNIBCECG.NIJCKENBIHJ();
		if (OFFJPDGKNDL != null && OFFJPDGKNDL.PCPFALMGEFF && HKIFEAOGDOM.GHBBPPICJHA)
		{
			foreach (DarkovMapNameConfig item in HDBJHBOHDDL.OKCKFIKGGLN)
			{
				if (item == null)
				{
					continue;
				}
				Vector3 oPADFCOKLIM = new Vector3(item.worldPosition.x, 0f, item.worldPosition.y);
				if (HDBJHBOHDDL.NFPCBJLKFBL(oPADFCOKLIM, OFFJPDGKNDL) && (item.regionId == 0 || item.regionId == OFFJPDGKNDL.DKFNAKMCHAF.regionId))
				{
					if (item.nameType == MGKNOFPIMFF.Place)
					{
						JAOPKNCIPGP.LDLOOKIHCMO(item);
					}
					else
					{
						OPGFNIBCECG.LDLOOKIHCMO(item);
					}
				}
			}
		}
		if (DEAHIPBBLNA)
		{
			AKAACJFJBJA();
			DADMEGLBCPF();
			PGFFGKMAPDP();
			OBGNIIGNAMK();
		}
	}

	private void OKCJFLMKDHE(AHLHMLDPFNL LFINFBDFFJP)
	{
		PNLLLKBOMKA CS_0024_003C_003E8__locals2 = new PNLLLKBOMKA();
		CS_0024_003C_003E8__locals2.selection = LFINFBDFFJP;
		int num = DNENAEDCFEE.FindIndex((GAOOFLGBMEG option) => option.KNPNPCECFFF.Equals(CS_0024_003C_003E8__locals2.selection));
		if (num < 0)
		{
			return;
		}
		Canvas.ForceUpdateCanvases();
		List<Transform> list = KNBFCIFPLDD.MHBABPIHAGI.PGCCFJPCIPJ();
		if (num < list.Count)
		{
			ScrollRect oLPJEJCIIBM = KNBFCIFPLDD.OLPJEJCIIBM;
			RectTransform viewport = oLPJEJCIIBM.viewport;
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, list.get_Item(num));
			float num2;
			if (bounds.max.y > viewport.rect.yMax)
			{
				num2 = bounds.max.y - viewport.rect.yMax;
			}
			else
			{
				num2 = ((bounds.min.y < viewport.rect.yMin) ? (bounds.min.y - viewport.rect.yMin) : 0f);
			}
			float num3 = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, oLPJEJCIIBM.content).size.y - viewport.rect.height;
			if (!Mathf.Approximately(num2, 0f) && !(num3 <= 0f))
			{
				oLPJEJCIIBM.StopMovement();
				oLPJEJCIIBM.verticalNormalizedPosition = Mathf.Clamp01(oLPJEJCIIBM.verticalNormalizedPosition + num2 / num3);
			}
		}
	}

	public void Dispose()
	{
		if (MHCBMOBLJEN())
		{
			KNBFCIFPLDD.NAPEHNFBMFI.ResetTrigger(OMPEPJPLKIF);
			KNBFCIFPLDD.NAPEHNFBMFI.ResetTrigger(FILEAIPOCDO);
		}
		JCEKGAECDJO = null;
		NMNAFIBMHJE = JEFGAOFLCNM.Idle;
		KNBFCIFPLDD.PNBKEKBEALL.onClick.RemoveListener(PNBKEKBEALL);
		foreach (DLJAGMFGAOB item in MPDKDKGDONF)
		{
			item.Dispose();
		}
		foreach (BONDIMEEALO item2 in DGPIBDONLHC)
		{
			item2.GCOIBHGFMOC();
		}
		KNBFCIFPLDD.MHBABPIHAGI.PNIJEOPHBEE();
		KNBFCIFPLDD.EPCGDNPIDEG.PNIJEOPHBEE();
		DGMEEJKEBEH.GCOIBHGFMOC();
		JAOPKNCIPGP.GCOIBHGFMOC();
		OPGFNIBCECG.GCOIBHGFMOC();
		HKIFEAOGDOM.Dispose();
		foreach (KeyValuePair<string, Sprite> item3 in NNALIEBGEGI)
		{
			if (item3.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item3.Value);
			}
		}
	}

	private bool MHCBMOBLJEN()
	{
		Animator nAPEHNFBMFI = KNBFCIFPLDD.NAPEHNFBMFI;
		if (nAPEHNFBMFI == null || !nAPEHNFBMFI.isActiveAndEnabled || nAPEHNFBMFI.runtimeAnimatorController == null || nAPEHNFBMFI.layerCount == 0)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		AnimatorControllerParameter[] parameters = nAPEHNFBMFI.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger)
			{
				flag |= animatorControllerParameter.nameHash == OMPEPJPLKIF;
				flag2 |= animatorControllerParameter.nameHash == FILEAIPOCDO;
			}
		}
		if ((flag & flag2) && nAPEHNFBMFI.HasState(0, JJGKHLNAJNO))
		{
			return nAPEHNFBMFI.HasState(0, DOAJOBOFHFE);
		}
		return false;
	}

	public FAIALDOJJHK(Transform IIHMKDNGOAA, PJMHEMDCKDO PGBOJOIBNEE, HLIKEDGONHF KCIPCCIDDNC, Action GJLMBIAACPN)
	{
		KNBFCIFPLDD = new AIKLLLOGGOI(IIHMKDNGOAA);
		HDBJHBOHDDL = PGBOJOIBNEE;
		MKEBDNFIBFA = KCIPCCIDDNC;
		PFEHEFGFNIJ = GJLMBIAACPN;
		HKIFEAOGDOM = new BENFNENABOK(KNBFCIFPLDD, NMJBENFMHEF, OFGICFLLLLN);
		DGMEEJKEBEH = new MIFFDNKNBHJ(KNBFCIFPLDD.CKNPHAENDJK, HKIFEAOGDOM.PNANMBHNGHC, HCDFMDCFFCL, Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>, (string path, Sprite sprite) =>
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(sprite);
		}, MKOMKNKKNMG: false);
		JAOPKNCIPGP = new FLMKADIIKNM(KNBFCIFPLDD.MALFPEANACG, HKIFEAOGDOM.PNANMBHNGHC);
		OPGFNIBCECG = new FLMKADIIKNM(KNBFCIFPLDD.IPMOELHACFA, HKIFEAOGDOM.PNANMBHNGHC);
		KNBFCIFPLDD.EPCGDNPIDEG.PNIJEOPHBEE();
		foreach (BKGIAHOFACG item in PGBOJOIBNEE.FHEKCGFFFOA)
		{
			_ = item;
			DGPIBDONLHC.Add(new BONDIMEEALO(KNBFCIFPLDD.EPCGDNPIDEG.JBJILGPFMHJ()));
		}
		KNBFCIFPLDD.HNEAFHONMHK.gameObject.SetActive(PGBOJOIBNEE.FHEKCGFFFOA.Count > 1 || (PGBOJOIBNEE.FHEKCGFFFOA.Count == 1 && PGBOJOIBNEE.FHEKCGFFFOA.get_Item(0).DKFNAKMCHAF.regionId != 0));
		KNBFCIFPLDD.PNBKEKBEALL.onClick.AddListener(PNBKEKBEALL);
	}

	private Vector3? OFGICFLLLLN()
	{
		GAOOFLGBMEG gAOOFLGBMEG = KPHLJIBOOHP.JICBBPKPFFC(POEEIJICKCL, MKEBDNFIBFA.MOMJPJODJGC);
		if (gAOOFLGBMEG == null || !gAOOFLGBMEG.PCPFALMGEFF || !gAOOFLGBMEG.IGPHADGBGBG || !HDBJHBOHDDL.NFPCBJLKFBL(gAOOFLGBMEG.BMPKMJAHGJB, KLACBCEDCCH))
		{
			return null;
		}
		return gAOOFLGBMEG.BMPKMJAHGJB;
	}

	private void FCBAFMICCKC(BKGIAHOFACG OFFJPDGKNDL)
	{
		JCEKGAECDJO = OFFJPDGKNDL;
		DADMEGLBCPF();
		if (!KABEBCLAION)
		{
			if (OFFJPDGKNDL == KLACBCEDCCH)
			{
				JCEKGAECDJO = null;
				return;
			}
			if (!MHCBMOBLJEN())
			{
				BKHKDHPNPBP();
				return;
			}
			HKIFEAOGDOM.EBKKGGGKCDH(KBMCMMKGLBK: true);
			JOJHEJCILNB = KNBFCIFPLDD.NGKDJOAJPGD.anchoredPosition;
			KNBFCIFPLDD.OLPJEJCIIBM.StopMovement();
			NMNAFIBMHJE = JEFGAOFLCNM.FadingOut;
			KNBFCIFPLDD.NAPEHNFBMFI.ResetTrigger(FILEAIPOCDO);
			KNBFCIFPLDD.NAPEHNFBMFI.SetTrigger(OMPEPJPLKIF);
		}
	}

	private void PNBKEKBEALL()
	{
		PFEHEFGFNIJ();
	}

	private void JJJMFIPNNIP()
	{
		NNGHJAJIFFM nNGHJAJIFFM = HKIFEAOGDOM.LNODJAJCKKC;
		JAOPKNCIPGP?.FCHGPGONDMM(nNGHJAJIFFM != NNGHJAJIFFM.Level3);
		OPGFNIBCECG?.FCHGPGONDMM(nNGHJAJIFFM == NNGHJAJIFFM.Level3);
		DGMEEJKEBEH?.GMFAHCGMBKB(nNGHJAJIFFM == NNGHJAJIFFM.Level1, NIIFDJDJMNP: false);
	}

	private Sprite CMDEJGAGEPA(string HJANMMINPGN)
	{
		string text = OAPJEDFGEFL.OKBKOOIDHFD(HJANMMINPGN);
		if (!NNALIEBGEGI.TryGetValue(text, out var value))
		{
			NNALIEBGEGI.set_Item(text, value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(text));
		}
		return value;
	}

	public void EFEJEEBLILJ()
	{
		if (!KABEBCLAION)
		{
			return;
		}
		if (!MHCBMOBLJEN())
		{
			if (NMNAFIBMHJE == JEFGAOFLCNM.FadingOut)
			{
				BKHKDHPNPBP();
			}
			OBFLPDJMFCJ();
			return;
		}
		Animator nAPEHNFBMFI = KNBFCIFPLDD.NAPEHNFBMFI;
		AnimatorStateInfo currentAnimatorStateInfo = nAPEHNFBMFI.GetCurrentAnimatorStateInfo(0);
		int num = ((NMNAFIBMHJE == JEFGAOFLCNM.FadingOut) ? JJGKHLNAJNO : DOAJOBOFHFE);
		if (currentAnimatorStateInfo.fullPathHash == num && !(currentAnimatorStateInfo.normalizedTime < 1f) && !nAPEHNFBMFI.IsInTransition(0))
		{
			if (NMNAFIBMHJE == JEFGAOFLCNM.FadingOut)
			{
				BKHKDHPNPBP();
				NMNAFIBMHJE = JEFGAOFLCNM.FadingIn;
				nAPEHNFBMFI.ResetTrigger(OMPEPJPLKIF);
				nAPEHNFBMFI.SetTrigger(FILEAIPOCDO);
			}
			else
			{
				OBFLPDJMFCJ();
			}
		}
	}

	private void BKHKDHPNPBP()
	{
		BKGIAHOFACG jCEKGAECDJO = JCEKGAECDJO;
		JCEKGAECDJO = null;
		if (jCEKGAECDJO != null && jCEKGAECDJO.PCPFALMGEFF && jCEKGAECDJO != KLACBCEDCCH)
		{
			AMGEOBMKAMA(jCEKGAECDJO);
			JOJHEJCILNB = KNBFCIFPLDD.NGKDJOAJPGD.anchoredPosition;
		}
		else
		{
			DADMEGLBCPF();
		}
	}

	private void PGFFGKMAPDP()
	{
		DLJCGPPDCMG.Clear();
		if (HKIFEAOGDOM.GHBBPPICJHA)
		{
			foreach (EKBHOIHCBHH item in HDBJHBOHDDL.CKNPHAENDJK)
			{
				if (HDBJHBOHDDL.NFPCBJLKFBL(item.PKGABAEELAA, KLACBCEDCCH))
				{
					DLJCGPPDCMG.Add(item);
				}
			}
			foreach (GAOOFLGBMEG item2 in POEEIJICKCL)
			{
				if (item2.PCPFALMGEFF && item2.IGPHADGBGBG && HDBJHBOHDDL.NFPCBJLKFBL(item2.BMPKMJAHGJB, KLACBCEDCCH))
				{
					bool flag = item2.KNPNPCECFFF.HPJHGCMDJAB == BBPIJINCIDA.Death;
					DLJCGPPDCMG.Add(new EKBHOIHCBHH
					{
						BJHIGAPDGBP = (flag ? 1879048192u : (0x70000000 | item2.KNPNPCECFFF.IPJLIJJDJBC)),
						PKGABAEELAA = item2.BMPKMJAHGJB,
						HEAKDELLBPK = item2.MOLMKCBPIAH,
						MHEOFPKFHEI = OAPJEDFGEFL.OKBKOOIDHFD(flag ? "Icon_ESPlayerDetails_Map_Lost" : "Icon_ESPlayerDetails_Map_Born"),
						IKCBLPCLLLK = "OutsideSpawn_" + (flag ? "Death" : item2.KNPNPCECFFF.IPJLIJJDJBC.ToString()),
						AFCKCGOPEPP = GMKOGKNBNCK.Interact,
						DNOKOEGHHEB = 100,
						MHDMOKEMAGI = false,
						HJBIAIOJGHG = item2.KNPNPCECFFF.Equals(MKEBDNFIBFA.MOMJPJODJGC)
					});
				}
			}
		}
		JJJMFIPNNIP();
		DGMEEJKEBEH.COLDJCAAFOG(DLJCGPPDCMG);
		KNBFCIFPLDD.FADPDDGAHPD();
	}

	private void OBGNIIGNAMK()
	{
		KNBFCIFPLDD.OLPJEJCIIBM.StopMovement();
		Canvas.ForceUpdateCanvases();
		KNBFCIFPLDD.OLPJEJCIIBM.verticalNormalizedPosition = 1f;
		OKCJFLMKDHE(MKEBDNFIBFA.MOMJPJODJGC);
	}

	private void OCNBCIADBHH()
	{
		GAOOFLGBMEG gAOOFLGBMEG = KPHLJIBOOHP.JICBBPKPFFC(POEEIJICKCL, MKEBDNFIBFA.MOMJPJODJGC);
		KNBFCIFPLDD.COAJIAIFHLN.text = gAOOFLGBMEG?.MOLMKCBPIAH ?? string.Empty;
		KNBFCIFPLDD.PNBKEKBEALL.interactable = gAOOFLGBMEG?.MJAMAPCOICO ?? false;
		for (int i = 0; i < MPDKDKGDONF.Count; i++)
		{
			MPDKDKGDONF.get_Item(i).OOBMAFNFHCM(DNENAEDCFEE.get_Item(i), DNENAEDCFEE.get_Item(i).KNPNPCECFFF.Equals(MKEBDNFIBFA.MOMJPJODJGC), MKEBDNFIBFA.FODBJDFHHJC(DNENAEDCFEE.get_Item(i)), CMDEJGAGEPA((DNENAEDCFEE.get_Item(i).KNPNPCECFFF.HPJHGCMDJAB == BBPIJINCIDA.Death) ? "Icon_ESPlayerDetails_Map_Lost" : "Icon_ESPlayerDetails_Map_Born"));
		}
	}

	private void DADMEGLBCPF()
	{
		for (int i = 0; i < DGPIBDONLHC.Count; i++)
		{
			BDGPAOEMIOI CS_0024_003C_003E8__locals9 = new BDGPAOEMIOI();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			CS_0024_003C_003E8__locals9.region = HDBJHBOHDDL.FHEKCGFFFOA.get_Item(i);
			bool iEDFNEGOLPB = CS_0024_003C_003E8__locals9.region.PCPFALMGEFF && POEEIJICKCL.Exists((GAOOFLGBMEG option) => CS_0024_003C_003E8__locals9._003C_003E4__this.MKEBDNFIBFA.FODBJDFHHJC(option) && CS_0024_003C_003E8__locals9._003C_003E4__this.NKEOJKPBNPM(option, CS_0024_003C_003E8__locals9.region));
			DGPIBDONLHC.get_Item(i).PKBKGFGNFBL(CS_0024_003C_003E8__locals9.region.DKFNAKMCHAF, i + 1, CS_0024_003C_003E8__locals9.region == (JCEKGAECDJO ?? KLACBCEDCCH), CS_0024_003C_003E8__locals9.region.PCPFALMGEFF, LALMKINLJED: false, NFJGFMHPGCK, iEDFNEGOLPB);
		}
	}
}
