using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class GOPCEEGCCMP : global::CNKJFNHAEPF<JNPAFKKJLJI>, FLLIIPINAPP
{
	[CompilerGenerated]
	private sealed class PGOOENAPHFM
	{
		public GOPCEEGCCMP _003C_003E4__this;

		public Animation animation;

		internal void ALAOADGGKED()
		{
			_003C_003E4__this.JNBIGPAGCKN = false;
			_003C_003E4__this.GBGMHGEKNDP = false;
			for (int num = _003C_003E4__this.FINKDKNOJFD.Count - 1; num >= 0; num--)
			{
				GOEJOCBCHAB bBABDCGEBPN = _003C_003E4__this.FINKDKNOJFD.get_Item(num);
				_003C_003E4__this.FDOMLCKCNDO(bBABDCGEBPN);
			}
			Animation kHMCCADJJAD = _003C_003E4__this.AJEIKDPGGEK.KHMCCADJJAD;
			kHMCCADJJAD.Stop();
			kHMCCADJJAD.clip.SampleAnimation(animation.gameObject, 0f);
		}

		public PGOOENAPHFM()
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

	private int JKMKDMCODLD;

	private GameObject BNHJFJNDFOE;

	private Queue<GCONGKBEPMD> NMJNPMDAMLI = new Queue<GCONGKBEPMD>();

	private Queue<GCONGKBEPMD> NNNDKDKKBGJ = new Queue<GCONGKBEPMD>();

	private Queue<GOEJOCBCHAB> GICDGEBKPMJ = new Queue<GOEJOCBCHAB>();

	private List<GOEJOCBCHAB> FINKDKNOJFD = new List<GOEJOCBCHAB>();

	private const float JKEJOMCDAPJ = 0.1f;

	private const float NLLIBFMMNLC = 2f;

	private float MKONBKIDHJJ;

	private bool JNBIGPAGCKN;

	private bool GBGMHGEKNDP;

	private bool PHAHAAAMANF;

	private bool HNEJMNBKCNA;

	private void KLBLMFDCNON()
	{
		PGOOENAPHFM CS_0024_003C_003E8__locals13 = new PGOOENAPHFM();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.animation = AJEIKDPGGEK.KHMCCADJJAD;
		CS_0024_003C_003E8__locals13.animation.Stop();
		CS_0024_003C_003E8__locals13.animation.clip.SampleAnimation(CS_0024_003C_003E8__locals13.animation.gameObject, 0f);
		CS_0024_003C_003E8__locals13.animation.Play();
		FLDPHCBCHLC.ANCIDODDOAI(0.2f, () =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.JNBIGPAGCKN = false;
			CS_0024_003C_003E8__locals13._003C_003E4__this.GBGMHGEKNDP = false;
			for (int num = CS_0024_003C_003E8__locals13._003C_003E4__this.FINKDKNOJFD.Count - 1; num >= 0; num--)
			{
				GOEJOCBCHAB bBABDCGEBPN = CS_0024_003C_003E8__locals13._003C_003E4__this.FINKDKNOJFD.get_Item(num);
				CS_0024_003C_003E8__locals13._003C_003E4__this.FDOMLCKCNDO(bBABDCGEBPN);
			}
			Animation kHMCCADJJAD = CS_0024_003C_003E8__locals13._003C_003E4__this.AJEIKDPGGEK.KHMCCADJJAD;
			kHMCCADJJAD.Stop();
			kHMCCADJJAD.clip.SampleAnimation(CS_0024_003C_003E8__locals13.animation.gameObject, 0f);
		});
	}

	public override void CNOJEBGJKCK(ODBPJMAPHKG CKAAEELGKDP)
	{
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		NMJNPMDAMLI.Clear();
		NNNDKDKKBGJ.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100001u, BMHJDJHDLOL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110030u, ECBFFHPMMKE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000008u, CNDEPJIDGGM);
	}

	private void ECBFFHPMMKE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HNEJMNBKCNA = true;
		NMJNPMDAMLI.Clear();
		NNNDKDKKBGJ.Clear();
		if (PHAHAAAMANF)
		{
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(30032);
		}
	}

	private void FAMADPDDGPM()
	{
		while (NMJNPMDAMLI.Count > 0 && FINKDKNOJFD.Count < JKMKDMCODLD && MKONBKIDHJJ <= 0f)
		{
			GCONGKBEPMD oAFCNJEKLJM = NMJNPMDAMLI.Dequeue();
			ENIEIHECIMN(oAFCNJEKLJM);
			MKONBKIDHJJ = 0.1f;
		}
	}

	private void HBFGMAPIKAL()
	{
		if (NNNDKDKKBGJ.Count > 0)
		{
			GCONGKBEPMD oAFCNJEKLJM = NNNDKDKKBGJ.Dequeue();
			ENIEIHECIMN(oAFCNJEKLJM);
		}
	}

	private void CNDEPJIDGGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HNEJMNBKCNA = false;
	}

	public void IFEOEGOLKAI()
	{
		if (MKONBKIDHJJ > 0f)
		{
			MKONBKIDHJJ -= Time.deltaTime;
			return;
		}
		if (FINKDKNOJFD.Count == JKMKDMCODLD || (FINKDKNOJFD.Count > 0 && NMJNPMDAMLI.Count == 0))
		{
			JNBIGPAGCKN = true;
		}
		if (JNBIGPAGCKN && !GBGMHGEKNDP)
		{
			FLDPHCBCHLC.ANCIDODDOAI(2f, () =>
			{
				KLBLMFDCNON();
			});
			GBGMHGEKNDP = true;
		}
		if (!JNBIGPAGCKN)
		{
			FAMADPDDGPM();
			if (!HNEJMNBKCNA && !fix64.DPCKPIFHMEG(DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM, fix64.MEKONCAOKFG(0)) && !PHAHAAAMANF && !DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzGameSettle))
			{
				HBFGMAPIKAL();
			}
		}
	}

	private void ENIEIHECIMN(GCONGKBEPMD OAFCNJEKLJM)
	{
		if (OAFCNJEKLJM.ONEOFGBMACH == LHOCAKKJHFH.Tips)
		{
			GOEJOCBCHAB gOEJOCBCHAB = GICDGEBKPMJ.Dequeue();
			gOEJOCBCHAB.PKBKGFGNFBL(OAFCNJEKLJM);
			FINKDKNOJFD.Add(gOEJOCBCHAB);
			gOEJOCBCHAB.PADJHECFOCO();
		}
		else if (OAFCNJEKLJM.ONEOFGBMACH == LHOCAKKJHFH.NormalDialog)
		{
			CDCPFBBPNCD.OIBGJMBOCNN lCHDHKPOFMB = new CDCPFBBPNCD.OIBGJMBOCNN(OAFCNJEKLJM.HFECNFHCGGM, OAFCNJEKLJM.INBEPFFJIJG, DGGGAABGJKG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneItemDetailsDialog, lCHDHKPOFMB);
			PHAHAAAMANF = true;
		}
		else if (OAFCNJEKLJM.ONEOFGBMACH == LHOCAKKJHFH.SpecialDialog)
		{
			CDCPFBBPNCD.OIBGJMBOCNN lCHDHKPOFMB2 = new CDCPFBBPNCD.OIBGJMBOCNN(OAFCNJEKLJM.HFECNFHCGGM, OAFCNJEKLJM.INBEPFFJIJG, DGGGAABGJKG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneSpecialItemDetailsDialog, lCHDHKPOFMB2);
			PHAHAAAMANF = true;
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("预期外的类型: {0}", OAFCNJEKLJM.ONEOFGBMACH);
		}
	}

	[CompilerGenerated]
	private void HHAKMPMEEKN()
	{
		KLBLMFDCNON();
	}

	private void FDOMLCKCNDO(GOEJOCBCHAB BBABDCGEBPN)
	{
		BBABDCGEBPN.OFCHJEBIIKP();
		FINKDKNOJFD.Remove(BBABDCGEBPN);
		GICDGEBKPMJ.Enqueue(BBABDCGEBPN);
	}

	private void BMHJDJHDLOL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GCONGKBEPMD item = GCONGKBEPMD.GHMPEKMPECH((ENHANIIMJNA)DKMPBDOFJNA.PGLIFEADPLM);
		if (item.ONEOFGBMACH == LHOCAKKJHFH.Tips)
		{
			NMJNPMDAMLI.Enqueue(item);
		}
		else
		{
			NNNDKDKKBGJ.Enqueue(item);
		}
	}

	public override void KHKKOIACPJF(ODBPJMAPHKG CKAAEELGKDP)
	{
		string lJOKKHADJFE = "Assets/_UI/Darkzone/DarkzoneGetItem.prefab";
		BNHJFJNDFOE = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
		Singleton<MessageSystemEx>.Instance.AddListener(1100001u, BMHJDJHDLOL);
		Singleton<MessageSystemEx>.Instance.AddListener(110030u, ECBFFHPMMKE);
		Singleton<MessageSystemEx>.Instance.AddListener(1000008u, CNDEPJIDGGM);
	}

	private void DGGGAABGJKG()
	{
		PHAHAAAMANF = false;
	}

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		do
		{
			GameObject gameObject = AGAKLCLLJEN.KELFAFLJCMA(BNHJFJNDFOE, AJEIKDPGGEK.POAGNMJOELN);
			GOEJOCBCHAB gOEJOCBCHAB = new GOEJOCBCHAB();
			gOEJOCBCHAB.GDCNKNLNPAN(gameObject);
			GICDGEBKPMJ.Enqueue(gOEJOCBCHAB);
			if (JKMKDMCODLD == 0)
			{
				gameObject.SetActive(value: true);
				Canvas.ForceUpdateCanvases();
				float num = gOEJOCBCHAB.LMMECNLGAOD();
				gameObject.SetActive(value: false);
				float spacing = MHCKECCEIAH.KIFLDOINIAC(AJEIKDPGGEK.POAGNMJOELN).spacing;
				float y = AJEIKDPGGEK.POAGNMJOELN.parent.GetComponent<RectTransform>().rect.size.y;
				JKMKDMCODLD = Mathf.FloorToInt((y + spacing * 2f) / (num + spacing));
			}
		}
		while (GICDGEBKPMJ.Count < JKMKDMCODLD);
	}
}
