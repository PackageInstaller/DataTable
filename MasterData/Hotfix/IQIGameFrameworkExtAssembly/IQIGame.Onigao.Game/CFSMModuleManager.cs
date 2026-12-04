using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Game;

public class CFSMModuleManager : IReusableClass
{
	private ICFSMResLoaderCreater _resLoaderCreater;

	private ICFSMResLoader _resLoader;

	private float _updateMinInterval;

	private float _updateElapsedTime;

	private float _accumulatedDeltaTime;

	private int _frameInterval;

	private int _elapsedFrame;

	private Dictionary<string, CFSMConfig> _cfgDict = new Dictionary<string, CFSMConfig>();

	private Dictionary<object, ConfigurableFSM> _fsms = new Dictionary<object, ConfigurableFSM>();

	private List<ConfigurableFSM> _tempUpdateFSMs = new List<ConfigurableFSM>();

	public uint MaxStore => 10u;

	public bool driveBySelf { get; private set; }

	public bool UpdateByTime => _updateMinInterval > 0f;

	public void Init(ICFSMResLoaderCreater resLoaderCreater, bool driveBySelf)
	{
		_resLoaderCreater = resLoaderCreater;
		_resLoader = resLoaderCreater.CreateLoader();
		this.driveBySelf = driveBySelf;
	}

	public void SetInterval(float updateMinInterval)
	{
		_updateMinInterval = ((updateMinInterval <= 0f) ? 0f : updateMinInterval);
	}

	public void SetInterval(int frameInterval)
	{
		_frameInterval = ((frameInterval <= 0) ? 1 : frameInterval);
	}

	public ConfigurableFSM AddFSM(string path, ICFSMEntity entity)
	{
		CFSMConfig cfg = GetCfg(path);
		if (cfg == null)
		{
			LogGame.LogError("添加状态机失败，找不到配置文件：" + path);
			return null;
		}
		ConfigurableFSM configurableFSM = ClassPool.Get<ConfigurableFSM>();
		configurableFSM.Init(cfg, entity);
		_fsms.Add(entity, configurableFSM);
		return configurableFSM;
	}

	public void RemoveFSM(object entity)
	{
		if (_fsms.Remove(entity, out var value))
		{
			ClassPool.Put(value);
		}
	}

	private CFSMConfig GetCfg(string path)
	{
		if (_cfgDict.TryGetValue(path, out var value))
		{
			return value;
		}
		byte[] array = _resLoader.Load(path);
		if (array == null)
		{
			return null;
		}
		ByteBuf buf = new ByteBuf(array);
		value = new CFSMConfig();
		value.DeSerialize(buf);
		_cfgDict.Add(path, value);
		return value;
	}

	public void OnUpdate(float deltaTime)
	{
		_accumulatedDeltaTime += deltaTime;
		if (UpdateByTime)
		{
			if (_updateMinInterval > 0f)
			{
				_updateElapsedTime += deltaTime;
			}
			if (_updateMinInterval <= 0f || _updateElapsedTime >= _updateMinInterval)
			{
				_updateElapsedTime -= _updateMinInterval;
				InnerUpdate(_accumulatedDeltaTime);
				_accumulatedDeltaTime = 0f;
			}
		}
		else
		{
			_elapsedFrame++;
			if (_elapsedFrame >= _frameInterval)
			{
				_elapsedFrame = 0;
				InnerUpdate(_accumulatedDeltaTime);
				_accumulatedDeltaTime = 0f;
			}
		}
	}

	private void InnerUpdate(float deltaTime)
	{
		_tempUpdateFSMs.Clear();
		foreach (KeyValuePair<object, ConfigurableFSM> fsm in _fsms)
		{
			_tempUpdateFSMs.Add(fsm.Value);
		}
		for (int i = 0; i < _tempUpdateFSMs.Count; i++)
		{
			_tempUpdateFSMs.get_Item(i).Update(deltaTime);
		}
	}

	public void OnReset()
	{
		_tempUpdateFSMs.Clear();
		foreach (KeyValuePair<object, ConfigurableFSM> fsm in _fsms)
		{
			ClassPool.Put(fsm.Value);
		}
		_fsms.Clear();
		_cfgDict.Clear();
		driveBySelf = false;
		ICFSMResLoader resLoader = _resLoader;
		_resLoader = null;
		_resLoaderCreater?.ReleaseLoader(resLoader);
		_resLoaderCreater = null;
		_updateMinInterval = 0f;
		_updateElapsedTime = 0f;
		_accumulatedDeltaTime = 0f;
		_frameInterval = 0;
		_elapsedFrame = 0;
	}
}
