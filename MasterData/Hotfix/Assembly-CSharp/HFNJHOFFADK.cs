using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.ECS;
using UnityEngine;

public class HFNJHOFFADK
{
	private readonly List<GKAIIDMNPMN> DDIEJAJHMPA = new List<GKAIIDMNPMN>();

	private readonly List<GKAIIDMNPMN> MAHCIIDIGAB = new List<GKAIIDMNPMN>();

	private MIMOBPMHLHO BCEIDFDFECC;

	private bool ILKBJOILFNA;

	private bool FEKGKFDGHOF;

	private bool JCKJBFDIBPI;

	private float DAJCDMAMFBD;

	private int OBMCIMMGMJO;

	private float CEIDEFJBIAD;

	private Action<MIMOBPMHLHO> NGGIGNINOKP;

	private Action KPJKCKFFIMH;

	[CompilerGenerated]
	private readonly uint PNPDJPFILGN__BackingField;

	[CompilerGenerated]
	private IBALDOEDCEJ LIKOHIPHPHM__BackingField;

	[CompilerGenerated]
	private float AFLKGPCMMBH__BackingField;

	private const float APPKCIJDOKF = 15f;

	public uint BOEJKPDMCBH
	{
		[CompilerGenerated]
		get
		{
			return PNPDJPFILGN__BackingField;
		}
	}

	public IBALDOEDCEJ APDEAGJFCDI
	{
		[CompilerGenerated]
		get
		{
			return LIKOHIPHPHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIKOHIPHPHM__BackingField = value;
		}
	}

	public bool OCPCPAPOHFG => APDEAGJFCDI == IBALDOEDCEJ.Active;

	public float FHGFCABIMMN
	{
		[CompilerGenerated]
		get
		{
			return AFLKGPCMMBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFLKGPCMMBH__BackingField = value;
		}
	}

