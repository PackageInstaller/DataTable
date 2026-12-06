using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UniRx;
using UnityEngine;

public class PDNBLCLCHDH
{
	protected GameObject BPNAMLNEDMJ;

	protected RectTransform AJCPPGBMDJO;

	protected string LJOKKHADJFE = "ChrTouchEffectV3";

	protected Vector2 OPADFCOKLIM;

	protected float IGGJIGCDGHA;

	protected IDisposable PAABIENMFOC;

	public virtual void MHEEICBDOEE()
	{
		if (null != BPNAMLNEDMJ)
		{
			BPNAMLNEDMJ.SetActive(value: false);
		}
	}

	public virtual void BCHALHMDDGC()
	{
		PAABIENMFOC = Observable.Timer(TimeSpan.FromSeconds(IGGJIGCDGHA)).Subscribe((long EPKAPFGDHLC) =>
		{
			ANHEPEABKHK();
		});
		if (null != BPNAMLNEDMJ)
		{
			BPNAMLNEDMJ.SetActive(value: true);
		}
	}

	protected virtual void FAGHHFMMNLH()
	{
		GBNCDMBLKMC();
	}

	public PDNBLCLCHDH()
	{
		FAGHHFMMNLH();
	}

	public GameObject GBNCDMBLKMC()
	{
		if (null != BPNAMLNEDMJ)
		{
			return BPNAMLNEDMJ;
		}
		BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.ALIEOMDMDBN(LJOKKHADJFE);
		BPNAMLNEDMJ.transform.SetParent(HEJKFDEPOPK.NPPKNPJMJNP.transform);
		BPNAMLNEDMJ.transform.localScale = Vector3.one;
		AJCPPGBMDJO = BPNAMLNEDMJ.GetComponent<RectTransform>();
		return BPNAMLNEDMJ;
	}

	public bool MMFGANLNBLJ()
	{
		if (null != BPNAMLNEDMJ)
		{
			return BPNAMLNEDMJ.activeSelf;
		}
		return false;
	}

	public void PKBKGFGNFBL(Vector2 OPADFCOKLIM, float IGGJIGCDGHA)
	{
		GBNCDMBLKMC();
		if (null == BPNAMLNEDMJ || null == AJCPPGBMDJO)
		{
			return;
		}
		this.OPADFCOKLIM = OPADFCOKLIM;
		this.IGGJIGCDGHA = IGGJIGCDGHA;
		try
		{
			AJCPPGBMDJO.localPosition = OPADFCOKLIM;
		}
		catch (Exception ex)
		{
			LoggerHelper.Info("Set TouchEffect Pos Error:" + ex);
		}
	}

	public virtual void ANHEPEABKHK()
	{
		GBNCDMBLKMC();
		PAABIENMFOC?.Dispose();
		if (null != BPNAMLNEDMJ)
		{
			BPNAMLNEDMJ.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void HOHIHGFAIAD(long EPKAPFGDHLC)
	{
		ANHEPEABKHK();
	}
}
