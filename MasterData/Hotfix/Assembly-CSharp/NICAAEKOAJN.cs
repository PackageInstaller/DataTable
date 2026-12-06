using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class NICAAEKOAJN : KNENPGBDCJE
{
	public bool AJKKOGIDBFC;

	private MIDCHPOCOAJ GDLEOKDBOJD;

	private GPNBDNAILNP NJGKNGAIBJD;

	private List<MIDCHPOCOAJ> PFMIFKCIKHJ = new List<MIDCHPOCOAJ>();

	private Quaternion AODKNNHNBPE;

	private Quaternion HINMOMNPGEA;

	private float IBADOMBCDIJ;

	private float KDLNJLNPEDM;

	private float LAHBOLBDLDM;

	private float GNFHBLBHEBI;

	public void NHMNKCHKFHM(MIDCHPOCOAJ IEELGIJIDAL)
	{
		IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>()?.MGENFCLAJHM((int)NJGKNGAIBJD.JCIJBMOJOCI, KFNJFGGPNCE, NJGKNGAIBJD.NAOJHDDFNNL, ENEANMHCBIP: true);
	}

	public void DACPJNEEAKI()
	{
		foreach (MIDCHPOCOAJ item in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
		{
			if (item.BHNDPDHFOFL != MIDCHPOCOAJ.IIFMFDHDHHP.Die && !PFMIFKCIKHJ.Contains(item) && !(FOCEFNCHCFL(item) >= 1.0392001f) && DLPLGNHPJKE.HBHPMJLBJMM(KFNJFGGPNCE, item))
			{
				if (item == GDLEOKDBOJD)
				{
					JHLNADCADLC();
					EKIPAJLFOMI(item);
				}
				else
				{
					PFMIFKCIKHJ.Add(item);
					NHMNKCHKFHM(item);
				}
			}
		}
	}

	public override void PPDFDNHBAIB()
	{
	}

	public float FOCEFNCHCFL(MIDCHPOCOAJ IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return float.MaxValue;
		}
		return Vector3.Distance(IIHMKDNGOAA.transform.position, IEELGIJIDAL.IIHMKDNGOAA.position);
	}

	public void GIOHGPIKGPK()
	{
		GNFHBLBHEBI = 0f;
		AJKKOGIDBFC = false;
		KFNJFGGPNCE.IKFEKJOELCN(KFNJFGGPNCE.KPPMGLIFBPL);
		LoggerHelper.Info(IIHMKDNGOAA.gameObject.name + "冲撞结束，目标" + KFNJFGGPNCE?.KPPMGLIFBPL);
		IGGPAILHDAB(ACKOOLJKGCD.OnEndDash);
		HFDJAMHIMAA<KOHBNEOHIPJ>()?.EGADOOBAOPG();
	}

	public void JHLNADCADLC()
	{
		KFNJFGGPNCE.IKFEKJOELCN(KFNJFGGPNCE.KPPMGLIFBPL);
		LoggerHelper.Info(IIHMKDNGOAA.gameObject.name + "撞到目标！冲撞结束！目标" + KFNJFGGPNCE?.KPPMGLIFBPL);
		GNFHBLBHEBI = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK + GEHFOMPPFCM(MIDCHPOCOAJ.IIFMFDHDHHP.EndDash);
		IGGPAILHDAB(ACKOOLJKGCD.OnDashToTarget);
	}

	public void LAPODIFMAJB(MIDCHPOCOAJ IEELGIJIDAL, GPNBDNAILNP BLBAOLKJKLI)
	{
		if (IEELGIJIDAL == null)
		{
			LoggerHelper.Info("没有目标 发起冲撞失败");
			return;
		}
		PFMIFKCIKHJ.Clear();
		GDLEOKDBOJD = IEELGIJIDAL;
		HINMOMNPGEA = Quaternion.LookRotation(GDLEOKDBOJD.IIHMKDNGOAA.position - IIHMKDNGOAA.position);
		AODKNNHNBPE = IIHMKDNGOAA.rotation;
		IBADOMBCDIJ = Quaternion.Angle(AODKNNHNBPE, HINMOMNPGEA) / 360f;
		KDLNJLNPEDM = 0f;
		NJGKNGAIBJD = BLBAOLKJKLI;
		AJKKOGIDBFC = true;
		LAHBOLBDLDM = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK + GEHFOMPPFCM(MIDCHPOCOAJ.IIFMFDHDHHP.StartDash);
		IGGPAILHDAB(ACKOOLJKGCD.OnStartDash);
	}

	private string KODPPPPMEDI(MIDCHPOCOAJ.IIFMFDHDHHP DCNCKLOKFJM)
	{
		EEDMAIKFGPE eEDMAIKFGPE = KFNJFGGPNCE.IHIFLPDMCCL();
		if (eEDMAIKFGPE == EEDMAIKFGPE.Skill_1)
		{
			switch (DCNCKLOKFJM)
			{
			case MIDCHPOCOAJ.IIFMFDHDHHP.StartDash:
				return "battle_skill1_start";
			case MIDCHPOCOAJ.IIFMFDHDHHP.Dash:
				return "battle_skill1_loop";
			case MIDCHPOCOAJ.IIFMFDHDHHP.EndDash:
				return "battle_skill1_end";
			}
		}
		if (eEDMAIKFGPE == EEDMAIKFGPE.Skill_2)
		{
			switch (DCNCKLOKFJM)
			{
			case MIDCHPOCOAJ.IIFMFDHDHHP.StartDash:
				return "battle_skill2_start";
			case MIDCHPOCOAJ.IIFMFDHDHHP.Dash:
				return "battle_skill2_loop";
			case MIDCHPOCOAJ.IIFMFDHDHHP.EndDash:
				return "battle_skill2_end";
			}
		}
		return "";
	}

	public override void FAGHHFMMNLH()
	{
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		if (!AJKKOGIDBFC)
		{
			return;
		}
		MIDCHPOCOAJ.IIFMFDHDHHP bHNDPDHFOFL = KFNJFGGPNCE.BHNDPDHFOFL;
		if (bHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die || bHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Stun || KFNJFGGPNCE == null)
		{
			return;
		}
		uint num = DLPLGNHPJKE.MAFLJFGCOKI(KFNJFGGPNCE);
		if (num == 0)
		{
			return;
		}
		if (LAHBOLBDLDM > 0f)
		{
			if (Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK > LAHBOLBDLDM)
			{
				LoggerHelper.Info(IIHMKDNGOAA.name + " - Dash 抬手结束, 开始冲撞");
				LAHBOLBDLDM = 0f;
				IGGPAILHDAB(ACKOOLJKGCD.OnDash);
			}
			return;
		}
		if (GNFHBLBHEBI > 0f)
		{
			if (Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK > GNFHBLBHEBI)
			{
				LoggerHelper.Info(IIHMKDNGOAA.name + " - Dash end 后摇结束, 结束冲撞");
				GIOHGPIKGPK();
			}
			return;
		}
		KFNJFGGPNCE.GKHFIMHFEOP.NMHPJGKAJGK = null;
		AKJAHNFLLBL gKHFIMHFEOP = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(num);
		KFNJFGGPNCE.GKHFIMHFEOP = gKHFIMHFEOP;
		KFNJFGGPNCE.GKHFIMHFEOP.NMHPJGKAJGK = KFNJFGGPNCE;
		if (GDLEOKDBOJD == null || GDLEOKDBOJD.BHNDPDHFOFL == MIDCHPOCOAJ.IIFMFDHDHHP.Die)
		{
			GIOHGPIKGPK();
			return;
		}
		float num2 = HFDJAMHIMAA<CEPLGABIMLC>().JOKJKBCBJAG(OAHBCEPFCAL.Speed);
		float num3 = PHLIBECGKMO * num2 / 100f * 1.0392001f;
		if ((GDLEOKDBOJD.IIHMKDNGOAA.position - IIHMKDNGOAA.position).sqrMagnitude <= num3 * num3)
		{
			IIHMKDNGOAA.position = GDLEOKDBOJD.IIHMKDNGOAA.position;
		}
		else
		{
			IIHMKDNGOAA.position += (GDLEOKDBOJD.IIHMKDNGOAA.position - IIHMKDNGOAA.position).normalized * num3;
		}
		KDLNJLNPEDM += PHLIBECGKMO;
		IIHMKDNGOAA.rotation = Quaternion.Slerp(AODKNNHNBPE, HINMOMNPGEA, Mathf.Min(KDLNJLNPEDM / IBADOMBCDIJ, 1f));
		DACPJNEEAKI();
	}

	private float GEHFOMPPFCM(MIDCHPOCOAJ.IIFMFDHDHHP DCNCKLOKFJM)
	{
		Animator jODIKCJCEIP = HFDJAMHIMAA<HPKFHINNGDB>().JODIKCJCEIP;
		AnimationClip animationClip = null;
		string text = KODPPPPMEDI(DCNCKLOKFJM);
		AnimationClip[] animationClips = jODIKCJCEIP.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip2 in animationClips)
		{
			if (animationClip2.name == text)
			{
				animationClip = animationClip2;
				break;
			}
		}
		return animationClip?.length ?? 0f;
	}

	public void EKIPAJLFOMI(MIDCHPOCOAJ IEELGIJIDAL)
	{
		IEELGIJIDAL.HFDJAMHIMAA<KOLKCGIIHIP>()?.MGENFCLAJHM((int)NJGKNGAIBJD.LPIPABBGODL, KFNJFGGPNCE, NJGKNGAIBJD.EPNOHDDPCCO, ENEANMHCBIP: true);
	}

	public override void EPAEMFLAKDN()
	{
		PFMIFKCIKHJ.Clear();
		AJKKOGIDBFC = false;
		IBADOMBCDIJ = 0f;
		KDLNJLNPEDM = 0f;
		LAHBOLBDLDM = 0f;
		GNFHBLBHEBI = 0f;
	}
}
