using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCitySerialBubbleComponent : TReusableEvtComponent
{
	private uint _bubbleTimer;

	public override uint MaxStore => 10u;

	public int serialBubbleCid { get; set; }

	public Dictionary<int, float> serialBubbleCdCleanTime { get; set; } = new Dictionary<int, float>();

	public bool CheckSerialBubbleCD(int cid)
	{
		if (serialBubbleCid != 0)
		{
			return false;
		}
		if (serialBubbleCdCleanTime.TryGetValue(cid, out var value) && value > Time.realtimeSinceStartup)
		{
			return false;
		}
		return true;
	}

	public async UniTaskVoid ShowBubbleSeries(CfgSerialBubbleStory cfgSerialBubbleStory, Action onComplete)
	{
		serialBubbleCid = cfgSerialBubbleStory.Id;
		List<int> validBubbleCids = ListPool<int>.Get();
		try
		{
			MainCityEntityCtrl entityCtrl = Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl;
			for (int i = 0; i < cfgSerialBubbleStory.BubbleSeries.Count; i++)
			{
				int num = cfgSerialBubbleStory.BubbleSeries.get_Item(i);
				int num2 = cfgSerialBubbleStory.EntityMcid.get_Item(i);
				TViewEntity tViewEntity = num2 switch
				{
					0 => _entity, 
					-1 => entityCtrl.playerAvatarEntity, 
					_ => entityCtrl.GetEntityByMcid(num2), 
				};
				if (tViewEntity == null)
				{
					LogGame.LogError($"根据mcid {num2} 找不到实体，SerialBubbleStory.Id: {cfgSerialBubbleStory.Id}。");
					break;
				}
				CfgEntityBubbleGroup cfgEntityBubbleGroup = TableCenter.entityBubbleGroup.Get(num);
				validBubbleCids.Clear();
				int bubbleLifeTimeMilliSec = GameScenePlayUtil.GetBubbleLifeTimeMilliSec(cfgEntityBubbleGroup, validBubbleCids, _entity);
				if (validBubbleCids.Count == 0)
				{
					LogGame.LogError($"根据BubbleGroupId[{cfgEntityBubbleGroup.Id}]找不到任何满足条件的气泡。");
					break;
				}
				Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityViewCtrl.StartEntityBubble(tViewEntity, num, validBubbleCids).Forget();
				_bubbleTimer = ManagerCenter.Timer.StartOneTimer(bubbleLifeTimeMilliSec.MillisecToSec());
				await _bubbleTimer.AwaitTimer();
				_bubbleTimer = 0u;
				if (_entity == null || (_entity as MainCityBaseEntity).dynEntity == null)
				{
					break;
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ListPool<int>.Put(validBubbleCids);
			serialBubbleCid = 0;
			_bubbleTimer = 0u;
			if (cfgSerialBubbleStory.CD != 0)
			{
				float value = ((cfgSerialBubbleStory.CD != -1) ? (Time.realtimeSinceStartup + cfgSerialBubbleStory.CD.MillisecToSec()) : float.MaxValue);
				serialBubbleCdCleanTime.set_Item(cfgSerialBubbleStory.Id, value);
			}
			onComplete?.Invoke();
		}
	}

	public void Cancel()
	{
		if (_bubbleTimer != 0)
		{
			uint bubbleTimer = _bubbleTimer;
			_bubbleTimer = 0u;
			bubbleTimer.StopTimer();
		}
	}

	public override void OnPoolReset()
	{
		Cancel();
		serialBubbleCid = 0;
		serialBubbleCdCleanTime.Clear();
		_bubbleTimer = 0u;
	}
}
