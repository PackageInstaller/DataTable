using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.Managers;

public sealed class RTManager : Singleton<RTManager>
{
	public const RenderTextureFormat DEFAULT_FORMAT = RenderTextureFormat.Default;

	private RTTracker m_tracker;

	private bool m_lowMemoryHooked;

	private RTTracker Tracker
	{
		get
		{
			if (m_tracker == null)
			{
				m_tracker = new RTTracker();
			}
			EnsureLowMemoryHook();
			return m_tracker;
		}
	}

	public event Action OnLowMemory;

	public event Action OnTierChanged;

	private static Vector2Int GetScreenSize()
	{
		return new Vector2Int(Screen.width, Screen.height);
	}

	public static RenderTexture GetBySize(int width, int height, string owner, bool temp = true, int depthOverride = -1, RenderTextureFormat formatOverride = RenderTextureFormat.Default, ColorSpace colorSpace = ColorSpace.Uninitialized, bool acceptDowngrade = true)
	{
		if (!acceptDowngrade)
		{
			long num = (long)Mathf.Max(1, width) * (long)Mathf.Max(1, height);
			long num2 = RTTierConfig.GetPixels(ERTTier.Tier1);
			if (num > num2)
			{
				throw new ArgumentException($"[RTManager] GetBySize 请求 {width}x{height}（{num} 像素）超过最高档位 {ERTTier.Tier1} 的预算 {num2} 像素，" + "acceptDowngrade=false 不允许降档或等比钳制（owner=" + owner + "）");
			}
			return GetInternal(ERTTier.Tier1, width, height, owner, temp, depthOverride, formatOverride, colorSpace, acceptDowngrade: false);
		}
		return GetInternal(RTTierConfig.MatchTier(width, height), width, height, owner, temp, depthOverride, formatOverride, colorSpace);
	}

	public static RenderTexture GetByCameraSize(string owner, bool temp = true, RenderTextureFormat formatOverride = RenderTextureFormat.Default, ColorSpace colorSpace = ColorSpace.Uninitialized, bool useRecommendSize = false)
	{
		Vector2Int vector2Int = (useRecommendSize ? UniversalRenderPipeline.GetTemporalCaptureRecommendedSize() : UniversalRenderPipeline.GetTemporalCaptureRenderSize());
		int x = vector2Int.x;
		int y = vector2Int.y;
		_ = (long)x * (long)y;
		long num = RTTierConfig.GetPixels(ERTTier.Tier1);
		return GetInternal(RTTierConfig.MatchTier(x, y), x, y, owner, temp, -1, formatOverride, colorSpace, acceptDowngrade: false);
	}

	public static RenderTexture Get(ERTTier tier, string owner, bool temp = true, int depthOverride = -1, RenderTextureFormat formatOverride = RenderTextureFormat.Default, ColorSpace colorSpace = ColorSpace.Uninitialized)
	{
		Vector2Int screenSize = GetScreenSize();
		return GetInternal(tier, screenSize.x, screenSize.y, owner, temp, depthOverride, formatOverride, colorSpace);
	}

	private static RenderTexture GetInternal(ERTTier requestedTier, int width, int height, string owner, bool temp, int depthOverride, RenderTextureFormat format, ColorSpace colorSpace, bool acceptDowngrade = true)
	{
		RTTracker tracker = Singleton<RTManager>.Instance.Tracker;
		ERTTier eRTTier = (acceptDowngrade ? ResolveTierWithinBudget(requestedTier, owner, width, height, depthOverride, format, tracker, colorSpace) : requestedTier);
		RenderTextureDescriptor desc = RTTierConfig.Resolve(eRTTier, width, height, format, colorSpace, !acceptDowngrade);
		if (depthOverride >= 0)
		{
			desc.depthBufferBits = depthOverride;
		}
		string text = BuildRtName(temp ? "Temp" : "Persistent", owner, eRTTier);
		RenderTexture renderTexture;
		if (temp)
		{
			renderTexture = RenderTexture.GetTemporary(desc);
		}
		else
		{
			renderTexture = AssetManager.Instance.NewRenderTexture(text, desc);
			if (renderTexture != null)
			{
				renderTexture.Create();
			}
		}
		if (renderTexture == null)
		{
			MJLog.LogError("[RTManager] 申请 RT 失败：tier={0}, owner={1}, temp={2}", eRTTier, owner, temp);
			return null;
		}
		if (desc.colorFormat != format && !RTTierConfig.IsPlaceholderFormat(format))
		{
			MJLog.LogError("[RTManager] 硬件不支持格式 {0}，已回退为 {1}（tier={2}，{3}x{4}，owner={5}）", format, desc.colorFormat, eRTTier, desc.width, desc.height, owner);
		}
		renderTexture.name = text;
		tracker.TryTrack(renderTexture, owner, eRTTier, temp);
		return renderTexture;
	}

