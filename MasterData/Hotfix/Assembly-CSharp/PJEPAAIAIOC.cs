using System.Collections.Generic;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine;

public class PJEPAAIAIOC : IALDMMBIMPE
{
	public enum IEJKCDBPJPD
	{
		TableConfig = 1,
		BossTimeLine,
		InBattle,
		DzCameraFsmSceneShow,
		DzGlobalEventCameraEffect,
		DzFinish,
		AirDrop
	}

	private FogofWarFollowTarget KOJLLCLHHAF;

	private bool NCEADJGHDID;

	private float KCPNHIPCOEC;

	private HashSet<IEJKCDBPJPD> LAJHIFNFNIB = new HashSet<IEJKCDBPJPD>();

	protected override OEPPBAJLEHL ONINIDALKHL => OEPPBAJLEHL.EffecFog;

	protected override bool GGCMJEPFFIN => true;

	protected override void DOOCCEOCFCO()
	{
		if (!(KKBBOCJAIJI == null))
		{
			GameObject pJIBLJBPEAO = INEMMMDIKIL.JOJECJKDEOF(KKBBOCJAIJI, "DzCameraEffectFog");
			KOJLLCLHHAF = INEMMMDIKIL.DGNOIAMIIEE<FogofWarFollowTarget>(pJIBLJBPEAO);
			KOJLLCLHHAF.DAFOBJKFBJG(IMBDBDFDNLH: false);
			if (LKPKEOCIFAI.FNDKCHDODEH.KAMLBIANPHK == 0 || LKPKEOCIFAI.FNDKCHDODEH.MBGDMNPIJAB == 1)
			{
				LAJHIFNFNIB.Add(IEJKCDBPJPD.TableConfig);
			}
			else
			{
				NCEADJGHDID = true;
			}
			Singleton<MessageSystemEx>.Instance.AddListener(1110025u, PJKHFJIADDO);
			Singleton<MessageSystemEx>.Instance.AddListener(1110014u, KGHHLGHHBKG);
		}
	}

	public PJEPAAIAIOC(GameObject GHOGAOMOFMP)
		: base(GHOGAOMOFMP)
	{
	}

	private void IJMDHLJDIHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(KOJLLCLHHAF == null))
		{
			bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
			IEJKCDBPJPD item = (IEJKCDBPJPD)DKMPBDOFJNA.NGKDJOAJPGD;
			if (flag)
			{
				LAJHIFNFNIB.Remove(item);
			}
			else
			{
				LAJHIFNFNIB.Add(item);
			}
			KOJLLCLHHAF.DAFOBJKFBJG(NCEADJGHDID && CDGECNPCONJ());
			KOJLLCLHHAF.FEFCMDCNIAL(KCPNHIPCOEC);
		}
	}

	protected override void PPDFDNHBAIB()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110025u, PJKHFJIADDO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110014u, KGHHLGHHBKG);
		if (KOJLLCLHHAF != null)
		{
			Object.Destroy(KOJLLCLHHAF);
			KOJLLCLHHAF = null;
		}
	}

	private void AANOJBONKLG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(KOJLLCLHHAF == null))
		{
			bool flag = KOJLLCLHHAF.OMENMOBFAGC();
			KOJLLCLHHAF.DAFOBJKFBJG(!flag);
		}
	}

	private bool CDGECNPCONJ()
	{
		return LAJHIFNFNIB.Count == 0;
	}

	protected override void KEINKKPOJNL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1110027u, GAOLPLPGMLO);
		Singleton<MessageSystemEx>.Instance.AddListener(1110021u, AANOJBONKLG);
		Singleton<MessageSystemEx>.Instance.AddListener(1110023u, IJMDHLJDIHK);
	}

	private void KGHHLGHHBKG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is DzCameraSettingData dzCameraSettingData && !(KOJLLCLHHAF == null))
		{
			NCEADJGHDID = dzCameraSettingData.IsEnable;
			KOJLLCLHHAF.DAFOBJKFBJG(NCEADJGHDID && CDGECNPCONJ());
			KCPNHIPCOEC = dzCameraSettingData.Range;
			if (dzCameraSettingData.Range > 0f)
			{
				KOJLLCLHHAF.FEFCMDCNIAL(KCPNHIPCOEC);
			}
		}
	}

	private void GAOLPLPGMLO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Transform transform = (Transform)DKMPBDOFJNA.PGLIFEADPLM;
		if ((bool)transform)
		{
			KOJLLCLHHAF.HCCDCOBLCHG(transform);
		}
	}

	protected override void CHOIAHPHGDP()
	{
		LAJHIFNFNIB.Add(IEJKCDBPJPD.InBattle);
		NCEADJGHDID = false;
		KOJLLCLHHAF.DAFOBJKFBJG(NCEADJGHDID && CDGECNPCONJ());
		KOJLLCLHHAF.FEFCMDCNIAL(KCPNHIPCOEC);
	}

	protected override void KMOJODPFGFL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110027u, GAOLPLPGMLO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110021u, AANOJBONKLG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110023u, IJMDHLJDIHK);
		if ((bool)KOJLLCLHHAF)
		{
			KOJLLCLHHAF.DAFOBJKFBJG(IMBDBDFDNLH: false);
		}
	}

	private void PJKHFJIADDO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(KOJLLCLHHAF == null))
		{
			LAJHIFNFNIB.Add(IEJKCDBPJPD.DzFinish);
			KOJLLCLHHAF.DAFOBJKFBJG(NCEADJGHDID && CDGECNPCONJ());
		}
	}

	protected override void ANBLLGBNHCE()
	{
		LAJHIFNFNIB.Remove(IEJKCDBPJPD.InBattle);
		NCEADJGHDID = true;
		KOJLLCLHHAF.DAFOBJKFBJG(NCEADJGHDID && CDGECNPCONJ());
		KOJLLCLHHAF.FEFCMDCNIAL(KCPNHIPCOEC);
	}
}
