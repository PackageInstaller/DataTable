using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientAiControllerSystem : ExecuteSystemBase<Game>
{
	private Array mAiLevelEnumArray;

	public ClientAiControllerSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		if (world == null || AIUtility.IsDisableAI(world) || !(world.GetService<IService>("AiControllerService") is ClientAiControllerService clientAiControllerService))
		{
			return;
		}
		if (mAiLevelEnumArray == null)
		{
			mAiLevelEnumArray = Enum.GetValues(typeof(EAiLodLevel));
		}
		foreach (EAiLodLevel item in mAiLevelEnumArray)
		{
			List<AiControllerData> aiControllerDataListByAiLodLevel = clientAiControllerService.GetAiControllerDataListByAiLodLevel(item);
			int _pointer = clientAiControllerService.GetAiControllerTickPointer(item);
			int maxTickNumByAiLodLevel = clientAiControllerService.GetMaxTickNumByAiLodLevel(item);
			TickAiControllerList(world, aiControllerDataListByAiLodLevel, ref _pointer, maxTickNumByAiLodLevel);
			clientAiControllerService.SetAiControllerTickPointer(item, _pointer);
		}
		clientAiControllerService.RealRemoveControllers();
	}

	private void TickAiControllerList(World _world, List<AiControllerData> _list, ref int _pointer, int _maxNum)
	{
		if (_list == null)
		{
			return;
		}
		int count = _list.Count;
		if (count == 0)
		{
			return;
		}
		if (_pointer >= count)
		{
			_pointer = 0;
		}
		int num = 0;
		uint commandFrame = _world.CommandFrame;
		float commandFrameTime = _world.CommandFrameTime;
		while ((num < _maxNum || _maxNum <= 0) && _pointer < _list.Count)
		{
			num++;
			AiControllerData aiControllerData = _list.get_Item(_pointer++);
			if (CheckAiControllerDataTickAble(aiControllerData, commandFrame))
			{
				float dt = commandFrameTime - (float)aiControllerData.LastTickFrame * _world.ConstantCommandFrameInterval;
				aiControllerData.LastTickFrame = commandFrame;
				aiControllerData.AiBrain.Tick(dt);
			}
		}
	}

	private bool CheckAiControllerDataTickAble(AiControllerData _data, uint _curFrame)
	{
		if (_data == null)
		{
			return false;
		}
		if (_data.AiBrain == null)
		{
			return false;
		}
		if (!_data.Alive)
		{
			return false;
		}
		if (!_data.Running)
		{
			return false;
		}
		if (_curFrame <= _data.LastTickFrame)
		{
			return false;
		}
		return true;
	}
}
