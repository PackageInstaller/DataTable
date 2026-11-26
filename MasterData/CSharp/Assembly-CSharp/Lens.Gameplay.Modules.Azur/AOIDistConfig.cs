using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

internal sealed class AOIDistConfig
{
	private const int MonsterProfileCount = 5;

	private const int NpcProfileCount = 2;

	private const int ObjectProfileCount = 8;

	public const int ProfilesPerQuality = 15;

	private const int LODFieldCount = 3;

	public const int UseDefaultFlag = -1;

	public const int NoLODLimit = int.MinValue;

	private readonly ParamReader m_ListReader = new ParamReader();

	private readonly ConstType[] m_AOI2DKeys;

	private readonly ConstType[] m_AOI3DKeys;

	private readonly ConstType[] m_LODKeys;

	private readonly int m_LevelCount;

	private readonly int[] m_Ranges;

	private readonly int[] m_Heights;

	public int[] KiboMonsterLODLv { get; }

	public int[] WorldItemLODLv { get; }

	public int[] HumanoidNPCLODLv { get; }

	public bool HasLODLv => m_LODKeys != null;

	private AOIDistConfig(ConstType[] aoi2DKeys, ConstType[] aoi3DKeys, ConstType[] lodKeys = null)
	{
		m_AOI2DKeys = aoi2DKeys;
		m_AOI3DKeys = aoi3DKeys;
		m_LODKeys = lodKeys;
		m_LevelCount = aoi2DKeys.Length;
		int num = m_LevelCount * 15;
		m_Ranges = new int[num];
		m_Heights = new int[num];
		KiboMonsterLODLv = new int[m_LevelCount];
		WorldItemLODLv = new int[m_LevelCount];
		HumanoidNPCLODLv = new int[m_LevelCount];
	}

	public static AOIDistConfig LoadMobile()
	{
		return new AOIDistConfig(new ConstType[3]
		{
			ConstType.BIG_WORLD_AOI2D_LOW_MOBILE,
			ConstType.BIG_WORLD_AOI2D_MIDDLE_MOBILE,
			ConstType.BIG_WORLD_AOI2D_HIGH_MOBILE
		}, new ConstType[3]
		{
			ConstType.BIG_WORLD_AOI3D_LOW_MOBILE,
			ConstType.BIG_WORLD_AOI3D_MIDDLE_MOBILE,
			ConstType.BIG_WORLD_AOI3D_HIGH_MOBILE
		}, new ConstType[3]
		{
			ConstType.BIG_WORLD_LOD_LOW_MOBILE,
			ConstType.BIG_WORLD_LOD_MIDDLE_MOBILE,
			ConstType.BIG_WORLD_LOD_HIGH_MOBILE
		}).Load();
	}

	public static AOIDistConfig LoadPCFly()
	{
		return new AOIDistConfig(new ConstType[4]
		{
			ConstType.BIG_WORLD_AOI2D_LOW_PCFly,
			ConstType.BIG_WORLD_AOI2D_MIDDLE_PCFly,
			ConstType.BIG_WORLD_AOI2D_HIGH_PCFly,
			ConstType.BIG_WORLD_AOI2D_BEST_PCFly
		}, new ConstType[4]
		{
			ConstType.BIG_WORLD_AOI3D_LOW_PCFly,
			ConstType.BIG_WORLD_AOI3D_MIDDLE_PCFly,
			ConstType.BIG_WORLD_AOI3D_HIGH_PCFly,
			ConstType.BIG_WORLD_AOI3D_BEST_PCFly
		}).Load();
	}

	public static AOIDistConfig LoadPC()
	{
		return new AOIDistConfig(new ConstType[4]
		{
			ConstType.BIG_WORLD_AOI2D_LOW_PC,
			ConstType.BIG_WORLD_AOI2D_MIDDLE_PC,
			ConstType.BIG_WORLD_AOI2D_HIGH_PC,
			ConstType.BIG_WORLD_AOI2D_BEST_PC
		}, new ConstType[4]
		{
			ConstType.BIG_WORLD_AOI3D_LOW_PC,
			ConstType.BIG_WORLD_AOI3D_MIDDLE_PC,
			ConstType.BIG_WORLD_AOI3D_HIGH_PC,
			ConstType.BIG_WORLD_AOI3D_BEST_PC
		}).Load();
	}

