using System;
using CommonFrameWork;
using LogEngine;
using MiniGames.TpsShoot;
using UnityEngine;

public class KCCNJPMMHIE : BHJNPKAMMBF
{
	private uint GLMHFKJLMDP;

	private Player FOKCCMBPPMC;

	public GIFFKPOBHJF DEMPCKPCKPG;

	public bool OMIHKEHMPAI;

	public int DFEKMJOBHHJ;

	public bool NBKHNKKKJKE;

	private float INNGKLFNNLP;

	public float KIFEJKLINCE;

	private bool ECEEGDFHHIO;

	public HIEJIPNLGIL KHPNDKKKENF;

	public IMDEJPDABIO KKAILHOFOAE;

	private EJNIMGOPKGL EGPCDADEGAM;

	private float MOAPMFAMCLA;

	private int EFDEFGFKKHF;

	private int BFCLBGKEEON;

	private int FEJHBJBGLFF;

	private int KKNEGPELIIJ;

	private GameObject LIHLOMBEIKN;

	private float COJHBNLHEBF;

	public int GAPECPJJNHJ;

	public float AHFCDBMGLGI;

	public float INFDHJHGMPF;

	public float IPBOONIAFHA;

	public int PBOHGPNCOMI;

	public int IJNAIHLLCNJ;

	public int GAKEGNPLBMJ;

	public int JFJLENCNBCB;

	public bool MGHNLPNDFNI;

	public bool JEGDKPGJPFH
	{
		get
		{
			if (!ECEEGDFHHIO)
			{
				return DBCDJHACIAG.HGBFLAPDKOG == 0;
			}
			return true;
		}
		set
		{
			ECEEGDFHHIO = value;
		}
	}

	public AAGFPNLJNJN DBCDJHACIAG => MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MADNJMAPIHA();

	public int BHJKHLHPOBG => (int)DBCDJHACIAG.HGBFLAPDKOG + GAPECPJJNHJ;

	public float LKLEPHHDJGC => (float)DBCDJHACIAG.OGCOKKPNJNI * 0.01f + AHFCDBMGLGI;

	public float EPGPFCMBOEC => (float)DBCDJHACIAG.LIOGPAIGCND * 0.001f + INFDHJHGMPF;

	public float COHKGGENHIA => (float)DBCDJHACIAG.CPNIHAIPNPJ * 0.001f + IPBOONIAFHA;

	public int EJFJMPGILAF => (int)DBCDJHACIAG.HMHAFJHLOIB + PBOHGPNCOMI;

	public int CBNGIPHHJEA => KKNEGPELIIJ + IJNAIHLLCNJ;

	public int GOPPCPNADDN => Math.Max((int)((GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC) ? KKAILHOFOAE.MDBCPFGIFHO : KKAILHOFOAE.EINGHIFDAOK) + GAKEGNPLBMJ, 0);

	public int FPIMNBINBNC => Math.Max((int)((GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC) ? KKAILHOFOAE.EJKAGOEMBNK : KKAILHOFOAE.FBECMLLEIAF) + JFJLENCNBCB, 0);

	private void JOJMAFNJALL()
	{
		if (DBCDJHACIAG.DPPNLFAIEDF.Length >= 2)
		{
			EFDEFGFKKHF = (int)DBCDJHACIAG.DPPNLFAIEDF[0];
			BFCLBGKEEON = (int)DBCDJHACIAG.DPPNLFAIEDF[1];
		}
		if (DBCDJHACIAG.BKNDNKKJGIE.Length >= 2)
		{
			FEJHBJBGLFF = (int)DBCDJHACIAG.BKNDNKKJGIE[0];
			KKNEGPELIIJ = (int)DBCDJHACIAG.BKNDNKKJGIE[1];
		}
		HILCEABJOLC();
		if (DEMPCKPCKPG == GIFFKPOBHJF.None)
		{
			if (DBCDJHACIAG.HMHAFJHLOIB != 0)
			{
				DEMPCKPCKPG = GIFFKPOBHJF.Shotgun;
			}
			else if (DBCDJHACIAG.OIEKGNACAFM != 0)
			{
				DEMPCKPCKPG = GIFFKPOBHJF.SniperRifle;
			}
			else
			{
				DEMPCKPCKPG = GIFFKPOBHJF.AssaultRifle;
			}
		}
	}

	public void OKHHPCNMIAC()
	{
		if (!NBKHNKKKJKE && DFEKMJOBHHJ < BHJKHLHPOBG && !JEGDKPGJPFH)
		{
			LoggerHelper.Info("Gun Reload");
			NBKHNKKKJKE = true;
			INNGKLFNNLP = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
			KIFEJKLINCE = 0f;
		}
	}

	public void HILCEABJOLC()
	{
		DFEKMJOBHHJ = BHJKHLHPOBG;
	}

	public void MEKJKPBGBIC()
	{
		if (NBKHNKKKJKE)
		{
			NBKHNKKKJKE = false;
		}
	}

	public bool AJKNLFGKEND()
	{
		if (DFEKMJOBHHJ <= 0)
		{
			return JEGDKPGJPFH;
		}
		return true;
	}

	public void NDPMJPLJBJF(AAGFPNLJNJN DFGPLNFHAEB)
	{
		JOJMAFNJALL();
	}

	public bool HAEIKNIIDCF()
	{
		if (!NBKHNKKKJKE && DFEKMJOBHHJ < BHJKHLHPOBG)
		{
			return !JEGDKPGJPFH;
		}
		return false;
	}

