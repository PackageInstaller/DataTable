using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UI.Panel.MiniGame.DarkzoneGameTurntable;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONBOHMLBPHH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private CCDAEFDOEMP KIHIODEPKPK;

	private FGBAOCEIGOG DGDNCLHGGBH;

	private ICAJMGNMKJN BKJMAHIAKOD;

	private uint ALLGIAAMFNF;

	private uint OOEEIHKMBOK;

	private uint CLIJMMCEEHL;

	private uint BGLJIHLMBKB;

	private AJKNCHEJGEA POMJAFHMFNI;

	private float EKIGMBOHLGJ = 2.7f;

	private bool HNLNOGBIPGE;

	private Text AEAEMNGPIFA;

	private Text GCCECLGBNNO;

	private Button GDAFPBPJKPG;

	private Button LKCDBAIEFKO;

	private Animator PEPNNHLLHHC;

	private Animator KNLOEPNJDIK;

	private ScrollListChild[] AAMPKNCCHBG;

	private RectTransform BLDJJFDKDJN;

	private Transform[] GNHMOHCKCKA;

	public bool OMLFDMBPECE;

	public float OKPDHJEAANI = 30f;

	private AJKNCHEJGEA KFEFONGIGHM;

	public float GFNDHJCMCCM = 5f;

	private AJKNCHEJGEA MACDKLEKOCK;

	private float CJPGFMNLEIC;

	private int PBALPCBEHHG = 8;

	private readonly int[] PEPGNKGCKII = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };

	private List<DarkzoneTurntableWedge> IIMBCOOPBNF;

	private Dictionary<int, DarkzoneTurntableWedge> GGMFGJHHEPG;

	private DarkzoneTurntableSpinner JEDANAKGPGL;

	private float MACEDPAOFME => JEDANAKGPGL.SpinnerRotateSpeed;

	private int[] EANOPGKECDO(int[] CKGCAOMHEGM, int OHGNCLJIIIE)
	{
		int[] array = new int[OHGNCLJIIIE];
		System.Random random = new System.Random();
		int num = CKGCAOMHEGM.Length - 1;
		for (int i = 0; i < OHGNCLJIIIE; i++)
		{
			int num2 = random.Next(0, num + 1);
			array[i] = CKGCAOMHEGM[num2];
			CKGCAOMHEGM[num2] = CKGCAOMHEGM[num];
			num--;
		}
		return array;
	}

	private void LFPHBCLMCHF(GameObject PJIBLJBPEAO)
	{
		if (HNLNOGBIPGE)
		{
			DarkzoneTurntableWedge darkzoneTurntableWedge = JNAEAIGJMFB();
			if (null != darkzoneTurntableWedge)
			{
				bool flag = darkzoneTurntableWedge.GGAMCFHBHBP();
				darkzoneTurntableWedge.FPNPPHIPMGF(!flag);
				CLIJMMCEEHL++;
				ALLGIAAMFNF++;
				GPEGJBHKPEE();
				PNEEJPCAKJB();
			}
		}
	}

	private void MMFJCOPOJMM()
	{
		IMGBBLMHIGH();
		int value = (int)BKJMAHIAKOD.DNDPDELONBG;
		value = Mathf.Clamp(value, 0, PBALPCBEHHG);
		if (BKJMAHIAKOD.BHAAPNHAABJ == 1)
		{
			int[] array = new int[8];
			Array.Copy(PEPGNKGCKII, array, PEPGNKGCKII.Length);
			int[] array2 = EANOPGKECDO(array, value);
			foreach (int num in array2)
			{
				DarkzoneTurntableWedge darkzoneTurntableWedge = MAGNEGPDBJE(num);
				IIMBCOOPBNF.Add(darkzoneTurntableWedge);
				GGMFGJHHEPG.Add(num, darkzoneTurntableWedge);
			}
			for (int j = 0; j < IIMBCOOPBNF.Count; j++)
			{
				if (j < BKJMAHIAKOD.BOABLAAEMOB)
				{
					IIMBCOOPBNF.get_Item(j).FPNPPHIPMGF(ECACABAAFDJ: true);
				}
			}
		}
		else
		{
			if (BKJMAHIAKOD.BHAAPNHAABJ != 2)
			{
				return;
			}
			if (BKJMAHIAKOD.ANANNIOHELO.Count != 0)
			{
				foreach (KeyValuePair<uint, uint> item in BKJMAHIAKOD.ANANNIOHELO)
				{
					int num2 = (int)(item.Key - 1);
					DarkzoneTurntableWedge darkzoneTurntableWedge2 = MAGNEGPDBJE(num2);
					IIMBCOOPBNF.Add(darkzoneTurntableWedge2);
					GGMFGJHHEPG.Add(num2, darkzoneTurntableWedge2);
					darkzoneTurntableWedge2.FPNPPHIPMGF(item.Value == 1);
				}
				return;
			}
			Debug.LogError("mylog:配置错误，固定模式没有配置内容");
			GOAHMBMDENB();
		}
	}

	private new void OBBAHOMKLNP()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneGameTurntableDialog);
	}

	private void BOEMCIMHBLG()
	{
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = component.GMBACJEEACH<Text>("mText_Time");
		GCCECLGBNNO = component.GMBACJEEACH<Text>("mText_TextTip");
		GDAFPBPJKPG = component.GMBACJEEACH<GFButton>("mBtn_Close");
		LKCDBAIEFKO = component.GMBACJEEACH<GFButton>("mBtn_Start");
		PEPNNHLLHHC = component.GMBACJEEACH<Animator>("mAnimator_GrpTime");
		KNLOEPNJDIK = component.GMBACJEEACH<Animator>("mAnimator_Root");
		BLDJJFDKDJN = component.GMBACJEEACH<RectTransform>("mTrans_Sel");
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = LFPHBCLMCHF;
		AAMPKNCCHBG = new ScrollListChild[8];
		GNHMOHCKCKA = new Transform[8];
		for (int i = 0; i < AAMPKNCCHBG.Length; i++)
		{
			ScrollListChild scrollListChild = component.GMBACJEEACH<ScrollListChild>($"mScrollListChild_GrpTurntable{i + 1}");
			AAMPKNCCHBG[i] = scrollListChild;
			GNHMOHCKCKA[i] = scrollListChild.transform.GetChild(0);
		}
	}

	private void KBECHKOOGKI()
	{
		KFEFONGIGHM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(OKPDHJEAANI, (object BPHHALPPCME) =>
		{
			GOAHMBMDENB();
		});
		MACDKLEKOCK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(OKPDHJEAANI - GFNDHJCMCCM, (object BPHHALPPCME) =>
		{
			AJJKHADNGPC();
		});
		MMFJCOPOJMM();
		MCJHOMOPFNJ();
	}

	private new void Update()
	{
		if (OEIDPLOFDEI() || DebugCenter.Instance.DZCarMiniGameWin)
		{
			if (DebugCenter.Instance.DZCarMiniGameWin)
			{
				DebugCenter.Instance.DZCarMiniGameWin = false;
			}
			GDAFPBPJKPG.enabled = false;
			GALOOILPCIG();
			return;
		}
		if (MKKBGFEOMCK())
		{
			LFPHBCLMCHF(null);
		}
		CJHPBNGFMCH();
		PNEEJPCAKJB();
		MIBONJMIEJH(Time.deltaTime * MACEDPAOFME * JEDANAKGPGL.Direction);
		DarkzoneTurntableWedge darkzoneTurntableWedge = JNAEAIGJMFB();
		foreach (DarkzoneTurntableWedge item in IIMBCOOPBNF)
		{
			item.DNODLOGKAIC(null != darkzoneTurntableWedge && darkzoneTurntableWedge == item);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KFEFONGIGHM?.OFCHJEBIIKP();
		MACDKLEKOCK?.OFCHJEBIIKP();
		IMGBBLMHIGH();
	}

	private void MIBONJMIEJH(float KLAAIILAPBE)
	{
		JEDANAKGPGL.MIBONJMIEJH(KLAAIILAPBE);
	}

	private void PNEEJPCAKJB()
	{
		if (DGDNCLHGGBH.KBMKDNAHJFF.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<uint, uint> item in DGDNCLHGGBH.KBMKDNAHJFF)
		{
			if (item.Key == 1)
			{
				if (ALLGIAAMFNF >= item.Value)
				{
					flag = true;
					break;
				}
			}
			else if (item.Key == 2 && OKPDHJEAANI - CJPGFMNLEIC <= (float)item.Value)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			JEDANAKGPGL.SpinnerRotateSpeed = DGDNCLHGGBH.KKEDFFPLFKF;
		}
	}

	private bool MKKBGFEOMCK()
	{
		return Input.GetKeyDown(KeyCode.Space);
	}

	private void GMPKONFIHJI()
	{
		MapField<uint, uint> mapField = DGDNCLHGGBH.FNEGCPDHFOI;
		if (mapField.Count != 0)
		{
			KeyValuePair<uint, uint> keyValuePair = mapField.First();
			OOEEIHKMBOK = keyValuePair.Key;
			BGLJIHLMBKB = keyValuePair.Value;
		}
	}

	private void IMGBBLMHIGH()
	{
		if (IIMBCOOPBNF != null && IIMBCOOPBNF.Count > 0)
		{
			foreach (DarkzoneTurntableWedge item in IIMBCOOPBNF)
			{
				item.GCOIBHGFMOC();
			}
		}
		IIMBCOOPBNF = new List<DarkzoneTurntableWedge>();
		GGMFGJHHEPG = new Dictionary<int, DarkzoneTurntableWedge>();
		Transform[] gNHMOHCKCKA = GNHMOHCKCKA;
		for (int i = 0; i < gNHMOHCKCKA.Length; i++)
		{
			gNHMOHCKCKA[i].gameObject.SetActive(value: true);
		}
	}

	private void CJHPBNGFMCH()
	{
		CJPGFMNLEIC += Time.deltaTime;
		float num = Mathf.Clamp(OKPDHJEAANI - CJPGFMNLEIC, 0.1f, OKPDHJEAANI);
		AEAEMNGPIFA.text = num.ToString("F1") + "S";
	}

	[CompilerGenerated]
	private void BHKOPDLBMGI(object BPHHALPPCME)
	{
		GOAHMBMDENB();
	}

	[CompilerGenerated]
	private void OOILPKIFIDE(object BPHHALPPCME)
	{
		OBBAHOMKLNP();
		KIHIODEPKPK.JJKNCOLEFOO?.Invoke(new CMDGNECGEKI
		{
			IDFMPOOJKII = KIHIODEPKPK.DMLAAAJAFLL,
			LPOHFLALDKF = JNOKFCGCIOG.IGAOKMACDAN.Win,
			KKKKIHAGAIE = CJPGFMNLEIC,
			ENCOLHJFDKJ = KIHIODEPKPK.ENCOLHJFDKJ,
			ICNKNJLOLML = KIHIODEPKPK.ICNKNJLOLML
		});
	}

	private bool OEIDPLOFDEI()
	{
		for (int i = 0; i < IIMBCOOPBNF.Count; i++)
		{
			if (IIMBCOOPBNF.get_Item(i) != null && !IIMBCOOPBNF.get_Item(i).GGAMCFHBHBP())
			{
				OMLFDMBPECE = false;
				return OMLFDMBPECE;
			}
		}
		OMLFDMBPECE = true;
		return OMLFDMBPECE;
	}

	private void Start()
	{
		KBECHKOOGKI();
	}

	public ONBOHMLBPHH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		uint num;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			KIHIODEPKPK = (CCDAEFDOEMP)BLBAOLKJKLI.CEGOMBCLFEM;
			num = KIHIODEPKPK.AGPKDLOOENP;
		}
		else
		{
			Debug.LogError("mylog:未传入小游戏参数");
			num = 1u;
		}
		DGDNCLHGGBH = LKPKEOCIFAI.HEGHNOPJBEK.GetDataById(num);
		OKPDHJEAANI = (float)DGDNCLHGGBH.EIDLLAIHCCC + KIHIODEPKPK.HEIHNKPOBIP;
		GFNDHJCMCCM = DGDNCLHGGBH.NBCMIIHIEAJ;
		BKJMAHIAKOD = LKPKEOCIFAI.HJENKHIMOEM.GetDataById(DGDNCLHGGBH.ICILCOOOHEK);
		GMPKONFIHJI();
	}

	[CompilerGenerated]
	private void BLKCMOCBDAM(object BPHHALPPCME)
	{
		OBBAHOMKLNP();
		KIHIODEPKPK.JJKNCOLEFOO?.Invoke(new CMDGNECGEKI
		{
			IDFMPOOJKII = KIHIODEPKPK.DMLAAAJAFLL,
			LPOHFLALDKF = JNOKFCGCIOG.IGAOKMACDAN.Defeat,
			KKKKIHAGAIE = CJPGFMNLEIC,
			ENCOLHJFDKJ = KIHIODEPKPK.ENCOLHJFDKJ,
			ICNKNJLOLML = KIHIODEPKPK.ICNKNJLOLML
		});
	}

	private void MCJHOMOPFNJ()
	{
		if (null == JEDANAKGPGL)
		{
			JEDANAKGPGL = BLDJJFDKDJN.GGIKAPJFCNL<DarkzoneTurntableSpinner>();
			JEDANAKGPGL.FBDPGDOINDK(0f);
			JEDANAKGPGL.SpinnerRotateSpeed = DGDNCLHGGBH.MPLEHMENABB;
		}
	}

	[CompilerGenerated]
	private void DPJJBIPNJLP(object BPHHALPPCME)
	{
		AJJKHADNGPC();
	}

	private void PCFANCANBJF()
	{
		KFEFONGIGHM?.OFCHJEBIIKP();
		MACDKLEKOCK?.OFCHJEBIIKP();
	}

	protected override void LKOLLIOIEBI()
	{
		if (HNLNOGBIPGE)
		{
			base.LKOLLIOIEBI();
			Update();
		}
	}

	private void AJJKHADNGPC()
	{
		PEPNNHLLHHC.SetBool("Bool", value: true);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (GDAFPBPJKPG.enabled)
		{
			PCFANCANBJF();
			POMJAFHMFNI?.OFCHJEBIIKP();
			POMJAFHMFNI = null;
			OBBAHOMKLNP();
			JNOKFCGCIOG.IGAOKMACDAN lPOHFLALDKF = JNOKFCGCIOG.IGAOKMACDAN.Defeat;
			if (OMLFDMBPECE)
			{
				lPOHFLALDKF = JNOKFCGCIOG.IGAOKMACDAN.Win;
			}
			KIHIODEPKPK.JJKNCOLEFOO?.Invoke(new CMDGNECGEKI
			{
				IDFMPOOJKII = KIHIODEPKPK.DMLAAAJAFLL,
				LPOHFLALDKF = lPOHFLALDKF,
				KKKKIHAGAIE = CJPGFMNLEIC,
				ENCOLHJFDKJ = KIHIODEPKPK.ENCOLHJFDKJ,
				ICNKNJLOLML = KIHIODEPKPK.ICNKNJLOLML
			});
		}
	}

	protected override void HEIOIBOCHLK()
	{
		if (Singleton<JNOKFCGCIOG>.Instance.ALLLEMFBHJF)
		{
			LoggerHelper.Error("暗区小游戏异常关闭，flag：" + DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle));
			OBBAHOMKLNP();
			KIHIODEPKPK.JJKNCOLEFOO?.Invoke(new CMDGNECGEKI
			{
				IDFMPOOJKII = KIHIODEPKPK.DMLAAAJAFLL,
				LPOHFLALDKF = JNOKFCGCIOG.IGAOKMACDAN.Break,
				KKKKIHAGAIE = 0f,
				ENCOLHJFDKJ = KIHIODEPKPK.ENCOLHJFDKJ,
				ICNKNJLOLML = KIHIODEPKPK.ICNKNJLOLML
			});
		}
		else
		{
			Start();
			HNLNOGBIPGE = true;
			GDAFPBPJKPG.enabled = true;
			base.HEIOIBOCHLK();
		}
	}

	private DarkzoneTurntableWedge JNAEAIGJMFB()
	{
		int num = Mathf.CeilToInt(JEDANAKGPGL.HJFMEKNFHOF() + 22.5f);
		if (num > 360)
		{
			num -= 360;
		}
		int num2 = (360 - num) / 45 + 1;
		if (num2 >= PBALPCBEHHG)
		{
			num2 %= PBALPCBEHHG;
		}
		GGMFGJHHEPG.TryGetValue(num2, out var value);
		return value;
	}

	private DarkzoneTurntableWedge MAGNEGPDBJE(int JFDBEBMJNEE)
	{
		GGMFGJHHEPG.TryGetValue(JFDBEBMJNEE, out var value);
		if (null != value)
		{
			return value;
		}
		value = AAMPKNCCHBG[JFDBEBMJNEE].GHHMGPGKEBD().GGIKAPJFCNL<DarkzoneTurntableWedge>();
		value.BOEMCIMHBLG();
		value.FBDPGDOINDK(JFDBEBMJNEE);
		GNHMOHCKCKA[JFDBEBMJNEE].gameObject.SetActive(value: false);
		return value;
	}

	protected override void FAGHHFMMNLH()
	{
		BOEMCIMHBLG();
	}

	public void GALOOILPCIG()
	{
		PCFANCANBJF();
		HNLNOGBIPGE = false;
		PDOCNHDPILG.OCAIIOGODFN(HOMJKCMHFCE.OEFJKLGKDEC(271079));
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EKIGMBOHLGJ, (object BPHHALPPCME) =>
		{
			OBBAHOMKLNP();
			KIHIODEPKPK.JJKNCOLEFOO?.Invoke(new CMDGNECGEKI
			{
				IDFMPOOJKII = KIHIODEPKPK.DMLAAAJAFLL,
				LPOHFLALDKF = JNOKFCGCIOG.IGAOKMACDAN.Win,
				KKKKIHAGAIE = CJPGFMNLEIC,
				ENCOLHJFDKJ = KIHIODEPKPK.ENCOLHJFDKJ,
				ICNKNJLOLML = KIHIODEPKPK.ICNKNJLOLML
			});
		});
		KNLOEPNJDIK.SetTrigger("Win");
	}

	private void GPEGJBHKPEE()
	{
		if (CLIJMMCEEHL >= OOEEIHKMBOK)
		{
			CLIJMMCEEHL = 0u;
			bool flag = UnityEngine.Random.Range(0, 100) < BGLJIHLMBKB;
			JEDANAKGPGL.Direction *= ((!flag) ? 1 : (-1));
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void GOAHMBMDENB()
	{
		PCFANCANBJF();
		GDAFPBPJKPG.enabled = false;
		HNLNOGBIPGE = false;
		AEAEMNGPIFA.text = "0.0S";
		PDOCNHDPILG.CLMNOHCAADB(HOMJKCMHFCE.OEFJKLGKDEC(271080));
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EKIGMBOHLGJ, (object BPHHALPPCME) =>
		{
			OBBAHOMKLNP();
			KIHIODEPKPK.JJKNCOLEFOO?.Invoke(new CMDGNECGEKI
			{
				IDFMPOOJKII = KIHIODEPKPK.DMLAAAJAFLL,
				LPOHFLALDKF = JNOKFCGCIOG.IGAOKMACDAN.Defeat,
				KKKKIHAGAIE = CJPGFMNLEIC,
				ENCOLHJFDKJ = KIHIODEPKPK.ENCOLHJFDKJ,
				ICNKNJLOLML = KIHIODEPKPK.ICNKNJLOLML
			});
		});
	}
}
