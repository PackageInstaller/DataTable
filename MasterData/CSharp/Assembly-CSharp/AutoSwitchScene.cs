using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

public class AutoSwitchScene : MonoBehaviour
{
	private List<int> _sceneIdList = new List<int> { 100, 701, 101, 200 };

	private int _totalIndex;

	private int _index;

	private float _deltaTime = 10f;

	public float currentWaitTime;

	private bool _canLoadScene;

	private void Start()
	{
		_canLoadScene = true;
		currentWaitTime = 0f;
	}

	private void Update()
	{
		if (_canLoadScene)
		{
			currentWaitTime += Time.deltaTime;
			if (currentWaitTime > _deltaTime)
			{
				SwitchScene();
			}
		}
	}

	private void SwitchScene()
	{
		_canLoadScene = false;
		_totalIndex++;
		int index = _index++ % _sceneIdList.Count;
		int nextWorldId = _sceneIdList.get_Item(index);
		AzurWorld.proxyCenter.RequestTransfer(nextWorldId);
		Debug.Log("[AutoSwitchScene]切换场景：" + nextWorldId + " totalIndex:" + _totalIndex);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		if (id == EGameFlowEvent.CutWorldEnd)
		{
			currentWaitTime = 0f;
			_canLoadScene = true;
		}
	}
}
