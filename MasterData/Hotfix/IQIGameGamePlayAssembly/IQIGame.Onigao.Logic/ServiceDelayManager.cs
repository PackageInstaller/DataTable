using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ServiceDelayManager
{
	private List<DelayService> _delayServiceList = new List<DelayService>();

	private List<DelayService> _tempRemoveServices = new List<DelayService>();

	public void AddBackendService(LevelPlayer player, LevelEntity entity, int serviceCid, DelayServiceCondition conditionState, int delayFrame)
	{
		LevelServiceConfig value;
		if (serviceCid == 0)
		{
			LogicLog.LogWarning("添加后台延迟服务失败，服务id为0");
		}
		else if (entity.region.gameplayConfig.services.TryGetValue(serviceCid, out value))
		{
			for (int i = 0; i < value.serviceUnits.Count; i++)
			{
				LevelServiceUnitConfig unitConfig = value.serviceUnits.get_Item(i);
				LevelServiceUnit levelServiceUnit = ClassPool.Get<LevelServiceUnit>();
				levelServiceUnit.Init(value.id, i, unitConfig, entity);
				AddDelayServiceByDelayFrame(delayFrame, player, levelServiceUnit, conditionState, autoRelease: true);
			}
		}
	}

	public void AddDelayService(LevelPlayer player, LevelServiceUnit service, DelayServiceCondition conditionState, bool autoRelease)
	{
		AddDelayServiceByDelayFrame(LgLevelConvertUtil.MillisecToFrame(service.delay), player, service, conditionState, autoRelease);
	}

	public void AddDelayServiceByDelayFrame(int delayFrame, LevelPlayer player, LevelServiceUnit serviceUnit, DelayServiceCondition conditionState, bool autoRelease)
	{
		DelayService delayService = ClassPool.Get<DelayService>();
		delayService.Init(delayFrame, player, serviceUnit, conditionState, autoRelease);
		_delayServiceList.Add(delayService);
	}

	public void LogicOnUpdate()
	{
		for (int i = 0; i < _delayServiceList.Count; i++)
		{
			DelayService delayService = _delayServiceList.get_Item(i);
			delayService.LogicOnUpdate();
			if (delayService.isExpired)
			{
				_tempRemoveServices.Add(delayService);
			}
		}
		for (int j = 0; j < _tempRemoveServices.Count; j++)
		{
			DelayService delayService2 = _tempRemoveServices.get_Item(j);
			_delayServiceList.Remove(delayService2);
			ClassPool.Put(delayService2);
		}
		_tempRemoveServices.Clear();
	}

	public void CancelDelayByEntity(int entityId)
	{
		for (int i = 0; i < _delayServiceList.Count; i++)
		{
			DelayService delayService = _delayServiceList.get_Item(i);
			if (delayService.entity != null && delayService.entity.id == entityId)
			{
				delayService.isExpired = true;
			}
		}
	}

	public void CancelDelayByEntityTagOrMcid(int tagOrMcid)
	{
		for (int i = 0; i < _delayServiceList.Count; i++)
		{
			DelayService delayService = _delayServiceList.get_Item(i);
			bool flag = LgLevelEntityUtil.IsTag(tagOrMcid);
			if (delayService.entity != null && ((!flag && delayService.entity.entityConfig.id == tagOrMcid) || (flag && delayService.entity.tags.Contains((ushort)tagOrMcid))))
			{
				delayService.isExpired = true;
			}
		}
	}

	public void CancelDelayByServiceCid(int serviceCid)
	{
		for (int i = 0; i < _delayServiceList.Count; i++)
		{
			DelayService delayService = _delayServiceList.get_Item(i);
			if (delayService.serviceUnit.serviceId == serviceCid)
			{
				delayService.isExpired = true;
			}
		}
	}

	public void CancelDelayByPlayer(LevelPlayer player)
	{
		for (int i = 0; i < _delayServiceList.Count; i++)
		{
			DelayService delayService = _delayServiceList.get_Item(i);
			if (delayService.player != null && delayService.player == player)
			{
				delayService.isExpired = true;
			}
		}
	}

	public bool KeyDelayExisted()
	{
		for (int i = 0; i < _delayServiceList.Count; i++)
		{
			if (_delayServiceList.get_Item(i).isKeyDelay)
			{
				return true;
			}
		}
		return false;
	}

	public void Dispose()
	{
		for (int i = 0; i < _delayServiceList.Count; i++)
		{
			ClassPool.Put(_delayServiceList.get_Item(i));
		}
		_delayServiceList.Clear();
		_tempRemoveServices.Clear();
	}
}
