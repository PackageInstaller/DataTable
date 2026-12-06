using System;
using System.Collections.Generic;
using System.Diagnostics;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class COHFBBKFNFG : NNMDFGDHBIO
{
	private sealed class LHIPFFJCPHB
	{
		public Dictionary<string, object> HJHLAKMMHNK;

		public LHIPFFJCPHB()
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

	private sealed class LLPEIMNMKOL : IBOIEAAPEMO
	{
		private readonly Dictionary<string, string> CHKLBPEMAAL = new Dictionary<string, string>(StringComparer.Ordinal);

		public int GMBACJEEACH(string HCABKPDFIFA, out string MCKHOKCGENJ)
		{
			MCKHOKCGENJ = null;
			if (string.IsNullOrWhiteSpace(HCABKPDFIFA))
			{
				return -1;
			}
			HCABKPDFIFA = HCABKPDFIFA.Trim();
			if (CHKLBPEMAAL.TryGetValue(HCABKPDFIFA, out MCKHOKCGENJ))
			{
				return 0;
			}
			string text = FFHMEDHDOCG.HMIGGDPECIN(HCABKPDFIFA);
			if (string.IsNullOrWhiteSpace(text))
			{
				return -1;
			}
			try
			{
				TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
				if (textAsset == null || string.IsNullOrWhiteSpace(textAsset.text))
				{
					ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 加载 BT JSON 配置失败：btKey={0}, path={1}", HCABKPDFIFA, text);
					return -4;
				}
				MCKHOKCGENJ = textAsset.text;
				CHKLBPEMAAL.set_Item(HCABKPDFIFA, MCKHOKCGENJ);
				return 0;
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 加载 BT JSON 配置异常：btKey={0}, path={1}, ex={2}", HCABKPDFIFA, text, ex.Message);
				MCKHOKCGENJ = null;
				return -4;
			}
		}
	}

	private PHEEPCOGGGB JEFDKEIDCJE;

	private int ELJKNFMGAMN = int.MinValue;

	private readonly object LIJLNNNAKKI = new object();

	private IBOIEAAPEMO DMEKBAHIEHJ = new LLPEIMNMKOL();

	private HGMDAIPMIGB MKBILANLIFG = new HGMDAIPMIGB();

	private MJIEIJDPCHK JIHHBKLLPJC = new MJIEIJDPCHK();

	private readonly Dictionary<uint, LHIPFFJCPHB> CLOOICAGABN = new Dictionary<uint, LHIPFFJCPHB>();

	private FHMLOLGIBEK JNAEELGJKLN;

	private readonly Dictionary<(OAJMNCFBCPF, LBDMPAKIOIA), BehaviorSource> PIIHFPGHKAJ = new Dictionary<(OAJMNCFBCPF, LBDMPAKIOIA), BehaviorSource>();

	private readonly global::CBJBMMNFNCJ<BehaviorSource> MKAPNBHPLBB = new global::CBJBMMNFNCJ<BehaviorSource>(100, 1000);

	public override void BIAFEHHDHEF()
	{
		DILJNJOMLCC();
		NMKIGEANBHH();
	}

	private void AICIACOPIHN(uint IHCHOJFOAAJ, Dictionary<string, object> HABODKHJOLD)
	{
		if (CLOOICAGABN.ContainsKey(IHCHOJFOAAJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] NPC 参数覆盖映射检测到重复 Id：{0}", IHCHOJFOAAJ);
			return;
		}
		CLOOICAGABN.set_Item(IHCHOJFOAAJ, new LHIPFFJCPHB
		{
			HJHLAKMMHNK = HABODKHJOLD
		});
	}

	public BehaviorSource CICJFJPPDKB(OAJMNCFBCPF PAGNAPPDHCK, LBDMPAKIOIA EGMNGJHACHK)
	{
		if (!PIIHFPGHKAJ.TryGetValue((PAGNAPPDHCK, EGMNGJHACHK), out var value))
		{
			return BOLLOOPPHBP(PAGNAPPDHCK, EGMNGJHACHK);
		}
		return value;
	}

	public FHMLOLGIBEK NMKIGEANBHH()
	{
		return JNAEELGJKLN ?? (JNAEELGJKLN = new LEPPNLIMCHK());
	}

	private void NHLCMLPHFFH(OAJMNCFBCPF PAGNAPPDHCK, LBDMPAKIOIA EGMNGJHACHK)
	{
		PBBDCHLHEGL.DEAGFOOGAHP(FFHMEDHDOCG.ILMAFDCKEOG(PAGNAPPDHCK, EGMNGJHACHK));
	}

	private void OFCKOOBGJAL()
	{
		StcTableDataMap<LEDDKCLHJMF> stcTableDataMap = LKPKEOCIFAI.EMDOPKILFMK;
		if (stcTableDataMap == null)
		{
			return;
		}
		foreach (LEDDKCLHJMF item in stcTableDataMap.GetList())
		{
			if (item != null)
			{
				AICIACOPIHN(item.IHCHOJFOAAJ, new Dictionary<string, object>(StringComparer.Ordinal) { { "tmp", item.JDIPBLFEOGD } });
			}
		}
	}

	public override void HFDIIEGCJFF()
	{
		foreach (KeyValuePair<(OAJMNCFBCPF, LBDMPAKIOIA), BehaviorSource> item in PIIHFPGHKAJ)
		{
			NHLCMLPHFFH(item.Key.Item1, item.Key.Item2);
		}
		JEFDKEIDCJE = null;
		PIIHFPGHKAJ.Clear();
	}

	private void EDGHFOMFEAG()
	{
	}

	public int ECOMDHMCKPN(IServiceProvider MBEAKNLJDEM, uint ICCHCKKEGIJ, string FJONPLLNEDG, out GLCOBLDMFIF GLEDBAMEPNB)
	{
		IIOJCIEBJGG();
		GLEDBAMEPNB = null;
		if (!CLOOICAGABN.TryGetValue(ICCHCKKEGIJ, out var value) || value == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 加载 AiTaskStack 失败：未找到 btProfileType 对应参数覆盖，btProfileType={0}", ICCHCKKEGIJ);
			return -51;
		}
		if (string.IsNullOrWhiteSpace(FJONPLLNEDG))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 加载 AiTaskStack 失败：aiStackKey 为空, btProfileType={0}", ICCHCKKEGIJ);
			return -1;
		}
		string text = FFHMEDHDOCG.HMIGGDPECIN(FJONPLLNEDG);
		if (string.IsNullOrEmpty(text))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 加载 AiTaskStack 失败：路径构建失败, aiStackKey={0}, btProfileType={1}", FJONPLLNEDG, ICCHCKKEGIJ);
			return -1;
		}
		BKEDGDGJAAP.COCPCFDKMPI cOCPCFDKMPI = new BKEDGDGJAAP.COCPCFDKMPI
		{
			NEFHLLBFFFJ = OPKIFFAPCND.IMEHFOJFKKB,
			HJHLAKMMHNK = value.HJHLAKMMHNK,
			DNLNOIMJBCN = (MBEAKNLJDEM?.GetService(typeof(AMINIABJBLC)) as AMINIABJBLC)
		};
		BJDGLBJDJMD eGDBNFCGDDA = new BJDGLBJDJMD
		{
			NEFHLLBFFFJ = OPKIFFAPCND.IMEHFOJFKKB,
			HAJOBPNFCDA = cOCPCFDKMPI
		};
		int num = JAABFBAOOHH.FEAJPHDHFKC(text, AFGBLGGAIOE.IMEHFOJFKKB, MBEAKNLJDEM, JEFDKEIDCJE, DMEKBAHIEHJ, JIHHBKLLPJC, MKBILANLIFG, out GLEDBAMEPNB, eGDBNFCGDDA);
		if (num != 0 || GLEDBAMEPNB == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 加载 AiTaskStack 失败：{0}, btProfileType={1}, 错误码：{2}", text, ICCHCKKEGIJ, num);
			return num;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		string text2 = FJONPLLNEDG + "_Guard";
		int num2 = DMEKBAHIEHJ.GMBACJEEACH(text2, out var MCKHOKCGENJ);
		if (num2 != 0 || string.IsNullOrWhiteSpace(MCKHOKCGENJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] AiTaskStack 追加 LongTerm 任务失败：btKey={0}，配置结果码={1}", text2, num2);
			return num;
		}
		int num3 = BKEDGDGJAAP.PNJENMEMLGE(MBEAKNLJDEM, MCKHOKCGENJ, JEFDKEIDCJE, out var DJDJEPMCFMI, cOCPCFDKMPI);
		if (num3 != 0 || DJDJEPMCFMI == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] AiTaskStack 追加 LongTerm 任务失败：btKey={0}，加载结果码={1}", text2, num3);
			return num;
		}
		GLEDBAMEPNB.JIIAFPHALLO().DKFGGMGIDHM(new GKMMMLBGIHK(text2, DJDJEPMCFMI));
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		return num;
	}

	private void FMOPHIHDGJD()
	{
		try
		{
			KLLOIHAOKND(MKBILANLIFG);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] EventHandler Registry 初始化失败：{0}", ex.Message);
		}
	}

	public override void DMACILDKJIL()
	{
	}

	public Dictionary<string, object> LDLBBHAIFMJ(uint BDCCJCDKOHF)
	{
		IIOJCIEBJGG();
		if (CLOOICAGABN.TryGetValue(BDCCJCDKOHF, out var value) && value != null)
		{
			return value.HJHLAKMMHNK;
		}
		return null;
	}

	public int DILJNJOMLCC()
	{
		IIOJCIEBJGG();
		return ELJKNFMGAMN;
	}

	private BehaviorSource BOLLOOPPHBP(OAJMNCFBCPF PAGNAPPDHCK, LBDMPAKIOIA EGMNGJHACHK)
	{
		if (PAGNAPPDHCK == OAJMNCFBCPF.None)
		{
			return null;
		}
		BehaviorSourceAsset behaviorSourceAsset = PBBDCHLHEGL.EOOJPPCBNLE<BehaviorSourceAsset>("Assets/Config/Darkov/BehaviourTree/BehaviorTreeNew.bt");
		if (behaviorSourceAsset == null)
		{
			return null;
		}
		BehaviorSource behaviorSource = MKAPNBHPLBB.KIOMHMGBHLJ();
		behaviorSource.Init(behaviorSourceAsset.bytes);
		return behaviorSource;
	}

	private void IIOJCIEBJGG()
	{
		if (JEFDKEIDCJE != null)
		{
			return;
		}
		lock (LIJLNNNAKKI)
		{
			if (JEFDKEIDCJE == null)
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				PHEEPCOGGGB pHEEPCOGGGB = new PHEEPCOGGGB();
				pHEEPCOGGGB.NEFHLLBFFFJ = OPKIFFAPCND.IMEHFOJFKKB;
				int eLJKNFMGAMN = DNMGBBAIHBB(pHEEPCOGGGB);
				JEFDKEIDCJE = pHEEPCOGGGB;
				ELJKNFMGAMN = eLJKNFMGAMN;
				MPMAHJKDDGK();
				FMOPHIHDGJD();
				EDGHFOMFEAG();
				GGCBOEODLBK();
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI))
				{
					_ = stopwatch.ElapsedMilliseconds;
				}
			}
		}
	}

	private void DDGGNJCGEPH()
	{
		StcTableDataMap<PAAAIHONBMO> stcTableDataMap = LKPKEOCIFAI.AONIHHEKNFO;
		if (stcTableDataMap == null)
		{
			return;
		}
		foreach (PAAAIHONBMO item in stcTableDataMap.GetList())
		{
			if (item != null)
			{
				AICIACOPIHN(item.IHCHOJFOAAJ, new Dictionary<string, object>(StringComparer.Ordinal) { { "tmp", item.JDIPBLFEOGD } });
			}
		}
	}

	private void MPMAHJKDDGK()
	{
		DMEKBAHIEHJ = new LLPEIMNMKOL();
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
	}

	private void LPEDDFBJPNG()
	{
		StcTableDataMap<PHJLMNOALBH> stcTableDataMap = LKPKEOCIFAI.LMLFIOPMNBO;
		if (stcTableDataMap == null)
		{
			return;
		}
		foreach (PHJLMNOALBH item in stcTableDataMap.GetList())
		{
			if (item != null)
			{
				AICIACOPIHN(item.IHCHOJFOAAJ, new Dictionary<string, object>(StringComparer.Ordinal) { { "out_combat_grace_time_ms", item.EHAEEKKDCLO } });
			}
		}
	}

	public int KALPFGLLEJI(IServiceProvider MBEAKNLJDEM, string FBIHLBMACFJ, out CEJFFOIOEOF BHKPBMAIPNM)
	{
		IIOJCIEBJGG();
		AMINIABJBLC iMBDBDFDNLH = MBEAKNLJDEM?.GetService(typeof(AMINIABJBLC)) as AMINIABJBLC;
		int num = BKEDGDGJAAP.PJBJKMFNEIJ(MBEAKNLJDEM, FBIHLBMACFJ, JEFDKEIDCJE, out BHKPBMAIPNM, new BKEDGDGJAAP.COCPCFDKMPI
		{
			DNLNOIMJBCN = iMBDBDFDNLH
		});
		if (num != 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] 加载 AI 行为树失败：{0}, 错误码：{1}", FBIHLBMACFJ, num);
		}
		else
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
		return num;
	}

	private void GGCBOEODLBK()
	{
		CLOOICAGABN.Clear();
		LPEDDFBJPNG();
		OFCKOOBGJAL();
		PJJDCNBFOHF();
		KFAGENNPLAD();
		DDGGNJCGEPH();
		PJJJPMLFNDN();
		KNOMFEGOKPP();
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
	}

	private void PJJDCNBFOHF()
	{
		StcTableDataMap<PEEDABLPDHP> stcTableDataMap = LKPKEOCIFAI.KMODDJJCBJA;
		if (stcTableDataMap == null)
		{
			return;
		}
		foreach (PEEDABLPDHP item in stcTableDataMap.GetList())
		{
			if (item != null)
			{
				AICIACOPIHN(item.IHCHOJFOAAJ, new Dictionary<string, object>(StringComparer.Ordinal) { { "tmp", item.JDIPBLFEOGD } });
			}
		}
	}

	private int LBANNKBDCAH(Func<int> MDDDLKCKNHK)
	{
		try
		{
			return MDDDLKCKNHK();
		}
		catch
		{
			return -6;
		}
	}

	public void ACKHJALNABF(BehaviorTree PFAFLNKDOPJ, OAJMNCFBCPF PAPJDGEPNMB, LBDMPAKIOIA EGMNGJHACHK)
	{
		BehaviorSource mBehaviorSource = CICJFJPPDKB(PAPJDGEPNMB, EGMNGJHACHK);
		PFAFLNKDOPJ.mBehaviorSource = mBehaviorSource;
		PFAFLNKDOPJ.Clear();
		PFAFLNKDOPJ.ClearSharedVar();
		PFAFLNKDOPJ.DisableBehavior(TaskStatus.Inactive);
		PFAFLNKDOPJ.RestartBehavior();
	}

	private void PJJJPMLFNDN()
	{
		StcTableDataMap<BAMHONKFCEL> stcTableDataMap = LKPKEOCIFAI.BDJHBIPANKG;
		if (stcTableDataMap == null)
		{
			return;
		}
		foreach (BAMHONKFCEL item in stcTableDataMap.GetList())
		{
			if (item != null)
			{
				AICIACOPIHN(item.IHCHOJFOAAJ, new Dictionary<string, object>(StringComparer.Ordinal) { { "tmp", item.JDIPBLFEOGD } });
			}
		}
	}

	private void KLLOIHAOKND(HGMDAIPMIGB FAPBHCGKGLH)
	{
		IOMNADDEMOK.PCMKFAELKIL(FAPBHCGKGLH);
	}

	private int DNMGBBAIHBB(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return PPKGBGNGKPG.CCMIHKDCKPG(FAPBHCGKGLH);
	}

	private void KNOMFEGOKPP()
	{
		StcTableDataMap<DMGOMMOLLHL> stcTableDataMap = LKPKEOCIFAI.AFKMACPHADF;
		if (stcTableDataMap == null)
		{
			return;
		}
		foreach (DMGOMMOLLHL item in stcTableDataMap.GetList())
		{
			if (item != null)
			{
				AICIACOPIHN(item.IHCHOJFOAAJ, new Dictionary<string, object>(StringComparer.Ordinal) { { "tmp", item.JDIPBLFEOGD } });
			}
		}
	}

	public IBOIEAAPEMO DACCFKEKPEJ()
	{
		IIOJCIEBJGG();
		return DMEKBAHIEHJ;
	}

	public PHEEPCOGGGB OGMCKICGHEO()
	{
		IIOJCIEBJGG();
		return JEFDKEIDCJE;
	}

	private void KFAGENNPLAD()
	{
		StcTableDataMap<GNODKDINKBN> stcTableDataMap = LKPKEOCIFAI.CNLHPPEABID;
		if (stcTableDataMap == null)
		{
			return;
		}
		foreach (GNODKDINKBN item in stcTableDataMap.GetList())
		{
			if (item != null)
			{
				AICIACOPIHN(item.IHCHOJFOAAJ, new Dictionary<string, object>(StringComparer.Ordinal) { { "tmp", item.JDIPBLFEOGD } });
			}
		}
	}
}
