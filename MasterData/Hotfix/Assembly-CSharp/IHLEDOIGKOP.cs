using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.ECS;
using UnityEngine;

public class IHLEDOIGKOP : BOKNLBMHDEO, JCMIIHNGEBA, IAOOPEPOJDO
{
	private DkDecoChildController IOJMKNOCDPL;

	private DkDecoFxController GJMJPENOJLF;

	private Dictionary<uint, HDPNPLCJOLL> FEBBHDGDDHH;

	private HashSet<ParticleSystem> BPIFJHICNLA;

	private HashSet<uint> DKFOMPBDPBB = new HashSet<uint>();

	private Dictionary<uint, DecoPerformFxParam> LCKEDNKJNKK;

	private Dictionary<uint, uint> JDANDHGHKKN;

	private List<uint> IBOBFNGDKOL;

	private int AGJFLBMADJA = -1;

	private NPGAFLGEGIL DLIOGPHHGBC;

	[CompilerGenerated]
	private int AHKKGGIFMNL__BackingField;

	public int MPGDGALNHOB
	{
		[CompilerGenerated]
		get
		{
			return AHKKGGIFMNL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHKKGGIFMNL__BackingField = value;
		}
	}

	private Transform NDNOIOMJCGA => DNCPDCJEAIG.FMFKPIGFEJD;