	private static ERTTier ResolveTierWithinBudget(ERTTier tier, string owner, int width, int height, int depth, RenderTextureFormat format, RTTracker tracker, ColorSpace colorSpace)
	{
		ERTTier eRTTier = tier;
		long num = EstimateTierBytes(eRTTier, width, height, depth, format, colorSpace);
		while (eRTTier < ERTTier.Fallback && tracker.TotalBytes + num > RTBudgetConfig.TotalMemoryLimit)
		{
			eRTTier++;
			num = EstimateTierBytes(eRTTier, width, height, depth, format, colorSpace);
		}
		if (eRTTier == tier)
		{
			return eRTTier;
		}
		if (eRTTier >= ERTTier.Fallback)
		{
			MJLog.LogError("[RTManager] 显存预算不足，已降至兜底超低档：请求 {0} → {1}，owner={2}，当前 {3}MB + 预估 {4}MB", tier, eRTTier, owner, (float)(tracker.TotalBytes + num) / 1048576f, RTBudgetConfig.TotalMemoryLimit / 1048576);
		}
		return eRTTier;
	}

	private static long EstimateTierBytes(ERTTier tier, int width, int height, int depthOverride, RenderTextureFormat format, ColorSpace colorSpace)
	{
		RenderTextureDescriptor renderTextureDescriptor = RTTierConfig.Resolve(tier, width, height, format, colorSpace);
		int depth = ((depthOverride >= 0) ? depthOverride : renderTextureDescriptor.depthBufferBits);
		return RTTracker.EstimateMemoryBytes(renderTextureDescriptor.width, renderTextureDescriptor.height, renderTextureDescriptor.colorFormat, depth);
	}

	public static void Release(ref RenderTexture rt)
	{
		if (!(rt == null))
		{
			RTTracker tracker = Singleton<RTManager>.Instance.Tracker;
			RTRecord rTRecord = tracker.FindRecord(rt);
			if (rTRecord != null)
			{
				tracker.Untrack(rt);
				ReleaseBySource(rt, rTRecord.isTemp);
			}
			else
			{
				MJLog.LogError("RTManager.Release: 未登记的 RT name={0} size={1}x{2}，按安全路径释放显存，请检查生命周期", rt.name, rt.width, rt.height);
				rt.Release();
			}
			rt = null;
		}
	}

	public static void MarkPending(RenderTexture rt, string pendingOwner)
	{
		if (!(rt == null))
		{
			Singleton<RTManager>.Instance.Tracker.MarkPending(rt, pendingOwner);
		}
	}

	public static void UnmarkPending(RenderTexture rt)
	{
		if (!(rt == null))
		{
			Singleton<RTManager>.Instance.Tracker.UnmarkPending(rt);
		}
	}

	public static void ReleaseAllPending(string pendingOwner)
	{
		if (string.IsNullOrEmpty(pendingOwner))
		{
			return;
		}
		RTTracker tracker = Singleton<RTManager>.Instance.Tracker;
		List<RenderTexture> list = tracker.CollectPending(pendingOwner);
		if (list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			RenderTexture renderTexture = list.get_Item(i);
			bool flag = tracker.FindRecord(renderTexture)?.isTemp ?? true;
			if (!flag)
			{
				MJLog.LogError("[RTManager] 兜底销毁持久 RT「{0}」，请检查该业务的释放逻辑", renderTexture.name);
			}
			if (tracker.Untrack(renderTexture))
			{
				ReleaseBySource(renderTexture, flag);
			}
		}
	}

	public static void NotifyTierChanged()
	{
		if (Singleton<RTManager>.isInstanced)
		{
			Singleton<RTManager>.Instance.OnTierChanged?.Invoke();
		}
	}

	public override void Dispose()
	{
		if (m_tracker != null)
		{
			_ = m_tracker.Count;
			_ = 0;
		}
		if (m_lowMemoryHooked)
		{
			Application.lowMemory -= HandleLowMemory;
			m_lowMemoryHooked = false;
		}
		m_tracker = null;
		base.Dispose();
	}

	private void EnsureLowMemoryHook()
	{
		if (!m_lowMemoryHooked)
		{
			Application.lowMemory += HandleLowMemory;
			m_lowMemoryHooked = true;
		}
	}

	private void HandleLowMemory()
	{
		_ = Tracker;
		OnLowMemory?.Invoke();
	}

	private static void ReleaseBySource(RenderTexture rt, bool isTemp)
	{
		if (!(rt == null))
		{
			if (!isTemp)
			{
				rt.Release();
				AssetManager.Instance.DestroyNewAsset(rt);
			}
			else
			{
				RenderTexture.ReleaseTemporary(rt);
			}
		}
	}

	private static string BuildRtName(string kind, string owner, ERTTier tier)
	{
		return $"[RT][{kind}][{tier}]{owner}";
	}
}
