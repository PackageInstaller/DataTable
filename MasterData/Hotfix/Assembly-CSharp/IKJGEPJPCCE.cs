using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using UnityEngine;

public class IKJGEPJPCCE : FMABEJIKOKB, IAOOPEPOJDO, HJMBKBNJAML
{
	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.CarDestroyInBattle))
		{
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.CarDestroyInBattle);
			EKPFEPNCBGM();
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.Visible)
		{
			CriWareAudioController.KDKCFCNPGIJ(!KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
		}
	}

	public IKJGEPJPCCE(BDMBBEEBBJP AGFOOEIJDHF)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0005: Stack underflow*/ ^ 0x1A) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void LPIEMICCHKM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OAGGCNIJFPO();
	}

	private void EKPFEPNCBGM()
	{
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzCar || DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzRogue || GIHKAGKCKEL.DIMLPEDMIBI.PECNJHLPLBO == null)
		{
			return;
		}
		TweenerCore<Vector3, Vector3, VectorOptions> t = GIHKAGKCKEL.DIMLPEDMIBI.FMFKPIGFEJD.DOScale(0f, 2f);
		KNOHAFAPDHF.ILDEOKADAJG(JPABIPECNKA.CarDestroyReturnStart);
		GIHKAGKCKEL.LIFAOOOJAKP.KHDONKCMHDL(KGLHBNLBMMA: false);
		t.OnComplete(() =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(2000046u, null);
			if (GIHKAGKCKEL.DIMLPEDMIBI.HKIAHPPIIPP)
			{
				GIHKAGKCKEL.DIMLPEDMIBI.FMFKPIGFEJD.localScale = Vector3.one;
				GIHKAGKCKEL.KFBECIBMOEF.GBNOEHEOHOI = false;
				GIHKAGKCKEL.LIFAOOOJAKP.KHDONKCMHDL(KGLHBNLBMMA: true);
				OAGGCNIJFPO();
			}
		});
	}

	private void EHHMFPJMNOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.CarDestroyInBattle);
			GIHKAGKCKEL.KFBECIBMOEF.GBNOEHEOHOI = true;
		}
		else if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF != NODFEJPDEFA.DzCar && DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF != NODFEJPDEFA.DzRogue)
		{
			GIHKAGKCKEL.KFBECIBMOEF.GBNOEHEOHOI = true;
			EKPFEPNCBGM();
		}
	}

	[CompilerGenerated]
	private void PPBINBJOINB()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(2000046u, null);
		if (GIHKAGKCKEL.DIMLPEDMIBI.HKIAHPPIIPP)
		{
			GIHKAGKCKEL.DIMLPEDMIBI.FMFKPIGFEJD.localScale = Vector3.one;
			GIHKAGKCKEL.KFBECIBMOEF.GBNOEHEOHOI = false;
			GIHKAGKCKEL.LIFAOOOJAKP.KHDONKCMHDL(KGLHBNLBMMA: true);
			OAGGCNIJFPO();
		}
	}

	public override void Init()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2000010u, LPIEMICCHKM);
		Singleton<MessageSystemEx>.Instance.AddListener(2000045u, EHHMFPJMNOE);
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
	}

	public override void Destroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000010u, LPIEMICCHKM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000045u, EHHMFPJMNOE);
	}

	private void OAGGCNIJFPO()
	{
		JGKOIJNHLMG jGKOIJNHLMG = GIHKAGKCKEL.JOHAFKBDFPB.GMBACJEEACH<JGKOIJNHLMG>(PHLIOKDGPGM.DzData_Physic);
		if (jGKOIJNHLMG?.KKHIHGAKHLH == null)
		{
			return;
		}
		foreach (APGHGGBJOIO item in jGKOIJNHLMG.KKHIHGAKHLH)
		{
			APGHGGBJOIO current = item;
			if (current.GLAPMCNCKAJ != LDDPMEJCKEG.Cat1)
			{
				continue;
			}
			float kKLLNAOJDIL = ((GIHKAGKCKEL.JJBHJHOIKJJ.JLEPJJLANJG == 1) ? ((float)LKPKEOCIFAI.FNDKCHDODEH.EBFCKOGICOI * 0.01f) : ((float)GIHKAGKCKEL.JJBHJHOIKJJ.LLJCOCNNEHL.OJPKHAAKDPM * 0.01f));
			current.ACHEPEFANEH.KKLLNAOJDIL = kKLLNAOJDIL;
			if (!GIHKAGKCKEL.DIMLPEDMIBI.KEDJINKIKOB.LFHDPPJKIBN(DMKIJJNKNLA.SupportLayer, out var BPNAMLNEDMJ) || BPNAMLNEDMJ.DMFODEFHOFF == null)
			{
				continue;
			}
			foreach (Collider item2 in BPNAMLNEDMJ.DMFODEFHOFF)
			{
				GEGELDJIGAF.NPKJGAOPLCK(item2, current.ACHEPEFANEH);
			}
		}
	}
}