	public void GALMANNLBNI()
	{
		LBDLCCAFBDM(DNCPDCJEAIG);
		HKNEPIEJNNK(DNCPDCJEAIG);
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public void BJGHCNAPLKN(int DCNCKLOKFJM)
	{
		if (!DLIOGPHHGBC.HPLEJNFMHJN(DCNCKLOKFJM, out List<DecoPerformFxParam> BLBAOLKJKLI))
		{
			return;
		}
		foreach (DecoPerformFxParam item in BLBAOLKJKLI)
		{
			if (item.type == BFIABEKLCLC.Animator)
			{
				KPCBIGPMEIM(item);
			}
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.AddEffect:
			KPCBIGPMEIM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.RemoveEffect:
			OLHFJCKFJBL(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.SwitchEffectLayer:
			IONFNFMFKKH(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.StateChange:
		{
			int dCNCKLOKFJM = (int)KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			LMANGAELFLM(dCNCKLOKFJM, GJJKJMMOGGM: false);
			FPPGGADHMOB(dCNCKLOKFJM);
			break;
		}
		case GNGCBBDALLC.Visible:
			FCHGPGONDMM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		}
	}

	private void OLHFJCKFJBL(uint BKHPKKIMCDF, bool HLNKKAIPOLE = true)
	{
		if (FEBBHDGDDHH == null || BKHPKKIMCDF == 0)
		{
			return;
		}
		if (HLNKKAIPOLE)
		{
			JDANDHGHKKN.Remove(BKHPKKIMCDF);
		}
		if (LCKEDNKJNKK.ContainsKey(BKHPKKIMCDF))
		{
			LCKEDNKJNKK.Remove(BKHPKKIMCDF);
		}
		if (FEBBHDGDDHH.TryGetValue(BKHPKKIMCDF, out var value))
		{
			if (value.GPLALFMHHMK)
			{
				DMAIBPDOCDD.DFEEPCCOFGG.OFCHJEBIIKP(value.BJHIGAPDGBP);
			}
			FEBBHDGDDHH.Remove(BKHPKKIMCDF);
		}
	}

	private void FCHGPGONDMM(bool JLDANEKNAAH)
	{
		if (!JLDANEKNAAH)
		{
			KDHBOCEPDEK(HKBJPDLDIBK: false, JMGNOFMLNJG: false);
			AGJFLBMADJA = -1;
			return;
		}
		int dCNCKLOKFJM = (int)(DNCPDCJEAIG.MAOHHLJACDI.EFNIKCHMADF?.CAALNAJGKJO ?? 0);
		LMANGAELFLM(dCNCKLOKFJM, GJJKJMMOGGM: true);
		LCGKCLFGIBA();
		IIKPGIAONJC();
		FPPGGADHMOB(dCNCKLOKFJM);
		APHMJGNMMEJ();
	}

	public IHLEDOIGKOP()
	{
		FEBBHDGDDHH = new Dictionary<uint, HDPNPLCJOLL>();
		BPIFJHICNLA = new HashSet<ParticleSystem>();
		LCKEDNKJNKK = new Dictionary<uint, DecoPerformFxParam>();
		DLIOGPHHGBC = new NPGAFLGEGIL();
		JDANDHGHKKN = new Dictionary<uint, uint>();
		IBOBFNGDKOL = new List<uint>();
	}

	public void KDHBOCEPDEK(bool HKBJPDLDIBK, bool JMGNOFMLNJG)
	{
		foreach (KeyValuePair<uint, DecoPerformFxParam> item in LCKEDNKJNKK)
		{
			DecoPerformFxParam value = item.Value;
			if (HKBJPDLDIBK || !value.isCreateWithoutAsset)
			{
				DKFOMPBDPBB.Add(item.Key);
			}
		}
		foreach (uint item2 in DKFOMPBDPBB)
		{
			OLHFJCKFJBL(item2, HLNKKAIPOLE: false);
		}
		DKFOMPBDPBB.Clear();
		if (JMGNOFMLNJG)
		{
			DLIOGPHHGBC.GNHHLAEPCMF();
			BPIFJHICNLA?.Clear();
		}
	}

	private void IIKPGIAONJC()
	{
		if (JDANDHGHKKN.Count <= 0)
		{
			return;
		}
		IBOBFNGDKOL.Clear();
		foreach (KeyValuePair<uint, uint> item in JDANDHGHKKN)
		{
			if (!LCKEDNKJNKK.ContainsKey(item.Key))
			{
				IBOBFNGDKOL.Add(item.Key);
			}
		}
		foreach (uint item2 in IBOBFNGDKOL)
		{
			int dCNCKLOKFJM = (int)JDANDHGHKKN.get_Item(item2);
			bool flag = false;
			if (DLIOGPHHGBC.HPLEJNFMHJN(dCNCKLOKFJM, out List<DecoPerformFxParam> BLBAOLKJKLI))
			{
				foreach (DecoPerformFxParam item3 in BLBAOLKJKLI)
				{
					if (item3.dzAssetID == item2 && item3.type == BFIABEKLCLC.Stay)
					{
						KPCBIGPMEIM(item3);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				JDANDHGHKKN.Remove(item2);
			}
		}
		IBOBFNGDKOL.Clear();
	}

	private void LMANGAELFLM(int DCNCKLOKFJM, bool GJJKJMMOGGM)
	{
		if (AGJFLBMADJA == DCNCKLOKFJM && !GJJKJMMOGGM)
		{
			return;
		}
		if (AGJFLBMADJA >= 0 && DLIOGPHHGBC.HPLEJNFMHJN(AGJFLBMADJA, out List<DecoPerformFxParam> BLBAOLKJKLI))
		{
			foreach (DecoPerformFxParam item in BLBAOLKJKLI)
			{
				if (item.NDDGNALHBKD())
				{
					OLHFJCKFJBL(item.dzAssetID);
				}
			}
		}
		AGJFLBMADJA = DCNCKLOKFJM;
		List<DecoPerformFxParam> BLBAOLKJKLI2 = null;
		if (!DLIOGPHHGBC.HPLEJNFMHJN(DCNCKLOKFJM, out BLBAOLKJKLI2))
		{
			return;
		}
		foreach (DecoPerformFxParam item2 in BLBAOLKJKLI2)
		{
			if (item2.type != BFIABEKLCLC.Animator)
			{
				KPCBIGPMEIM(item2);
			}
		}
	}

	private void PFHBPKDKPNH(KLEJAKJNEKA IMKMEEMFBJP)
	{
		DLIOGPHHGBC.HBLIAAAFPEH();
		GJMJPENOJLF = IMKMEEMFBJP.OMKOFFPGBEH<DkDecoFxController>();
		if ((bool)GJMJPENOJLF && GJMJPENOJLF.playList != null)
		{
			foreach (DecoPerformFxParam play in GJMJPENOJLF.playList)
			{
				DLIOGPHHGBC.NHADGMBGJIC((int)play.state, play);
			}
		}
		BPIFJHICNLA.Clear();
		if (IMKMEEMFBJP.KABMFOHBPCK<ParticleSystem>(out var COAFHLEADCK))
		{
			ParticleSystem[] array = COAFHLEADCK;
			foreach (ParticleSystem item in array)
			{
				BPIFJHICNLA.Add(item);
			}
		}
		IOJMKNOCDPL = IMKMEEMFBJP.OMKOFFPGBEH<DkDecoChildController>();
	}

	public void KLILEMFNENK(NPGAFLGEGIL OHOBGIGFMNL)
	{
		DLIOGPHHGBC = OHOBGIGFMNL;
	}

	private void FPPGGADHMOB(int DCNCKLOKFJM)
	{
		IOJMKNOCDPL?.FFLBFMHNFIJ(DCNCKLOKFJM);
	}

	private void KPCBIGPMEIM(uint NDJODELPCEN)
	{
		if (NDJODELPCEN != 0 && !LCKEDNKJNKK.ContainsKey(NDJODELPCEN))
		{
			DecoPerformFxParam bLBAOLKJKLI = DecoPerformFxParam.LLHFFOMLLKP(0u, NDJODELPCEN, NGLBMGNDDOD: false, FDHMLKMMGIF: false);
			KPCBIGPMEIM(bLBAOLKJKLI);
		}
	}

	public override void LPGHBBNLIFA()
	{
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		PFHBPKDKPNH(IMKMEEMFBJP);
		int dCNCKLOKFJM = (int)(DNCPDCJEAIG.MAOHHLJACDI.EFNIKCHMADF?.CAALNAJGKJO ?? 0);
		LMANGAELFLM(dCNCKLOKFJM, GJJKJMMOGGM: true);
		LCGKCLFGIBA();
		IIKPGIAONJC();
		FPPGGADHMOB(dCNCKLOKFJM);
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		KDHBOCEPDEK(HKBJPDLDIBK: false, JMGNOFMLNJG: true);
		AGJFLBMADJA = -1;
	}

	private void KPCBIGPMEIM(DecoPerformFxParam BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI.layer != MPGDGALNHOB)
		{
			return;
		}
		uint dzAssetID = BLBAOLKJKLI.dzAssetID;
		if (dzAssetID == 0 || (LCKEDNKJNKK.ContainsKey(dzAssetID) && !BLBAOLKJKLI.NDDGNALHBKD()))
		{
			return;
		}
		OLHFJCKFJBL(dzAssetID);
		if (!LCKEDNKJNKK.ContainsKey(dzAssetID))
		{
			LCKEDNKJNKK.Add(dzAssetID, BLBAOLKJKLI);
		}
		if (BLBAOLKJKLI.type == BFIABEKLCLC.Stay && !BLBAOLKJKLI.isCreateWithoutAsset)
		{
			JDANDHGHKKN.set_Item(dzAssetID, BLBAOLKJKLI.state);
		}
		if (DNCPDCJEAIG.MAOHHLJACDI.KHADJFMKDMC)
		{
			Transform arg = ((null == BLBAOLKJKLI.bindNode) ? NDNOIOMJCGA : BLBAOLKJKLI.bindNode.transform);
			OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(BLBAOLKJKLI, DNCPDCJEAIG);
			HDPNPLCJOLL value = DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
			if (!value.AFFJPPPMDLD())
			{
				ICGIBJMKKJL.HCACLDKOOCC($"播放特效失败 需要播放特效的资源 Path =  {DNCPDCJEAIG.BEDLNMOFOIA} 播放的特效ID = {dzAssetID} 挂点 = {arg}");
			}
			else if (!BLBAOLKJKLI.OGIBJMPHBCJ())
			{
				FEBBHDGDDHH.Add(dzAssetID, value);
			}
		}
	}

	private void LCGKCLFGIBA()
	{
		if (!DNCPDCJEAIG.MAOHHLJACDI.KHADJFMKDMC || LCKEDNKJNKK == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, DecoPerformFxParam> item in LCKEDNKJNKK)
		{
			uint key = item.Key;
			DecoPerformFxParam value = item.Value;
			if (FEBBHDGDDHH.TryGetValue(key, out var value2))
			{
				if (value2.GPLALFMHHMK)
				{
					DMAIBPDOCDD.DFEEPCCOFGG.OFCHJEBIIKP(value2.BJHIGAPDGBP);
				}
				FEBBHDGDDHH.Remove(key);
			}
			Transform arg = ((null == value.bindNode) ? NDNOIOMJCGA : value.bindNode.transform);
			OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(value, DNCPDCJEAIG);
			HDPNPLCJOLL value3 = DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
			if (!value3.AFFJPPPMDLD())
			{
				ICGIBJMKKJL.HCACLDKOOCC($"播放特效失败 需要播放特效的资源 Path =  {DNCPDCJEAIG.BEDLNMOFOIA} 播放的特效ID = {key} 挂点 = {arg}");
			}
			else
			{
				FEBBHDGDDHH.Add(key, value3);
			}
		}
	}

	private void APHMJGNMMEJ()
	{
		if (BPIFJHICNLA == null)
		{
			return;
		}
		foreach (ParticleSystem item in BPIFJHICNLA)
		{
			item?.Clear();
			item?.Play();
		}
	}

	private void IONFNFMFKKH(int MOOIAKONNFG)
	{
		if (MOOIAKONNFG == MPGDGALNHOB)
		{
			return;
		}
		MPGDGALNHOB = MOOIAKONNFG;
		if (!DLIOGPHHGBC.HPLEJNFMHJN(AGJFLBMADJA, out List<DecoPerformFxParam> BLBAOLKJKLI))
		{
			return;
		}
		foreach (DecoPerformFxParam item in BLBAOLKJKLI)
		{
			if (MPGDGALNHOB == item.layer)
			{
				KPCBIGPMEIM(item);
			}
			else
			{
				OLHFJCKFJBL(item.dzAssetID);
			}
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		KDHBOCEPDEK(HKBJPDLDIBK: true, JMGNOFMLNJG: true);
		JDANDHGHKKN.Clear();
	}
}
