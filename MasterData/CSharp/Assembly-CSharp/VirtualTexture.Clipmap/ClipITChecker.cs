using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture.Clipmap;

public class ClipITChecker
{
	private ClipFileLogger _logger;

	public ClipFileLogger Logger
	{
		get
		{
			return _logger;
		}
		set
		{
			_logger = value;
		}
	}

	public ClipITChecker(ClipFileLogger logger = null)
	{
		_logger = logger;
	}

	private bool CheckITRegion(Color32[] itPixels, int itSize, int itBlockX, int itBlockY, int itBlockW, int itBlockH, byte expectedR, byte expectedG, byte expectedB, byte expectedA, int mip, int worldCoordX, int worldCoordZ, ref int errorCount)
	{
		bool result = true;
		for (int i = 0; i < itBlockH; i++)
		{
			for (int j = 0; j < itBlockW; j++)
			{
				int num = ClipJobUtility.PosMod(itBlockX + j, itSize);
				int num2 = ClipJobUtility.PosMod(itBlockY + i, itSize);
				int num3 = num2 * itSize + num;
				if (num3 < 0 || num3 >= itPixels.Length)
				{
					LogError($"[ClipITChecker] Mip{mip} worldCoord=({worldCoordX},{worldCoordZ}) IT pixel ({num},{num2}) index={num3} out of range");
					errorCount++;
					result = false;
					continue;
				}
				Color32 color = itPixels[num3];
				int b = color.b;
				if (color.r == byte.MaxValue && color.g == byte.MaxValue && color.b == byte.MaxValue && color.a == byte.MaxValue)
				{
					LogWarning($"[ClipITChecker] Mip{mip} worldCoord=({worldCoordX},{worldCoordZ}) IT pixel ({num},{num2}) is empty (all 255)");
				}
				else if (b >= mip && b <= mip && (color.r != expectedR || color.g != expectedG || color.b != expectedB))
				{
					LogError($"[ClipITChecker] Mip{mip} worldCoord=({worldCoordX},{worldCoordZ}) IT pixel ({num},{num2}) RGB mismatch: " + $"got=({color.r},{color.g},{color.b}) expected=({expectedR},{expectedG},{expectedB})");
					errorCount++;
					result = false;
				}
			}
		}
		return result;
	}

	private bool CheckITRegionHasData(Color32[] itPixels, int itSize, int itBlockX, int itBlockY, int itBlockW, int itBlockH)
	{
		for (int i = 0; i < itBlockH; i++)
		{
			for (int j = 0; j < itBlockW; j++)
			{
				int num = ClipJobUtility.PosMod(itBlockX + j, itSize);
				int num2 = ClipJobUtility.PosMod(itBlockY + i, itSize) * itSize + num;
				if (num2 >= 0 && num2 < itPixels.Length && itPixels[num2].a > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckITRegionHasOverrideData(Color32[] itPixels, int itSize, int itBlockX, int itBlockY, int itBlockW, int itBlockH, int currentMip)
	{
		for (int i = 0; i < itBlockH; i++)
		{
			for (int j = 0; j < itBlockW; j++)
			{
				int num = ClipJobUtility.PosMod(itBlockX + j, itSize);
				int num2 = ClipJobUtility.PosMod(itBlockY + i, itSize) * itSize + num;
				if (num2 >= 0 && num2 < itPixels.Length)
				{
					Color32 color = itPixels[num2];
					if (color.a > 0 && color.a - 1 > currentMip)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckMipCoverage(ClipConfigs configs, ClipDatas datas, float3 terrainPos, Color32[] itPixels, int itSize, ref int errorCount)
	{
		NativeArray<ClipPageData> pages = datas.PageDatas.Pages;
		NativeArray<ClipMips> mips = datas.PageDatas.Mips;
		_ = datas.TileDatas.Tiles;
		bool flag = true;
		Log("[ClipITChecker] --- Mip Coverage Check (high mip should override low mip) ---");
		for (int i = 0; i < configs.MaxMip; i++)
		{
			ClipMips clipMips = mips.get_Item(i);
			int loadRange = clipMips.LoadRange;
			int num = configs.PageWorldSize << i;
			int num2 = 1 << i;
			int num3 = (int)math.floor(terrainPos.x / (float)num);
			int num4 = (int)math.floor(terrainPos.z / (float)num);
			for (int j = -loadRange; j <= loadRange; j++)
			{
				for (int k = -loadRange; k <= loadRange; k++)
				{
					int num5 = num3 + j;
					int num6 = num4 + k;
					int num7 = loadRange * 2 + 2;
					int num8 = ClipJobUtility.PosMod(num5, num7);
					int num9 = ClipJobUtility.PosMod(num6, num7);
					int num10 = clipMips.PageOffset + num8 * num7 + num9;
					if (num10 < 0 || num10 >= pages.Length || pages.get_Item(num10).Status != EClipPageStatus.Loaded)
					{
						continue;
					}
					int num11 = ClipJobUtility.PosMod(num5 * num2, itSize);
					int num12 = ClipJobUtility.PosMod(num6 * num2, itSize);
					for (int l = 0; l < num2; l++)
					{
						for (int m = 0; m < num2; m++)
						{
							int num13 = ClipJobUtility.PosMod(num11 + m, itSize);
							int num14 = ClipJobUtility.PosMod(num12 + l, itSize);
							int num15 = num14 * itSize + num13;
							if (num15 >= 0 && num15 < itPixels.Length)
							{
								int b = itPixels[num15].b;
								if (b > i && b >= 0)
								{
									LogError($"[ClipITChecker] Coverage violation: IT pixel ({num13},{num14}) encodedMip={b} " + $"but highMip={i} page at worldCoord=({num5},{num6}) is Loaded. " + "High mip should override low mip data.");
									errorCount++;
									flag = false;
								}
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			Log("[ClipITChecker] Mip Coverage Check: PASSED");
		}
		return flag;
	}

	private void Log(string message)
	{
		if (_logger != null)
		{
			_logger.Log(message);
		}
	}

	private void LogWarning(string message)
	{
		if (_logger != null)
		{
			_logger.LogWarning(message);
		}
	}

	private void LogError(string message)
	{
		if (_logger != null)
		{
			_logger.LogError(message);
		}
	}
}
