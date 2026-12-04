using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class DelayService : BaseLevelEO
{
	private DelayServiceCondition _conditionState;

	private bool _autoRelease;

	private int _execFrame;

	public override uint MaxStore => 50u;

	public bool isExpired { get; set; }

	public LevelServiceUnit serviceUnit { get; private set; }

	public LevelPlayer player { get; private set; }

	public LevelEntity entity => serviceUnit.host as LevelEntity;

	public LevelRegion region => serviceUnit.host?.region ?? player.region;

	public bool isKeyDelay => serviceUnit.isKeyDelay;

	public void Init(int delay, LevelPlayer player, LevelServiceUnit serviceUnit, DelayServiceCondition conditionState, bool autoRelease)
	{
		this.serviceUnit = serviceUnit;
		this.player = player;
		_conditionState = conditionState;
		_autoRelease = autoRelease;
		_execFrame = region.level.levelFrame + delay;
	}

	public void LogicOnUpdate()
	{
		if (!isExpired && region.level.levelFrame >= _execFrame)
		{
			bool isConditionOK = _conditionState switch
			{
				DelayServiceCondition.True => true, 
				DelayServiceCondition.False => false, 
				DelayServiceCondition.Realtime => serviceUnit.CheckCondition(player), 
				_ => false, 
			};
			serviceUnit.Execute(player, isConditionOK);
			isExpired = true;
		}
	}

	public override IPOD GeneratePOD()
	{
		return new DelayServicePOD
		{
			serviceCid = serviceUnit.serviceId,
			unitIndex = serviceUnit.index,
			regionCid = region.CfgRegionInstance.Id,
			playerId = player.id,
			entityId = ((entity != null) ? entity.id : 0),
			leftFrame = _execFrame - region.level.levelFrame,
			conditionState = (int)_conditionState
		};
	}

	public override void OnReset()
	{
		if (_autoRelease)
		{
			ClassPool.Put(serviceUnit);
		}
		serviceUnit = null;
		_autoRelease = false;
		player = null;
		isExpired = false;
		_conditionState = DelayServiceCondition.None;
		_execFrame = 0;
	}
}
