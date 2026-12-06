using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class MIDCHPOCOAJ : MDOOOEFIHNC, DCGFONBNBAC
{
	public enum IIFMFDHDHHP
	{
		Idle = 1,
		Drag,
		Move,
		Skill,
		Stun,
		StartDash,
		Dash,
		EndDash,
		Die,
		Final
	}

	public uint IMMJDDPMPDO;

	public IIFMFDHDHHP BHNDPDHFOFL;

	public AKJAHNFLLBL GKHFIMHFEOP;

	public float JCGNCIJIMFN;

	public List<KOHBNEOHIPJ.APDDHANMPEF> EHKHDKBIIGH = new List<KOHBNEOHIPJ.APDDHANMPEF>();

	private float GCNFBCDOOGI;

	private KOHBNEOHIPJ.APDDHANMPEF NKACNJNHLPE;

	public uint KPPMGLIFBPL => GKHFIMHFEOP.JJHIEGJDPCP;

	public string MOLMKCBPIAH => INPCDELNIBI()?.MOLMKCBPIAH.EFBNCCHMFCE ?? IMMJDDPMPDO.ToString();

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	public override void EEOPEAFLOCC()
	{
		KDKIIMDDIBM<HPKFHINNGDB>();
		KDKIIMDDIBM<CEPLGABIMLC>();
		KDKIIMDDIBM<KOLKCGIIHIP>();
		KDKIIMDDIBM<KOHBNEOHIPJ>();
		KDKIIMDDIBM<HNGKMMECGEF>();
		KDKIIMDDIBM<GFHPAIOHGLI>();
		KDKIIMDDIBM<NICAAEKOAJN>();
		KDKIIMDDIBM<HDNLDKLHGEH>();
		KDKIIMDDIBM<EFEOGLDKDEB>();
	}

	public PICCAADLCED INPCDELNIBI()
	{
		return LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(IMMJDDPMPDO);
	}

	public void HOJOIHKJBIN(int CMIJCFHPPEM)
	{
		MIDCHPOCOAJ mIDCHPOCOAJ = null;
		KOHBNEOHIPJ.APDDHANMPEF aPDDHANMPEF = null;
		if (EHKHDKBIIGH.Count <= 0)
		{
			KOHBNEOHIPJ kOHBNEOHIPJ = HFDJAMHIMAA<KOHBNEOHIPJ>();
			EHKHDKBIIGH.Add(kOHBNEOHIPJ.KOOOJJNOIMJ(EEDMAIKFGPE.Skill_2));
			EHKHDKBIIGH.Add(kOHBNEOHIPJ.KOOOJJNOIMJ(EEDMAIKFGPE.Skill_1));
			EHKHDKBIIGH.Add(kOHBNEOHIPJ.KOOOJJNOIMJ(EEDMAIKFGPE.Attack));
		}
		for (int i = 0; i < EHKHDKBIIGH.Count; i++)
		{
			KOHBNEOHIPJ.APDDHANMPEF aPDDHANMPEF2 = EHKHDKBIIGH.get_Item(i);
			if (aPDDHANMPEF2 != null && aPDDHANMPEF2.CMIJCFHPPEM == CMIJCFHPPEM && aPDDHANMPEF2.HDGHMAOGEDP())
			{
				AIDOIOPOLOD aIDOIOPOLOD = aPDDHANMPEF2.FAMPFDMHIFL();
				if (aIDOIOPOLOD != null && aIDOIOPOLOD.PLDNADKNAIA?.Length > 0)
				{
					mIDCHPOCOAJ = Singleton<CCIBFPNNJGO>.Instance.DDDIEPGEELJ(this, aIDOIOPOLOD.PLDNADKNAIA[0], MNABFIDFKBC: true);
				}
				if (mIDCHPOCOAJ != null)
				{
					aPDDHANMPEF = aPDDHANMPEF2;
					break;
				}
			}
		}
		if (aPDDHANMPEF != null)
		{
			KACFPMJMCIL kACFPMJMCIL = aPDDHANMPEF.DFHBJFMABCE();
			if (kACFPMJMCIL == null)
			{
				return;
			}
			int bNLFCPKNLMH = (int)DLPLGNHPJKE.OBMBLPHCNOB(this, mIDCHPOCOAJ, kACFPMJMCIL.FMDDONDECMJ);
			bNLFCPKNLMH = CCIBFPNNJGO.JBEAHFDLHAI(this, bNLFCPKNLMH);
			uint num = DLPLGNHPJKE.NDBEAIKIAEE(KPPMGLIFBPL, mIDCHPOCOAJ.KPPMGLIFBPL);
			HNGKMMECGEF hNGKMMECGEF = HFDJAMHIMAA<HNGKMMECGEF>();
			if (num <= bNLFCPKNLMH)
			{
				IIHMKDNGOAA.transform.rotation = Quaternion.LookRotation(mIDCHPOCOAJ.IIHMKDNGOAA.position - IIHMKDNGOAA.position);
				aPDDHANMPEF.AAHLMJMJLOG(mIDCHPOCOAJ);
				NKACNJNHLPE = null;
				return;
			}
			NKACNJNHLPE = aPDDHANMPEF;
			if (!((HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(OAHBCEPFCAL.Move_forbid) ?? 0f) > 0f))
			{
				Singleton<CCIBFPNNJGO>.Instance.AMBMGOFJCBB(out var BILMEBKBMAE, KPPMGLIFBPL, mIDCHPOCOAJ.KPPMGLIFBPL, bNLFCPKNLMH);
				uint jJHIEGJDPCP = hNGKMMECGEF.CGGBHPDECMG(BILMEBKBMAE);
				GKHFIMHFEOP.NMHPJGKAJGK = null;
				AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(jJHIEGJDPCP);
				aKJAHNFLLBL.NMHPJGKAJGK = this;
				GKHFIMHFEOP = aKJAHNFLLBL;
			}
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < EHKHDKBIIGH.Count; j++)
			{
				stringBuilder.Append($"[{EHKHDKBIIGH.get_Item(j)?.CMIJCFHPPEM}]");
			}
		}
	}

	public override void ALFEAOLLACP()
	{
	}

	public void LFDOPFOJFNM(StringBuilder PPONOKJECGK)
	{
		PPONOKJECGK.Append("[").Append(MOLMKCBPIAH).Append("]");
		HNGKMMECGEF hNGKMMECGEF = HFDJAMHIMAA<HNGKMMECGEF>();
		if (hNGKMMECGEF != null)
		{
			PPONOKJECGK.Append($" 位置:{KPPMGLIFBPL}");
		}
		PPONOKJECGK.AppendLine().AppendLine("技能:");
		KOHBNEOHIPJ kOHBNEOHIPJ = HFDJAMHIMAA<KOHBNEOHIPJ>();
		if (kOHBNEOHIPJ != null)
		{
			foreach (KeyValuePair<EEDMAIKFGPE, KOHBNEOHIPJ.APDDHANMPEF> item in kOHBNEOHIPJ.GOAGGEKDGLB())
			{
				KOHBNEOHIPJ.APDDHANMPEF value = item.Value;
				PPONOKJECGK.Append($"{(global::CMGGOFEDIIJ<EEDMAIKFGPE>.AOGICOKKCMM(value.BDGFOHHAONG))}:{value.CMIJCFHPPEM}").Append($" CD:{value.DFFCPEGLCKA():F1}s 剩余CD:{value.BEKHOMNAEMO():F1}s").AppendLine();
			}
		}
		Singleton<CCIBFPNNJGO>.Instance.ILIBBEBCDEH(PPONOKJECGK, HFDJAMHIMAA<KOLKCGIIHIP>());
		PPONOKJECGK.AppendLine().AppendLine("属性(过滤了数值为0的):");
		CEPLGABIMLC cEPLGABIMLC = HFDJAMHIMAA<CEPLGABIMLC>();
		if (cEPLGABIMLC == null)
		{
			return;
		}
		foreach (KeyValuePair<OAHBCEPFCAL, MECLECLGJHN> item2 in cEPLGABIMLC.OILJKMBDHLO)
		{
			float num = cEPLGABIMLC.MGHIHCGBACM(item2.Key);
			float num2 = cEPLGABIMLC.OPODKNHGLMD(item2.Key);
			if (num != 0f || num2 != 0f)
			{
				PPONOKJECGK.Append($"[{(global::CMGGOFEDIIJ<OAHBCEPFCAL>.AOGICOKKCMM(item2.Key))}]  基础值:{num:F1}  当前值:{num2:F1}").AppendLine();
			}
		}
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		if (BHNDPDHFOFL != IIFMFDHDHHP.Die)
		{
			CEPLGABIMLC cEPLGABIMLC = HFDJAMHIMAA<CEPLGABIMLC>();
			if (cEPLGABIMLC != null)
			{
				bool flag = cEPLGABIMLC.JOKJKBCBJAG(OAHBCEPFCAL.Move_forbid) > 0f;
				bool flag2 = cEPLGABIMLC.JOKJKBCBJAG(OAHBCEPFCAL.Skill_forbid) > 0f;
				bool flag3 = cEPLGABIMLC.JOKJKBCBJAG(OAHBCEPFCAL.Prohibit_Attack) > 0f;
				bool flag4 = flag & flag2 & flag3;
				if (BHNDPDHFOFL == IIFMFDHDHHP.Stun)
				{
					if (!flag4)
					{
						IGGPAILHDAB(ACKOOLJKGCD.OnStunRecover);
					}
				}
				else if (flag4)
				{
					IGGPAILHDAB(ACKOOLJKGCD.OnStun);
				}
			}
		}
		if (BHNDPDHFOFL == IIFMFDHDHHP.Idle && GCNFBCDOOGI + 0.1f < Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK)
		{
			MIDCHPOCOAJ mIDCHPOCOAJ = null;
			KOHBNEOHIPJ.APDDHANMPEF aPDDHANMPEF = null;
			if (EHKHDKBIIGH.Count <= 0)
			{
				KOHBNEOHIPJ kOHBNEOHIPJ = HFDJAMHIMAA<KOHBNEOHIPJ>();
				EHKHDKBIIGH.Add(kOHBNEOHIPJ.KOOOJJNOIMJ(EEDMAIKFGPE.Skill_2));
				EHKHDKBIIGH.Add(kOHBNEOHIPJ.KOOOJJNOIMJ(EEDMAIKFGPE.Skill_1));
				EHKHDKBIIGH.Add(kOHBNEOHIPJ.KOOOJJNOIMJ(EEDMAIKFGPE.Attack));
			}
			for (int i = 0; i < EHKHDKBIIGH.Count; i++)
			{
				KOHBNEOHIPJ.APDDHANMPEF aPDDHANMPEF2 = EHKHDKBIIGH.get_Item(i);
				if (aPDDHANMPEF2 == null || !aPDDHANMPEF2.HDGHMAOGEDP())
				{
					continue;
				}
				if (aPDDHANMPEF2.BDGFOHHAONG == EEDMAIKFGPE.Attack)
				{
					KOHBNEOHIPJ kOHBNEOHIPJ2 = HFDJAMHIMAA<KOHBNEOHIPJ>();
					if (kOHBNEOHIPJ2 == null || kOHBNEOHIPJ2.EPDAFFJOOPF())
					{
						continue;
					}
				}
				AIDOIOPOLOD aIDOIOPOLOD = aPDDHANMPEF2.FAMPFDMHIFL();
				KACFPMJMCIL kACFPMJMCIL = aPDDHANMPEF2.DFHBJFMABCE();
				if (aIDOIOPOLOD != null && aIDOIOPOLOD.PLDNADKNAIA?.Length > 0 && kACFPMJMCIL != null)
				{
					List<MIDCHPOCOAJ> list = Singleton<CCIBFPNNJGO>.Instance.BPLAJCNIEDK(this, aIDOIOPOLOD.PLDNADKNAIA[0], MNABFIDFKBC: true);
					foreach (MIDCHPOCOAJ item in list)
					{
						int bNLFCPKNLMH = (int)DLPLGNHPJKE.OBMBLPHCNOB(this, item, kACFPMJMCIL.FMDDONDECMJ);
						bNLFCPKNLMH = CCIBFPNNJGO.JBEAHFDLHAI(this, bNLFCPKNLMH);
						if (DLPLGNHPJKE.NDBEAIKIAEE(KPPMGLIFBPL, item.KPPMGLIFBPL) > bNLFCPKNLMH)
						{
							if (DLPLGNHPJKE.JMHJBBHKEEC(item.KPPMGLIFBPL, bNLFCPKNLMH))
							{
								mIDCHPOCOAJ = item;
								break;
							}
							continue;
						}
						mIDCHPOCOAJ = ((list.Count > 0) ? list.get_Item(0) : null);
						break;
					}
					if (mIDCHPOCOAJ == null)
					{
						mIDCHPOCOAJ = ((list.Count > 0) ? list.get_Item(0) : null);
					}
				}
				if (mIDCHPOCOAJ != null)
				{
					aPDDHANMPEF = aPDDHANMPEF2;
					break;
				}
			}
			if (aPDDHANMPEF != null)
			{
				KACFPMJMCIL kACFPMJMCIL2 = aPDDHANMPEF.DFHBJFMABCE();
				if (kACFPMJMCIL2 == null)
				{
					return;
				}
				int bNLFCPKNLMH2 = (int)DLPLGNHPJKE.OBMBLPHCNOB(this, mIDCHPOCOAJ, kACFPMJMCIL2.FMDDONDECMJ);
				bNLFCPKNLMH2 = CCIBFPNNJGO.JBEAHFDLHAI(this, bNLFCPKNLMH2);
				uint num = DLPLGNHPJKE.NDBEAIKIAEE(KPPMGLIFBPL, mIDCHPOCOAJ.KPPMGLIFBPL);
				HNGKMMECGEF hNGKMMECGEF = HFDJAMHIMAA<HNGKMMECGEF>();
				if (num <= bNLFCPKNLMH2)
				{
					Vector3 position = mIDCHPOCOAJ.GKHFIMHFEOP.IIHMKDNGOAA.position;
					position.y = IIHMKDNGOAA.position.y;
					Quaternion b = Quaternion.LookRotation(position - IIHMKDNGOAA.position);
					if (Quaternion.Angle(IIHMKDNGOAA.transform.rotation, b) < 1f || mIDCHPOCOAJ == this)
					{
						aPDDHANMPEF.AAHLMJMJLOG(mIDCHPOCOAJ);
					}
					else
					{
						hNGKMMECGEF.BPDALEJBNMO(position);
					}
				}
				else
				{
					if ((HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(OAHBCEPFCAL.Move_forbid) ?? 0f) > 0f)
					{
						return;
					}
					Singleton<CCIBFPNNJGO>.Instance.AMBMGOFJCBB(out var BILMEBKBMAE, KPPMGLIFBPL, mIDCHPOCOAJ.KPPMGLIFBPL, bNLFCPKNLMH2);
					uint jJHIEGJDPCP = hNGKMMECGEF.CGGBHPDECMG(BILMEBKBMAE);
					GKHFIMHFEOP.NMHPJGKAJGK = null;
					AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(jJHIEGJDPCP);
					aKJAHNFLLBL.NMHPJGKAJGK = this;
					GKHFIMHFEOP = aKJAHNFLLBL;
				}
			}
		}
		if (BHNDPDHFOFL == IIFMFDHDHHP.Die && Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK > JCGNCIJIMFN)
		{
			Singleton<CCIBFPNNJGO>.Instance.GOMOEJOBOPC(this);
		}
	}

	private BMGBLAKBGPL PIBDIFHHGNL()
	{
		EEDMAIKFGPE eEDMAIKFGPE = IHIFLPDMCCL();
		if (eEDMAIKFGPE == EEDMAIKFGPE.Skill_1)
		{
			if (BHNDPDHFOFL == IIFMFDHDHHP.StartDash)
			{
				return BMGBLAKBGPL.Skill_1_start;
			}
			if (BHNDPDHFOFL == IIFMFDHDHHP.Dash)
			{
				return BMGBLAKBGPL.Skill_1_loop;
			}
			if (BHNDPDHFOFL == IIFMFDHDHHP.EndDash)
			{
				return BMGBLAKBGPL.Skill_1_end;
			}
		}
		if (eEDMAIKFGPE == EEDMAIKFGPE.Skill_2)
		{
			if (BHNDPDHFOFL == IIFMFDHDHHP.StartDash)
			{
				return BMGBLAKBGPL.Skill_2_start;
			}
			if (BHNDPDHFOFL == IIFMFDHDHHP.Dash)
			{
				return BMGBLAKBGPL.Skill_2_loop;
			}
			if (BHNDPDHFOFL == IIFMFDHDHHP.EndDash)
			{
				return BMGBLAKBGPL.Skill_2_end;
			}
		}
		return BMGBLAKBGPL.Idle;
	}

	public void IKFEKJOELCN(Vector3 DPAELDAPDIF)
	{
		IIHMKDNGOAA.transform.position = DPAELDAPDIF;
	}

	public override void FAGHHFMMNLH()
	{
		IIHMKDNGOAA.gameObject.name = GetType().Name + "-" + IMMJDDPMPDO + "-" + OKNPJEMAEGG;
		HFDJAMHIMAA<HPKFHINNGDB>().GLGDGONNDCH(IMMJDDPMPDO);
		HFDJAMHIMAA<HDNLDKLHGEH>().MMPBIJEPPNK();
		BHNDPDHFOFL = IIFMFDHDHHP.Idle;
		HFDJAMHIMAA<HPKFHINNGDB>().LPPAJJGAGKC(BMGBLAKBGPL.Idle);
		GCNFBCDOOGI = 0f;
		EHKHDKBIIGH.Clear();
	}

	public override void PPDFDNHBAIB()
	{
		EHKHDKBIIGH.Clear();
		GKHFIMHFEOP.NMHPJGKAJGK = null;
		GKHFIMHFEOP = null;
	}

	public EEDMAIKFGPE IHIFLPDMCCL()
	{
		foreach (KOHBNEOHIPJ.APDDHANMPEF item in EHKHDKBIIGH)
		{
			if (item.BDGFOHHAONG != EEDMAIKFGPE.Attack)
			{
				return item.BDGFOHHAONG;
			}
		}
		return EEDMAIKFGPE.Attack;
	}

	public void IKFEKJOELCN(uint HHNJOGBIBIF)
	{
		AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(HHNJOGBIBIF);
		if (aKJAHNFLLBL.NMHPJGKAJGK != null && aKJAHNFLLBL.NMHPJGKAJGK != this)
		{
			LoggerHelper.Error("移动错误 地块已有单位" + HHNJOGBIBIF);
			return;
		}
		if (GKHFIMHFEOP != null)
		{
			GKHFIMHFEOP.NMHPJGKAJGK = null;
		}
		GKHFIMHFEOP = aKJAHNFLLBL;
		GKHFIMHFEOP.NMHPJGKAJGK = this;
		Vector3 position = GKHFIMHFEOP.IIHMKDNGOAA.transform.position;
		IIHMKDNGOAA.transform.position = position;
	}

	public override void MGNDPPLEBDM(ACKOOLJKGCD ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (BHNDPDHFOFL == IIFMFDHDHHP.Die)
		{
			return;
		}
		HPKFHINNGDB hPKFHINNGDB = HFDJAMHIMAA<HPKFHINNGDB>();
		switch (ILCDDLDDHCM)
		{
		case ACKOOLJKGCD.OnStartMove:
			BHNDPDHFOFL = IIFMFDHDHHP.Move;
			hPKFHINNGDB.LPPAJJGAGKC(BMGBLAKBGPL.Walk);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.OnAnyEntityMoving, null, new List<object> { this }));
			break;
		case ACKOOLJKGCD.OnStartDash:
			BHNDPDHFOFL = IIFMFDHDHHP.StartDash;
			hPKFHINNGDB.LPPAJJGAGKC(PIBDIFHHGNL());
			break;
		case ACKOOLJKGCD.OnDash:
			BHNDPDHFOFL = IIFMFDHDHHP.Dash;
			hPKFHINNGDB.LPPAJJGAGKC(PIBDIFHHGNL());
			break;
		case ACKOOLJKGCD.OnDashToTarget:
			BHNDPDHFOFL = IIFMFDHDHHP.EndDash;
			hPKFHINNGDB.LPPAJJGAGKC(PIBDIFHHGNL());
			break;
		case ACKOOLJKGCD.OnStartSkill:
			BHNDPDHFOFL = IIFMFDHDHHP.Skill;
			hPKFHINNGDB.LPPAJJGAGKC(((KOHBNEOHIPJ.APDDHANMPEF)AAIHONDHEGA).PGHIOPLDGKB());
			break;
		case ACKOOLJKGCD.OnDragEntityBegin:
			if (Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE == PCEKHDLEJFP.Preparing && this is EGAEFMHBKFJ)
			{
				BHNDPDHFOFL = IIFMFDHDHHP.Drag;
				hPKFHINNGDB.LPPAJJGAGKC(BMGBLAKBGPL.Drag);
			}
			break;
		case ACKOOLJKGCD.OnDie:
		{
			BHNDPDHFOFL = IIFMFDHDHHP.Die;
			hPKFHINNGDB.LPPAJJGAGKC(BMGBLAKBGPL.Die);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnBuffTriggerCond, null, new FDCMMMEJFPM(ICNBOCJADDK.OnEntityDie, null, new List<object> { this }));
			Animator jODIKCJCEIP = HFDJAMHIMAA<HPKFHINNGDB>().JODIKCJCEIP;
			if (jODIKCJCEIP == null || jODIKCJCEIP.runtimeAnimatorController == null)
			{
				break;
			}
			AnimationClip[] animationClips = jODIKCJCEIP.runtimeAnimatorController.animationClips;
			foreach (AnimationClip animationClip in animationClips)
			{
				if (animationClip.name == "battle_die")
				{
					JCGNCIJIMFN = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK + animationClip.length;
					break;
				}
			}
			IGGPAILHDAB(ACKOOLJKGCD.Died);
			break;
		}
		case ACKOOLJKGCD.OnStun:
			BHNDPDHFOFL = IIFMFDHDHHP.Stun;
			hPKFHINNGDB.LPPAJJGAGKC(BMGBLAKBGPL.Stun);
			break;
		case ACKOOLJKGCD.OnEndMove:
		case ACKOOLJKGCD.OnDragEntityEnd:
		case ACKOOLJKGCD.OnEndSkill:
		case ACKOOLJKGCD.OnStunRecover:
		case ACKOOLJKGCD.OnEndDash:
			BHNDPDHFOFL = IIFMFDHDHHP.Idle;
			hPKFHINNGDB.LPPAJJGAGKC(BMGBLAKBGPL.Idle);
			GCNFBCDOOGI = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK;
			break;
		case ACKOOLJKGCD.OnDragEntity:
		case ACKOOLJKGCD.OnSkillAdd:
		case ACKOOLJKGCD.Died:
		case ACKOOLJKGCD.OnTakeDamage:
		case ACKOOLJKGCD.OnAttrChanged:
		case ACKOOLJKGCD.OnBuffChanged:
			break;
		}
	}
}
