using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BJMBPMHMJLF
{
	public class BIPEDKMOGKM
	{
		private Text BFDBOIFOODE;

		private Transform AAHPDFLEJGB;

		private Transform HGLCPDDJELL;

		private GameObject EANLGNOHIBE;

		private ScrollListChild EIJLILGDNBP;

		private Transform BGFPLDLHENO;

		private GFButton CPJNBHOENLF;

		private bool BHJPPMKMIFL;

		private List<KEPBFELDMDD> LGNLFBFLMGO = new List<KEPBFELDMDD>();

		private Action<BIPEDKMOGKM> FMJNDFAFFPP;

		private ScrollRect JHINJEPGMPA;

		public BIPEDKMOGKM(Transform KMJIHGABOMM, IFJCCKIFPHC HDJIJGPCHHM, Action<BIPEDKMOGKM> FLHPKCKBJEE, ScrollRect MGNMELGJAHL)
		{
			JHINJEPGMPA = MGNMELGJAHL;
			FMJNDFAFFPP = FLHPKCKBJEE;
			EANLGNOHIBE = KMJIHGABOMM.gameObject;
			LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
			BFDBOIFOODE = component.GMBACJEEACH<Text>("m_Text");
			AAHPDFLEJGB = component.GMBACJEEACH<Transform>("m_TransUnCompleted");
			HGLCPDDJELL = component.GMBACJEEACH<Transform>("m_TransCompleted");
			EIJLILGDNBP = component.GMBACJEEACH<ScrollListChild>("m_GrpSub");
			EIJLILGDNBP.KJKHOEOBEPE(JLDANEKNAAH: false);
			BHJPPMKMIFL = false;
			BGFPLDLHENO = component.GMBACJEEACH<Transform>("m_TransSub");
			CPJNBHOENLF = component.GMBACJEEACH<GFButton>("m_BtnSub");
			BFDBOIFOODE.text = HDJIJGPCHHM.LOFOELMBDBM + "(" + HOMJKCMHFCE.OEFJKLGKDEC(112016).LDCKJACLBFO(CPCHHGOFGPK.EJFGEPCKBFA(HDJIJGPCHHM.GPBFNMIBNGM), CPCHHGOFGPK.EJFGEPCKBFA(HDJIJGPCHHM.GEHEJEKGCGI)) + ")";
			AAHPDFLEJGB.KJKHOEOBEPE(!HDJIJGPCHHM.PNPKGJGDIMB);
			HGLCPDDJELL.KJKHOEOBEPE(HDJIJGPCHHM.PNPKGJGDIMB);
			LDAKDGIGNHA dataById = LKPKEOCIFAI.CNJCIFNIAEN.GetDataById(HDJIJGPCHHM.JKBFIAPPDKF.DBOHNGAAECE);
			if (dataById != null)
			{
				for (int i = 0; i < dataById.BJHIGAPDGBP.Length; i++)
				{
					uint num = dataById.BJHIGAPDGBP[i];
					IFJCCKIFPHC hDJIJGPCHHM = new IFJCCKIFPHC(LKPKEOCIFAI.KILMIAGCNLI.GetDataById(num), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklyChallenge);
					GameObject gameObject = UnityEngine.Object.Instantiate(EIJLILGDNBP.childItem.gameObject, EIJLILGDNBP.transform);
					LGNLFBFLMGO.Add(new KEPBFELDMDD(gameObject.transform, hDJIJGPCHHM));
				}
			}
			BGFPLDLHENO.KJKHOEOBEPE(LGNLFBFLMGO.Count > 0);
			CPJNBHOENLF.OFGHPEHAJFA(IGIHENEOABL);
		}

		public void MHEEICBDOEE()
		{
			UnityEngine.Object.Destroy(EANLGNOHIBE);
			foreach (KEPBFELDMDD item in LGNLFBFLMGO)
			{
				item.MHEEICBDOEE();
			}
			LGNLFBFLMGO.Clear();
			LGNLFBFLMGO = null;
		}

		private void IGIHENEOABL()
		{
			FMJNDFAFFPP?.Invoke(this);
			BHJPPMKMIFL = !BHJPPMKMIFL;
			EIJLILGDNBP.KJKHOEOBEPE(BHJPPMKMIFL);
			CPJNBHOENLF.transform.localScale = new Vector3(CPJNBHOENLF.transform.localScale.x, (!BHJPPMKMIFL) ? 1 : (-1), CPJNBHOENLF.transform.localScale.z);
			if (BHJPPMKMIFL)
			{
				Canvas.ForceUpdateCanvases();
				JHINJEPGMPA.normalizedPosition = JHINJEPGMPA.JBPKHAOKDEN(EANLGNOHIBE.AJCPPGBMDJO(), 5f);
			}
		}

		public void EPAEMFLAKDN()
		{
			EIJLILGDNBP.KJKHOEOBEPE(JLDANEKNAAH: false);
			BHJPPMKMIFL = false;
			CPJNBHOENLF.transform.localScale = new Vector3(CPJNBHOENLF.transform.localScale.x, 1f, CPJNBHOENLF.transform.localScale.z);
		}
	}

	private class KEPBFELDMDD
	{
		private Text BFDBOIFOODE;

		private Transform AAHPDFLEJGB;

		private Transform HGLCPDDJELL;

		private GameObject EANLGNOHIBE;

		public KEPBFELDMDD(Transform KMJIHGABOMM, IFJCCKIFPHC HDJIJGPCHHM)
		{
			EANLGNOHIBE = KMJIHGABOMM.gameObject;
			LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
			BFDBOIFOODE = component.GMBACJEEACH<Text>("m_Text");
			AAHPDFLEJGB = component.GMBACJEEACH<Transform>("m_TransUnCompleted");
			HGLCPDDJELL = component.GMBACJEEACH<Transform>("m_TransCompleted");
			BFDBOIFOODE.text = HDJIJGPCHHM.LOFOELMBDBM + "(" + HOMJKCMHFCE.OEFJKLGKDEC(112016).LDCKJACLBFO(CPCHHGOFGPK.EJFGEPCKBFA(HDJIJGPCHHM.GPBFNMIBNGM), CPCHHGOFGPK.EJFGEPCKBFA(HDJIJGPCHHM.GEHEJEKGCGI)) + ")";
			AAHPDFLEJGB.KJKHOEOBEPE(!HDJIJGPCHHM.PNPKGJGDIMB);
			HGLCPDDJELL.KJKHOEOBEPE(HDJIJGPCHHM.PNPKGJGDIMB);
		}

		public void MHEEICBDOEE()
		{
			UnityEngine.Object.Destroy(EANLGNOHIBE);
		}
	}

	private Transform KMJIHGABOMM;

	private List<BIPEDKMOGKM> EADIJFAOEAK;

	public void GCOIBHGFMOC()
	{
		foreach (BIPEDKMOGKM item in EADIJFAOEAK)
		{
			item.MHEEICBDOEE();
		}
		EADIJFAOEAK.Clear();
		EADIJFAOEAK = null;
	}

	public void APGMGPMLDEK(BIPEDKMOGKM EKFEKPBBOFK)
	{
		foreach (BIPEDKMOGKM item in EADIJFAOEAK)
		{
			if (item != EKFEKPBBOFK)
			{
				item.EPAEMFLAKDN();
			}
		}
	}

	public BJMBPMHMJLF(ScrollListChild OKPCKJFLLPD, List<IFJCCKIFPHC> KELPFEGAMKM, ScrollRect MGNMELGJAHL)
	{
		EADIJFAOEAK = new List<BIPEDKMOGKM>();
		if (KELPFEGAMKM == null)
		{
			return;
		}
		foreach (IFJCCKIFPHC item in KELPFEGAMKM)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(OKPCKJFLLPD.childItem.gameObject, OKPCKJFLLPD.transform);
			EADIJFAOEAK.Add(new BIPEDKMOGKM(gameObject.transform, item, APGMGPMLDEK, MGNMELGJAHL));
		}
	}
}
