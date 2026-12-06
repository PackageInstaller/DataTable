using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;

public class CHFBEHHOOLJ : KJHCBGLKHPJ, HJMBKBNJAML, IAOOPEPOJDO
{
	private DzDecoFxController GJMJPENOJLF;

	private Dictionary<uint, OANIHDEJCNP> FEBBHDGDDHH;

	private HashSet<ParticleSystem> BPIFJHICNLA;

	private HashSet<uint> DKFOMPBDPBB = new HashSet<uint>();

	private Dictionary<uint, DecoPerformFxParam> LCKEDNKJNKK;

	private int AGJFLBMADJA = -1;

	private OKGMDDMBDBM DLIOGPHHGBC;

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

	private Transform NDNOIOMJCGA
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFA*/;
		}
	}

	private void KPCBIGPMEIM(uint NDJODELPCEN)
	{
		if (NDJODELPCEN != 0 && !LCKEDNKJNKK.ContainsKey(NDJODELPCEN))
		{
			DecoPerformFxParam bLBAOLKJKLI = DecoPerformFxParam.LLHFFOMLLKP(0u, NDJODELPCEN, NGLBMGNDDOD: false, FDHMLKMMGIF: false);
			KPCBIGPMEIM(bLBAOLKJKLI);
		}
	}

	public CHFBEHHOOLJ()
	{
		FEBBHDGDDHH = new Dictionary<uint, OANIHDEJCNP>();
		BPIFJHICNLA = new HashSet<ParticleSystem>();
		LCKEDNKJNKK = new Dictionary<uint, DecoPerformFxParam>();
	}

	public void GALMANNLBNI()
	{
		LBDLCCAFBDM(DIMLPEDMIBI);
		HKNEPIEJNNK(DIMLPEDMIBI);
	}

	public void KDHBOCEPDEK(bool HKBJPDLDIBK)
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
			OLHFJCKFJBL(item2);
		}
		DKFOMPBDPBB.Clear();
		DLIOGPHHGBC.GNHHLAEPCMF();
		BPIFJHICNLA?.Clear();
	}

	private void PFHBPKDKPNH(IKDBLFHJGFF IMKMEEMFBJP)
	{
		GJMJPENOJLF = IMKMEEMFBJP.OMKOFFPGBEH<DzDecoFxController>();
		if ((bool)GJMJPENOJLF && GJMJPENOJLF.playList != null)
		{
			foreach (DecoPerformFxParam play in GJMJPENOJLF.playList)
			{
				DLIOGPHHGBC.NHADGMBGJIC(play.state, play);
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
			LMANGAELFLM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC), GJJKJMMOGGM: false);
			break;
		case GNGCBBDALLC.Visible:
			FCHGPGONDMM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		}
	}

	public override void Destroy()
	{
		KDHBOCEPDEK(HKBJPDLDIBK: true);
	}

	private void FCHGPGONDMM(bool JLDANEKNAAH)
	{
		if (!JLDANEKNAAH)
		{
			KDHBOCEPDEK(HKBJPDLDIBK: false);
			return;
		}
		LCGKCLFGIBA();
		APHMJGNMMEJ();
	}

	private void KPCBIGPMEIM(DecoPerformFxParam BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI.layer != MPGDGALNHOB)
		{
			return;
		}
		uint dzAssetID = BLBAOLKJKLI.dzAssetID;
		if (dzAssetID == 0)
		{
			return;
		}
		OLHFJCKFJBL(dzAssetID);
		if (!LCKEDNKJNKK.ContainsKey(dzAssetID))
		{
			LCKEDNKJNKK.Add(dzAssetID, BLBAOLKJKLI);
		}
		if (DIMLPEDMIBI.MAOHHLJACDI.NFPCBJLKFBL)
		{
			Transform transform = ((null == BLBAOLKJKLI.bindNode) ? NDNOIOMJCGA : BLBAOLKJKLI.bindNode.transform);
			PAIJACDGACI mEMIBMAANBM = PAIJACDGACI.KCOFDBJFLGB(BLBAOLKJKLI);
			mEMIBMAANBM.OHIJFGOFOPE = true;
			OANIHDEJCNP value = EDJDPPGNCAM.LEOCFCLLOOO(dzAssetID, transform, mEMIBMAANBM);
			if (!value.AFFJPPPMDLD())
			{
				ICGIBJMKKJL.HCACLDKOOCC($"播放特效失败 需要播放特效的资源 Path =  {DIMLPEDMIBI.BEDLNMOFOIA} 播放的特效ID = {dzAssetID} 挂点 = {transform}");
			}
			else if (!BLBAOLKJKLI.OGIBJMPHBCJ())
			{
				FEBBHDGDDHH.Add(mEMIBMAANBM.MAHFFPNNFGN, value);
			}
		}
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
			if (item2.type != NJFFPHODEDP.Animator)
			{
				KPCBIGPMEIM(item2);
			}
		}
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
		KDHBOCEPDEK(HKBJPDLDIBK: false);
	}

	public void BJGHCNAPLKN(int DCNCKLOKFJM)
	{
		if (!DLIOGPHHGBC.HPLEJNFMHJN(DCNCKLOKFJM, out List<DecoPerformFxParam> BLBAOLKJKLI))
		{
			return;
		}
		foreach (DecoPerformFxParam item in BLBAOLKJKLI)
		{
			if (item.type == NJFFPHODEDP.Animator)
			{
				KPCBIGPMEIM(item);
			}
		}
	}

	private void OLHFJCKFJBL(uint BKHPKKIMCDF)
	{
		if (FEBBHDGDDHH == null || BKHPKKIMCDF == 0)
		{
			return;
		}
		if (LCKEDNKJNKK.ContainsKey(BKHPKKIMCDF))
		{
			LCKEDNKJNKK.Remove(BKHPKKIMCDF);
		}
		if (FEBBHDGDDHH.TryGetValue(BKHPKKIMCDF, out var value))
		{
			if (value.GPLALFMHHMK)
			{
				DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(value.CGGKBCLLMFM);
			}
			FEBBHDGDDHH.Remove(BKHPKKIMCDF);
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

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		PFHBPKDKPNH(IMKMEEMFBJP);
		LMANGAELFLM((int)DIMLPEDMIBI.MAOHHLJACDI.BFNMHCFDELN, GJJKJMMOGGM: true);
		LCGKCLFGIBA();
	}

	private void LCGKCLFGIBA()
	{
		if (!DIMLPEDMIBI.MAOHHLJACDI.NFPCBJLKFBL || LCKEDNKJNKK == null)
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
					DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(value2.CGGKBCLLMFM);
				}
				FEBBHDGDDHH.Remove(key);
			}
			Transform transform = ((null == value.bindNode) ? NDNOIOMJCGA : value.bindNode.transform);
			PAIJACDGACI mEMIBMAANBM = PAIJACDGACI.KCOFDBJFLGB(value);
			mEMIBMAANBM.OHIJFGOFOPE = true;
			OANIHDEJCNP value3 = EDJDPPGNCAM.LEOCFCLLOOO(key, transform, mEMIBMAANBM);
			if (!value3.AFFJPPPMDLD())
			{
				ICGIBJMKKJL.HCACLDKOOCC($"播放特效失败 需要播放特效的资源 Path =  {DIMLPEDMIBI.BEDLNMOFOIA} 播放的特效ID = {key} 挂点 = {transform}");
			}
			else
			{
				FEBBHDGDDHH.Add(key, value3);
			}
		}
	}

	public void KLILEMFNENK(OKGMDDMBDBM OHOBGIGFMNL)
	{
		DLIOGPHHGBC = OHOBGIGFMNL;
	}

	public override void Init()
	{
	}
}
