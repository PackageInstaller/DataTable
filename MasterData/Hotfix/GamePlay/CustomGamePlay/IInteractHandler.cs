using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public interface IInteractHandler
{
	void OnHandleTriggered(Entity _handlingCollector, int _handleStateId, float _startTime);

	void OnHandleSucceed(Entity _handlingCollector, int _handleStateId, float _startTime);

	void OnHandleInterrupt(Entity _handlingCollector, int _handleStateId, float _startTime, float _handlingStartTime);

	void OnHandleStateEnter(InteractHandleState _handleStateXls, float _startTime, int oldValue);

	void OnHandleStateExit(InteractHandleState _handleStateXls, float _startTime);

	void OnExcuteDeath(bool _forceDestroy, float _startTime);

	void OnDelayDeathEnd();

	void OnSetMultiHandleData(uint _handlingCollectorId, VersionList<InteractMultiHandleData> data);

	void OnSetMultiHandleInterrupt(uint _handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime);

	void OnSetMultiHandleTrigger(uint _handlingCollectorId, int TeamId, float CurrentProcess, List<uint> CurrentHandleList, float LastHandleTime);
}
