#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using cfg;
using cfg.common;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameLevelStaticDataCacheComponent : BaseComponent
{
	private Tables mTabls;

	private BaseGameModeConfigData mModeConfig;

	private SingleGameConfigData mSingleGameConfig;

	private GameModeConst mGameModeConst;

	private Dictionary<EModuleCfgType, OriginalSceneConfigBase> mOriginalSceneConfigDic = new Dictionary<EModuleCfgType, OriginalSceneConfigBase>();

	private Dictionary<Type, IConfig> mIconfigDic = new Dictionary<Type, IConfig>();

	private BDConfigs mBdConfigs;

	private Dictionary<int, SkillCfg> mSkillConfigDic = new Dictionary<int, SkillCfg>();

	private float3 mSceneBoundsMin = new float3(-1000f, -200f, -1000f);

	private float3 mSceneBoundsMax = new float3(1000f, 200f, 1000f);

	public void SetTables(Tables _tables)
	{
		mTabls = _tables;
	}

	public Tables GetTables()
	{
		return mTabls;
	}

	public void SetModeConfig(BaseGameModeConfigData _data)
	{
		if (_data == null)
		{
			Log.Error("[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetModeConfig Error!!! Data Is Null!!!");
			return;
		}
		mModeConfig = _data;
		Log.Publish($"[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetModeConfig Success!!! mModeConfig : {mModeConfig.GameMode}");
	}

	public BaseGameModeConfigData GetModeConfig()
	{
		return mModeConfig;
	}

	public void SetSingleGameConfig(SingleGameConfigData _data)
	{
		if (_data == null)
		{
			Log.Error("[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetSingleGameConfig Error!!! Data Is Null!!!");
			return;
		}
		mSingleGameConfig = _data;
		Log.Publish("[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetSingleGameConfig Success!!!");
	}

	public SingleGameConfigData GetCurSingleGameConfig()
	{
		return mSingleGameConfig;
	}

	public void SetGameModeConst(GameModeConst _const)
	{
		mGameModeConst = _const;
	}

	public GameModeConst GetGameModeConst()
	{
		return mGameModeConst;
	}

	public void SetBdConfigs(BDConfigs _data)
	{
		if (_data == null)
		{
			Log.Warning("[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetBdConfigs Fail!!! Data Is Null!!!");
			return;
		}
		mBdConfigs = _data;
		Log.Publish("[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetBdConfigs Success!!!");
	}

	public BDConfigs GetBdConfigs()
	{
		return mBdConfigs;
	}

	public void SetOriginalSceneConfig(EModuleCfgType _moduleType, OriginalSceneConfigBase _data)
	{
		if (mOriginalSceneConfigDic.ContainsKey(_moduleType))
		{
			Log.Warning($"[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetOriginalSceneConfig Warning!!! Already Has Config Of Module : {_moduleType}， Remove And Add New!!!");
			mOriginalSceneConfigDic.Remove(_moduleType);
		}
		mOriginalSceneConfigDic.Add(_moduleType, _data);
		Log.Publish($"[LevelProcess][DataProcess]GameLevelStaticDataCacheComponent SetOriginalSceneConfig Success!!! EModuleCfgType : 【{_moduleType}】");
	}

	public T GetOriginalSceneConfig<T>(EModuleCfgType _moduleType) where T : OriginalSceneConfigBase
	{
		if (!mOriginalSceneConfigDic.TryGetValue(_moduleType, out OriginalSceneConfigBase value))
		{
			return null;
		}
		if (value is T result)
		{
			return result;
		}
		return null;
	}

	public T GetIConfig<T>(World _world) where T : IConfig
	{
		return GetIConfig<T>(_world, typeof(T));
	}

	public T GetIConfig<T>(World _world, Type _type) where T : IConfig
	{
		if (mIconfigDic.TryGetValue(_type, out IConfig value))
		{
			if (value is T)
			{
				return (T)value;
			}
			mIconfigDic.Remove(_type);
		}
		if (ReflectionUtil.CreateInstance(_type) is IConfig config)
		{
			config.Init(_world);
			mIconfigDic.Add(_type, config);
			return (T)config;
		}
		Log.Error("[DataProcess]GameLevelStaticDataCacheComponent GetIConfig Error!!! CreateNewtype " + _type.FullName + " true but Reflection Null!!! ");
		return default;
	}

	public void SetSceneBounds(float3 _min, float3 _max)
	{
		mSceneBoundsMin = _min;
		mSceneBoundsMax = _max;
		Log.Publish($"GameConfigManager SetSceneBounds _min:{_min},_max:{_max}");
	}

	public float3 GetSceneBoundsMin()
	{
		return mSceneBoundsMin;
	}

	public float3 GetSceneBoundsMax()
	{
		return mSceneBoundsMax;
	}

	public bool TryGetSkillCfg(World world, int skillid, out SkillCfg cfg)
	{
		return mSkillConfigDic.TryGetValue(skillid, out cfg);
	}

	public bool TryAddSkillCfg(World world, PassiveSkill skillInfo, out SkillCfg cfg)
	{
		if (mSkillConfigDic.TryGetValue(skillInfo.Id, out cfg))
		{
			return true;
		}
		cfg = new SkillCfg();
		cfg.Init(world, skillInfo);
		mSkillConfigDic[skillInfo.Id] = cfg;
		return true;
	}

	public override void OnReset()
	{
		Log.Publish("[LevelProcess]GameLevelStaticDataCacheComponent OnReset");
		mModeConfig = null;
		mSingleGameConfig = null;
		mOriginalSceneConfigDic.Clear();
		mIconfigDic.Clear();
		mSkillConfigDic.Clear();
		mTabls = null;
		mGameModeConst = null;
	}
}