	public void DEOLKPJOOIJ()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		JCKJBFDIBPI = true;
		ILKBJOILFNA = false;
		APDEAGJFCDI = IBALDOEDCEJ.End;
		for (int num = MAHCIIDIGAB.Count - 1; num >= 0; num--)
		{
			if (num < MAHCIIDIGAB.Count)
			{
				MAHCIIDIGAB.get_Item(num).DEOLKPJOOIJ();
			}
		}
		BCEIDFDFECC = MIMOBPMHLHO.Interrupt;
		NGGIGNINOKP?.Invoke(BCEIDFDFECC);
	}

	public void EKELMLFAEFL()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		FEKGKFDGHOF = false;
		for (int num = MAHCIIDIGAB.Count - 1; num >= 0; num--)
		{
			if (num < MAHCIIDIGAB.Count)
			{
				MAHCIIDIGAB.get_Item(num).EKELMLFAEFL();
			}
		}
	}

	private void JODBHGDFDHP(float PHLIBECGKMO)
	{
		int num = MAHCIIDIGAB.Count - 1;
		while (num >= 0 && ILKBJOILFNA && !JCKJBFDIBPI)
		{
			if (num < MAHCIIDIGAB.Count)
			{
				MAHCIIDIGAB.get_Item(num).Update(PHLIBECGKMO);
			}
			num--;
		}
	}

	private List<DarKovPlayableAssetExportData> KELLKAKFKHB(DarKovSkillTimelineExportData FHPFEEENPGG)
	{
		List<DarKovPlayableAssetExportData> list = new List<DarKovPlayableAssetExportData>();
		if (FHPFEEENPGG?.Tracks == null)
		{
			return list;
		}
		for (int i = 0; i < FHPFEEENPGG.Tracks.Count; i++)
		{
			DarKovTrackExportData darKovTrackExportData = FHPFEEENPGG.Tracks.get_Item(i);
			if (darKovTrackExportData?.ClipDatas == null)
			{
				continue;
			}
			for (int j = 0; j < darKovTrackExportData.ClipDatas.Count; j++)
			{
				DarKovPlayableAssetExportData darKovPlayableAssetExportData = darKovTrackExportData.ClipDatas.get_Item(j);
				if (darKovPlayableAssetExportData != null)
				{
					list.Add(darKovPlayableAssetExportData);
				}
			}
		}
		list.Sort(MDNGOBCLJML);
		return list;
	}

	public void PADJHECFOCO(Action<MIMOBPMHLHO> LBMGENDDBAI = null)
	{
		if (ILKBJOILFNA)
		{
			LBMGENDDBAI?.Invoke(MIMOBPMHLHO.PlayFailed);
			return;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Skill);
		ILKBJOILFNA = true;
		NGGIGNINOKP = LBMGENDDBAI;
		DAJCDMAMFBD = 0f;
		APDEAGJFCDI = IBALDOEDCEJ.WindUp;
		Update(0f);
	}

	private void HLHJAGDJIBA()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		if (DAJCDMAMFBD > CEIDEFJBIAD)
		{
			DEOLKPJOOIJ();
			return;
		}
		for (int i = 0; i < DDIEJAJHMPA.Count; i++)
		{
			GKAIIDMNPMN gKAIIDMNPMN = DDIEJAJHMPA.get_Item(i);
			if (gKAIIDMNPMN != null && !(DAJCDMAMFBD < gKAIIDMNPMN.JNFCCBKEFEE) && !gKAIIDMNPMN.FGODCDDKECC)
			{
				JPPEDODFBPI(gKAIIDMNPMN);
				if (!ILKBJOILFNA || JCKJBFDIBPI)
				{
					break;
				}
			}
		}
	}

	private void IBNGOMEDHEE()
	{
		JCKJBFDIBPI = true;
		ILKBJOILFNA = false;
		APDEAGJFCDI = IBALDOEDCEJ.End;
		for (int num = MAHCIIDIGAB.Count - 1; num >= 0; num--)
		{
			if (num < MAHCIIDIGAB.Count)
			{
				MAHCIIDIGAB.get_Item(num).IBNGOMEDHEE();
			}
		}
		BCEIDFDFECC = MIMOBPMHLHO.Complete;
		NGGIGNINOKP?.Invoke(BCEIDFDFECC);
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Skill);
	}

	private static float ALLAKBJMIBA(DarKovSkillTimelineExportData FHPFEEENPGG)
	{
		if (FHPFEEENPGG == null)
		{
			return 15f;
		}
		if (!(FHPFEEENPGG.MaxTimelineDuration > 0f))
		{
			return 15f;
		}
		return FHPFEEENPGG.MaxTimelineDuration;
	}

	private void GONMDIAFIKN()
	{
		DAJCDMAMFBD = 0f;
		OBMCIMMGMJO = 0;
		FEKGKFDGHOF = false;
		JCKJBFDIBPI = false;
		ILKBJOILFNA = false;
		NGGIGNINOKP = null;
		CEIDEFJBIAD = 15f;
		FHGFCABIMMN = 0f;
		APDEAGJFCDI = IBALDOEDCEJ.None;
	}

	public void GCOIBHGFMOC()
	{
		for (int i = 0; i < DDIEJAJHMPA.Count; i++)
		{
			GKAIIDMNPMN gKAIIDMNPMN = DDIEJAJHMPA.get_Item(i);
			if (gKAIIDMNPMN != null)
			{
				gKAIIDMNPMN.HGOLLIJAOMA -= AOMOJGJBAMI;
				gKAIIDMNPMN.GCOIBHGFMOC();
			}
		}
		DDIEJAJHMPA.Clear();
		MAHCIIDIGAB.Clear();
		ILKBJOILFNA = false;
		JCKJBFDIBPI = true;
	}

	private bool KNMFGJICKCI()
	{
		for (int i = 0; i < DDIEJAJHMPA.Count; i++)
		{
			GKAIIDMNPMN gKAIIDMNPMN = DDIEJAJHMPA.get_Item(i);
			if (gKAIIDMNPMN != null && !gKAIIDMNPMN.FGODCDDKECC)
			{
				return false;
			}
		}
		return true;
	}

	private void HELKFDBANBP(GKAIIDMNPMN CALAGKJPPDG, KIBJEACOMBK APPPNBFMJHG)
	{
		if (CALAGKJPPDG != null)
		{
			DDIEJAJHMPA.Add(CALAGKJPPDG);
			CALAGKJPPDG.HGOLLIJAOMA += AOMOJGJBAMI;
			CALAGKJPPDG.LPGHBBNLIFA(this, APPPNBFMJHG);
			FHGFCABIMMN = Mathf.Max(FHGFCABIMMN, CALAGKJPPDG.BNLGLMGGLOG);
		}
	}

	private void JPPEDODFBPI(GKAIIDMNPMN CALAGKJPPDG)
	{
		bool flag = CALAGKJPPDG.IOGKIIDMBLJ;
		if (flag)
		{
			MAHCIIDIGAB.Add(CALAGKJPPDG);
		}
		try
		{
			CALAGKJPPDG.Start();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarKovSkill{BOEJKPDMCBH}]开始执行task 报错{arg}");
		}
		if (flag && !CALAGKJPPDG.GCKEKIHDCJN)
		{
			MAHCIIDIGAB.Remove(CALAGKJPPDG);
		}
		if (CALAGKJPPDG.ILHJJCKDBCP == EOOBCALLNAF.Moment && CALAGKJPPDG.FGODCDDKECC)
		{
			CALAGKJPPDG.IBNGOMEDHEE();
		}
		if (CALAGKJPPDG.OKKMDFJDHMB && CALAGKJPPDG.GCKEKIHDCJN)
		{
			OBMCIMMGMJO++;
		}
		DPFEJFKADKN();
	}

	internal void ICIJJDOCOKE(IBALDOEDCEJ GEGHENLENEF)
	{
		if (!JCKJBFDIBPI && APDEAGJFCDI != GEGHENLENEF)
		{
			APDEAGJFCDI = GEGHENLENEF;
			if (GEGHENLENEF == IBALDOEDCEJ.Active)
			{
				KPJKCKFFIMH?.Invoke();
			}
		}
	}

	private void AOMOJGJBAMI(GKAIIDMNPMN CALAGKJPPDG)
	{
		if (CALAGKJPPDG != null)
		{
			CALAGKJPPDG.HGOLLIJAOMA -= AOMOJGJBAMI;
			MAHCIIDIGAB.Remove(CALAGKJPPDG);
			if (CALAGKJPPDG.OKKMDFJDHMB)
			{
				OBMCIMMGMJO = Mathf.Max(0, OBMCIMMGMJO - 1);
			}
			DPFEJFKADKN();
		}
	}

	public HFNJHOFFADK(KIBJEACOMBK APPPNBFMJHG, DarKovSkillTimelineExportData FHPFEEENPGG)
	{
		PNPDJPFILGN__BackingField = APPPNBFMJHG.BOEJKPDMCBH;
		GONMDIAFIKN();
		HMKIGMPKPHG(FHPFEEENPGG, APPPNBFMJHG);
	}

	private void HMKIGMPKPHG(DarKovSkillTimelineExportData FHPFEEENPGG, KIBJEACOMBK APPPNBFMJHG)
	{
		FHPFEEENPGG = KEJMNNMOGLO.IGKGCKBGDDN(FHPFEEENPGG);
		List<DarKovPlayableAssetExportData> list = KELLKAKFKHB(FHPFEEENPGG);
		for (int i = 0; i < list.Count; i++)
		{
			HELKFDBANBP(GKAIIDMNPMN.HKLHANAMGJN(list.get_Item(i)), APPPNBFMJHG);
		}
		CEIDEFJBIAD = ALLAKBJMIBA(FHPFEEENPGG);
		FHGFCABIMMN = Mathf.Max(FHGFCABIMMN, FHPFEEENPGG?.Duration ?? 0f);
	}

	public void FANBMNGPLKC()
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI)
		{
			return;
		}
		FEKGKFDGHOF = true;
		for (int num = MAHCIIDIGAB.Count - 1; num >= 0; num--)
		{
			if (num < MAHCIIDIGAB.Count)
			{
				MAHCIIDIGAB.get_Item(num).FANBMNGPLKC();
			}
		}
	}

	private static int MDNGOBCLJML(DarKovPlayableAssetExportData MDANKFBCFDK, DarKovPlayableAssetExportData KOKKONFAHHP)
	{
		if (MDANKFBCFDK == KOKKONFAHHP)
		{
			return 0;
		}
		if (MDANKFBCFDK == null)
		{
			return -1;
		}
		if (KOKKONFAHHP == null)
		{
			return 1;
		}
		int num = MDANKFBCFDK.StartTime.CompareTo(KOKKONFAHHP.StartTime);
		if (num != 0)
		{
			return num;
		}
		int num2 = MDANKFBCFDK.TrackOrder.CompareTo(KOKKONFAHHP.TrackOrder);
		if (num2 != 0)
		{
			return num2;
		}
		return MDANKFBCFDK.ClipOrder.CompareTo(KOKKONFAHHP.ClipOrder);
	}

	internal void IIAAPHFIELP(Action JJKNCOLEFOO)
	{
		KPJKCKFFIMH = JJKNCOLEFOO;
	}

	private void DPFEJFKADKN()
	{
		if (ILKBJOILFNA && !JCKJBFDIBPI && KNMFGJICKCI() && MAHCIIDIGAB.Count <= 0)
		{
			IBNGOMEDHEE();
		}
	}

	public void Update(float PHLIBECGKMO)
	{
		if (!ILKBJOILFNA || JCKJBFDIBPI || FEKGKFDGHOF)
		{
			return;
		}
		DAJCDMAMFBD += PHLIBECGKMO;
		HLHJAGDJIBA();
		if (ILKBJOILFNA && !JCKJBFDIBPI)
		{
			JODBHGDFDHP(PHLIBECGKMO);
			if (ILKBJOILFNA && !JCKJBFDIBPI)
			{
				DPFEJFKADKN();
			}
		}
	}
}
