using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public abstract class APHFKCMIALK : NJAHFIIIBEB.KNNNIENEKNF, DBHGHBPDJLL
{
	protected FBMILMFLJFI.ICBDFCLCDCG OAFPJILGJFG;

	private float DEILPFDJMLK;

	public float NBDEHPJFELO => DEILPFDJMLK;

	protected abstract void HPEMFOAJBLD();

	public override void DGFCIHCNDKP()
	{
		LoggerHelper.Info($"[{OAFPJILGJFG.ILCBHCICCNI}] Load Scene Task:{GetType()}({IKGLCCPIDLH()}) Start");
		try
		{
			HPEMFOAJBLD();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[{OAFPJILGJFG.ILCBHCICCNI}] 场景加载异常 OnExecute Task:{GetType()} Error：{arg}");
		}
	}

	protected virtual void LKOLLIOIEBI()
	{
	}

	public override void Update()
	{
		try
		{
			LKOLLIOIEBI();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[{OAFPJILGJFG.ILCBHCICCNI}] 场景加载异常 OnUpdate Task:{GetType()} Error：{arg}");
		}
	}

	public override void Clear()
	{
		base.Clear();
		OAFPJILGJFG = null;
	}

	public void NALMLFBHNBK()
	{
		try
		{
			EANFJGHKCNK();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[{OAFPJILGJFG.ILCBHCICCNI}] 场景加载异常 OnRecycle Task:{GetType()} Error：{arg}");
		}
		Clear();
	}

	public float KCOGMHAFCME()
	{
		if (CHBHOPHEGHL())
		{
			return NBDEHPJFELO;
		}
		if (!PCEGKJEEPBI.LEODJPDDNKK(IKGLCCPIDLH()))
		{
			return 0f;
		}
		return Mathf.Clamp01(PCJJKIHNMGO() * NBDEHPJFELO);
	}

	protected virtual void PFHHDCLAEDL()
	{
	}

	public override void LCJPHCHEHGO()
	{
		base.LCJPHCHEHGO();
	}

	public NJAHFIIIBEB.KNNNIENEKNF PEEKCGBNGIF(AJEEMIAPBIE JPGKOJEIKCO, FBMILMFLJFI.ICBDFCLCDCG IAFDJEGAPCB, float NGMFCEMLNPN = 0f)
	{
		LPGHBBNLIFA(JPGKOJEIKCO);
		OAFPJILGJFG = IAFDJEGAPCB;
		DEILPFDJMLK = NGMFCEMLNPN;
		try
		{
			PFHHDCLAEDL();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[{OAFPJILGJFG.ILCBHCICCNI}] 场景加载异常 OnExecute Task:{GetType()} Error：{arg}");
		}
		return this;
	}

	public override void IGLHALBFJMC()
	{
		Singleton<DAKEBNIBNDP>.Instance.GIAOFNMGONF.NALMLFBHNBK((object)this);
	}

	public void GCOIBHGFMOC()
	{
	}

	protected abstract float PCJJKIHNMGO();

	protected abstract void EANFJGHKCNK();
}
