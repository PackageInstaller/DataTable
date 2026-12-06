using System.Collections.Generic;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class IFHCJMDLPCO : PFBMJGNNMAN
{
	private readonly Dictionary<string, LPAMMIIBJPK> LNDDLFBNLCH = new Dictionary<string, LPAMMIIBJPK>();

	private readonly List<CBIIGOGMDED> ANANNAEEJGJ = new List<CBIIGOGMDED>();

	private readonly Dictionary<uint, OHKHEOEJDIA> KKFEJIOFCKE = new Dictionary<uint, OHKHEOEJDIA>();

	private readonly global::CBJBMMNFNCJ<NAAGPBHAIKK> EFEBJPDPELD = new global::CBJBMMNFNCJ<NAAGPBHAIKK>(1);

	private readonly global::CBJBMMNFNCJ<CBIIGOGMDED> OFCOLPPJIHM = new global::CBJBMMNFNCJ<CBIIGOGMDED>(1);

	public override void FLEEKHBILKG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2000058u, HPLIKCGMMED);
		Singleton<MessageSystemEx>.Instance.AddListener(2000059u, JDOILHIFLGM);
	}

	private void JDOILHIFLGM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CBIIGOGMDED item = (CBIIGOGMDED)DKMPBDOFJNA.PGLIFEADPLM;
		bool flag = ANANNAEEJGJ.Contains(item);
		ANANNAEEJGJ.Remove(item);
		if (flag && ANANNAEEJGJ.Count <= 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(2000057u, null);
		}
	}

	public MADPBOMAJEK BBAPJKONMMM(NIBLELJNBMD APPPNBFMJHG)
	{
		return BBAPJKONMMM(APPPNBFMJHG.MFNJDMDKFLP, APPPNBFMJHG.BOEJKPDMCBH);
	}

	public void EPMHCKALLEN(CBIIGOGMDED PAICNDDONKG)
	{
		OFCOLPPJIHM.GCOIBHGFMOC(PAICNDDONKG);
	}

	private bool AHHJOFFIDDD(string LJOKKHADJFE)
	{
		if (LNDDLFBNLCH.ContainsKey(LJOKKHADJFE))
		{
			return true;
		}
		LPAMMIIBJPK lPAMMIIBJPK = new LPAMMIIBJPK(LJOKKHADJFE);
		lPAMMIIBJPK.LPGHBBNLIFA();
		LNDDLFBNLCH.set_Item(LJOKKHADJFE, lPAMMIIBJPK);
		return true;
	}

	public OHKHEOEJDIA NEKFILCEPKI(uint AAJLHNBAJEF)
	{
		if (KKFEJIOFCKE.TryGetValue(AAJLHNBAJEF, out var value))
		{
			return value;
		}
		if (value.EDFCOHOJPJN == null)
		{
			value.EDFCOHOJPJN = new List<DzPlayableAssetBase>();
		}
		string lJOKKHADJFE = EBIOAJIHKDM(AAJLHNBAJEF);
		HEBCIGFNFDA hEBCIGFNFDA = ILOPAGHKMLE(lJOKKHADJFE);
		if (!hEBCIGFNFDA.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			return default;
		}
		foreach (PlayableBinding output in BPNAMLNEDMJ.GetComponent<PlayableDirector>().playableAsset.outputs)
		{
			if (!(output.sourceObject is DzBaseTrackAsset dzBaseTrackAsset))
			{
				continue;
			}
			foreach (TimelineClip clip in dzBaseTrackAsset.GetClips())
			{
				if (clip.asset is DzPlayableAssetBase dzPlayableAssetBase)
				{
					value.EDFCOHOJPJN.Add(dzPlayableAssetBase);
					dzPlayableAssetBase.Duration = (float)clip.duration;
					dzPlayableAssetBase.StartTime = (float)clip.start;
					float num = dzPlayableAssetBase.StartTime + dzPlayableAssetBase.Duration;
					value.FHGFCABIMMN = ((value.FHGFCABIMMN > num) ? value.FHGFCABIMMN : num);
				}
			}
		}
		KKFEJIOFCKE.Add(AAJLHNBAJEF, value);
		KILOEBOMGKG(lJOKKHADJFE, hEBCIGFNFDA);
		return value;
	}

	public MADPBOMAJEK BBAPJKONMMM(BDMBBEEBBJP PLJIMODMACH, uint KHFJEGFCFDA = 0u)
	{
		NAAGPBHAIKK nAAGPBHAIKK = null;
		nAAGPBHAIKK = ((KHFJEGFCFDA == 0) ? PLJIMODMACH.GPOLBJDHLIF.FGIFBGMKINL() : PLJIMODMACH.GPOLBJDHLIF.FHDAGNCLMFK(KHFJEGFCFDA));
		uint num = 0u;
		int item = 0;
		if (nAAGPBHAIKK == null)
		{
			return new MADPBOMAJEK((byte)num, (item, 0, 0, 0));
		}
		GEIPIIAABCO dataById = LKPKEOCIFAI.COBHDONLGEP.GetDataById(nAAGPBHAIKK.HPOLCJAAJLM);
		if (dataById != null)
		{
			num = dataById.HFMEINEPBBE;
			item = (int)(dataById.AKBCMAECIMG * 100);
		}
		return new MADPBOMAJEK((byte)num, (item, 0, 0, 0));
	}

	private void HPLIKCGMMED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ANANNAEEJGJ.Add((CBIIGOGMDED)DKMPBDOFJNA.PGLIFEADPLM);
	}

	public override void GHPCAEGMIMN()
	{
	}

	private string EBIOAJIHKDM(uint CCJICNFOMPO)
	{
		return string.Format("{0}/SkillTimeline/{1}.prefab", "Assets/Cutscene/DarkSpace/Timeline", CCJICNFOMPO);
	}

	public void KILOEBOMGKG(string LJOKKHADJFE, HEBCIGFNFDA BPNAMLNEDMJ)
	{
		if (LNDDLFBNLCH.TryGetValue(LJOKKHADJFE, out var value))
		{
			BPNAMLNEDMJ.FPNPPHIPMGF(HAMJCPFIONN: false);
			BPNAMLNEDMJ.BACGNJEFFDB();
			value.GCOIBHGFMOC(BPNAMLNEDMJ);
		}
	}

	public HEBCIGFNFDA ILOPAGHKMLE(string LJOKKHADJFE)
	{
		if (LNDDLFBNLCH.TryGetValue(LJOKKHADJFE, out var value))
		{
			HEBCIGFNFDA hEBCIGFNFDA = value.KIOMHMGBHLJ();
			hEBCIGFNFDA.JKCOFNDNCDI = false;
			hEBCIGFNFDA.CBBBACEDFIK();
			hEBCIGFNFDA.FPNPPHIPMGF(HAMJCPFIONN: true);
			return hEBCIGFNFDA;
		}
		AHHJOFFIDDD(LJOKKHADJFE);
		HEBCIGFNFDA hEBCIGFNFDA2 = LNDDLFBNLCH.get_Item(LJOKKHADJFE).KIOMHMGBHLJ();
		hEBCIGFNFDA2.JKCOFNDNCDI = false;
		hEBCIGFNFDA2.CBBBACEDFIK();
		hEBCIGFNFDA2.FPNPPHIPMGF(HAMJCPFIONN: true);
		return hEBCIGFNFDA2;
	}

	public override void NICOKPIEMHN()
	{
		EFEBJPDPELD.FCPGOMPBDOK(8);
		OFCOLPPJIHM.FCPGOMPBDOK(8);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000058u, HPLIKCGMMED);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000059u, JDOILHIFLGM);
		foreach (LPAMMIIBJPK value in LNDDLFBNLCH.Values)
		{
			value.FCPGOMPBDOK();
		}
		ANANNAEEJGJ.Clear();
		LNDDLFBNLCH.Clear();
	}

	public CBIIGOGMDED NLEMNGLDOCE(NAAGPBHAIKK LKALAAJENMF)
	{
		CBIIGOGMDED cBIIGOGMDED = OFCOLPPJIHM.KIOMHMGBHLJ();
		cBIIGOGMDED.HABHCMHFGCM(LKALAAJENMF);
		return cBIIGOGMDED;
	}
}
