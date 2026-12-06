using System.Collections.Generic;
using CommonFrameWork;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Timeline;

public class MFBDELOAKJE : FMKCEJCOOJM
{
	private DNJBEJGCEKM KDOAMJNDKFM;

	private GEDOJPFMCMG EHEOJHJICKM;

	private Vector3 DJBLFJKCJLB;

	private List<TimerRootAssets> NGBBEODHLMI = new List<TimerRootAssets>();

	public override NCNLJOAEJGK EFNOKNLJFLE(uint ADGAEJOCILH)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xF2*/;
	}

	public override void DLPNOBMCNHA(CameraLoadMarker KHBGGLIGKEL)
	{
		GEGAANEDIJH.NENHNPOMHCE(KDOAMJNDKFM, KHBGGLIGKEL);
	}

	public override void GMCLLBHDDGA(GDEKFHEBPLB OODGHJHLMFL)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(EHEOJHJICKM.GPNEDNDNELJ);
		if (gEDOJPFMCMG is OAPGPFCGHPA oAPGPFCGHPA)
		{
			oAPGPFCGHPA.MJKGBIBNEHC.BMECJDJCBDP();
		}
		else if (gEDOJPFMCMG is HCMEGELGGDA hCMEGELGGDA)
		{
			hCMEGELGGDA.BMECJDJCBDP();
		}
	}

	public override void PBABPKDMMDF(BOKIHGAIAGG BJNGHCLFJAL)
	{
	}

	public MFBDELOAKJE(GEDOJPFMCMG EBMBKEMFICN, Vector3 AFEANGCIHIP)
	{
		DJBLFJKCJLB = AFEANGCIHIP;
		EHEOJHJICKM = EBMBKEMFICN;
		FOKLFJGDFBB();
	}

	public override string CAGEDEEIJKO(IReadOnlyList<int> EKBAFBDLKFM, string IAAHBOJGJKI, GDEKFHEBPLB OODGHJHLMFL)
	{
		return IAAHBOJGJKI;
	}

	public override void GCOIBHGFMOC()
	{
	}

	public override void FAGHHFMMNLH(BOKIHGAIAGG BJNGHCLFJAL)
	{
		NGBBEODHLMI.Clear();
		base.FAGHHFMMNLH(BJNGHCLFJAL);
		foreach (TrackAsset outputTrack in BJNGHCLFJAL.KPOLCAJCBNO.GetOutputTracks())
		{
			foreach (TimelineClip clip in outputTrack.GetClips())
			{
				if (clip.asset is ProjectileAsset projectileAsset && BJNGHCLFJAL.HMCIPCHCCCH is GFKMDABLMPH gFKMDABLMPH)
				{
					Vector3 vector = BJNGHCLFJAL.HMCIPCHCCCH.HDNOFLPMLOE.JILALONNJLE.MPJKALMKEDE(projectileAsset.Projectile.Route.StartLogicPoint).OPADFCOKLIM;
					if (Mathf.Abs(GLOHNDDICHG.OEOEOIIONHD(gFKMDABLMPH.EJODENNLAPI - vector, BJNGHCLFJAL.HMCIPCHCCCH.HDNOFLPMLOE.JILALONNJLE.KEDKDBNFCJF)) > 90f)
					{
						gFKMDABLMPH.EALEJMLPDDM = true;
					}
				}
			}
		}
	}

	private void FOKLFJGDFBB()
	{
		KDOAMJNDKFM = new DNJBEJGCEKM(545u, null);
		GEDOJPFMCMG iMBDBDFDNLH = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(EHEOJHJICKM.GPNEDNDNELJ);
		KDOAMJNDKFM.HPBNKJPDKIC("SkillAttacker", (object)iMBDBDFDNLH);
		KDOAMJNDKFM.NGKDJOAJPGD = null;
		KDOAMJNDKFM.HPBNKJPDKIC("TriggerTargets", (object)null);
		KDOAMJNDKFM.HPBNKJPDKIC("SkillTargetRole", (object)null);
		KDOAMJNDKFM.HPBNKJPDKIC("SkillTargetPos", (object)DJBLFJKCJLB);
		KDOAMJNDKFM.HPBNKJPDKIC("HurtRolePos", (object)Vector3.zero);
		KDOAMJNDKFM.HPBNKJPDKIC("hurtRoleDir", (object)Quaternion.LookRotation(Vector3.forward));
	}
}