	public void DPEPAMAHHCO(Character MBPEFNNNPMB, int LOKMLJIFKIO, Transform MDCCFNMLKHI, Vector3 HJLOLBKCMOJ, bool MNPOKNDMJLB)
	{
		if (AJKNLFGKEND())
		{
			if (NBKHNKKKJKE)
			{
				NBKHNKKKJKE = false;
			}
			if (LIHLOMBEIKN != null)
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.HIGJEMBMIAO(LIHLOMBEIKN);
			}
			LIHLOMBEIKN = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.BGEOCLCLCCG();
			if (LIHLOMBEIKN != null)
			{
				LIHLOMBEIKN.transform.position = MBPEFNNNPMB.LNBPCIDIPBG(0).position;
				LIHLOMBEIKN.transform.forward = HJLOLBKCMOJ;
				COJHBNLHEBF = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
			}
			NLONCCDHIPP();
			MPPEFDEKKMP(MBPEFNNNPMB, LOKMLJIFKIO, MDCCFNMLKHI, HJLOLBKCMOJ, EFDEFGFKKHF, BFCLBGKEEON, IIHFNBFIEOO: false);
			for (int i = 0; i < EJFJMPGILAF; i++)
			{
				int lOKMLJIFKIO = (int)Math.Round((float)(LOKMLJIFKIO * DBCDJHACIAG.AEFOFNLJNNE) * 0.01f);
				MPPEFDEKKMP(MBPEFNNNPMB, lOKMLJIFKIO, MDCCFNMLKHI, HJLOLBKCMOJ, FEJHBJBGLFF, CBNGIPHHJEA, IIHFNBFIEOO: true);
			}
			if (!JEGDKPGJPFH)
			{
				DFEKMJOBHHJ--;
				DFEKMJOBHHJ = Mathf.Max(DFEKMJOBHHJ, 0);
			}
			MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.ECBLAMOCEIE(0.1f, MOAPMFAMCLA);
			if (!MNPOKNDMJLB)
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.NOCJCLHADHL();
			}
		}
	}

	public void NLONCCDHIPP()
	{
		uint num = EGPCDADEGAM.ALDPPDAJBDK;
		if (num == 0)
		{
			return;
		}
		EIJBMFNOAEM dataById = LKPKEOCIFAI.KKMDFAHBMLF.GetDataById(num);
		if (dataById != null)
		{
			if (string.IsNullOrWhiteSpace(dataById.DMLMEKCKICG))
			{
				LoggerHelper.Error($"[策划配表bug] bulletTypeId：{dataById.LKKDKMMMOKM}中的res_path是空！");
				return;
			}
			string aIAFJJENNMK = "Assets/ArtsResource/Effect/" + dataById.DMLMEKCKICG.Replace('\\', '/') + ".prefab";
			EffectFx effectFx = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IFNOGMCLLNE(aIAFJJENNMK);
			effectFx.LEEGGLBECPL(2f);
			Transform transform = FOKCCMBPPMC.EDMBEPIGOKE(PIMILFHPNJI.EjectNode);
			effectFx.transform.position = transform.transform.position;
			effectFx.transform.rotation = transform.transform.rotation;
		}
	}

	public void Update()
	{
		if (NBKHNKKKJKE)
		{
			KIFEJKLINCE = (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - INNGKLFNNLP) / COHKGGENHIA;
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - INNGKLFNNLP >= COHKGGENHIA)
			{
				DFEKMJOBHHJ = BHJKHLHPOBG;
				NBKHNKKKJKE = false;
				Debug.Log("Gun Reload End");
			}
		}
		if (COJHBNLHEBF > 0f && LIHLOMBEIKN != null && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - COJHBNLHEBF >= 0.5f)
		{
			COJHBNLHEBF = 0f;
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.HIGJEMBMIAO(LIHLOMBEIKN);
			LIHLOMBEIKN = null;
		}
	}

	private void MPPEFDEKKMP(Character MBPEFNNNPMB, int LOKMLJIFKIO, Transform MDCCFNMLKHI, Vector3 HJLOLBKCMOJ, int JMLDIMPIMDI, int KKLLNAOJDIL, bool IIHFNBFIEOO)
	{
		if (JMLDIMPIMDI > 0 && KKLLNAOJDIL > 0)
		{
			Vector3 position = MBPEFNNNPMB.transform.position;
			Vector3 vector = position + HJLOLBKCMOJ * JMLDIMPIMDI;
			float f = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
			float f2 = UnityEngine.Random.Range(0f, (float)Math.PI);
			Vector3 normalized = (vector + new Vector3((float)KKLLNAOJDIL * Mathf.Sin(f2) * Mathf.Cos(f), (float)KKLLNAOJDIL * Mathf.Sin(f2) * Mathf.Sin(f), (float)KKLLNAOJDIL * Mathf.Cos(f2)) - position).normalized;
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LJNFNOJDBAO(MBPEFNNNPMB, LOKMLJIFKIO, MDCCFNMLKHI, normalized, IIHFNBFIEOO);
		}
		else
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LJNFNOJDBAO(MBPEFNNNPMB, LOKMLJIFKIO, MDCCFNMLKHI, HJLOLBKCMOJ, IIHFNBFIEOO);
		}
	}

	public KCCNJPMMHIE(uint GLMHFKJLMDP, Player FOKCCMBPPMC)
	{
		this.GLMHFKJLMDP = GLMHFKJLMDP;
		this.FOKCCMBPPMC = FOKCCMBPPMC;
		KHPNDKKKENF = LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(GLMHFKJLMDP);
		KKAILHOFOAE = LKPKEOCIFAI.IBFFECGIGKP.GetDataById(1L);
		EGPCDADEGAM = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(KHPNDKKKENF.FGMDAFAMOFP);
		MOAPMFAMCLA = ((GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC) ? ((float)KKAILHOFOAE.JCHJLAGJAAF) : ((float)KKAILHOFOAE.PDJDGFJFNEA));
	}
}
