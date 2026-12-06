using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GF.DarKov.Cutscene;

internal sealed class DarKovCutsceneWatchdog : MonoBehaviour
{
	private static DarKovCutsceneWatchdog HIBKCGELMJI;

	private readonly GPOEIGMBKID JGLCHGFPNHL = new GPOEIGMBKID();

	private float DFPFGFPIDFG;

	public Action<float> OnTick;

	public Action OnLateTick;

	public Action OnSweep;

	public Action<HPJBDJAJMHL> OnAbortRequest;

	public Func<bool> IsTakingOverProvider;

	public void LKHDEPDIMGF()
	{
		OnTick = null;
		OnLateTick = null;
		OnSweep = null;
		OnAbortRequest = null;
		IsTakingOverProvider = null;
		JGLCHGFPNHL.GGMBBFPLMHH();
	}

	public static void GCCMABMJBBD()
	{
		if (!(HIBKCGELMJI == null))
		{
			HIBKCGELMJI.LKHDEPDIMGF();
			UnityEngine.Object.Destroy(HIBKCGELMJI.gameObject);
			HIBKCGELMJI = null;
		}
	}

	private void MJKCMEGNFJC(float MDIJHOFAPFM)
	{
		if (JGLCHGFPNHL.EHGMILFHLOA(MDIJHOFAPFM, 0f) != IBGFNPCIFKD.None)
		{
			JGLCHGFPNHL.GGMBBFPLMHH();
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] escape hatch fired -> abort");
			GJBFCFGPBNL(() =>
			{
				OnAbortRequest?.Invoke(HPJBDJAJMHL.EscapeHatch);
			}, "abort-escape");
		}
	}

	public static DarKovCutsceneWatchdog NGHCOKBEAEJ()
	{
		if (HIBKCGELMJI != null)
		{
			return HIBKCGELMJI;
		}
		GameObject gameObject = new GameObject("DarKovCutsceneWatchdog");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		HIBKCGELMJI = gameObject.AddComponent<DarKovCutsceneWatchdog>();
		return HIBKCGELMJI;
	}

	private void Update()
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		try
		{
			OnTick?.Invoke(unscaledDeltaTime);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] watchdog tick failed: {arg}");
		}
		DFPFGFPIDFG += unscaledDeltaTime;
		if (DFPFGFPIDFG >= 1f)
		{
			DFPFGFPIDFG = 0f;
			try
			{
				OnSweep?.Invoke();
			}
			catch (Exception arg2)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] watchdog sweep failed: {arg2}");
			}
		}
		if (IsTakingOverProvider == null || !IsTakingOverProvider())
		{
			JGLCHGFPNHL.GGMBBFPLMHH();
		}
		else
		{
			MJKCMEGNFJC(unscaledDeltaTime);
		}
	}

	private void LateUpdate()
	{
		try
		{
			OnLateTick?.Invoke();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] watchdog lateTick failed: {arg}");
		}
	}

	private static void GJBFCFGPBNL(Action EKKHGACDHMG, string FGFDEEDIBAO)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] watchdog {FGFDEEDIBAO} failed: {arg}");
		}
	}

	[CompilerGenerated]
	private void KFCJPNJGKKO()
	{
		OnAbortRequest?.Invoke(HPJBDJAJMHL.EscapeHatch);
	}

	private void OnDestroy()
	{
		if ((object)HIBKCGELMJI == this)
		{
			HIBKCGELMJI = null;
		}
	}
}
