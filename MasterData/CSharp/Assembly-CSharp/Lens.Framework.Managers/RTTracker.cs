using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Managers;

public sealed class RTTracker
{
	private readonly List<RTRecord> m_records = new List<RTRecord>(64);

	private long m_totalBytes;

	public int Count => m_records.Count;

	public long TotalBytes => m_totalBytes;

	public bool TryTrack(RenderTexture rt, string owner, ERTTier tier, bool isTemp)
	{
		if (rt == null)
		{
			return false;
		}
		if (FindRecord(rt) != null)
		{
			return true;
		}
		RTRecord rTRecord = new RTRecord
		{
			rt = rt,
			owner = owner,
			tier = tier,
			isTemp = isTemp,
			width = rt.width,
			height = rt.height,
			depth = rt.depth,
			format = rt.format,
			bytes = EstimateMemoryBytes(rt.width, rt.height, rt.format, rt.depth),
			acquireTime = Time.realtimeSinceStartup
		};
		m_records.Add(rTRecord);
		m_totalBytes += rTRecord.bytes;
		CheckBudgets(rTRecord);
		return false;
	}

	public bool Untrack(RenderTexture rt)
	{
		if (rt == null)
		{
			return false;
		}
		for (int i = 0; i < m_records.Count; i++)
		{
			RTRecord rTRecord = m_records.get_Item(i);
			if (rTRecord.Matches(rt))
			{
				m_totalBytes -= rTRecord.bytes;
				m_records.RemoveAt(i);
				return true;
			}
		}
		return true;
	}

	public RTRecord FindRecord(RenderTexture rt)
	{
		if (rt == null)
		{
			return null;
		}
		for (int i = 0; i < m_records.Count; i++)
		{
			if (m_records.get_Item(i).Matches(rt))
			{
				return m_records.get_Item(i);
			}
		}
		return null;
	}

	public bool MarkPending(RenderTexture rt, string pendingOwner)
	{
		RTRecord rTRecord = FindRecord(rt);
		if (rTRecord == null)
		{
			return false;
		}
		rTRecord.pending = true;
		rTRecord.pendingOwner = pendingOwner;
		return true;
	}

	public bool UnmarkPending(RenderTexture rt)
	{
		RTRecord rTRecord = FindRecord(rt);
		if (rTRecord == null)
		{
			return false;
		}
		rTRecord.pending = false;
		rTRecord.pendingOwner = null;
		return true;
	}

	public List<RenderTexture> CollectPending(string pendingOwner)
	{
		List<RenderTexture> list = new List<RenderTexture>();
		for (int i = 0; i < m_records.Count; i++)
		{
			RTRecord rTRecord = m_records.get_Item(i);
			if (rTRecord.pending && rTRecord.pendingOwner == pendingOwner && rTRecord.rt != null)
			{
				list.Add(rTRecord.rt);
			}
		}
		return list;
	}

	public static long EstimateMemoryBytes(int width, int height, RenderTextureFormat format, int depth)
	{
		long num = (long)Mathf.Max(1, width) * (long)Mathf.Max(1, height);
		long num2 = num * GetFormatBytesPerPixel(format);
		long num3 = ((depth > 0) ? (num * ((depth >= 24) ? 4 : 2)) : 0);
		return num2 + num3;
	}

	private static long GetFormatBytesPerPixel(RenderTextureFormat format)
	{
		switch (format)
		{
		case RenderTextureFormat.ARGBHalf:
		case RenderTextureFormat.ARGB64:
		case RenderTextureFormat.RGFloat:
		case RenderTextureFormat.RGInt:
		case RenderTextureFormat.RG32:
		case RenderTextureFormat.RGBAUShort:
			return 8L;
		case RenderTextureFormat.ARGB32:
		case RenderTextureFormat.ARGB2101010:
		case RenderTextureFormat.RGHalf:
		case RenderTextureFormat.RFloat:
		case RenderTextureFormat.RInt:
		case RenderTextureFormat.BGRA32:
		case RenderTextureFormat.RGB111110Float:
		case RenderTextureFormat.RG16:
		case RenderTextureFormat.BGRA10101010_XR:
			return 4L;
		case RenderTextureFormat.RGB565:
		case RenderTextureFormat.ARGB4444:
		case RenderTextureFormat.ARGB1555:
		case RenderTextureFormat.RHalf:
		case RenderTextureFormat.R16:
			return 2L;
		case RenderTextureFormat.R8:
			return 1L;
		case RenderTextureFormat.ARGBFloat:
		case RenderTextureFormat.ARGBInt:
			return 16L;
		default:
			return 4L;
		}
	}

	private void CheckBudgets(RTRecord newRecord)
	{
		_ = m_totalBytes;
		_ = RTBudgetConfig.TotalMemoryLimit;
	}
}
