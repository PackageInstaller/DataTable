using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;

public sealed class JANBGGKIOBC : NLJMIDDLAFP
{
	private const float CEAFHIEDCGH = 10f;

	private GameObject MHIAOKMAGEO;

	private InputField EFHHBMFAMCE;

	private InputField KMGLBIINMMH;

	private InputField EBPCINGKIIP;

	private InputField JBBBNPGDBOG;

	private Text HMAAIIOEJMG;

	private bool NPCADNPBKPK;

	private bool CDOBGOIJCDC;

	private bool OPIOMAMOLKJ;

	private bool LABGBKCLCNK;

	private bool PFJPIMCKCPL;

	private uint MOGAGNHBEJD;

	private long NOEBJOLPJFM;

	private uint BCPBNADIMNB;

	private int CGOHDLPNBOP;

	private uint CKDOBGOIDEN;

	private int MDAJGFEHFCA;

	private float DDJBELLBLBF;

	private volatile string NHCMGMBPIGO;

	private bool HAIKOHIACAF;

	private HCMEGELGGDA IEDNFPBNMIE;

	private bool EGMAPBGIOEA;

	private volatile bool JIFGJJHHDJN;

	private volatile string NENINANIEAJ;

	private bool DOMPJPPAPBA;

	private bool JNKEPPIDNGA;

	private uint APAMINMHHOE;

	private float MMEKKHAHIPB;

	private volatile bool LNHCMCONGEE;

	private volatile string GOFHCIDJNBB;

	private bool HJHJADFONIL;

	private float DLPDKBBFNHA;

	private void CPJFEIJIGGK()
	{
		if (!NPCADNPBKPK)
		{
			INNEPKDCCGK lBAGFFMFJLC = LEADNIFHFPD.EMLACPILNKI();
			MEPEGIKJGCD = new JEDDCELOEPH();
			MEPEGIKJGCD.LPGHBBNLIFA(lBAGFFMFJLC, PLIAKPIMEOB, MNMDFEKCDNE);
			Singleton<OGNDAJIEOHA>.Instance.KBJEEOMGKAI();
			Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK = true;
			MEPEGIKJGCD.NJKDDNEAFPC();
			GJIHJHCODEA();
			NPCADNPBKPK = true;
			LoggerHelper.Info($"[BattlePerformance] 空场与 CombatMainPanel 已就绪，StageId={PLIAKPIMEOB.BJHIGAPDGBP}");
		}
	}

	private void HNDGJGGOOGI()
	{
		if (!DOMPJPPAPBA)
		{
			return;
		}
		if (LNHCMCONGEE)
		{
			if (!string.IsNullOrEmpty(GOFHCIDJNBB))
			{
				DOMPJPPAPBA = false;
				CINGBNDIAGE($"支援编队 {APAMINMHHOE} 创建失败：{GOFHCIDJNBB}", DMABCFMOFHP: false);
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA == null)
			{
				if (!(Time.realtimeSinceStartup - MMEKKHAHIPB <= 10f))
				{
					DOMPJPPAPBA = false;
					CINGBNDIAGE($"支援编队 {APAMINMHHOE} 已在逻辑层创建，但表现层超时未收到 SupportUnit", DMABCFMOFHP: false);
				}
			}
			else
			{
				DOMPJPPAPBA = false;
				JNKEPPIDNGA = true;
				Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.HFFOFCMHGFD?.FGFGGACNMCL?.gameObject.SetActive(value: true);
				CINGBNDIAGE($"支援编队 {APAMINMHHOE} 已通过 StageSupport 创建并推送到战斗界面", DMABCFMOFHP: true);
				LoggerHelper.Info($"[BattlePerformance] 支援编队 {APAMINMHHOE} 已通过 StageSupport 创建");
			}
		}
		else if (Time.realtimeSinceStartup - MMEKKHAHIPB > 10f)
		{
			DOMPJPPAPBA = false;
			CINGBNDIAGE($"支援编队 {APAMINMHHOE} 的 StageSupport 创建命令超时", DMABCFMOFHP: false);
		}
	}

	public override void GCOIBHGFMOC()
	{
		LABGBKCLCNK = false;
		PFJPIMCKCPL = false;
		NOEBJOLPJFM = 0L;
		CGOHDLPNBOP = 0;
		OPIOMAMOLKJ = false;
		HAIKOHIACAF = false;
		IEDNFPBNMIE = null;
		EGMAPBGIOEA = false;
		JIFGJJHHDJN = false;
		NENINANIEAJ = null;
		NHCMGMBPIGO = null;
		CKDOBGOIDEN = 0u;
		MDAJGFEHFCA = 0;
		DOMPJPPAPBA = false;
		JNKEPPIDNGA = false;
		APAMINMHHOE = 0u;
		LNHCMCONGEE = false;
		GOFHCIDJNBB = null;
		if (MHIAOKMAGEO != null)
		{
			UnityEngine.Object.Destroy(MHIAOKMAGEO);
			MHIAOKMAGEO = null;
		}
		EFHHBMFAMCE = null;
		KMGLBIINMMH = null;
		EBPCINGKIIP = null;
		JBBBNPGDBOG = null;
		HMAAIIOEJMG = null;
		base.GCOIBHGFMOC();
	}

	private static void EIJDDJJLBCH(RepeatedField<uint> DPEPHAICLOO, uint CMIJCFHPPEM)
	{
		if (CMIJCFHPPEM != 0 && !DPEPHAICLOO.Contains(CMIJCFHPPEM))
		{
			DPEPHAICLOO.Add(CMIJCFHPPEM);
		}
	}

	public override void Update()
	{
		HOLDMCLBOGI();
		base.Update();
		if (BFNMHCFDELN == JNPLIJFMHMB.eUpdate)
		{
			EINLJKCLLCC.IBMHAOFCNAA();
			AAIPLOHGODN();
			HNMCGPHDKCP();
			JJJLCLMLCLO();
			NCLDECBNKBE();
			HNDGJGGOOGI();
			AAKBIECOONJ();
		}
	}

	[CompilerGenerated]
	private void HMEBICDBPPG(string PGJKIKKCAPJ)
	{
		NENINANIEAJ = PGJKIKKCAPJ;
		JIFGJJHHDJN = true;
	}

