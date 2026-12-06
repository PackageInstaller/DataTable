using System.Collections.Generic;
using GF.DarKov.ECS;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovBehaviorArbiter : DarKovMonoDebugBase<DebugDarKovBehaviorArbiter>
{
	private enum FGCMJLOAJAK : byte
	{
		Idle,
		Setup,
		Act,
		Assert,
		Resume,
		Cleanup
	}

	private sealed class DJJBAJGMCPI
	{
		public string MOLMKCBPIAH;

		public MLOPDAPGEGH DBBHDPDBONL;

		public MLOPDAPGEGH NABDKHEKFPI;

		public NHMIALIMBEH AHJLHJGPKFO;

		public byte JGOECKFMOCM;

		public DJJBAJGMCPI()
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

	private sealed class PJBOJJKDGPM
	{
		public string MOLMKCBPIAH;

		public string BFNMHCFDELN = "待跑";

		public string BJLHMOBMAMJ = "";
	}

	private const string LKJNMDNJIOF = "状态迁移诊断";

	private const string OOAMHHCMMLA = "状态迁移诊断/在场集";

	private const string ONIDPKKKHKN = "状态迁移诊断/输入准入(按键为什么没反应)";

	private const string PCPBNMCKHIA = "状态迁移诊断/起手裁决(动作为什么没起来)";

	private const string HMMEAACGACC = "状态迁移诊断/单点功能(X键·切人·续接)";

	private const string PKMCKDJDEJP = "状态迁移诊断/最近流水";

	private const float APKAHPKIGBE = 300f;

	private readonly List<string> GLHOMOHOHIB = new List<string>(64);

	public uint targetInstanceId;

	public List<MLOPDAPGEGH> simulate = new List<MLOPDAPGEGH>();

	private const string IJAJCJGHKHI = "状态迁移诊断/用例(自动播放:状态A→注入→断言B)";

	private const int FCLKOFLDMCA = 90;

	private const int EHOGGEJPJCE = 45;

	private const int KPKMMGPJNGL = 120;

	private const int LPELDPJPDMC = 150;

	private readonly List<DJJBAJGMCPI> AEKJILJNKMI = new List<DJJBAJGMCPI>();

	private readonly List<PJBOJJKDGPM> DEDCBHFBOGK = new List<PJBOJJKDGPM>();

	private int IDGJGPKGPAD = -1;

	private FGCMJLOAJAK GGNONENIOLC;

	private int CNKJFGOKNMC;

	private bool KEIPMJLMIHP;

	private bool BCOADHKOIDA;

	private bool JHGAMCHMPCD;

	private MLOPDAPGEGH LJAFMFAEMDK;

	private bool MFINGOIONAJ;

	private NOIBENINIII KKGEHCPMFDC
	{
		get
		{
			if (targetInstanceId != 0)
			{
				if (!HEODGCFIIHL.JLJOLABANJN(targetInstanceId, out var DKCCIKDMMLJ))
				{
					return null;
				}
				return DKCCIKDMMLJ;
			}
			return PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		}
	}

	private AIIIDGEAPCF NEBOGDFMGPF
	{
		get
		{
			NOIBENINIII nOIBENINIII = KKGEHCPMFDC;
			if (nOIBENINIII != null && nOIBENINIII.HPMHAMDGPII != null)
			{
				return nOIBENINIII.HPMHAMDGPII.EKECCBHMBDD;
			}
			return null;
		}
	}

	private string MPENFOAMDEL
	{
		get
		{
			NOIBENINIII nOIBENINIII = KKGEHCPMFDC;
			if (nOIBENINIII == null)
			{
				return "取不到目标实体";
			}
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			if (aIIIDGEAPCF == null)
			{
				return "未装配 —— 该实体没有裁决层，全部输入直通（怪物/NPC 属正常）";
			}
			if (!aIIIDGEAPCF.LILPLCJDLOI)
			{
				return "未装配 —— 行为状态表为空或缺失，整层直通";
			}
			DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
			int num = ((!(runtime == null)) ? runtime.States.Count : 0);
			return "已装配 —— 实体 id=" + nOIBENINIII.DECAHODEMEC + "，表 " + num + " 行";
		}
	}

	private List<string> HCFFMDCGENJ
	{
		get
		{
			List<string> list = new List<string>();
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			if (aIIIDGEAPCF == null || !aIIIDGEAPCF.LILPLCJDLOI)
			{
				return list;
			}
			uint num = aIIIDGEAPCF.BINEPHJJIBM;
			for (int i = 1; i < 22; i++)
			{
				if (((num >> i) & 1) != 0)
				{
					list.Add(KKLCDLIJPOO.HEAKDELLBPK((MLOPDAPGEGH)i));
				}
			}
			if (list.Count == 0)
			{
				list.Add("(空 —— 没有任何行为在场)");
			}
			return list;
		}
	}

	private List<string> EJACKBIPPKN
	{
		get
		{
			List<string> list = new List<string>();
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			if (aIIIDGEAPCF == null || !aIIIDGEAPCF.LILPLCJDLOI)
			{
				return list;
			}
			for (int i = 1; i < 22; i++)
			{
				MLOPDAPGEGH kAAFGNGLFGL = (MLOPDAPGEGH)i;
				LFOEDDOIEMJ lFOEDDOIEMJ = aIIIDGEAPCF.DAKHGPKNHDI(kAAFGNGLFGL);
				if (lFOEDDOIEMJ != null && lFOEDDOIEMJ.OCFHEPBPONL())
				{
					list.Add(KKLCDLIJPOO.HEAKDELLBPK(kAAFGNGLFGL) + "  参数=" + lFOEDDOIEMJ.MOCBMBGABEK);
				}
			}
			return list;
		}
	}

	private uint KHGNHOPLAPF
	{
		get
		{
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			if (simulate == null || simulate.Count == 0)
			{
				return aIIIDGEAPCF?.BINEPHJJIBM ?? 0;
			}
			uint num = 0u;
			for (int i = 0; i < simulate.Count; i++)
			{
				if (KKLCDLIJPOO.AFFJPPPMDLD(simulate.get_Item(i)))
				{
					num |= (uint)(1 << (int)simulate.get_Item(i));
				}
			}
			return num;
		}
	}

	private string KOJAJMNDAMJ
	{
		get
		{
			if (simulate == null || simulate.Count <= 0)
			{
				return "实际在场集";
			}
			return "模拟在场集(" + simulate.Count + " 项) —— 不影响运行，纯查询";
		}
	}

	private List<string> GFLKCHNGHAF
	{
		get
		{
			List<string> list = new List<string>();
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			if (aIIIDGEAPCF == null || !aIIIDGEAPCF.LILPLCJDLOI)
			{
				return list;
			}
			uint bCDLGENOHEG = KHGNHOPLAPF;
			for (int i = 1; i < 11; i++)
			{
				NHMIALIMBEH nJLELAOLJLP = (NHMIALIMBEH)i;
				string text = JMMBFCGNAKA.HEAKDELLBPK(nJLELAOLJLP);
				list.Add(aIIIDGEAPCF.ECKGNKLKFPL(bCDLGENOHEG, nJLELAOLJLP, out var BEBJAKLBNOM) ? ("通过    " + text) : ("被拦    " + text + "   拦者=" + KKLCDLIJPOO.HEAKDELLBPK(BEBJAKLBNOM)));
			}
			return list;
		}
	}

	private List<string> EBODCPFGMAD
	{
		get
		{
			List<string> list = new List<string>();
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			if (aIIIDGEAPCF == null || !aIIIDGEAPCF.LILPLCJDLOI)
			{
				return list;
			}
			uint bCDLGENOHEG = KHGNHOPLAPF;
			for (int i = 1; i < 22; i++)
			{
				MLOPDAPGEGH mLOPDAPGEGH = (MLOPDAPGEGH)i;
				list.Add(aIIIDGEAPCF.JIHNEEDEIEC(bCDLGENOHEG, mLOPDAPGEGH, out var BEBJAKLBNOM) ? ("可起手  " + KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH)) : ("被挡    " + KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH) + "   拦者=" + KKLCDLIJPOO.HEAKDELLBPK(BEBJAKLBNOM)));
			}
			return list;
		}
	}

	private List<string> JPHKMNIOLOK
	{
		get
		{
			List<string> list = new List<string>();
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
			if (aIIIDGEAPCF == null || !aIIIDGEAPCF.LILPLCJDLOI || runtime == null)
			{
				return list;
			}
			GBCIMOIDKBA.DNMCPHKFIAH = true;
			list.Add(aIIIDGEAPCF.HKLFMHMOHPG(out var BEBJAKLBNOM) ? "可切人" : ("不可切人   拦者=" + KKLCDLIJPOO.HEAKDELLBPK(BEBJAKLBNOM)));
			GBCIMOIDKBA.DNMCPHKFIAH = false;
			uint num = aIIIDGEAPCF.BINEPHJJIBM;
			for (int i = 1; i < 22; i++)
			{
				if (((num >> i) & 1) != 0)
				{
					MLOPDAPGEGH mLOPDAPGEGH = (MLOPDAPGEGH)i;
					list.Add(KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH) + "  X键断=" + (runtime.AIOCONJCHIP(mLOPDAPGEGH) ? "是" : "否") + "  切人断=" + (runtime.CJNMNOBOAEM(mLOPDAPGEGH) ? "是" : "否") + "  打断续=" + (runtime.EDANDEHOMEB(mLOPDAPGEGH) ? "是" : "否"));
				}
			}
			return list;
		}
	}

	private List<string> FHMPCJKIHJI
	{
		get
		{
			List<string> list = new List<string>();
			AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
			if (aIIIDGEAPCF == null || !aIIIDGEAPCF.LILPLCJDLOI)
			{
				return list;
			}
			for (int i = 1; i < 22; i++)
			{
				MLOPDAPGEGH kAAFGNGLFGL = (MLOPDAPGEGH)i;
				MLOPDAPGEGH mLOPDAPGEGH = aIIIDGEAPCF.BHECJICPFII(kAAFGNGLFGL);
				if (mLOPDAPGEGH != MLOPDAPGEGH.None)
				{
					list.Add(KKLCDLIJPOO.HEAKDELLBPK(kAAFGNGLFGL) + "  等 " + KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH) + " 退场");
				}
			}
			return list;
		}
	}

	private List<string> PNHKPNAADGN
	{
		get
		{
			GBCIMOIDKBA.ONKMIDJEIFG(GLHOMOHOHIB, 64);
			return GLHOMOHOHIB;
		}
	}

	private string BFEJDNECHNA
	{
		get
		{
			if (!KEIPMJLMIHP)
			{
				return "空闲(用例 " + AEKJILJNKMI.Count + " 条)";
			}
			string text = ((IDGJGPKGPAD >= 0 && IDGJGPKGPAD < AEKJILJNKMI.Count) ? AEKJILJNKMI.get_Item(IDGJGPKGPAD).MOLMKCBPIAH : "-");
			return string.Concat("跑第 ", IDGJGPKGPAD + 1, "/", AEKJILJNKMI.Count, " 条 [", GGNONENIOLC, " F", CNKJFGOKNMC, "] ", text);
		}
	}

	private List<string> MHMEGGALNCL
	{
		get
		{
			List<string> list = new List<string>(DEDCBHFBOGK.Count);
			for (int i = 0; i < DEDCBHFBOGK.Count; i++)
			{
				PJBOJJKDGPM pJBOJJKDGPM = DEDCBHFBOGK.get_Item(i);
				list.Add(pJBOJJKDGPM.BFNMHCFDELN + "  " + pJBOJJKDGPM.MOLMKCBPIAH + (string.IsNullOrEmpty(pJBOJJKDGPM.BJLHMOBMAMJ) ? "" : ("  | " + pJBOJJKDGPM.BJLHMOBMAMJ)));
			}
			return list;
		}
	}

	private NOIBENINIII HHIKCNDAADP => PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;

	private void HLGJIOPHCPJ(NOIBENINIII ILCDDLDDHCM)
	{
		if (CNKJFGOKNMC == 1)
		{
			HNIOKBKFBDN();
		}
		uint num = ILCDDLDDHCM.HPMHAMDGPII.EKECCBHMBDD.BINEPHJJIBM & 0xFFFFFFF3u;
		if (num == 0 || CNKJFGOKNMC >= 120)
		{
			if (num != 0)
			{
				Debug.LogWarning("[状态迁移] 清场超时,残留在场集=" + num.ToString("X"));
			}
			HKHFDIBNLKH();
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "状态迁移诊断";
	}

	private void LIKKOLIBJJJ(string DCNCKLOKFJM, string GLGNFCLLIKL)
	{
		DEDCBHFBOGK.get_Item(IDGJGPKGPAD).BFNMHCFDELN = DCNCKLOKFJM;
		DEDCBHFBOGK.get_Item(IDGJGPKGPAD).BJLHMOBMAMJ = GLGNFCLLIKL;
		GGNONENIOLC = FGCMJLOAJAK.Cleanup;
		CNKJFGOKNMC = 0;
	}

	private void PIDNHPLNGCE(NOIBENINIII ILCDDLDDHCM, DJJBAJGMCPI EPCMFJADIGC)
	{
		AIIIDGEAPCF eLMGNNBNEHD = ILCDDLDDHCM.HPMHAMDGPII.EKECCBHMBDD;
		if (EPCMFJADIGC.DBBHDPDBONL == MLOPDAPGEGH.None || NCIIKDOGKKE(eLMGNNBNEHD, EPCMFJADIGC.DBBHDPDBONL))
		{
			HIBBIHMBIPP(ILCDDLDDHCM, EPCMFJADIGC);
			return;
		}
		if (EPCMFJADIGC.DBBHDPDBONL == MLOPDAPGEGH.Run && CNKJFGOKNMC % 10 == 0)
		{
			LLIMCHONDJM(ILCDDLDDHCM, new MKKCPIMKFAE(LAPECPONGPF: true));
		}
		if (CNKJFGOKNMC >= 90)
		{
			LIKKOLIBJJJ("跳过", "预置未成立:" + CILFKBNHIKD(EPCMFJADIGC.DBBHDPDBONL) + " 未在场(缺弹药/技能等业务前置)");
		}
	}

	private void IGJONLMPNAJ(NOIBENINIII ILCDDLDDHCM, DJJBAJGMCPI EPCMFJADIGC)
	{
		bool num = EPCMFJADIGC.DBBHDPDBONL == MLOPDAPGEGH.Move || EPCMFJADIGC.DBBHDPDBONL == MLOPDAPGEGH.Run || (EPCMFJADIGC.NABDKHEKFPI == MLOPDAPGEGH.Move && (int)GGNONENIOLC >= 2);
		bool flag = EPCMFJADIGC.DBBHDPDBONL == MLOPDAPGEGH.Run;
		if (num && GGNONENIOLC != FGCMJLOAJAK.Cleanup)
		{
			LLIMCHONDJM(ILCDDLDDHCM, new IAAJCMKPMCF(Vector2.up));
		}
		if (flag && GGNONENIOLC != FGCMJLOAJAK.Cleanup)
		{
			LLIMCHONDJM(ILCDDLDDHCM, new MKKCPIMKFAE(LAPECPONGPF: false));
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.状态与动作;
	}

	private void AMNLMOMHJLD()
	{
		GGNONENIOLC = FGCMJLOAJAK.Assert;
		CNKJFGOKNMC = 0;
	}

	private void IEEGFOEAEKH()
	{
		KEIPMJLMIHP = false;
		GGNONENIOLC = FGCMJLOAJAK.Idle;
		HNIOKBKFBDN();
	}

	private void GLEPOHPOFOJ(NOIBENINIII ILCDDLDDHCM, AIIIDGEAPCF ELMGNNBNEHD)
	{
		bool flag = NCIIKDOGKKE(ELMGNNBNEHD, MLOPDAPGEGH.Aim);
		if (!MFINGOIONAJ)
		{
			if (flag)
			{
				MFINGOIONAJ = true;
				CNKJFGOKNMC = 0;
				LLIMCHONDJM<IEMCNMIAAIK>(ILCDDLDDHCM, default);
			}
			else if (CNKJFGOKNMC >= 45)
			{
				LIKKOLIBJJJ("失败", "按住瞄准后瞄准行未在场");
			}
		}
		else if (!flag)
		{
			LIKKOLIBJJJ("通过", "起落完整:在场→退场");
		}
		else if (CNKJFGOKNMC >= 90)
		{
			LIKKOLIBJJJ("失败", "松开后瞄准行未退场");
		}
	}

	private static string CILFKBNHIKD(MLOPDAPGEGH KAAFGNGLFGL)
	{
		return KKLCDLIJPOO.HEAKDELLBPK(KAAFGNGLFGL);
	}

	private void HNIOKBKFBDN()
	{
		NOIBENINIII nOIBENINIII = HHIKCNDAADP;
		if (nOIBENINIII != null && nOIBENINIII.HPMHAMDGPII != null)
		{
			LLIMCHONDJM<GEBJIEOECGK>(nOIBENINIII, default);
			LLIMCHONDJM<BNALGCDBNCJ>(nOIBENINIII, default);
			LLIMCHONDJM<IEMCNMIAAIK>(nOIBENINIII, default);
			LLIMCHONDJM<MALLPOLEHNJ>(nOIBENINIII, default);
		}
	}

	private void NCEKNABAFFC(NOIBENINIII ILCDDLDDHCM)
	{
		AIIIDGEAPCF eLMGNNBNEHD = ILCDDLDDHCM.HPMHAMDGPII.EKECCBHMBDD;
		if (NCIIKDOGKKE(eLMGNNBNEHD, MLOPDAPGEGH.Reload))
		{
			if (CNKJFGOKNMC >= 150)
			{
				LIKKOLIBJJJ("失败", "换弹未在预算内结束");
			}
			return;
		}
		bool flag = DarKovBehaviorMatrixAsset.Runtime.EDANDEHOMEB(MLOPDAPGEGH.Run);
		bool flag2 = NCIIKDOGKKE(eLMGNNBNEHD, MLOPDAPGEGH.Run);
		if (flag2 == flag && (flag2 || CNKJFGOKNMC >= 60))
		{
			LIKKOLIBJJJ("通过", "表[打断续=" + flag + "] 实际回跑=" + flag2);
		}
		else if (CNKJFGOKNMC >= 150)
		{
			LIKKOLIBJJJ("失败", "表[打断续=" + flag + "] 实际回跑=" + flag2);
		}
	}

	private void Update()
	{
		if (!KEIPMJLMIHP)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = HHIKCNDAADP;
		if (nOIBENINIII == null || nOIBENINIII.HPMHAMDGPII == null)
		{
			IEEGFOEAEKH();
			return;
		}
		CNKJFGOKNMC++;
		DJJBAJGMCPI ePCMFJADIGC = AEKJILJNKMI.get_Item(IDGJGPKGPAD);
		IGJONLMPNAJ(nOIBENINIII, ePCMFJADIGC);
		switch (GGNONENIOLC)
		{
		case FGCMJLOAJAK.Setup:
			PIDNHPLNGCE(nOIBENINIII, ePCMFJADIGC);
			break;
		case FGCMJLOAJAK.Act:
			AMNLMOMHJLD();
			break;
		case FGCMJLOAJAK.Assert:
			HDECPIPONCM(nOIBENINIII, ePCMFJADIGC);
			break;
		case FGCMJLOAJAK.Resume:
			NCEKNABAFFC(nOIBENINIII);
			break;
		case FGCMJLOAJAK.Cleanup:
			HLGJIOPHCPJ(nOIBENINIII);
			break;
		}
	}

	private void CIAPMJHGHFC(NOIBENINIII ILCDDLDDHCM)
	{
		List<KKNLEHECDDI> list = ((ILCDDLDDHCM.GPOLBJDHLIF != null) ? ILCDDLDDHCM.GPOLBJDHLIF.MAGMCNKMKJF : null);
		if (list == null || list.Count == 0)
		{
			LIKKOLIBJJJ("跳过", "无主动技能");
			return;
		}
		LLIMCHONDJM(ILCDDLDDHCM, new PKFHFKAJLGN(Vector3.zero));
		LLIMCHONDJM(ILCDDLDDHCM, new DBDPMMOBAGN(list.get_Item(0).BOEJKPDMCBH));
	}

	private void BHEBEEDOJAD()
	{
		NOIBENINIII nOIBENINIII = HHIKCNDAADP;
		if (nOIBENINIII == null || nOIBENINIII.HPMHAMDGPII == null || nOIBENINIII.HPMHAMDGPII.EKECCBHMBDD == null || !nOIBENINIII.HPMHAMDGPII.EKECCBHMBDD.LILPLCJDLOI)
		{
			Debug.LogWarning("[状态迁移] 用例跳过:主控裁决层未装配");
			return;
		}
		HBCOFHHDLFK();
		DEDCBHFBOGK.Clear();
		for (int i = 0; i < AEKJILJNKMI.Count; i++)
		{
			DEDCBHFBOGK.Add(new PJBOJJKDGPM
			{
				MOLMKCBPIAH = AEKJILJNKMI.get_Item(i).MOLMKCBPIAH
			});
		}
		IDGJGPKGPAD = -1;
		KEIPMJLMIHP = true;
		HKHFDIBNLKH();
	}

	private static void LLIMCHONDJM<T>(NOIBENINIII ILCDDLDDHCM, T DMLAAAJAFLL) where T : HAJKBPMKPKJ
	{
		ILCDDLDDHCM.JCOLNIOJDID.LMLJCKHHONP(DMLAAAJAFLL);
	}

	private void GIJOJJALCNP(AIIIDGEAPCF ELMGNNBNEHD)
	{
		bool flag = NCIIKDOGKKE(ELMGNNBNEHD, MLOPDAPGEGH.Roll);
		if (!MFINGOIONAJ)
		{
			if (!flag)
			{
				MFINGOIONAJ = true;
				CNKJFGOKNMC = 0;
			}
			else if (CNKJFGOKNMC >= 150)
			{
				LIKKOLIBJJJ("失败", "第一次翻滚未在预算内结束");
			}
		}
		else if (flag)
		{
			LIKKOLIBJJJ("通过", "缓冲兑现:第二次翻滚已起");
		}
		else if (CNKJFGOKNMC >= 45)
		{
			LIKKOLIBJJJ("失败", "翻滚结束后缓冲未兑现(疑为翻滚期 Roll 输入被闸拦,预约通道未留口)");
		}
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void AKBFCBFOOCL()
	{
		AIIIDGEAPCF aIIIDGEAPCF = NEBOGDFMGPF;
		DarKovBehaviorMatrixAsset runtime = DarKovBehaviorMatrixAsset.Runtime;
		if (aIIIDGEAPCF == null || !aIIIDGEAPCF.LILPLCJDLOI || runtime == null)
		{
			Debug.LogWarning("[状态迁移] 体检跳过:未装配或表缺失");
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 1; i < 22; i++)
		{
			MLOPDAPGEGH mLOPDAPGEGH = (MLOPDAPGEGH)i;
			uint bCDLGENOHEG = (uint)(1 << i);
			for (int j = 1; j < 22; j++)
			{
				MLOPDAPGEGH mLOPDAPGEGH2 = (MLOPDAPGEGH)j;
				if (mLOPDAPGEGH2 != mLOPDAPGEGH)
				{
					num2++;
					bool flag = aIIIDGEAPCF.JIHNEEDEIEC(bCDLGENOHEG, mLOPDAPGEGH2, out var _);
					bool flag2 = AIIIDGEAPCF.MMKDJKLKBOM(mLOPDAPGEGH, mLOPDAPGEGH2) || runtime.EDIHDDEOMGA(mLOPDAPGEGH, mLOPDAPGEGH2);
					if (flag != flag2)
					{
						num++;
						Debug.LogError("[状态迁移] 起手格不一致 在场=" + KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH) + " 起手=" + KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH2) + " 表=" + flag2 + " 实际=" + flag);
					}
				}
			}
			for (int k = 1; k < 11; k++)
			{
				NHMIALIMBEH nJLELAOLJLP = (NHMIALIMBEH)k;
				num2++;
				bool flag3 = aIIIDGEAPCF.ECKGNKLKFPL(bCDLGENOHEG, nJLELAOLJLP, out var _);
				bool flag4 = runtime.FENLMHJFDPP(mLOPDAPGEGH, nJLELAOLJLP);
				if (flag3 != flag4)
				{
					num++;
					Debug.LogError("[状态迁移] 输入格不一致 在场=" + KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH) + " 输入=" + JMMBFCGNAKA.HEAKDELLBPK(nJLELAOLJLP) + " 表=" + flag4 + " 实际=" + flag3);
				}
			}
		}
		if (num == 0)
		{
			Debug.Log("[状态迁移] 体检通过:" + num2 + " 格，配置与查询逐格一致");
			return;
		}
		Debug.LogError("[状态迁移] 体检未通过:" + num2 + " 格中 " + num + " 格不一致");
	}

	private void JCPNEKECAPC()
	{
		GBCIMOIDKBA.LHJHPPBLKJO = targetInstanceId;
		GBCIMOIDKBA.JEILIHCEBPJ();
	}

	private void HIBBIHMBIPP(NOIBENINIII ILCDDLDDHCM, DJJBAJGMCPI EPCMFJADIGC)
	{
		AIIIDGEAPCF aIIIDGEAPCF = ILCDDLDDHCM.HPMHAMDGPII.EKECCBHMBDD;
		uint bCDLGENOHEG = aIIIDGEAPCF.BINEPHJJIBM;
		bool flag = EPCMFJADIGC.AHJLHJGPKFO == NHMIALIMBEH.None || aIIIDGEAPCF.ECKGNKLKFPL(bCDLGENOHEG, EPCMFJADIGC.AHJLHJGPKFO, out var BEBJAKLBNOM);
		bool flag2 = aIIIDGEAPCF.JIHNEEDEIEC(bCDLGENOHEG, EPCMFJADIGC.NABDKHEKFPI, out BEBJAKLBNOM);
		BCOADHKOIDA = flag & flag2;
		JHGAMCHMPCD = EPCMFJADIGC.DBBHDPDBONL == MLOPDAPGEGH.None || AIIIDGEAPCF.MMKDJKLKBOM(EPCMFJADIGC.DBBHDPDBONL, EPCMFJADIGC.NABDKHEKFPI) || !BCOADHKOIDA;
		GGNONENIOLC = FGCMJLOAJAK.Act;
		CNKJFGOKNMC = 0;
		switch (EPCMFJADIGC.NABDKHEKFPI)
		{
		case MLOPDAPGEGH.Move:
			LLIMCHONDJM(ILCDDLDDHCM, new IAAJCMKPMCF(Vector2.up));
			break;
		case MLOPDAPGEGH.Run:
			LLIMCHONDJM(ILCDDLDDHCM, new IAAJCMKPMCF(Vector2.up));
			LLIMCHONDJM(ILCDDLDDHCM, new MKKCPIMKFAE(LAPECPONGPF: true));
			break;
		case MLOPDAPGEGH.Roll:
			LLIMCHONDJM<EDBJFAFNMGL>(ILCDDLDDHCM, default);
			break;
		case MLOPDAPGEGH.Aim:
			LLIMCHONDJM(ILCDDLDDHCM, new LHHDMCOMBJK(DNELDFGMGDG: true));
			break;
		case MLOPDAPGEGH.Reload:
			LLIMCHONDJM<APFPGDBLMJN>(ILCDDLDDHCM, default);
			break;
		case MLOPDAPGEGH.Skill:
			CIAPMJHGHFC(ILCDDLDDHCM);
			break;
		}
	}

	private void JAMMPIMNFLH()
	{
		targetInstanceId = 0u;
		JCPNEKECAPC();
	}

	private static NHMIALIMBEH GFEEFGOOEKL(MLOPDAPGEGH KAAFGNGLFGL)
	{
		return KAAFGNGLFGL switch
		{
			MLOPDAPGEGH.Move => NHMIALIMBEH.Move, 
			MLOPDAPGEGH.Run => NHMIALIMBEH.Run, 
			MLOPDAPGEGH.Roll => NHMIALIMBEH.Roll, 
			MLOPDAPGEGH.Aim => NHMIALIMBEH.Aim, 
			MLOPDAPGEGH.Reload => NHMIALIMBEH.Reload, 
			MLOPDAPGEGH.Skill => NHMIALIMBEH.Skill, 
			_ => NHMIALIMBEH.None, 
		};
	}

	private static bool NCIIKDOGKKE(AIIIDGEAPCF ELMGNNBNEHD, MLOPDAPGEGH KAAFGNGLFGL)
	{
		return ((ELMGNNBNEHD.BINEPHJJIBM >> (int)KAAFGNGLFGL) & 1) != 0;
	}

	private void HDECPIPONCM(NOIBENINIII ILCDDLDDHCM, DJJBAJGMCPI EPCMFJADIGC)
	{
		AIIIDGEAPCF eLMGNNBNEHD = ILCDDLDDHCM.HPMHAMDGPII.EKECCBHMBDD;
		switch (EPCMFJADIGC.JGOECKFMOCM)
		{
		case 1:
			GIJOJJALCNP(eLMGNNBNEHD);
			return;
		case 3:
			NBNBMPLDNAF(eLMGNNBNEHD, EPCMFJADIGC);
			return;
		case 4:
			GLEPOHPOFOJ(ILCDDLDDHCM, eLMGNNBNEHD);
			return;
		}
		bool flag = NCIIKDOGKKE(eLMGNNBNEHD, EPCMFJADIGC.NABDKHEKFPI);
		bool flag2 = EPCMFJADIGC.DBBHDPDBONL == MLOPDAPGEGH.None || NCIIKDOGKKE(eLMGNNBNEHD, EPCMFJADIGC.DBBHDPDBONL);
		if (flag == BCOADHKOIDA && flag2 == JHGAMCHMPCD && (BCOADHKOIDA ? flag : (CNKJFGOKNMC >= 22)))
		{
			if (EPCMFJADIGC.JGOECKFMOCM == 2)
			{
				GGNONENIOLC = FGCMJLOAJAK.Resume;
				CNKJFGOKNMC = 0;
				return;
			}
			LIKKOLIBJJJ("通过", "期望[进=" + BCOADHKOIDA + " 原留=" + JHGAMCHMPCD + "] 达成");
		}
		else if (CNKJFGOKNMC >= 45)
		{
			LIKKOLIBJJJ("失败", "期望[进=" + BCOADHKOIDA + " 原留=" + JHGAMCHMPCD + "] 实际[进=" + flag + " 原留=" + flag2 + "]");
		}
	}

	private IEnumerable<ValueDropdownItem<MLOPDAPGEGH>> KPMPMKALGBE()
	{
		for (int i = 1; i < 22; i++)
		{
			MLOPDAPGEGH mLOPDAPGEGH = (MLOPDAPGEGH)i;
			yield return new ValueDropdownItem<MLOPDAPGEGH>(KKLCDLIJPOO.HEAKDELLBPK(mLOPDAPGEGH), mLOPDAPGEGH);
		}
	}

	private void HKHFDIBNLKH()
	{
		IDGJGPKGPAD++;
		if (IDGJGPKGPAD >= AEKJILJNKMI.Count)
		{
			KEIPMJLMIHP = false;
			GGNONENIOLC = FGCMJLOAJAK.Idle;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < DEDCBHFBOGK.Count; i++)
			{
				if (DEDCBHFBOGK.get_Item(i).BFNMHCFDELN == "通过")
				{
					num++;
				}
				else if (DEDCBHFBOGK.get_Item(i).BFNMHCFDELN == "失败")
				{
					num2++;
				}
				else if (DEDCBHFBOGK.get_Item(i).BFNMHCFDELN == "跳过")
				{
					num3++;
				}
			}
			Debug.Log("[状态迁移] 用例完成:通过 " + num + " / 失败 " + num2 + " / 跳过 " + num3);
		}
		else
		{
			GGNONENIOLC = FGCMJLOAJAK.Setup;
			CNKJFGOKNMC = 0;
			MFINGOIONAJ = false;
			LJAFMFAEMDK = MLOPDAPGEGH.None;
			DEDCBHFBOGK.get_Item(IDGJGPKGPAD).BFNMHCFDELN = "跑中";
			DJJBAJGMCPI dJJBAJGMCPI = AEKJILJNKMI.get_Item(IDGJGPKGPAD);
			NOIBENINIII iLCDDLDDHCM = HHIKCNDAADP;
			if (dJJBAJGMCPI.DBBHDPDBONL == MLOPDAPGEGH.Run)
			{
				LLIMCHONDJM(iLCDDLDDHCM, new MKKCPIMKFAE(LAPECPONGPF: true));
			}
			else if (dJJBAJGMCPI.DBBHDPDBONL == MLOPDAPGEGH.Roll)
			{
				LLIMCHONDJM<EDBJFAFNMGL>(iLCDDLDDHCM, default);
			}
			else if (dJJBAJGMCPI.DBBHDPDBONL == MLOPDAPGEGH.Aim)
			{
				LLIMCHONDJM(iLCDDLDDHCM, new LHHDMCOMBJK(DNELDFGMGDG: true));
			}
			else if (dJJBAJGMCPI.DBBHDPDBONL == MLOPDAPGEGH.Reload)
			{
				LLIMCHONDJM<APFPGDBLMJN>(iLCDDLDDHCM, default);
			}
		}
	}

	private void HOIPOGMCKMP()
	{
		GBCIMOIDKBA.JEILIHCEBPJ();
	}

	private void HBCOFHHDLFK()
	{
		AEKJILJNKMI.Clear();
		MLOPDAPGEGH[] array = new MLOPDAPGEGH[4]
		{
			MLOPDAPGEGH.Move,
			MLOPDAPGEGH.Run,
			MLOPDAPGEGH.Aim,
			MLOPDAPGEGH.Reload
		};
		MLOPDAPGEGH[] array2 = new MLOPDAPGEGH[5]
		{
			MLOPDAPGEGH.Move,
			MLOPDAPGEGH.Run,
			MLOPDAPGEGH.Roll,
			MLOPDAPGEGH.Aim,
			MLOPDAPGEGH.Reload
		};
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < array2.Length; j++)
			{
				if (array[i] != array2[j] && (array[i] != MLOPDAPGEGH.Run || array2[j] != MLOPDAPGEGH.Move))
				{
					AEKJILJNKMI.Add(new DJJBAJGMCPI
					{
						MOLMKCBPIAH = CILFKBNHIKD(array[i]) + " ← " + CILFKBNHIKD(array2[j]),
						DBBHDPDBONL = array[i],
						NABDKHEKFPI = array2[j],
						AHJLHJGPKFO = GFEEFGOOEKL(array2[j])
					});
				}
			}
		}
		AEKJILJNKMI.Add(new DJJBAJGMCPI
		{
			MOLMKCBPIAH = "连滚缓冲:翻滚中再按滚,滚完补一次",
			DBBHDPDBONL = MLOPDAPGEGH.Roll,
			NABDKHEKFPI = MLOPDAPGEGH.Roll,
			AHJLHJGPKFO = NHMIALIMBEH.Roll,
			JGOECKFMOCM = 1
		});
		AEKJILJNKMI.Add(new DJJBAJGMCPI
		{
			MOLMKCBPIAH = "续接:奔跑被换弹挤掉后按表回跑",
			DBBHDPDBONL = MLOPDAPGEGH.Run,
			NABDKHEKFPI = MLOPDAPGEGH.Reload,
			AHJLHJGPKFO = NHMIALIMBEH.Reload,
			JGOECKFMOCM = 2
		});
		AEKJILJNKMI.Add(new DJJBAJGMCPI
		{
			MOLMKCBPIAH = "技能释放(类别自适应):行走中放技能",
			DBBHDPDBONL = MLOPDAPGEGH.Move,
			NABDKHEKFPI = MLOPDAPGEGH.Skill,
			AHJLHJGPKFO = NHMIALIMBEH.Skill,
			JGOECKFMOCM = 3
		});
		AEKJILJNKMI.Add(new DJJBAJGMCPI
		{
			MOLMKCBPIAH = "瞄准起落:按住进瞄准行,松开退出",
			DBBHDPDBONL = MLOPDAPGEGH.None,
			NABDKHEKFPI = MLOPDAPGEGH.Aim,
			AHJLHJGPKFO = NHMIALIMBEH.Aim,
			JGOECKFMOCM = 4
		});
	}

	private void NBNBMPLDNAF(AIIIDGEAPCF ELMGNNBNEHD, DJJBAJGMCPI EPCMFJADIGC)
	{
		if (LJAFMFAEMDK == MLOPDAPGEGH.None)
		{
			if (NCIIKDOGKKE(ELMGNNBNEHD, MLOPDAPGEGH.HalfSkill))
			{
				LJAFMFAEMDK = MLOPDAPGEGH.HalfSkill;
			}
			else if (NCIIKDOGKKE(ELMGNNBNEHD, MLOPDAPGEGH.Skill))
			{
				LJAFMFAEMDK = MLOPDAPGEGH.Skill;
			}
			else if (CNKJFGOKNMC >= 45)
			{
				LIKKOLIBJJJ("跳过", "技能未进入在场(业务前置拒或无预备确认流程)");
			}
			return;
		}
		bool flag = NCIIKDOGKKE(ELMGNNBNEHD, EPCMFJADIGC.DBBHDPDBONL);
		bool flag2 = AIIIDGEAPCF.MMKDJKLKBOM(EPCMFJADIGC.DBBHDPDBONL, LJAFMFAEMDK);
		if (flag == flag2)
		{
			LIKKOLIBJJJ("通过", "实际类别=" + CILFKBNHIKD(LJAFMFAEMDK) + " 原留=" + flag + " 符合表");
		}
		else if (CNKJFGOKNMC >= 90)
		{
			LIKKOLIBJJJ("失败", "类别=" + CILFKBNHIKD(LJAFMFAEMDK) + " 期望原留=" + flag2 + " 实际=" + flag);
		}
	}
}
