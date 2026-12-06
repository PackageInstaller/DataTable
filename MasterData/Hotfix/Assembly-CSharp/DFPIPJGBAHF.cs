using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class DFPIPJGBAHF : global::IDMLPJNFGGC<DFPIPJGBAHF>
{
	private List<uint> HBBOCGBFJAB = new List<uint>();

	private FLCDGBIOPLE AHBLCOKJOEE;

	private AJKNCHEJGEA AMIBAAKNONO;

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DADNHHDHEGP>(AFKDMDMGOAJ.MsgScGachaGetPhaseReward, HOFJHLNDGCO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NJPGLCKIICC>(AFKDMDMGOAJ.MsgScGachaDailyRefresh, BCHOEFADKAN);
	}

	public bool LIPMIHPGFIB(uint BNGBDKFKIFH)
	{
		if (!NAICMNANOBK(BNGBDKFKIFH))
		{
			return GEAPJJAAJII(BNGBDKFKIFH);
		}
		return true;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<uint> EOCOALIGNGL(uint BNGBDKFKIFH)
	{
		List<uint> list = new List<uint>();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FDCANIMGAPA.GetDataById(BNGBDKFKIFH)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				list.Add(repeatedField[i]);
			}
			list.Sort();
		}
		return list;
	}

	public override void PDMONGPIPCG()
	{
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void FCJANODCMOJ()
	{
	}

	public override string JCMFDADMGFG()
	{
		return "";
	}

	public List<uint> HIMFHCPDLAG(uint BNGBDKFKIFH)
	{
		List<uint> list = new List<uint>();
		DGGCNFNKLAG dataById = LKPKEOCIFAI.ABPCDJBAHNH.GetDataById(BNGBDKFKIFH);
		if (dataById == null)
		{
			return list;
		}
		string[] array = dataById.IOBIIBIDNIC.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			for (int j = 1; j < array2.Length; j++)
			{
				list.Add(array2[j].KBPCOLMMOPB());
			}
		}
		return list;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.EventGachaClothes;
	}

	public void OOEAMHDELID(uint BNGBDKFKIFH, PGBKJMJHMEG CBJNHMPKKCN)
	{
		HBBOCGBFJAB.Clear();
		if (AHBLCOKJOEE == null)
		{
			AHBLCOKJOEE = new FLCDGBIOPLE();
		}
		if (CBJNHMPKKCN != null)
		{
			AHBLCOKJOEE.AIAKJLOKFKK[BNGBDKFKIFH] = CBJNHMPKKCN;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(31200u, null);
	}

	private void HOFJHLNDGCO(DADNHHDHEGP AGIAEBKPEIM)
	{
		for (int i = 0; i < AGIAEBKPEIM.EODKKOCOGDF.Count; i++)
		{
			HBBOCGBFJAB.Add(AGIAEBKPEIM.EODKKOCOGDF[i]);
		}
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		AMIBAAKNONO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(31201u, null);
		});
	}

	public uint HJABHHIFPIK(uint INBEPFFJIJG)
	{
		LKPKEOCIFAI.GBOKHMMOBBP.ForcePreLoadAll();
		uint num = 1u;
		for (int i = 0; i < LKPKEOCIFAI.GBOKHMMOBBP.Count; i++)
		{
			if (LKPKEOCIFAI.GBOKHMMOBBP[i].PLOJGEPEHHL > INBEPFFJIJG)
			{
				return LKPKEOCIFAI.GBOKHMMOBBP[i].IHCHOJFOAAJ;
			}
			num = ((num > LKPKEOCIFAI.GBOKHMMOBBP[i].IHCHOJFOAAJ) ? num : LKPKEOCIFAI.GBOKHMMOBBP[i].IHCHOJFOAAJ);
		}
		return num;
	}

	public void MOEEIJKEIHH(uint JCJKBHJOOEE = 0u)
	{
		if (LKPKEOCIFAI.HNIGEBFBJFC.GetDataById(9L).BJHIGAPDGBP.Count > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UISkinGashaponMainPanel, JCJKBHJOOEE);
		}
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (!LIPMIHPGFIB(dataById.CIJCPACCDMD.KBPCOLMMOPB()))
		{
			return 0u;
		}
		return 1u;
	}

	private void DNMBGNEOJPI()
	{
	}

	public void NNFDLOBNHFA(FLCDGBIOPLE KLKAMCIGFDL)
	{
		HBBOCGBFJAB.Clear();
		AHBLCOKJOEE = KLKAMCIGFDL;
		Singleton<MessageSystemEx>.Instance.SendMessage(31200u, null);
	}

	public bool GEAPJJAAJII(uint BNGBDKFKIFH)
	{
		DGGCNFNKLAG dataById = LKPKEOCIFAI.ABPCDJBAHNH.GetDataById(BNGBDKFKIFH);
		if (dataById == null)
		{
			return false;
		}
		AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(dataById.NGLFBDAEJCB);
		if (dataById2 == null)
		{
			return false;
		}
		return Singleton<OILGONAIODM>.Instance.LDNJGIMCPKE(dataById2.MEPOINDCEPE).Exists(Singleton<OILGONAIODM>.Instance.IIIJKDBODKN);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DADNHHDHEGP>(AFKDMDMGOAJ.MsgScGachaGetPhaseReward, HOFJHLNDGCO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NJPGLCKIICC>(AFKDMDMGOAJ.MsgScGachaDailyRefresh, BCHOEFADKAN);
		AMIBAAKNONO?.OFCHJEBIIKP();
	}

	public uint DAJOOCOAKOB(uint BNGBDKFKIFH)
	{
		DGGCNFNKLAG dataById = LKPKEOCIFAI.ABPCDJBAHNH.GetDataById(BNGBDKFKIFH);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KLIAADNFOLL.GetDataById(107L)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (LKPKEOCIFAI.GFPDNAOJING.GetDataById(repeatedField[i]).AGIAEBKPEIM.Contains(dataById.IIPOBKLHJJB.ToString()))
				{
					return repeatedField[i];
				}
			}
		}
		return 0u;
	}

	public List<uint> OMEAOJBJGMB(uint BNGBDKFKIFH)
	{
		if (AHBLCOKJOEE != null && HBBOCGBFJAB.Count <= 0 && AHBLCOKJOEE.AIAKJLOKFKK.TryGetValue(BNGBDKFKIFH, out var value))
		{
			for (int i = 0; i < value.APDEAGJFCDI.Count; i++)
			{
				HBBOCGBFJAB.Add(value.APDEAGJFCDI[i]);
			}
		}
		return HBBOCGBFJAB;
	}

	public PGBKJMJHMEG FBEBLMLHFLK(uint BNGBDKFKIFH)
	{
		PGBKJMJHMEG pGBKJMJHMEG = new PGBKJMJHMEG();
		pGBKJMJHMEG.DHJGDEJOFCP = 0u;
		pGBKJMJHMEG.OFCHBADIANN = 0u;
		if (AHBLCOKJOEE == null)
		{
			return pGBKJMJHMEG;
		}
		if (AHBLCOKJOEE.AIAKJLOKFKK.TryGetValue(BNGBDKFKIFH, out var value))
		{
			return value;
		}
		return pGBKJMJHMEG;
	}

	public List<uint> JMFOCMGBEML(uint BNGBDKFKIFH)
	{
		List<uint> list = new List<uint>();
		DGGCNFNKLAG dataById = LKPKEOCIFAI.ABPCDJBAHNH.GetDataById(BNGBDKFKIFH);
		if (dataById == null)
		{
			return list;
		}
		string[] array = dataById.IOBIIBIDNIC.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			for (int j = 1; j < array2.Length; j++)
			{
				list.Add(array2[j].KBPCOLMMOPB());
			}
		}
		string[] array3 = dataById.OJAGLNHHBPJ.Split(',');
		for (int k = 0; k < array3.Length; k++)
		{
			string[] array4 = array3[k].Split(':');
			for (int l = 1; l < array4.Length; l++)
			{
				list.Add(array4[l].KBPCOLMMOPB());
			}
		}
		return list;
	}

	public void LPGHBBNLIFA()
	{
		DNMBGNEOJPI();
	}

	private void BCHOEFADKAN(NJPGLCKIICC LDMHEHEFKNL)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(31200u, null);
	}

	public void BIGHGICMNKM(List<uint> CJNGNFKPNBF, uint BNGBDKFKIFH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BLECJGJMKMM bLECJGJMKMM = new BLECJGJMKMM();
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			bLECJGJMKMM.EODKKOCOGDF.Add(CJNGNFKPNBF.get_Item(i));
		}
		bLECJGJMKMM.BCHKCJMBCJF = BNGBDKFKIFH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bLECJGJMKMM, JJKNCOLEFOO);
	}

	public void DACBMJGCAPK()
	{
		JELBJONPGEB();
	}

	public uint LLBPHHLOKEO(uint KOKKEMABOMA)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KLIAADNFOLL.GetDataById(107L)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (LKPKEOCIFAI.GFPDNAOJING.GetDataById(repeatedField[i]).AGIAEBKPEIM.Contains(KOKKEMABOMA.ToString()))
				{
					return repeatedField[i];
				}
			}
		}
		return 0u;
	}

	private void JELBJONPGEB()
	{
	}

	public bool NAICMNANOBK(uint BNGBDKFKIFH)
	{
		List<uint> list = EOCOALIGNGL(BNGBDKFKIFH);
		List<uint> list2 = OMEAOJBJGMB(BNGBDKFKIFH);
		uint num = FBEBLMLHFLK(BNGBDKFKIFH).DHJGDEJOFCP;
		for (int i = 0; i < list.Count; i++)
		{
			if (list2.IndexOf(list.get_Item(i)) == -1)
			{
				GCHLLOOIEBA dataById = LKPKEOCIFAI.GBOKHMMOBBP.GetDataById(list.get_Item(i));
				if (num >= dataById.CCFNJIAIHMB)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void HIEEPMPIBJD()
	{
		Singleton<HAICIEFCEOB>.Instance.ONLKPHHKEAJ();
	}
}