	private static bool LBPBOGFJFOI(EOICOPLMKAL PCHAHEEJMHL, uint NJLONPDBNDG, uint ADGAEJOCILH, out LLFAEHDEFDG KFHNHONLCKJ, out uint GLDNMEIMCPN, out string DKMPBDOFJNA)
	{
		KFHNHONLCKJ = null;
		GLDNMEIMCPN = 0u;
		PCODPEIDJAH pCODPEIDJAH = PCHAHEEJMHL.KHPNDKKKENF;
		if (pCODPEIDJAH == null)
		{
			DKMPBDOFJNA = $"人形 {PCHAHEEJMHL.OMPKIALFHKL} 缺少 GunData";
			return false;
		}
		CEAEFDODDFO cEAEFDODDFO = PCHAHEEJMHL.DHANAGEHHOM.Clone();
		uint num;
		if (NJLONPDBNDG != 0)
		{
			num = NJLONPDBNDG;
		}
		else
		{
			num = ((cEAEFDODDFO.LMDNLBCMGBO != 0) ? cEAEFDODDFO.LMDNLBCMGBO : pCODPEIDJAH.LOOJIMMPAKK);
		}
		GLDNMEIMCPN = num;
		if (LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLDNMEIMCPN, ignoreEmpty: true) == null)
		{
			DKMPBDOFJNA = $"皮肤 ID 不存在：{GLDNMEIMCPN}";
			return false;
		}
		cEAEFDODDFO.LMDNLBCMGBO = GLDNMEIMCPN;
		if (NJLONPDBNDG != 0 || cEAEFDODDFO.HJAMBANEMFE == 0)
		{
			cEAEFDODDFO.HJAMBANEMFE = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(GLDNMEIMCPN, 2u, PCHAHEEJMHL.OMPKIALFHKL);
		}
		cEAEFDODDFO.JPDMBBLKAOK = cEAEFDODDFO.JPDMBBLKAOK?.Clone() ?? new CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK();
		if (cEAEFDODDFO.JPDMBBLKAOK.CNJPLDLMLKO == null)
		{
			if (PCHAHEEJMHL.GOOJKACKHMK?.LNFLJEKNLOI == null)
			{
				DKMPBDOFJNA = $"人形 {pCODPEIDJAH.IHCHOJFOAAJ} 的武器数据不存在";
				return false;
			}
			cEAEFDODDFO.JPDMBBLKAOK.CNJPLDLMLKO = PCHAHEEJMHL.GOOJKACKHMK.LNFLJEKNLOI.Clone();
		}
		INANBOKMMBD iNANBOKMMBD = PCHAHEEJMHL.AIKMAMJMDAH;
		if (iNANBOKMMBD == null)
		{
			DKMPBDOFJNA = $"人形 {pCODPEIDJAH.IHCHOJFOAAJ} 的阶级数据不存在：{PCHAHEEJMHL.KKEKLOFIBOE}";
			return false;
		}
		KFHNHONLCKJ = new LLFAEHDEFDG
		{
			JKOHLEAJKCF = cEAEFDODDFO,
			NDOJOCLFNJM = ADGAEJOCILH,
			OPPJLAANDMD = new Property(),
			EEBDPKHMIID = new InheritProperty(),
			FIBJGOPMPBK = new LFDNCDBCDAB(),
			OCCGECDCILC = new LFDNCDBCDAB(),
			GOKKPHDNOII = new GHAIJHLMINJ()
		};
		JHJAAIPJDKG(PCHAHEEJMHL, iNANBOKMMBD, KFHNHONLCKJ.GOKKPHDNOII);
		DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
		foreach (DevelopProperty developProperty in array)
		{
			KFHNHONLCKJ.FIBJGOPMPBK.OPPJLAANDMD[(int)developProperty] = PCHAHEEJMHL.PPABBJACPFG(developProperty);
			if (developProperty == DevelopProperty.FixedEffectBase)
			{
				KFHNHONLCKJ.FIBJGOPMPBK.OPPJLAANDMD[(int)developProperty] = 1;
			}
		}
		DKMPBDOFJNA = null;
		return true;
	}

	public override int CNPBKPOBKKB()
	{
		BPKKMBMFOFD bPKKMBMFOFD = Singleton<BPKKMBMFOFD>.Instance;
		if (!HJHJADFONIL)
		{
			HJHJADFONIL = true;
			DLPDKBBFNHA = Time.realtimeSinceStartup;
			bPKKMBMFOFD.GJHMPMOHEGO();
		}
		if (CPPIPJFAIPE(bPKKMBMFOFD))
		{
			return 100;
		}
		if (Time.realtimeSinceStartup - DLPDKBBFNHA >= 10f)
		{
			LoggerHelper.Error("[BattlePerformance] Ultra transition timeline preload timed out.");
			return 100;
		}
		return 50;
	}

	private static string BCCGGPBHALP(int PFNPEEJGDCC)
	{
		if (PFNPEEJGDCC != 0)
		{
			return $"副战场 {PFNPEEJGDCC}";
		}
		return "主战场";
	}

	private static void JHJAAIPJDKG(EOICOPLMKAL PCHAHEEJMHL, INANBOKMMBD PPAMBPNIEFC, GHAIJHLMINJ JMLCBKBPJPH)
	{
		PCHAHEEJMHL.KKLAAACDPCL(out var FBKEOILLGCB, JNBGDIEACLI: true);
		JMLCBKBPJPH.PJOFGPJCPND.AddRange(FBKEOILLGCB);
		JMLCBKBPJPH.PJOFGPJCPND.AddRange(PPAMBPNIEFC.IGCAOGEPHKF);
		CCLIEPEBJPB cCLIEPEBJPB = PCHAHEEJMHL.GOOJKACKHMK;
		HGDIHBDCBLK hGDIHBDCBLK = cCLIEPEBJPB?.NOLGKKHIFOJ;
		if (hGDIHBDCBLK != null)
		{
			uint iMBDBDFDNLH = hGDIHBDCBLK.PAICNDDONKG;
			if (cCLIEPEBJPB.ABNCCEFKMDP != 0)
			{
				JCNFHBHDCMN dataById = LKPKEOCIFAI.AGAFLMJCGHP.GetDataById(cCLIEPEBJPB.MHOKJHOPKPC);
				if (dataById != null && dataById.PAICNDDONKG != 0)
				{
					iMBDBDFDNLH = dataById.PAICNDDONKG;
				}
			}
			JMLCBKBPJPH.IKKLAJMJNFA = iMBDBDFDNLH;
			if (PCHAHEEJMHL.FDHPJIIIGOO())
			{
				JMLCBKBPJPH.CEGHADGLAIN = hGDIHBDCBLK.OCGNCPMIPCM;
			}
			foreach (uint item in hGDIHBDCBLK.HLAINECPEMA)
			{
				EIJDDJJLBCH(JMLCBKBPJPH.EIPJOAAMAAC, item);
			}
		}
		if (PCHAHEEJMHL.ALACNBEDHAP != null)
		{
			foreach (HOOKCBGHHLC item2 in PCHAHEEJMHL.ALACNBEDHAP)
			{
				EIJDDJJLBCH(JMLCBKBPJPH.ALACNBEDHAP, item2?.IHCHOJFOAAJ ?? 0);
			}
		}
		LDIMEBIIECP(PCHAHEEJMHL.DKNLBJLDEBP, JMLCBKBPJPH);
	}

	private void AKLOGBNDFND()
	{
		AKLOGBNDFND(LEADNIFHFPD.AKKOFPMMLNN);
		AKLOGBNDFND(LEADNIFHFPD.OFOEFOBAIOB);
	}

	private static void LDIMEBIIECP(DKNLBJLDEBP ADPCOMBJHDC, GHAIJHLMINJ JMLCBKBPJPH)
	{
		if (ADPCOMBJHDC == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in ADPCOMBJHDC.AFFKDCPJKPC())
		{
			KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(item.Key);
			if (kNILHBPDLDO == null)
			{
				continue;
			}
			NKIPIDONODB nKIPIDONODB = null;
			foreach (KeyValuePair<uint, NKIPIDONODB> item2 in kNILHBPDLDO.DIMJNKMKLIN)
			{
				if (item2.Key > item.Value)
				{
					break;
				}
				nKIPIDONODB = item2.Value;
			}
			EIJDDJJLBCH(JMLCBKBPJPH.DGFECMJGCOL, nKIPIDONODB?.EOCGNKMMAPK ?? 0);
		}
		foreach (uint item3 in ADPCOMBJHDC.FODADNJLKHO())
		{
			if (item3 != 0 && ADPCOMBJHDC.NGJGJMJNEJB(item3) == ALPIPCJHNHH.Finish)
			{
				LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(item3, ignoreEmpty: true);
				EIJDDJJLBCH(JMLCBKBPJPH.DGFECMJGCOL, dataById?.EOCGNKMMAPK ?? 0);
			}
		}
	}

	private unsafe bool EFGMKOJCLKD(uint MHNEDBJJAJC, out string DKMPBDOFJNA)
	{
		if (LABGBKCLCNK)
		{
			DKMPBDOFJNA = "上一个战斗单位仍在创建中";
			return false;
		}
		if (!GHHINIDBNIE(out var NOLEJPEIMPJ, out var PFNPEEJGDCC, out DKMPBDOFJNA))
		{
			return false;
		}
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNEDBJJAJC, ignoreEmpty: true);
		if (dataById == null)
		{
			DKMPBDOFJNA = $"未找到敌方 ID：{MHNEDBJJAJC}";
			return false;
		}
		int val = ((MDAJGFEHFCA <= 0) ? 1 : MDAJGFEHFCA);
		HFMDMMDOOMO hFMDMMDOOMO = new HFMDMMDOOMO
		{
			BJHIGAPDGBP = MHNEDBJJAJC,
			NDOJOCLFNJM = NOLEJPEIMPJ.GPNEDNDNELJ,
			CBLHHMLLKCE = Math.Max(1, val),
			IMCLHANGPAJ = dataById.IMCLHANGPAJ
		};
		uint num = NOLEJPEIMPJ.GPNEDNDNELJ;
		LABGBKCLCNK = true;
		PFJPIMCKCPL = true;
		MOGAGNHBEJD = MHNEDBJJAJC;
		NOEBJOLPJFM = 0L;
		BCPBNADIMNB = num;
		CGOHDLPNBOP = PFNPEEJGDCC;
		DDJBELLBLBF = Time.realtimeSinceStartup;
		NHCMGMBPIGO = null;
		try
		{
			if (!LNPADGHKLEF.FEBBDBGFPJJ(LEADNIFHFPD.AKKOFPMMLNN, StageSide.Player2, hFMDMMDOOMO, PFNPEEJGDCC, (long MGCHOMNCHKJ, string PGJKIKKCAPJ) =>
			{
				//IL_0003: Expected native int or pointer, but got F8
				//IL_0005: Expected F4, but got I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = *(sbyte*)(nint)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0009: Unknown opcode: 0xCF*/;
			}))
			{
				throw new InvalidOperationException("战斗逻辑 Core 尚未就绪");
			}
			DKMPBDOFJNA = $"正在向{BCCGGPBHALP(PFNPEEJGDCC)}添加敌人 {MHNEDBJJAJC}（Lv.{hFMDMMDOOMO.CBLHHMLLKCE}），出生格 {num}";
			return true;
		}
		catch (Exception arg)
		{
			LABGBKCLCNK = false;
			LoggerHelper.Error($"[BattlePerformance] 敌人 {MHNEDBJJAJC} 提交出生命令异常：{arg}");
			DKMPBDOFJNA = $"敌人 {MHNEDBJJAJC} 添加命令提交失败，请查看日志";
			return false;
		}
	}

	private void JJJLCLMLCLO()
	{
		if (OPIOMAMOLKJ || !Singleton<OGNDAJIEOHA>.Instance.BEIBGEIJAFF)
		{
			return;
		}
		IMACBEIAMOK iMACBEIAMOK = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (iMACBEIAMOK == null || iMACBEIAMOK.FFFGAJGEOLP == null)
		{
			return;
		}
		OPIOMAMOLKJ = true;
		try
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(11u, NJKDDNEAFPC);
			Singleton<MessageSystemEx>.Instance.SendMessage(69u, null);
			iMACBEIAMOK.FFFGAJGEOLP.OBOONDNMPED<FAEAPMFPLHK>();
			iMACBEIAMOK.JHKBBAOEMDB(DOPNDNCHIAB: true);
			MHIAOKMAGEO?.transform.SetAsLastSibling();
			LoggerHelper.Info("[BattlePerformance] CombatMainPanel 已打开");
		}
		catch (Exception arg)
		{
			iMACBEIAMOK.JHKBBAOEMDB(DOPNDNCHIAB: true);
			LoggerHelper.Error($"[BattlePerformance] CombatMainPanel 初始化异常：{arg}");
		}
	}

	protected override void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LoggerHelper.Info("[BattlePerformance] 忽略空场战斗结算");
	}

	private void AAKBIECOONJ()
	{
		HCMEGELGGDA iEDNFPBNMIE = IEDNFPBNMIE;
		if (iEDNFPBNMIE == null)
		{
			return;
		}
		if (iEDNFPBNMIE.LADOMFNPHAO || iEDNFPBNMIE.CMDCHMKIDID)
		{
			IEDNFPBNMIE = null;
			EGMAPBGIOEA = false;
			JIFGJJHHDJN = false;
			NENINANIEAJ = null;
			CINGBNDIAGE($"人形 {iEDNFPBNMIE.MCGAGLHLLPG} 在进入可操作状态前已离场", DMABCFMOFHP: false);
		}
		else
		{
			if (!OPIOMAMOLKJ || !iEDNFPBNMIE.OHAAPMNAEPF || Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
			{
				return;
			}
			if (!EGMAPBGIOEA)
			{
				EGMAPBGIOEA = true;
				JIFGJJHHDJN = false;
				NENINANIEAJ = null;
				if (!LNPADGHKLEF.FCNICIDPCON(LEADNIFHFPD.AKKOFPMMLNN, (string PGJKIKKCAPJ) =>
				{
					NENINANIEAJ = PGJKIKKCAPJ;
					JIFGJJHHDJN = true;
				}))
				{
					NENINANIEAJ = "战斗逻辑 Core 尚未就绪";
					JIFGJJHHDJN = true;
				}
			}
			else if (JIFGJJHHDJN)
			{
				if (!string.IsNullOrEmpty(NENINANIEAJ))
				{
					CINGBNDIAGE("人形已创建，但预算快照刷新失败：" + NENINANIEAJ, DMABCFMOFHP: false);
					IEDNFPBNMIE = null;
					return;
				}
				Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE = iEDNFPBNMIE;
				Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI = iEDNFPBNMIE;
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DBKDFKOEEIF.SendMessage(81u, null, iEDNFPBNMIE);
				IEDNFPBNMIE = null;
				EGMAPBGIOEA = false;
				JIFGJJHHDJN = false;
				NENINANIEAJ = null;
				CINGBNDIAGE($"人形 {iEDNFPBNMIE.MCGAGLHLLPG} 已可操作；需要目标的技能请先添加敌人", DMABCFMOFHP: true);
				LoggerHelper.Info($"[BattlePerformance] 人形 BattleRole={iEDNFPBNMIE.GPNEDNDNELJ} 已进入可操作状态并刷新技能 UI");
			}
		}
	}

	private void JAGNLNBJLIC()
	{
		if (!uint.TryParse(JBBBNPGDBOG?.text, out var result) || result == 0)
		{
			CINGBNDIAGE("请输入有效的支援编队序号", DMABCFMOFHP: false);
			return;
		}
		bool dMABCFMOFHP = FJAAIMOJKAK(result, out var DKMPBDOFJNA);
		CINGBNDIAGE(DKMPBDOFJNA, dMABCFMOFHP);
	}

	[CompilerGenerated]
	private unsafe void JOHKLEAIDBG(long MGCHOMNCHKJ, string PGJKIKKCAPJ)
	{
		//IL_0003: Expected native int or pointer, but got F8
		//IL_0005: Expected F4, but got I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((float[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = *(sbyte*)(nint)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Unknown opcode: 0xCF*/;
	}

	private void GJIHJHCODEA()
	{
		if (!(MHIAOKMAGEO != null) && !(Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC == null))
		{
			Font builtinResource = Resources.GetBuiltinResource<Font>("Arial.ttf");
			Transform transform = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.transform;
			MHIAOKMAGEO = new GameObject("BattlePerformanceGunPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			MHIAOKMAGEO.layer = transform.gameObject.layer;
			MHIAOKMAGEO.transform.SetParent(transform, worldPositionStays: false);
			RectTransform component = MHIAOKMAGEO.GetComponent<RectTransform>();
			MBEPCHBNNJO(component, new Vector2(0f, -20f), new Vector2(410f, 210f));
			MHIAOKMAGEO.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 0.92f);
			Text text = PKDAKJPLAOJ("Title", component, builtinResource, 18, Color.white, TextAnchor.MiddleLeft);
			text.text = "动态单位（人形/支援读取整备室）";
			MELGPMGMEGE(text.rectTransform, new Vector2(14f, -7f), new Vector2(382f, 28f));
			GameObject gameObject = new GameObject("GunIdInput", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(InputField));
			gameObject.layer = MHIAOKMAGEO.layer;
			gameObject.transform.SetParent(component, worldPositionStays: false);
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			MELGPMGMEGE(component2, new Vector2(14f, -39f), new Vector2(145f, 36f));
			Image component3 = gameObject.GetComponent<Image>();
			component3.color = new Color(0.14f, 0.16f, 0.2f, 1f);
			Text text2 = PKDAKJPLAOJ("Text", component2, builtinResource, 17, Color.white, TextAnchor.MiddleLeft);
			COJFAAKFLKH(text2.rectTransform, 10f, 6f);
			Text text3 = PKDAKJPLAOJ("Placeholder", component2, builtinResource, 17, new Color(1f, 1f, 1f, 0.45f), TextAnchor.MiddleLeft);
			text3.text = "人形 ID";
			text3.fontStyle = FontStyle.Italic;
			COJFAAKFLKH(text3.rectTransform, 10f, 6f);
			EFHHBMFAMCE = gameObject.GetComponent<InputField>();
			EFHHBMFAMCE.targetGraphic = component3;
			EFHHBMFAMCE.textComponent = text2;
			EFHHBMFAMCE.placeholder = text3;
			EFHHBMFAMCE.contentType = InputField.ContentType.IntegerNumber;
			EFHHBMFAMCE.lineType = InputField.LineType.SingleLine;
			GameObject gameObject2 = new GameObject("CostumeIdInput", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(InputField));
			gameObject2.layer = MHIAOKMAGEO.layer;
			gameObject2.transform.SetParent(component, worldPositionStays: false);
			RectTransform component4 = gameObject2.GetComponent<RectTransform>();
			MELGPMGMEGE(component4, new Vector2(166f, -39f), new Vector2(103f, 36f));
			Image component5 = gameObject2.GetComponent<Image>();
			component5.color = new Color(0.12f, 0.18f, 0.24f, 1f);
			Text text4 = PKDAKJPLAOJ("Text", component4, builtinResource, 15, Color.white, TextAnchor.MiddleLeft);
			COJFAAKFLKH(text4.rectTransform, 8f, 6f);
			Text text5 = PKDAKJPLAOJ("Placeholder", component4, builtinResource, 14, new Color(1f, 1f, 1f, 0.45f), TextAnchor.MiddleLeft);
			text5.text = "皮肤ID(可选)";
			text5.fontStyle = FontStyle.Italic;
			COJFAAKFLKH(text5.rectTransform, 8f, 6f);
			KMGLBIINMMH = gameObject2.GetComponent<InputField>();
			KMGLBIINMMH.targetGraphic = component5;
			KMGLBIINMMH.textComponent = text4;
			KMGLBIINMMH.placeholder = text5;
			KMGLBIINMMH.contentType = InputField.ContentType.IntegerNumber;
			KMGLBIINMMH.lineType = InputField.LineType.SingleLine;
			GameObject gameObject3 = new GameObject("DeployButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
			gameObject3.layer = MHIAOKMAGEO.layer;
			gameObject3.transform.SetParent(component, worldPositionStays: false);
			RectTransform component6 = gameObject3.GetComponent<RectTransform>();
			MELGPMGMEGE(component6, new Vector2(278f, -39f), new Vector2(118f, 36f));
			Image component7 = gameObject3.GetComponent<Image>();
			component7.color = new Color(0.12f, 0.48f, 0.78f, 1f);
			Button component8 = gameObject3.GetComponent<Button>();
			component8.targetGraphic = component7;
			component8.onClick.AddListener(OLALLEJPKAO);
			Text text6 = PKDAKJPLAOJ("Text", component6, builtinResource, 17, Color.white, TextAnchor.MiddleCenter);
			text6.text = "上阵人形";
			COJFAAKFLKH(text6.rectTransform, 0f, 0f);
			GameObject gameObject4 = new GameObject("EnemyIdInput", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(InputField));
			gameObject4.layer = MHIAOKMAGEO.layer;
			gameObject4.transform.SetParent(component, worldPositionStays: false);
			RectTransform component9 = gameObject4.GetComponent<RectTransform>();
			MELGPMGMEGE(component9, new Vector2(14f, -79f), new Vector2(255f, 36f));
			Image component10 = gameObject4.GetComponent<Image>();
			component10.color = new Color(0.2f, 0.14f, 0.14f, 1f);
			Text text7 = PKDAKJPLAOJ("Text", component9, builtinResource, 17, Color.white, TextAnchor.MiddleLeft);
			COJFAAKFLKH(text7.rectTransform, 10f, 6f);
			Text text8 = PKDAKJPLAOJ("Placeholder", component9, builtinResource, 17, new Color(1f, 1f, 1f, 0.45f), TextAnchor.MiddleLeft);
			text8.text = "输入敌方 ID";
			text8.fontStyle = FontStyle.Italic;
			COJFAAKFLKH(text8.rectTransform, 10f, 6f);
			EBPCINGKIIP = gameObject4.GetComponent<InputField>();
			EBPCINGKIIP.targetGraphic = component10;
			EBPCINGKIIP.textComponent = text7;
			EBPCINGKIIP.placeholder = text8;
			EBPCINGKIIP.contentType = InputField.ContentType.IntegerNumber;
			EBPCINGKIIP.lineType = InputField.LineType.SingleLine;
			EBPCINGKIIP.text = "61141";
			GameObject gameObject5 = new GameObject("AddEnemyButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
			gameObject5.layer = MHIAOKMAGEO.layer;
			gameObject5.transform.SetParent(component, worldPositionStays: false);
			RectTransform component11 = gameObject5.GetComponent<RectTransform>();
			MELGPMGMEGE(component11, new Vector2(278f, -79f), new Vector2(118f, 36f));
			Image component12 = gameObject5.GetComponent<Image>();
			component12.color = new Color(0.72f, 0.22f, 0.18f, 1f);
			Button component13 = gameObject5.GetComponent<Button>();
			component13.targetGraphic = component12;
			component13.onClick.AddListener(MJMDKNHHANH);
			Text text9 = PKDAKJPLAOJ("Text", component11, builtinResource, 17, Color.white, TextAnchor.MiddleCenter);
			text9.text = "添加敌人";
			COJFAAKFLKH(text9.rectTransform, 0f, 0f);
			GameObject gameObject6 = new GameObject("SupportFormationInput", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(InputField));
			gameObject6.layer = MHIAOKMAGEO.layer;
			gameObject6.transform.SetParent(component, worldPositionStays: false);
			RectTransform component14 = gameObject6.GetComponent<RectTransform>();
			MELGPMGMEGE(component14, new Vector2(14f, -119f), new Vector2(255f, 36f));
			Image component15 = gameObject6.GetComponent<Image>();
			component15.color = new Color(0.13f, 0.2f, 0.17f, 1f);
			Text text10 = PKDAKJPLAOJ("Text", component14, builtinResource, 17, Color.white, TextAnchor.MiddleLeft);
			COJFAAKFLKH(text10.rectTransform, 10f, 6f);
			Text text11 = PKDAKJPLAOJ("Placeholder", component14, builtinResource, 16, new Color(1f, 1f, 1f, 0.45f), TextAnchor.MiddleLeft);
			text11.text = "支援小队编队号";
			text11.fontStyle = FontStyle.Italic;
			COJFAAKFLKH(text11.rectTransform, 10f, 6f);
			JBBBNPGDBOG = gameObject6.GetComponent<InputField>();
			JBBBNPGDBOG.targetGraphic = component15;
			JBBBNPGDBOG.textComponent = text10;
			JBBBNPGDBOG.placeholder = text11;
			JBBBNPGDBOG.contentType = InputField.ContentType.IntegerNumber;
			JBBBNPGDBOG.lineType = InputField.LineType.SingleLine;
			uint lKMOLMMJKFB = Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB;
			JBBBNPGDBOG.text = ((lKMOLMMJKFB == 0) ? 1u : lKMOLMMJKFB).ToString();
			GameObject gameObject7 = new GameObject("DeploySupportButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
			gameObject7.layer = MHIAOKMAGEO.layer;
			gameObject7.transform.SetParent(component, worldPositionStays: false);
			RectTransform component16 = gameObject7.GetComponent<RectTransform>();
			MELGPMGMEGE(component16, new Vector2(278f, -119f), new Vector2(118f, 36f));
			Image component17 = gameObject7.GetComponent<Image>();
			component17.color = new Color(0.15f, 0.55f, 0.34f, 1f);
			Button component18 = gameObject7.GetComponent<Button>();
			component18.targetGraphic = component17;
			component18.onClick.AddListener(JAGNLNBJLIC);
			Text text12 = PKDAKJPLAOJ("Text", component16, builtinResource, 17, Color.white, TextAnchor.MiddleCenter);
			text12.text = "上阵支援";
			COJFAAKFLKH(text12.rectTransform, 0f, 0f);
			Text text13 = PKDAKJPLAOJ("GunHint", component, builtinResource, 13, new Color(0.6f, 0.66f, 0.72f, 1f), TextAnchor.MiddleLeft);
			text13.text = "人形默认读整备室数据（含皮肤/武器/技能）；未拥有则用默认数据";
			MELGPMGMEGE(text13.rectTransform, new Vector2(14f, -157f), new Vector2(382f, 22f));
			HMAAIIOEJMG = PKDAKJPLAOJ("Status", component, builtinResource, 14, new Color(0.75f, 0.8f, 0.85f, 1f), TextAnchor.MiddleLeft);
			HMAAIIOEJMG.text = "切换主/副战场后选格；支援填小队编队号（非小队ID），整队上阵";
			MELGPMGMEGE(HMAAIIOEJMG.rectTransform, new Vector2(14f, -181f), new Vector2(382f, 24f));
			MHIAOKMAGEO.transform.SetAsLastSibling();
		}
	}

	private static void MELGPMGMEGE(RectTransform AJCPPGBMDJO, Vector2 KFLDKEJAGNM, Vector2 MICLJJNHJEA)
	{
		AJCPPGBMDJO.anchorMin = new Vector2(0f, 1f);
		AJCPPGBMDJO.anchorMax = new Vector2(0f, 1f);
		AJCPPGBMDJO.pivot = new Vector2(0f, 1f);
		AJCPPGBMDJO.anchoredPosition = KFLDKEJAGNM;
		AJCPPGBMDJO.sizeDelta = MICLJJNHJEA;
	}

	public JANBGGKIOBC(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		LEADNIFHFPD = CEKBLCKNGPI(LHENFEFLINE: false);
		JDMEAEJNFII(LEADNIFHFPD.EMLACPILNKI());
		BFNMHCFDELN = JNPLIJFMHMB.eLoading;
	}

	private bool GHHINIDBNIE(out NCNLJOAEJGK NOLEJPEIMPJ, out int PFNPEEJGDCC, out string DKMPBDOFJNA)
	{
		NOLEJPEIMPJ = Singleton<OGNDAJIEOHA>.Instance.JEGKFCOOABH;
		PFNPEEJGDCC = 0;
		if (NOLEJPEIMPJ == null)
		{
			DKMPBDOFJNA = "请先在场景中点击选择出生地格";
			return false;
		}
		MOCCCNLKKBG mOCCCNLKKBG = LEADNIFHFPD.EMLACPILNKI().NKGFNBPBCGI<MOCCCNLKKBG>();
		PJMCJFAEDFP pJMCJFAEDFP = mOCCCNLKKBG?.HEKPCLACADD(NOLEJPEIMPJ);
		if (pJMCJFAEDFP == null || !pJMCJFAEDFP.BJLHJLFKMMM(NOLEJPEIMPJ))
		{
			DKMPBDOFJNA = "已选择的地格不属于当前关卡";
			return false;
		}
		PFNPEEJGDCC = mOCCCNLKKBG.CPJBPFPLICC(NOLEJPEIMPJ.GPNEDNDNELJ);
		int num = Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG;
		if (PFNPEEJGDCC != num)
		{
			DKMPBDOFJNA = "当前显示的是" + BCCGGPBHALP(num) + "，请重新点击该战场的出生地格";
			return false;
		}
		DKMPBDOFJNA = null;
		return true;
	}

	private void HOLDMCLBOGI()
	{
		if (NPCADNPBKPK && !CDOBGOIJCDC && LEADNIFHFPD.EMLACPILNKI().NKGFNBPBCGI<HGNAHHMJPDP>() is AHIHNDPHAFC aHIHNDPHAFC)
		{
			aHIHNDPHAFC.FANGKENIJCK();
			aHIHNDPHAFC.PHLIFCFAGCH?.OOJFDJIKOOG();
			CDOBGOIJCDC = true;
			LoggerHelper.Info("[BattlePerformance] 已跳过空阵营 StageStart 演出，动态出生事件可正常播放");
		}
	}

	private static void MBEPCHBNNJO(RectTransform AJCPPGBMDJO, Vector2 KFLDKEJAGNM, Vector2 MICLJJNHJEA)
	{
		AJCPPGBMDJO.anchorMin = new Vector2(0.5f, 1f);
		AJCPPGBMDJO.anchorMax = new Vector2(0.5f, 1f);
		AJCPPGBMDJO.pivot = new Vector2(0.5f, 1f);
		AJCPPGBMDJO.anchoredPosition = KFLDKEJAGNM;
		AJCPPGBMDJO.sizeDelta = MICLJJNHJEA;
	}

	private void OLALLEJPKAO()
	{
		if (!uint.TryParse(EFHHBMFAMCE.text, out var result) || result == 0)
		{
			CINGBNDIAGE("请输入有效的人形 ID", DMABCFMOFHP: false);
			return;
		}
		uint result2 = 0u;
		string text = KMGLBIINMMH?.text?.Trim();
		if (!string.IsNullOrEmpty(text) && (!uint.TryParse(text, out result2) || result2 == 0))
		{
			CINGBNDIAGE("皮肤 ID 无效；留空表示使用整备室当前皮肤", DMABCFMOFHP: false);
			return;
		}
		bool dMABCFMOFHP = BCCOHNPPACK(result, result2, out var DKMPBDOFJNA);
		CINGBNDIAGE(DKMPBDOFJNA, dMABCFMOFHP);
	}

	private static void COJFAAKFLKH(RectTransform AJCPPGBMDJO, float OHEAKKMACPP, float JFCHPPBNLEA)
	{
		AJCPPGBMDJO.anchorMin = Vector2.zero;
		AJCPPGBMDJO.anchorMax = Vector2.one;
		AJCPPGBMDJO.offsetMin = new Vector2(OHEAKKMACPP, JFCHPPBNLEA);
		AJCPPGBMDJO.offsetMax = new Vector2(0f - OHEAKKMACPP, 0f - JFCHPPBNLEA);
	}

	private static void AKLOGBNDFND(IABCJINPGJE EDLHCDFGJPN)
	{
		if (EDLHCDFGJPN == null)
		{
			return;
		}
		List<INNEPKDCCGK> list = new List<INNEPKDCCGK>();
		EDLHCDFGJPN.DODLONLADIJ(list);
		for (int i = 0; i < list.Count; i++)
		{
			HHJMIOFNAOC hHJMIOFNAOC = list.get_Item(i).EEJDOMEICDN.EPLOFHMNLLK;
			if (hHJMIOFNAOC != null)
			{
				HHJMIOFNAOC hHJMIOFNAOC2 = hHJMIOFNAOC.Clone();
				hHJMIOFNAOC2.KGCGOMHGGGG.Clear();
				list.get_Item(i).EEJDOMEICDN.EPLOFHMNLLK = hHJMIOFNAOC2;
			}
		}
	}

	public override void HOKBKJCEMDF()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((byte)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private static bool CPPIPJFAIPE(BPKKMBMFOFD LNLMNNFNDHH)
	{
		if (LNLMNNFNDHH.CFPCMMBCFND == null || LNLMNNFNDHH.NFJPKDAIJOA == null || LNLMNNFNDHH.BFMJLHNJBFD == null)
		{
			return false;
		}
		if (LNLMNNFNDHH.CFPCMMBCFND.IKEKDHBFAEP<CinemachineTrack>() != null)
		{
			return LNLMNNFNDHH.NFJPKDAIJOA.IKEKDHBFAEP<CinemachineTrack>() != null;
		}
		return false;
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
	}

	public override void PPBPGJPKPJB()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((byte)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CINGBNDIAGE(string DKMPBDOFJNA, bool DMABCFMOFHP)
	{
		if (!(HMAAIIOEJMG == null))
		{
			HMAAIIOEJMG.text = DKMPBDOFJNA;
			HMAAIIOEJMG.color = (DMABCFMOFHP ? new Color(0.35f, 0.9f, 0.45f, 1f) : new Color(1f, 0.4f, 0.35f, 1f));
		}
	}

	private bool FJAAIMOJKAK(uint JONOLPJOCKG, out string DKMPBDOFJNA)
	{
		if (DOMPJPPAPBA)
		{
			DKMPBDOFJNA = "支援编队仍在创建中";
			return false;
		}
		if (JNKEPPIDNGA)
		{
			DKMPBDOFJNA = "本次测试已经上阵过支援编队；请重新进入关卡后更换";
			return false;
		}
		if (!CANPHEDDEEM(JONOLPJOCKG, out var GHFCEHFMNMO, out var JLOCIPFFCOB, out var KKOOLBHLHJN, out DKMPBDOFJNA))
		{
			return false;
		}
		DOMPJPPAPBA = true;
		APAMINMHHOE = JONOLPJOCKG;
		MMEKKHAHIPB = Time.realtimeSinceStartup;
		LNHCMCONGEE = false;
		GOFHCIDJNBB = null;
		try
		{
			if (!LNPADGHKLEF.LONNLABCGLP(LEADNIFHFPD.AKKOFPMMLNN, StageSide.Player1, GHFCEHFMNMO, (long CABMHIFLLGP, string PGJKIKKCAPJ) =>
			{
				GOFHCIDJNBB = PGJKIKKCAPJ;
				LNHCMCONGEE = true;
			}))
			{
				throw new InvalidOperationException("战斗逻辑 Core 尚未就绪或支援编队为空");
			}
			DKMPBDOFJNA = $"正在上阵支援编队 {JONOLPJOCKG}「{JLOCIPFFCOB}」，包含 {KKOOLBHLHJN} 支小队";
			return true;
		}
		catch (Exception arg)
		{
			DOMPJPPAPBA = false;
			LoggerHelper.Error($"[BattlePerformance] 支援编队 {JONOLPJOCKG} 提交创建命令异常：{arg}");
			DKMPBDOFJNA = $"支援编队 {JONOLPJOCKG} 上阵命令提交失败，请查看日志";
			return false;
		}
	}

	private void MJMDKNHHANH()
	{
		if (!uint.TryParse(EBPCINGKIIP.text, out var result) || result == 0)
		{
			CINGBNDIAGE("请输入有效的敌方 ID", DMABCFMOFHP: false);
			return;
		}
		bool dMABCFMOFHP = EFGMKOJCLKD(result, out var DKMPBDOFJNA);
		CINGBNDIAGE(DKMPBDOFJNA, dMABCFMOFHP);
	}

	[CompilerGenerated]
	private unsafe void EKBAPNEGJPN(long MGCHOMNCHKJ, string PGJKIKKCAPJ)
	{
		//IL_0003: Expected native int or pointer, but got F8
		//IL_0005: Expected F4, but got I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((float[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = *(sbyte*)(nint)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Unknown opcode: 0xCF*/;
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		NKKIJGDCLGA.PGPEKBDFAJF(MNMDFEKCDNE.transform, PLIAKPIMEOB);
		FMACPHOOEBB();
		AKLOGBNDFND();
		uint num = Math.Max(1u, PLIAKPIMEOB.EOKOKEOPBGK);
		StageBattle stageBattle = new StageBattle
		{
			Id = BitConverter.ToInt64(Guid.NewGuid().ToByteArray(), 0),
			StcStageId = PLIAKPIMEOB.IHCHOJFOAAJ,
			StageClass = (INMIOHIAHLM)PLIAKPIMEOB.BDJMJJMOJBK,
			RandomSeed = DateTimeOffset.Now.ToUnixTimeSeconds(),
			BattleLevel = num,
			Side = DFPALOMGKIL.Player1,
			ViceBattleInfo = new StageBattle.Types.ViceBattleInfo
			{
				BattleLevel = num
			}
		};
		stageBattle.UserSides[Singleton<AccountNetCmdHandler>.Instance.GetUID()] = DFPALOMGKIL.Player1;
		stageBattle.Camps.Add(new FCLLMKKDFJD
		{
			ABJMHMEFHOE = DFPALOMGKIL.Player1
		});
		stageBattle.Camps.Add(new FCLLMKKDFJD
		{
			ABJMHMEFHOE = DFPALOMGKIL.Player2
		});
		LEADNIFHFPD.BFDANJGANNM(stageBattle.Clone(), (StageOther)null);
		LEADNIFHFPD.BLFPGCKKFLE(stageBattle, null);
		BFNMHCFDELN = JNPLIJFMHMB.eUpdate;
		LoggerHelper.Info($"[BattlePerformance] 空 StageInto 已就绪，等待 StageGun，StageId={PLIAKPIMEOB.BJHIGAPDGBP}，BattleLevel={num}");
	}

	private static Text PKDAKJPLAOJ(string LOFOELMBDBM, Transform NMMILDIJDLE, Font MHKLKGLANFF, int JANPGDKKKIN, Color DEMILDDLMBN, TextAnchor BBKENADMBEK)
	{
		GameObject gameObject = new GameObject(LOFOELMBDBM, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		gameObject.layer = NMMILDIJDLE.gameObject.layer;
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		Text component = gameObject.GetComponent<Text>();
		component.font = MHKLKGLANFF;
		component.fontSize = JANPGDKKKIN;
		component.color = DEMILDDLMBN;
		component.alignment = BBKENADMBEK;
		return component;
	}

	private static bool CANPHEDDEEM(uint JONOLPJOCKG, out PEGMCKGFJHN GHFCEHFMNMO, out string JLOCIPFFCOB, out int KKOOLBHLHJN, out string DKMPBDOFJNA)
	{
		GHFCEHFMNMO = null;
		JLOCIPFFCOB = string.Empty;
		KKOOLBHLHJN = 0;
		uint num = LKPKEOCIFAI.DCFFKEDABGN?.HJEIEMAONMA ?? 0;
		if (num == 0)
		{
			DKMPBDOFJNA = "整备室暂无支援编队数据，请先在整备室配置支援小队";
			return false;
		}
		if (JONOLPJOCKG > num)
		{
			DKMPBDOFJNA = $"支援编队序号超出范围：{JONOLPJOCKG}（可选 1-{num}）";
			return false;
		}
		try
		{
			ALFOOBAFOFO aLFOOBAFOFO = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI((int)JONOLPJOCKG)?.Clone();
			if (aLFOOBAFOFO == null)
			{
				DKMPBDOFJNA = $"没有找到支援编队 {JONOLPJOCKG}，请先在整备室配置支援小队";
				return false;
			}
			Singleton<CHBCOICEBKF>.Instance.IHMCAOJECOH(aLFOOBAFOFO);
			aLFOOBAFOFO.BBCCJFLDOBB();
			JLOCIPFFCOB = aLFOOBAFOFO.NFOHNMBCPAM((int)JONOLPJOCKG);
			GHFCEHFMNMO = new PEGMCKGFJHN
			{
				BOFNDDFNGMD = JONOLPJOCKG,
				MHJJDFIJHEK = 0u,
				FIBJGOPMPBK = new LFDNCDBCDAB(),
				JNOOCBHKNPD = 0u,
				BDFCKFKNCJN = false,
				CBLHHMLLKCE = Math.Max(1u, Singleton<AccountNetCmdHandler>.Instance.GetLevel())
			};
			List<uint> list = aLFOOBAFOFO.FHONKOFAJOB();
			for (int i = 0; i < list.Count; i++)
			{
				GHFCEHFMNMO.FIBJGOPMPBK.OPPJLAANDMD[i + 1] = (int)list.get_Item(i);
			}
			for (int j = 1; j <= KLFLJLFKEHA.GOMKKBPMFPA; j++)
			{
				EIMCGCHFEJM eIMCGCHFEJM = aLFOOBAFOFO.GBAGPFHFPKB(j);
				if (eIMCGCHFEJM != null && eIMCGCHFEJM.HMLOCELPAKD != 0)
				{
					JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(eIMCGCHFEJM.HMLOCELPAKD, ignoreEmpty: true);
					BGEEAGJOFJG bGEEAGJOFJG = aLFOOBAFOFO.HBDKGMAGHGP(j);
					if (dataById == null || bGEEAGJOFJG == null)
					{
						DKMPBDOFJNA = $"支援编队 {JONOLPJOCKG} 的第 {j} 槽数据不完整（小队 {eIMCGCHFEJM.HMLOCELPAKD}）";
						GHFCEHFMNMO = null;
						return false;
					}
					uint num2 = eIMCGCHFEJM.AGICJADEOFP();
					if (num2 == 0)
					{
						List<uint> list2 = eIMCGCHFEJM.DHNKCLMLGLN();
						num2 = ((list2.Count > 0) ? list2.get_Item(0) : 0u);
					}
					GHFCEHFMNMO.HBIMIOOGKMF.Add(new BMGAHDAOKGN
					{
						BJHIGAPDGBP = eIMCGCHFEJM.HMLOCELPAKD,
						AMOOGBFOCCJ = bGEEAGJOFJG.BJHIGAPDGBP,
						BBMCDCFNJII = num2
					});
					GHFCEHFMNMO.JNOOCBHKNPD += aLFOOBAFOFO.IIHAMKCMNFB(j);
					KKOOLBHLHJN++;
				}
			}
			foreach (uint item in aLFOOBAFOFO.FIIBMIKDFLK)
			{
				if (item != 0)
				{
					DJLMPMPJEBI dJLMPMPJEBI = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(item)?.BMHDJIOLBML();
					if (dJLMPMPJEBI != null)
					{
						GHFCEHFMNMO.EJDJJAOGPIC.Add(dJLMPMPJEBI.BJHIGAPDGBP);
					}
				}
			}
			if (KKOOLBHLHJN == 0)
			{
				DKMPBDOFJNA = $"支援编队 {JONOLPJOCKG} 没有配置任何支援小队，请先在整备室配置";
				GHFCEHFMNMO = null;
				return false;
			}
			DKMPBDOFJNA = null;
			return true;
		}
		catch (Exception ex)
		{
			GHFCEHFMNMO = null;
			DKMPBDOFJNA = $"读取支援编队 {JONOLPJOCKG} 失败：{ex.Message}";
			return false;
		}
	}

	private void NCLDECBNKBE()
	{
		if (!LABGBKCLCNK)
		{
			return;
		}
		if (!string.IsNullOrEmpty(NHCMGMBPIGO))
		{
			string arg = (PFJPIMCKCPL ? "敌人" : "人形");
			CINGBNDIAGE($"{arg} {MOGAGNHBEJD} 创建失败：{NHCMGMBPIGO}", DMABCFMOFHP: false);
			LABGBKCLCNK = false;
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = ((NOEBJOLPJFM == 0L) ? null : Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.EPNMLFLMPJF(NOEBJOLPJFM));
		if (hCMEGELGGDA == null)
		{
			NCNLJOAEJGK nCNLJOAEJGK = LEADNIFHFPD.EMLACPILNKI().NKGFNBPBCGI<MOCCCNLKKBG>().HEKPCLACADD(CGOHDLPNBOP)?.EFNOKNLJFLE(BCPBNADIMNB);
			hCMEGELGGDA = ((nCNLJOAEJGK == null) ? null : (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.OPBKGIGJJMN(nCNLJOAEJGK) as HCMEGELGGDA));
			if (hCMEGELGGDA != null && hCMEGELGGDA.MCGAGLHLLPG != MOGAGNHBEJD)
			{
				hCMEGELGGDA = null;
			}
		}
		if (hCMEGELGGDA != null)
		{
			if (hCMEGELGGDA.JEMOHMDKCNI != null)
			{
				hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = false;
			}
			if (!PFJPIMCKCPL && !HAIKOHIACAF)
			{
				CABDKIHGEDP.GGMBBFPLMHH(LEADNIFHFPD.PLPMIMIMGCB, LEADNIFHFPD.PEMKBPECDED);
				LEADNIFHFPD.Start();
				HAIKOHIACAF = true;
			}
			if (PFJPIMCKCPL)
			{
				CINGBNDIAGE($"已向{BCCGGPBHALP(CGOHDLPNBOP)}添加敌人 {MOGAGNHBEJD}，BattleRole={hCMEGELGGDA.GPNEDNDNELJ}，出生格 {hCMEGELGGDA.BHHDFGNPJGE.GPNEDNDNELJ}", DMABCFMOFHP: true);
				LoggerHelper.Info($"[BattlePerformance] 敌人 {MOGAGNHBEJD} 已通过 StageEnemy 创建，战场={CGOHDLPNBOP}，BattleRole={hCMEGELGGDA.GPNEDNDNELJ}，出生格={hCMEGELGGDA.BHHDFGNPJGE.GPNEDNDNELJ}");
			}
			else
			{
				IEDNFPBNMIE = hCMEGELGGDA;
				CINGBNDIAGE($"已上阵人形 {MOGAGNHBEJD}，皮肤 {CKDOBGOIDEN}，BattleRole={hCMEGELGGDA.GPNEDNDNELJ}；等待可操作", DMABCFMOFHP: true);
				LoggerHelper.Info($"[BattlePerformance] 人形 {MOGAGNHBEJD} 已通过 StageGun 创建 BattleRole={hCMEGELGGDA.GPNEDNDNELJ}，出生格={hCMEGELGGDA.BHHDFGNPJGE.GPNEDNDNELJ}");
			}
			LABGBKCLCNK = false;
		}
		else if (Time.realtimeSinceStartup - DDJBELLBLBF > 10f)
		{
			string arg2 = (PFJPIMCKCPL ? "敌人" : "人形");
			string arg3 = (PFJPIMCKCPL ? "StageEnemy" : "StageGun");
			CINGBNDIAGE($"{arg2} {MOGAGNHBEJD} 的 {arg3} 已下发，但 BattleRole 超时未创建", DMABCFMOFHP: false);
			LABGBKCLCNK = false;
		}
	}

	private unsafe bool BCCOHNPPACK(uint GLMHFKJLMDP, uint NLCJHAFHLMG, out string DKMPBDOFJNA)
	{
		if (LABGBKCLCNK)
		{
			DKMPBDOFJNA = "上一个战斗单位仍在创建中";
			return false;
		}
		if (!GHHINIDBNIE(out var NOLEJPEIMPJ, out var PFNPEEJGDCC, out DKMPBDOFJNA))
		{
			return false;
		}
		if (PFNPEEJGDCC != 0)
		{
			DKMPBDOFJNA = "普通人形只能上阵到主战场；敌人可上阵到当前副战场";
			return false;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) ?? Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(GLMHFKJLMDP);
		bool flag = eOICOPLMKAL == null || eOICOPLMKAL.DHANAGEHHOM == null || eOICOPLMKAL.AFJBHENALFN;
		if (flag)
		{
			eOICOPLMKAL = EOICOPLMKAL.LKGMMCOEACJ(GLMHFKJLMDP);
			PBFKEBDAPEC pBFKEBDAPEC = eOICOPLMKAL?.DHANAGEHHOM?.JPDMBBLKAOK?.CNJPLDLMLKO;
			if (pBFKEBDAPEC != null)
			{
				eOICOPLMKAL.EDCIGNLFJCC = new CCLIEPEBJPB(pBFKEBDAPEC);
			}
		}
		if (eOICOPLMKAL == null || eOICOPLMKAL.DHANAGEHHOM == null)
		{
			DKMPBDOFJNA = $"人形 ID 不存在或默认数据构造失败：{GLMHFKJLMDP}";
			return false;
		}
		if (!LBPBOGFJFOI(eOICOPLMKAL, NLCJHAFHLMG, NOLEJPEIMPJ.GPNEDNDNELJ, out var KFHNHONLCKJ, out var GLDNMEIMCPN, out DKMPBDOFJNA))
		{
			return false;
		}
		uint num = NOLEJPEIMPJ.GPNEDNDNELJ;
		LABGBKCLCNK = true;
		PFJPIMCKCPL = false;
		MOGAGNHBEJD = KFHNHONLCKJ.JKOHLEAJKCF.BJHIGAPDGBP;
		NOEBJOLPJFM = 0L;
		BCPBNADIMNB = num;
		CGOHDLPNBOP = PFNPEEJGDCC;
		CKDOBGOIDEN = GLDNMEIMCPN;
		DDJBELLBLBF = Time.realtimeSinceStartup;
		NHCMGMBPIGO = null;
		EGMAPBGIOEA = false;
		JIFGJJHHDJN = false;
		NENINANIEAJ = null;
		try
		{
			if (!LNPADGHKLEF.BKFPNPHMEHG(LEADNIFHFPD.AKKOFPMMLNN, StageSide.Player1, KFHNHONLCKJ, (long MGCHOMNCHKJ, string PGJKIKKCAPJ) =>
			{
				//IL_0003: Expected native int or pointer, but got F8
				//IL_0005: Expected F4, but got I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = *(sbyte*)(nint)(*(double*)(nint)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0009: Unknown opcode: 0xCF*/;
			}))
			{
				throw new InvalidOperationException("战斗逻辑 Core 尚未就绪");
			}
			MDAJGFEHFCA = Math.Max(MDAJGFEHFCA, (int)KFHNHONLCKJ.JKOHLEAJKCF.CBLHHMLLKCE);
			string text = (flag ? "默认数据" : "整备室数据");
			string text2;
			if (NLCJHAFHLMG != 0)
			{
				text2 = "自定义皮肤";
			}
			else
			{
				text2 = (flag ? "默认皮肤" : "整备室皮肤");
			}
			DKMPBDOFJNA = $"正在上阵人形 {GLMHFKJLMDP}（{text}），{text2} {GLDNMEIMCPN}，出生格 {num}";
			return true;
		}
		catch (Exception arg)
		{
			LABGBKCLCNK = false;
			LoggerHelper.Error($"[BattlePerformance] 人形 {GLMHFKJLMDP} 提交出生命令异常：{arg}");
			DKMPBDOFJNA = $"人形 {GLMHFKJLMDP} 上阵命令提交失败，请查看日志";
			return false;
		}
	}

	[CompilerGenerated]
	private void EDHEKBBJKBO(long CABMHIFLLGP, string PGJKIKKCAPJ)
	{
		GOFHCIDJNBB = PGJKIKKCAPJ;
		LNHCMCONGEE = true;
	}
}
