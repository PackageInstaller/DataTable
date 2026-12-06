using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UI.Panel.MiniGame.DarkzoneGameCircuit;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDHHCELDMPG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KHLPJMFMMFM
	{
		public JDHHCELDMPG _003C_003E4__this;

		public bool out1;

		internal void BFOLPCIPJBM(DarkzoneCircuitHexagon hex)
		{
			int num = 1;
			while ((num & 0x3F) != 0)
			{
				if ((hex.INIKDJNLHMI & num) != 0)
				{
					DarkzoneCircuitHexagon darkzoneCircuitHexagon = _003C_003E4__this.CFFBAPMDGIC(hex.MDLJCPCEJCM, hex.JNMGEKPDOCF, num);
					if (darkzoneCircuitHexagon == null)
					{
						out1 = false;
						break;
					}
					if ((darkzoneCircuitHexagon.INIKDJNLHMI & _003C_003E4__this.BNDIOALHPDK(num)) == 0)
					{
						out1 = false;
						break;
					}
				}
				num <<= 1;
			}
		}

		public KHLPJMFMMFM()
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

	[CompilerGenerated]
	private sealed class GPOCFHEAPNF
	{
		public bool changeConnBits;

		public GPOCFHEAPNF()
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

		internal void IDOJKGGPECA(DarkzoneCircuitHexagon hex)
		{
			hex.GGNNEMEMGOE(changeConnBits);
		}
	}

	private CCDAEFDOEMP KIHIODEPKPK;

	private CAHCJNLEOII BJFHEJJOLFE;

	private bool HNLNOGBIPGE;

	private System.Random GHDJDLDGADA;

	private System.Random JLFBFDBIFDN;

	private AJKNCHEJGEA POMJAFHMFNI;

	private float EKIGMBOHLGJ = 2.7f;

	private Text AEAEMNGPIFA;

	private Button GDAFPBPJKPG;

	private Animator PEPNNHLLHHC;

	private Animator KNLOEPNJDIK;

	private ScrollListChild[] PLBDNNBHEHL;

	private int ELFGOJGEBLJ = 4;

	public int[] PPCIGMFHBKD = new int[6] { 1, 2, 4, 8, 16, 32 };

	public Dictionary<int, int> DGBMJCMIKML = new Dictionary<int, int>
	{
		{ 1, 0 },
		{ 2, 1 },
		{ 4, 2 },
		{ 8, 3 },
		{ 16, 4 },
		{ 32, 5 }
	};

	public int IGNKEAIOOLM = 11;

	public int NGFNMAPFJBC = 10;

	private List<Tuple<int, int, int>> IKHAJAJOLLO = new List<Tuple<int, int, int>>
	{
		new Tuple<int, int, int>(1, 1, 3),
		new Tuple<int, int, int>(2, 2, 3),
		new Tuple<int, int, int>(3, 2, 2),
		new Tuple<int, int, int>(4, 1, 2),
		new Tuple<int, int, int>(5, 3, 2),
		new Tuple<int, int, int>(6, 2, 1),
		new Tuple<int, int, int>(7, 3, 1)
	};

	public float OKPDHJEAANI = 30f;

	private AJKNCHEJGEA KFEFONGIGHM;

	public float GFNDHJCMCCM = 5f;

	private AJKNCHEJGEA MACDKLEKOCK;

	private float CJPGFMNLEIC;

	public bool JEJMNIDAPKM = true;

	private List<DarkzoneCircuitHexagon> OANPFFHEEDF = new List<DarkzoneCircuitHexagon>();

	private DarkzoneCircuitHexagon[][] JCMPGFFGENB;

	private bool OENNHHMNBJE;

	[CompilerGenerated]
	private void PJJDOJDPPIE(DarkzoneCircuitHexagon BAALFJFKOCA)
	{
		BAALFJFKOCA.FPNPPHIPMGF(BAALFJFKOCA.INIKDJNLHMI != 0);
		PCIPAMNGDDM();
	}

	public void GGNNEMEMGOE(bool PPPEJEMJBOC)
	{
		GPOCFHEAPNF CS_0024_003C_003E8__locals2 = new GPOCFHEAPNF();
		CS_0024_003C_003E8__locals2.changeConnBits = PPPEJEMJBOC;
		GJMGAFFMNAH((DarkzoneCircuitHexagon hex) =>
		{
			hex.GGNNEMEMGOE(CS_0024_003C_003E8__locals2.changeConnBits);
		});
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
		GJMGAFFMNAH((DarkzoneCircuitHexagon hex) =>
		{
			hex.PMIBPHFKOAG(NMBFAHLNFFF: false);
			hex.COLFBFCIBGD();
		});
	}

	protected override void FAGHHFMMNLH()
	{
		BOEMCIMHBLG();
	}

	public DarkzoneCircuitHexagon CFFBAPMDGIC(int MDLJCPCEJCM, int JNMGEKPDOCF, int ODEGPCFMFJO = 0)
	{
		switch (ODEGPCFMFJO)
		{
		case 1:
			MDLJCPCEJCM++;
			break;
		case 2:
			JNMGEKPDOCF++;
			break;
		case 4:
			MDLJCPCEJCM--;
			JNMGEKPDOCF++;
			break;
		case 8:
			MDLJCPCEJCM--;
			break;
		case 16:
			JNMGEKPDOCF--;
			break;
		case 32:
			MDLJCPCEJCM++;
			JNMGEKPDOCF--;
			break;
		default:
			return null;
		case 0:
			break;
		}
		if (MDLJCPCEJCM < 0 || MDLJCPCEJCM >= ELFGOJGEBLJ || JNMGEKPDOCF < 0 || JNMGEKPDOCF >= ELFGOJGEBLJ)
		{
			return null;
		}
		return JCMPGFFGENB[MDLJCPCEJCM][JNMGEKPDOCF];
	}

	protected override void LKOLLIOIEBI()
	{
		if (HNLNOGBIPGE)
		{
			base.LKOLLIOIEBI();
			Update();
		}
	}

	private bool NBBLAMABOFD()
	{
		KHLPJMFMMFM CS_0024_003C_003E8__locals7 = new KHLPJMFMMFM();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.out1 = true;
		GJMGAFFMNAH((DarkzoneCircuitHexagon hex) =>
		{
			int num = 1;
			while ((num & 0x3F) != 0)
			{
				if ((hex.INIKDJNLHMI & num) != 0)
				{
					DarkzoneCircuitHexagon darkzoneCircuitHexagon = CS_0024_003C_003E8__locals7._003C_003E4__this.CFFBAPMDGIC(hex.MDLJCPCEJCM, hex.JNMGEKPDOCF, num);
					if (darkzoneCircuitHexagon == null)
					{
						CS_0024_003C_003E8__locals7.out1 = false;
						break;
					}
					if ((darkzoneCircuitHexagon.INIKDJNLHMI & CS_0024_003C_003E8__locals7._003C_003E4__this.BNDIOALHPDK(num)) == 0)
					{
						CS_0024_003C_003E8__locals7.out1 = false;
						break;
					}
				}
				num <<= 1;
			}
		});
		return CS_0024_003C_003E8__locals7.out1;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KFEFONGIGHM?.OFCHJEBIIKP();
		MACDKLEKOCK?.OFCHJEBIIKP();
		GCHHHBBFCMN();
	}

	[CompilerGenerated]
	private void GKCLMLKADLH(DarkzoneCircuitHexagon BAALFJFKOCA)
	{
		if (BAALFJFKOCA.INIKDJNLHMI == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 1;
		while ((num2 & 0x3F) != 0)
		{
			bool dEFDKNHGHEM = false;
			if ((BAALFJFKOCA.INIKDJNLHMI & num2) != 0)
			{
				DarkzoneCircuitHexagon darkzoneCircuitHexagon = CFFBAPMDGIC(BAALFJFKOCA.MDLJCPCEJCM, BAALFJFKOCA.JNMGEKPDOCF, num2);
				if (darkzoneCircuitHexagon != null && (darkzoneCircuitHexagon.INIKDJNLHMI & BNDIOALHPDK(num2)) != 0)
				{
					dEFDKNHGHEM = true;
				}
			}
			int jFDBEBMJNEE = BAALFJFKOCA.KKJPBFGMCPM(num2);
			BAALFJFKOCA.DNODLOGKAIC(dEFDKNHGHEM, jFDBEBMJNEE);
			num++;
			num2 <<= 1;
		}
	}

	[CompilerGenerated]
	private void JCMPMOCGDHP(object BPHHALPPCME)
	{
		AJJKHADNGPC();
	}

	private void Start()
	{
		JCMPGFFGENB = GJGPDDAFGEK.GMAMFJLPGLD<DarkzoneCircuitHexagon>(ELFGOJGEBLJ, ELFGOJGEBLJ);
		FOEKFNKHEEN();
	}

	[CompilerGenerated]
	private void JONJNAFFBBD(object BPHHALPPCME)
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

	private void BOEMCIMHBLG()
	{
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = component.GMBACJEEACH<Text>("mText_Time");
		GDAFPBPJKPG = component.GMBACJEEACH<GFButton>("mBtn_Close");
		PEPNNHLLHHC = component.GMBACJEEACH<Animator>("mAnimator_GrpTime");
		KNLOEPNJDIK = component.GMBACJEEACH<Animator>("mAnimator_Root");
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		PLBDNNBHEHL = new ScrollListChild[7];
		for (int i = 0; i < PLBDNNBHEHL.Length; i++)
		{
			ScrollListChild scrollListChild = component.GMBACJEEACH<ScrollListChild>($"mScrollListChild_GrpCircuit{i + 1}");
			PLBDNNBHEHL[i] = scrollListChild;
		}
	}

	public void NBIEBAPJDIG(DarkzoneCircuitHexagon LGNADLHOIPJ)
	{
		if (HNLNOGBIPGE)
		{
			if (LGNADLHOIPJ != null)
			{
				LGNADLHOIPJ.GNKIDKIGJPO();
				LGNADLHOIPJ.GGNNEMEMGOE(PPPEJEMJBOC: false, 0.2f);
			}
		}
	}

	public void NMINIOEOJPP()
	{
		FOEKFNKHEEN();
	}

	private new void Update()
	{
		if (NBBLAMABOFD() || DebugCenter.Instance.DZCarMiniGameWin)
		{
			if (DebugCenter.Instance.DZCarMiniGameWin)
			{
				DebugCenter.Instance.DZCarMiniGameWin = false;
			}
			GDAFPBPJKPG.enabled = false;
			OENNHHMNBJE = true;
			GALOOILPCIG();
		}
		else
		{
			CJHPBNGFMCH();
		}
	}

	private void AJJKHADNGPC()
	{
		PEPNNHLLHHC.SetBool("Bool", value: true);
	}

	private int IHGJADMJEFC(int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		return (int)(GHDJDLDGADA.NextDouble() * (double)(HIDMHKCBMGC - AHODKMPDNEP)) + AHODKMPDNEP;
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
		GJMGAFFMNAH((DarkzoneCircuitHexagon hex) =>
		{
			hex.PMIBPHFKOAG(NMBFAHLNFFF: false);
		});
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
			if (OENNHHMNBJE)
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

	public void GJMGAFFMNAH(Action<DarkzoneCircuitHexagon> GLOMABFJPLO)
	{
		for (int i = 0; i < OANPFFHEEDF.Count; i++)
		{
			GLOMABFJPLO(OANPFFHEEDF.get_Item(i));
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
				KKKKIHAGAIE = CJPGFMNLEIC,
				ENCOLHJFDKJ = KIHIODEPKPK.ENCOLHJFDKJ,
				ICNKNJLOLML = KIHIODEPKPK.ICNKNJLOLML
			});
		}
		else
		{
			base.HEIOIBOCHLK();
			Start();
			HNLNOGBIPGE = true;
			GDAFPBPJKPG.enabled = true;
		}
	}

	public JDHHCELDMPG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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
		BJFHEJJOLFE = LKPKEOCIFAI.DKFIJLKNHPO.GetDataById(num);
		IGNKEAIOOLM = (int)Mathf.Clamp(BJFHEJJOLFE.GGFDJIOBLGG, 4f, 11f);
		NGFNMAPFJBC = (int)Mathf.Clamp(BJFHEJJOLFE.HAGJPPHPKDO, 2f, 10f);
		if (NGFNMAPFJBC > IGNKEAIOOLM)
		{
			NGFNMAPFJBC = IGNKEAIOOLM;
		}
		OKPDHJEAANI = (float)BJFHEJJOLFE.EIDLLAIHCCC + KIHIODEPKPK.HEIHNKPOBIP;
		GFNDHJCMCCM = BJFHEJJOLFE.NBCMIIHIEAJ;
		GHDJDLDGADA = new System.Random();
		JLFBFDBIFDN = new System.Random();
	}

	public void PCIPAMNGDDM()
	{
		GJMGAFFMNAH((DarkzoneCircuitHexagon BAALFJFKOCA) =>
		{
			if (BAALFJFKOCA.INIKDJNLHMI != 0)
			{
				int num = 0;
				int num2 = 1;
				while ((num2 & 0x3F) != 0)
				{
					bool dEFDKNHGHEM = false;
					if ((BAALFJFKOCA.INIKDJNLHMI & num2) != 0)
					{
						DarkzoneCircuitHexagon darkzoneCircuitHexagon = CFFBAPMDGIC(BAALFJFKOCA.MDLJCPCEJCM, BAALFJFKOCA.JNMGEKPDOCF, num2);
						if (darkzoneCircuitHexagon != null && (darkzoneCircuitHexagon.INIKDJNLHMI & BNDIOALHPDK(num2)) != 0)
						{
							dEFDKNHGHEM = true;
						}
					}
					int jFDBEBMJNEE = BAALFJFKOCA.KKJPBFGMCPM(num2);
					BAALFJFKOCA.DNODLOGKAIC(dEFDKNHGHEM, jFDBEBMJNEE);
					num++;
					num2 <<= 1;
				}
			}
		});
	}

	public void JJEONGOAGFO(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		MDLJCPCEJCM += 2;
		JNMGEKPDOCF += 2;
		DarkzoneCircuitHexagon darkzoneCircuitHexagon = OBGHCANCLNA(MDLJCPCEJCM, JNMGEKPDOCF, 0);
		for (int num = 1; num < 64; num <<= 1)
		{
			DarkzoneCircuitHexagon darkzoneCircuitHexagon2 = CFFBAPMDGIC(MDLJCPCEJCM, JNMGEKPDOCF, num);
			if (darkzoneCircuitHexagon2 != null)
			{
				darkzoneCircuitHexagon.IGLJGLDECGI(darkzoneCircuitHexagon.INIKDJNLHMI | num);
				darkzoneCircuitHexagon2.IGLJGLDECGI(darkzoneCircuitHexagon2.INIKDJNLHMI | BNDIOALHPDK(num));
			}
		}
	}

	public void GCHHHBBFCMN()
	{
		JCMPGFFGENB = GJGPDDAFGEK.GMAMFJLPGLD<DarkzoneCircuitHexagon>(ELFGOJGEBLJ, ELFGOJGEBLJ);
		for (int i = 0; i < OANPFFHEEDF.Count; i++)
		{
			OANPFFHEEDF.get_Item(i).GCOIBHGFMOC();
		}
		OANPFFHEEDF.Clear();
	}

	private new void OBBAHOMKLNP()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneGameCircuitDialog);
	}

	[CompilerGenerated]
	private void NIONLOABHNK(object BPHHALPPCME)
	{
		GOAHMBMDENB();
	}

	private void PCFANCANBJF()
	{
		KFEFONGIGHM?.OFCHJEBIIKP();
		MACDKLEKOCK?.OFCHJEBIIKP();
	}

	private DarkzoneCircuitHexagon OBGHCANCLNA(int MDLJCPCEJCM, int JNMGEKPDOCF, int ODEGPCFMFJO)
	{
		if (JCMPGFFGENB[MDLJCPCEJCM][JNMGEKPDOCF] != null)
		{
			return JCMPGFFGENB[MDLJCPCEJCM][JNMGEKPDOCF];
		}
		int num = -1;
		foreach (Tuple<int, int, int> item in IKHAJAJOLLO)
		{
			if (item.Item2 == MDLJCPCEJCM && item.Item3 == JNMGEKPDOCF)
			{
				num = item.Item1;
				break;
			}
		}
		if (num == -1)
		{
			Debug.LogError("mylog:六边形id映射错了");
			return null;
		}
		DarkzoneCircuitHexagon darkzoneCircuitHexagon = PLBDNNBHEHL[num - 1].GGIKAPJFCNL<DarkzoneCircuitHexagon>();
		darkzoneCircuitHexagon.LDCPNAICDDJ(MDLJCPCEJCM, JNMGEKPDOCF, ODEGPCFMFJO, this);
		JCMPGFFGENB[MDLJCPCEJCM][JNMGEKPDOCF] = darkzoneCircuitHexagon;
		OANPFFHEEDF.Add(darkzoneCircuitHexagon);
		return darkzoneCircuitHexagon;
	}

	public int BNDIOALHPDK(int ODEGPCFMFJO)
	{
		return (ODEGPCFMFJO >> 3) + ((ODEGPCFMFJO & 7) << 3);
	}

	[CompilerGenerated]
	private void POBJNAMHKMM(DarkzoneCircuitHexagon BAALFJFKOCA)
	{
		int num = IHGJADMJEFC(1, 6);
		for (int i = 0; i < num; i++)
		{
			if (BAALFJFKOCA.INIKDJNLHMI != 0)
			{
				BAALFJFKOCA.GNKIDKIGJPO();
			}
		}
		BAALFJFKOCA.GGNNEMEMGOE();
	}

	private void CJHPBNGFMCH()
	{
		CJPGFMNLEIC += Time.deltaTime;
		float num = Mathf.Clamp(OKPDHJEAANI - CJPGFMNLEIC, 0.1f, OKPDHJEAANI);
		AEAEMNGPIFA.text = num.ToString("F1") + "S";
	}

	private void KHGMCOKBBNE(ref int[] GNCIPBELLEF)
	{
		for (int num = GNCIPBELLEF.Length - 1; num > 0; num--)
		{
			int num2 = IHGJADMJEFC(0, num + 1);
			ref int reference = ref GNCIPBELLEF[num];
			ref int reference2 = ref GNCIPBELLEF[num2];
			int num3 = GNCIPBELLEF[num2];
			int num4 = GNCIPBELLEF[num];
			reference = num3;
			reference2 = num4;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		GJMGAFFMNAH((DarkzoneCircuitHexagon BAALFJFKOCA) =>
		{
			BAALFJFKOCA.FPNPPHIPMGF(BAALFJFKOCA.INIKDJNLHMI != 0);
			PCIPAMNGDDM();
		});
	}

	[CompilerGenerated]
	private void BCOLMENNEMM(object BPHHALPPCME)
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

	private void FOEKFNKHEEN()
	{
		KFEFONGIGHM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(OKPDHJEAANI, (object BPHHALPPCME) =>
		{
			GOAHMBMDENB();
		});
		MACDKLEKOCK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(OKPDHJEAANI - GFNDHJCMCCM, (object BPHHALPPCME) =>
		{
			AJJKHADNGPC();
		});
		GCHHHBBFCMN();
		foreach (Tuple<int, int, int> item in IKHAJAJOLLO)
		{
			OBGHCANCLNA(item.Item2, item.Item3, 0);
		}
		for (int num = 0; num < 6; num++)
		{
			Tuple<int, int, int> tuple = IKHAJAJOLLO.get_Item(num);
			JJEONGOAGFO(tuple.Item2 - 2, tuple.Item3 - 2);
		}
		int[] GNCIPBELLEF = new int[6] { 1, 2, 4, 8, 16, 32 };
		int num2 = IHGJADMJEFC(NGFNMAPFJBC, IGNKEAIOOLM + 1);
		while (num2 > 0)
		{
			DarkzoneCircuitHexagon darkzoneCircuitHexagon = NHACJHEIPAF();
			if (darkzoneCircuitHexagon.INIKDJNLHMI == 0)
			{
				continue;
			}
			int num3 = IHGJADMJEFC(1, 1 + ((num2 > 6) ? 6 : num2));
			KHGMCOKBBNE(ref GNCIPBELLEF);
			for (int num4 = 0; num4 < 6; num4++)
			{
				if ((darkzoneCircuitHexagon.INIKDJNLHMI & GNCIPBELLEF[num4]) == 0)
				{
					continue;
				}
				int num5 = GNCIPBELLEF[num4];
				darkzoneCircuitHexagon.IGLJGLDECGI(darkzoneCircuitHexagon.INIKDJNLHMI & ~num5);
				DarkzoneCircuitHexagon darkzoneCircuitHexagon2 = CFFBAPMDGIC(darkzoneCircuitHexagon.MDLJCPCEJCM, darkzoneCircuitHexagon.JNMGEKPDOCF, num5);
				if (darkzoneCircuitHexagon2 != null)
				{
					num5 = BNDIOALHPDK(num5);
					if ((darkzoneCircuitHexagon2.INIKDJNLHMI & num5) != 0)
					{
						darkzoneCircuitHexagon2.IGLJGLDECGI(darkzoneCircuitHexagon2.INIKDJNLHMI & ~num5);
					}
				}
				num2--;
				if (--num3 < 1)
				{
					break;
				}
			}
		}
		GGNNEMEMGOE(PPPEJEMJBOC: true);
		if (!JEJMNIDAPKM)
		{
			return;
		}
		GJMGAFFMNAH((DarkzoneCircuitHexagon BAALFJFKOCA) =>
		{
			int num6 = IHGJADMJEFC(1, 6);
			for (int i = 0; i < num6; i++)
			{
				if (BAALFJFKOCA.INIKDJNLHMI != 0)
				{
					BAALFJFKOCA.GNKIDKIGJPO();
				}
			}
			BAALFJFKOCA.GGNNEMEMGOE();
		});
	}

	public DarkzoneCircuitHexagon NHACJHEIPAF()
	{
		return OANPFFHEEDF.get_Item(JLFBFDBIFDN.Next(0, OANPFFHEEDF.Count));
	}
}