	private AOIDistConfig Load()
	{
		for (int i = 0; i < m_LevelCount; i++)
		{
			FillProfileList(i, m_AOI2DKeys[i], TDGameTable.QueryString(m_AOI2DKeys[i]), m_Ranges);
			FillProfileList(i, m_AOI3DKeys[i], TDGameTable.QueryString(m_AOI3DKeys[i]), m_Heights);
			if (m_LODKeys != null)
			{
				FillLODLv(i, m_LODKeys[i], TDGameTable.QueryString(m_LODKeys[i]));
			}
		}
		return this;
	}

	private int ClampLevelIndex(EAOIDistQuality quality)
	{
		if ((int)quality < m_LevelCount)
		{
			return (int)quality;
		}
		return m_LevelCount - 1;
	}

	public int GetRange(EAOIDistQuality quality, int profile)
	{
		return m_Ranges[ClampLevelIndex(quality) * 15 + profile];
	}

	public int GetHeight(EAOIDistQuality quality, int profile)
	{
		return m_Heights[ClampLevelIndex(quality) * 15 + profile];
	}

	public void GetLODLv(EAOIDistQuality quality, out int kiboMonsterLODLv, out int worldItemLODLv, out int humanoidNPCLODLv)
	{
		int num = ClampLevelIndex(quality);
		kiboMonsterLODLv = KiboMonsterLODLv[num];
		worldItemLODLv = WorldItemLODLv[num];
		humanoidNPCLODLv = HumanoidNPCLODLv[num];
	}

	private void FillProfileList(int q, ConstType key, string param, int[] dst)
	{
		int num = q * 15;
		if (string.IsNullOrEmpty(param))
		{
			MJLog.LogError("初始化AOI距离参数有错误, <Game>表未配置 [{0}], 已用低一档配置兜底", key, ELogModule.AOI);
			for (int i = 0; i < 15; i++)
			{
				dst[num + i] = ((q > 0) ? dst[num - 15 + i] : (-1));
			}
			return;
		}
		m_ListReader.SetStr(param, '|');
		int num2 = Mathf.Min(m_ListReader.Count(), 15);
		for (int j = 0; j < num2; j++)
		{
			dst[num + j] = m_ListReader.ReadInt();
		}
		if (num2 < 15)
		{
			MJLog.LogError("初始化AOI距离参数有错误, <Game>表 [{0}] 只配置了 [{1}] 个参数, 应为 [{2}] 个, 缺少的按默认值处理", key, num2, 15, ELogModule.AOI);
			for (int k = num2; k < 15; k++)
			{
				dst[num + k] = -1;
			}
		}
	}

	private void FillLODLv(int q, ConstType key, string rawStr)
	{
		if (string.IsNullOrEmpty(rawStr))
		{
			MJLog.LogError("初始化LODLevel设置有错误, <Game>表未配置 [{0}], 已用低一档配置兜底", key, ELogModule.AOI);
			KiboMonsterLODLv[q] = ((q > 0) ? KiboMonsterLODLv[q - 1] : int.MinValue);
			WorldItemLODLv[q] = ((q > 0) ? WorldItemLODLv[q - 1] : int.MinValue);
			HumanoidNPCLODLv[q] = ((q > 0) ? HumanoidNPCLODLv[q - 1] : int.MinValue);
			return;
		}
		m_ListReader.SetStr(rawStr, '|');
		int num = m_ListReader.Count();
		KiboMonsterLODLv[q] = ((num > 0) ? m_ListReader.ReadInt() : int.MinValue);
		WorldItemLODLv[q] = ((num > 1) ? m_ListReader.ReadInt() : int.MinValue);
		HumanoidNPCLODLv[q] = ((num > 2) ? m_ListReader.ReadInt() : int.MinValue);
		if (num < 3)
		{
			MJLog.LogError("初始化LODLevel设置有错误, <Game>表 [{0}] 只配置了 [{1}] 个参数, 应为 [{2}] 个, 缺少的按不限制处理", key, num, 3, ELogModule.AOI);
		}
	}
}
