using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using XLua.LuaUiBind;

public class MGFEAPDMIPN : global::CNKJFNHAEPF<OKMMPGMJAGN>
{
	private Dictionary<uint, FMEBMLBDILB> EBIPHHHNFNL;

	private Dictionary<AGFFOFNFIOI, Sprite> IGPCLBBDHIO = new Dictionary<AGFFOFNFIOI, Sprite>();

	public void LFBLPAHKHEM(uint GLMHFKJLMDP)
	{
		if (EBIPHHHNFNL.TryGetValue(GLMHFKJLMDP, out var value))
		{
			value.OOBMAFNFHCM();
		}
	}

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		foreach (FMEBMLBDILB value in EBIPHHHNFNL.Values)
		{
			value.OOBMAFNFHCM();
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		AGAKLCLLJEN.IHDPIKDLLLP(AJEIKDPGGEK.IEPKHAPJKFK, LPJJAAILCMM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000056u, PKIBDCIJLHJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000062u, FOILFIGDNKA);
		FPBFKNMHPJF.HJDOGMMOIGF.DIALLPLKAPJ.MODICEEOPPK(LFBLPAHKHEM);
	}

	private void LPJJAAILCMM()
	{
		if (!DNCPDCJEAIG.KGCFOODLHMC)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"Panel:{DNCPDCJEAIG.EMJFPDEDCPB} InputAvailable is false");
		}
		else
		{
			if (!BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.MMFOJPGINHO(2u))
			{
				return;
			}
			List<NCFCOIONJIO> list = new List<NCFCOIONJIO>();
			foreach (uint item2 in FPBFKNMHPJF.HJDOGMMOIGF.ELOEFPBIGNP)
			{
				if (FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF.TryGetValue(item2, out var value))
				{
					NCFCOIONJIO item = NCFCOIONJIO.GHMPEKMPECH(value.GOIGHHDIENL, value.LFKNJJOCMHA);
					list.Add(item);
				}
			}
			KHGMBJADFOE.KDMLDNILJPO lCHDHKPOFMB = KHGMBJADFOE.KDMLDNILJPO.ONHEIDJKOBF(list.Count, list, (bool isChange, List<int> guns) =>
			{
				if (isChange)
				{
					JCFBEKBMEJI.MJPCBDEJIBN.ADBMEJBMPFH(guns, (int retCode) =>
					{
						if (retCode == -1000001)
						{
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(82012));
						}
					});
				}
			});
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(46, lCHDHKPOFMB);
		}
	}

	private void FOILFIGDNKA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint dKAMKHHDOLB = JKPFGPHNHNE.NJPHIOHJBJJ;
		foreach (FMEBMLBDILB value in EBIPHHHNFNL.Values)
		{
			value.GKELJHHJBNI(dKAMKHHDOLB);
		}
	}

	public Sprite JEFIPIADMBH(AGFFOFNFIOI IFBIGBJPJNO)
	{
		return IGPCLBBDHIO.get_Item(IFBIGBJPJNO);
	}

	public override void KHKKOIACPJF(ODBPJMAPHKG CKAAEELGKDP)
	{
		Sprite value = APCFNMEIDEM.GAAKIGODILO("Attribute/Icon_Steady_2");
		IGPCLBBDHIO.set_Item(AGFFOFNFIOI.Full, value);
		Sprite value2 = APCFNMEIDEM.GAAKIGODILO("Attribute/Icon_Steady_1");
		IGPCLBBDHIO.set_Item(AGFFOFNFIOI.Half, value2);
		Sprite value3 = APCFNMEIDEM.GAAKIGODILO("Attribute/Icon_Steady_0");
		IGPCLBBDHIO.set_Item(AGFFOFNFIOI.Empty, value3);
		List<JFDMGCFOLLO> list = JKPFGPHNHNE.EILECIKLFKA();
		uint dKAMKHHDOLB = JKPFGPHNHNE.NJPHIOHJBJJ;
		EBIPHHHNFNL = new Dictionary<uint, FMEBMLBDILB>();
		for (int i = 0; i < list.Count; i++)
		{
			FMEBMLBDILB fMEBMLBDILB = new FMEBMLBDILB();
			GameObject gameObject = AGAKLCLLJEN.KELFAFLJCMA(AJEIKDPGGEK.PKPBGIGGAOF.childItem.gameObject, AJEIKDPGGEK.PKPBGIGGAOF.transform);
			fMEBMLBDILB.GDCNKNLNPAN(this, gameObject.GetComponent<LuaBindingNew>());
			EBIPHHHNFNL.Add(list.get_Item(i).OMPKIALFHKL, fMEBMLBDILB);
			fMEBMLBDILB.PKBKGFGNFBL(list.get_Item(i), dKAMKHHDOLB, i);
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1000062u, FOILFIGDNKA);
		FPBFKNMHPJF.HJDOGMMOIGF.DIALLPLKAPJ.BKLNOBHICGJ(LFBLPAHKHEM);
		Singleton<MessageSystemEx>.Instance.AddListener(1000056u, PKIBDCIJLHJ);
		AGAKLCLLJEN.IBMAIAPBOFM(AJEIKDPGGEK.IEPKHAPJKFK, LPJJAAILCMM);
		if (CKAAEELGKDP is EMIFBKGBNHI.AOFMLEIKJIB aOFMLEIKJIB && aOFMLEIKJIB.BLBAOLKJKLI.OJAABOLCFIE == NODFEJPDEFA.DzWeekly && ODCOIAKIDED.FPGOIBFEEHA(aOFMLEIKJIB.BLBAOLKJKLI.OBABGIKACIM))
		{
			AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.IEPKHAPJKFK, ECACABAAFDJ: false);
		}
		else
		{
			AGAKLCLLJEN.FPNPPHIPMGF(AJEIKDPGGEK.IEPKHAPJKFK, ECACABAAFDJ: true);
		}
	}

	private void PKIBDCIJLHJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (FMEBMLBDILB value2 in EBIPHHHNFNL.Values)
		{
			value2.OMGJIIPIJOC();
		}
		List<uint> eLOEFPBIGNP = FPBFKNMHPJF.HJDOGMMOIGF.ELOEFPBIGNP;
		for (int i = 0; i < eLOEFPBIGNP.Count; i++)
		{
			uint num = eLOEFPBIGNP.get_Item(i);
			if (!EBIPHHHNFNL.TryGetValue(num, out var value))
			{
				ICGIBJMKKJL.HCACLDKOOCC("not find characterItem by id:{0}", num);
				continue;
			}
			value.PFCMEJCNCJO(i);
			value.ACKGHGKFJDJ();
		}
	}
}
