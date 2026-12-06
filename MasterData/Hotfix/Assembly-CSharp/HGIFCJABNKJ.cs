using System;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class HGIFCJABNKJ
{
	[CompilerGenerated]
	private global::KNKMJFCBJNF<HGIFCJABNKJ> IKAICLENNPP__BackingField;

	public readonly JEDDCELOEPH HLIPHBIPNJE;

	public readonly JEDDCELOEPH.JEEDBIGHHOM GDOKHMHOCKH;

	private JFJNGOIGKHF ILNEIEAKJMH;

	private JEDDCELOEPH.CLFPKNOMCEK[] CPHJMNPNHJH;

	private global::EGPLJDNJKAD<HGIFCJABNKJ> EKAOCDINPMF;

	private bool FPPPIOHACKE;

	private bool KJKLDAGMLKI;

	[CompilerGenerated]
	private Vector3 APOFILDDAEA__BackingField;

	public global::KNKMJFCBJNF<HGIFCJABNKJ> FFFGAJGEOLP
	{
		[CompilerGenerated]
		get
		{
			return IKAICLENNPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKAICLENNPP__BackingField = value;
		}
	}

	public virtual JFJNGOIGKHF PGMDKDCJLPH => ILNEIEAKJMH;

	public bool ECACABAAFDJ
	{
		get
		{
			return FPPPIOHACKE;
		}
		set
		{
			if (FPPPIOHACKE != value)
			{
				FPPPIOHACKE = value;
				if (FFFGAJGEOLP.LNIBOOHEIAD is JEDDCELOEPH.CLFPKNOMCEK cLFPKNOMCEK)
				{
					cLFPKNOMCEK.GBFEFEANGBB(value);
				}
			}
		}
	}

	public bool INKLLJLDMCA
	{
		get
		{
			return KJKLDAGMLKI;
		}
		set
		{
			if (KJKLDAGMLKI != value)
			{
				KJKLDAGMLKI = value;
				if (!value)
				{
					HLIPHBIPNJE.KAFPFDGJLDE(this);
				}
			}
		}
	}

	public Vector3 JHHCDCPEHGA
	{
		[CompilerGenerated]
		get
		{
			return APOFILDDAEA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			APOFILDDAEA__BackingField = value;
		}
	}

	public void OBMNGKAELJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (FFFGAJGEOLP == null)
		{
			return;
		}
		Type type = FFFGAJGEOLP.LNIBOOHEIAD.GetType();
		if (FFFGAJGEOLP.CLOIGAPKOJL(IHIJNGMLPPK.PGLIFEADPLM, (int)IHIJNGMLPPK.GPNEDNDNELJ, IHIJNGMLPPK))
		{
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog))
			{
				if (ECACABAAFDJ)
				{
					LoggerHelper.Info($"[CameraSystem]{GDOKHMHOCKH}Mode-><color=yellow>{type}</color> 处理了消息 <color=yellow>{MBOEHPHDNFD.NGIIINJNJAD(IHIJNGMLPPK.GPNEDNDNELJ)}</color> {IHIJNGMLPPK} frameCount = {Time.frameCount}");
				}
				else
				{
					LoggerHelper.Info($"[CameraSystem]<color=#787878>{GDOKHMHOCKH}Mode->{type} 处理了消息 {MBOEHPHDNFD.NGIIINJNJAD(IHIJNGMLPPK.GPNEDNDNELJ)} {IHIJNGMLPPK} frameCount = {Time.frameCount}</color>");
				}
			}
		}
		else if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog))
		{
			if (ECACABAAFDJ)
			{
				LoggerHelper.Info($"[CameraSystem]{GDOKHMHOCKH}Mode-><color=yellow>{type}</color> 忽略了消息 <color=yellow>{MBOEHPHDNFD.NGIIINJNJAD(IHIJNGMLPPK.GPNEDNDNELJ)}</color> {IHIJNGMLPPK} frameCount = {Time.frameCount}");
			}
			else
			{
				LoggerHelper.Info($"[CameraSystem]<color=#787878>{GDOKHMHOCKH}Mode->{type} 忽略了消息 {MBOEHPHDNFD.NGIIINJNJAD(IHIJNGMLPPK.GPNEDNDNELJ)} {IHIJNGMLPPK} frameCount = {Time.frameCount}</color>");
			}
		}
	}

	public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		FFFGAJGEOLP?.Update(LPEDLCHNPJK, AANEOANGHGB);
	}

	public void KDJGOAOGOLM()
	{
		FFFGAJGEOLP?.KDJGOAOGOLM();
		FFFGAJGEOLP = null;
	}

	public void Start<T>() where T : JEDDCELOEPH.CLFPKNOMCEK
	{
		string lOFOELMBDBM = GDOKHMHOCKH.ToString();
		global::EGPLJDNJKAD<HGIFCJABNKJ> eKAOCDINPMF = EKAOCDINPMF;
		global::LKIEDBJHDOG<HGIFCJABNKJ>[] cPHJMNPNHJH = CPHJMNPNHJH;
		FFFGAJGEOLP = global::KNKMJFCBJNF<HGIFCJABNKJ>.CPHAJOBJLKL(lOFOELMBDBM, this, eKAOCDINPMF, cPHJMNPNHJH);
		FFFGAJGEOLP.Start<T>();
	}

	public virtual float FPHJHJENBMM()
	{
		return ILNEIEAKJMH.BCJBNJOPFAF;
	}

	public virtual Vector3 CFPDNAKDNKH()
	{
		return ILNEIEAKJMH.CFPDNAKDNKH(FNMHDOBGBDN: false);
	}

	public HGIFCJABNKJ(JEDDCELOEPH.JEEDBIGHHOM GDOKHMHOCKH, JEDDCELOEPH HLIPHBIPNJE, global::EGPLJDNJKAD<HGIFCJABNKJ> DPCPNOJGPBI, params JEDDCELOEPH.CLFPKNOMCEK[] BJFADKFHDDO)
	{
		this.HLIPHBIPNJE = HLIPHBIPNJE;
		this.GDOKHMHOCKH = GDOKHMHOCKH;
		CPHJMNPNHJH = BJFADKFHDDO;
		EKAOCDINPMF = DPCPNOJGPBI;
		foreach (JEDDCELOEPH.CLFPKNOMCEK cLFPKNOMCEK in BJFADKFHDDO)
		{
			if (cLFPKNOMCEK is JFJNGOIGKHF)
			{
				ILNEIEAKJMH = cLFPKNOMCEK as JFJNGOIGKHF;
				break;
			}
		}
		if (ILNEIEAKJMH == null && GDOKHMHOCKH != JEDDCELOEPH.JEEDBIGHHOM.Auto)
		{
			Debug.LogError($"{GDOKHMHOCKH} 没有定义支持GlobalOffsetSupport接口的状态！！");
		}
	}

	public virtual Vector3 LBJAPELKOGO()
	{
		return ILNEIEAKJMH.LBJAPELKOGO();
	}

	public virtual void IIEHAIHDCMG(bool KDDEMBMFIMA = false)
	{
		ILNEIEAKJMH?.IIEHAIHDCMG(KDDEMBMFIMA);
	}
}
