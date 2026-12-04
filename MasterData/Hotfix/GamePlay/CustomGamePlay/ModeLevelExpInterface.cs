#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

public class ModeLevelExpInterface : IConfig
{
	private VersionList<ModeLevelExp> LevelInfo;

	private World _World;

	public void Init(World world)
	{
		_World = world;
		LevelInfo = new VersionList<ModeLevelExp>();
	}

	public void Reset()
	{
		LevelInfo.Clear();
	}

	public void Clear()
	{
		LevelInfo.Clear();
		LevelInfo = null;
	}

	private void ParseModeLevelExp(int modelId)
	{
		TBModeLevelExp tBModeLevelExp = _World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBModeLevelExp;
		if (tBModeLevelExp == null)
		{
			return;
		}
		foreach (ModeLevelExp data in tBModeLevelExp.DataList)
		{
			if (data.Mode == modelId)
			{
				LevelInfo.Add(data);
			}
		}
		if (LevelInfo.Count >= 2)
		{
			LevelInfo.Sort(CompareByLevel);
		}
	}

	public int GetCurrentLevelUpExp(int modelId, int level)
	{
		if (LevelInfo.Count <= 0)
		{
			ParseModeLevelExp(modelId);
		}
		if (level > 0 && level <= LevelInfo.Count)
		{
			ModeLevelExp modeLevelExp = LevelInfo.get_Item(level - 1);
			if (modeLevelExp != null)
			{
				return modeLevelExp.LevelUpExp;
			}
		}
		Log.Error($"[ModelLevel]  GetCurrentLevelUpExp error not levelExpInfo. level：{level}");
		return 0;
	}

	public int GetCurrentLevel(int modelId, int exp)
	{
		if (LevelInfo.Count <= 0)
		{
			ParseModeLevelExp(modelId);
		}
		int result = 1;
		for (int i = 0; i < LevelInfo.Count; i++)
		{
			if (exp >= LevelInfo.get_Item(i).LevelUpExp)
			{
				int index = math.clamp(i + 1, 1, LevelInfo.Count - 1);
				result = LevelInfo.get_Item(index).Level;
				exp -= LevelInfo.get_Item(i).LevelUpExp;
			}
		}
		return result;
	}

	public float GetCurrentLevelIncreaseRespawnTime(int modelId, int level)
	{
		if (LevelInfo.Count <= 0)
		{
			ParseModeLevelExp(modelId);
		}
		float num = 0f;
		if (level > 0 && level <= LevelInfo.Count)
		{
			for (int i = 0; i < level; i++)
			{
				ModeLevelExp modeLevelExp = LevelInfo.get_Item(i);
				num += modeLevelExp.IncreaseRespawnTime;
			}
			return num;
		}
		return 0f;
	}

	public (int, int, int) GetCurLevelInfo(int modelId, int exp)
	{
		if (LevelInfo.Count <= 0)
		{
			ParseModeLevelExp(modelId);
		}
		int item = 1;
		int item2 = 0;
		for (int i = 0; i < LevelInfo.Count; i++)
		{
			if (exp >= LevelInfo.get_Item(i).LevelUpExp)
			{
				int index = math.clamp(i + 1, 1, LevelInfo.Count - 1);
				item = LevelInfo.get_Item(index).Level;
				exp -= LevelInfo.get_Item(i).LevelUpExp;
				continue;
			}
			item2 = LevelInfo.get_Item(i).LevelUpExp;
			break;
		}
		return (item, exp, item2);
	}

	private int CompareByLevel(ModeLevelExp a, ModeLevelExp b)
	{
		return a.Level.CompareTo(b.Level);
	}
}
