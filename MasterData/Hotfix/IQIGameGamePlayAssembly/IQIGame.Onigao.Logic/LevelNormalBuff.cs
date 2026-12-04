using System;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class LevelNormalBuff : BaseLevelBuff
{
	private ServiceManager _serviceMgr;

	private int _lastTriggerFrame;

	private int _triggeredCount;

	public CfgLevelBuff cfg { get; private set; }

	public override int cid => cfg.Id;

	public override int durationFrame
	{
		get
		{
			if (cfg.Duration > 0)
			{
				return LgLevelConvertUtil.MillisecToFrame(cfg.Duration);
			}
			return -1;
		}
	}

	public override int triggerInterval
	{
		get
		{
			if (cfg.TriggerInverval > 0)
			{
				return LgLevelConvertUtil.MillisecToFrame(cfg.TriggerInverval);
			}
			return -1;
		}
	}

	public float speedRatio
	{
		get
		{
			if (cfg.SpeedRatio > 0)
			{
				return (float)cfg.SpeedRatio / 100f;
			}
			return 1f;
		}
	}

	public override int maxStack => cfg.MaxStack;

	public void Init(BaseLevelFunctionHost host, CfgLevelBuff cfg)
	{
		_host = host;
		this.cfg = cfg;
		if (cfg.Service != null && cfg.Service.Count > 0)
		{
			_serviceMgr = ClassPool.Get<ServiceManager>();
			_serviceMgr.SetHost(_host);
			_serviceMgr.Refresh(cfg.Service);
		}
	}

	public void SetData(int stack, float leftSec)
	{
		base.stack = stack;
		int num = (int)Math.Round(leftSec * 30f);
		_startFrame = _host.region.level.levelFrame + num - durationFrame;
	}

	public override void OnAdd()
	{
		base.OnAdd();
		_lastTriggerFrame = _startFrame;
		if ((byte)cfg.TriggerType == 1)
		{
			TryTriggerService();
		}
	}

	public override void OnRemove()
	{
		base.OnRemove();
		if ((byte)cfg.TriggerType == 3)
		{
			TryTriggerService();
		}
	}

	protected override void OnAddStack(int addValue, bool isManualModify)
	{
		base.OnAddStack(addValue, isManualModify);
		if (addValue > 0)
		{
			_startFrame = _host.region.level.levelFrame;
			if (!isManualModify && (byte)cfg.TriggerType == 1)
			{
				TryTriggerService();
			}
		}
	}

	protected override void OnUpdateIntervalTrigger()
	{
		if ((byte)cfg.TriggerType == 2 && triggerInterval > 0)
		{
			Level level = _host.region.level;
			if (level.levelFrame - _lastTriggerFrame >= triggerInterval)
			{
				_lastTriggerFrame = level.levelFrame;
				TryTriggerService();
			}
		}
	}

	public override bool TryTriggerService(ServiceTriggerType triggerType = ServiceTriggerType.None, object objectParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam))
	{
		if (_serviceMgr == null)
		{
			return false;
		}
		LevelPlayer player = null;
		if (_host is LevelPlayer)
		{
			player = _host as LevelPlayer;
		}
		else if (_host is LevelHero)
		{
			player = (_host as LevelHero).player;
		}
		if (ConditionLevelLogicUtil.Check(cfg.TriggerCondition, _host.region, player, _host as LevelEntity).Item1)
		{
			bool num = cfg.TriggerMaxNumber < 0 || _triggeredCount < cfg.TriggerMaxNumber;
			bool flag = cfg.TriggerProbability >= 100 || _host.region.level.random.randomInt(100) + 1 <= cfg.TriggerProbability;
			bool flag2 = false;
			if (num & flag)
			{
				flag2 = _serviceMgr.TryTrigger(player, triggerType, objectParam, valueTypeParam);
				if (flag2)
				{
					_triggeredCount++;
				}
			}
			if (cfg.TriggerMaxNumber >= 0 && _triggeredCount >= cfg.TriggerMaxNumber)
			{
				isExpired = true;
			}
			return flag2;
		}
		return false;
	}

	public int GetServiceCount()
	{
		return _serviceMgr?.serviceCount ?? 0;
	}

	public int GetServiceCount(ServiceTriggerType triggerType)
	{
		return _serviceMgr?.GetServiceCount(triggerType) ?? 0;
	}

	public override void OnReset()
	{
		base.OnReset();
		cfg = null;
		if (_serviceMgr != null)
		{
			ClassPool.Put(_serviceMgr);
			_serviceMgr = null;
		}
		_lastTriggerFrame = 0;
		_triggeredCount = 0;
	}
}
