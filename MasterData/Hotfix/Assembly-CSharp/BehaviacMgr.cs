using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.StoryModule;
using GameLogic.UI;
using UnityEngine;
using behaviac;

public class BehaviacMgr : MonoBehaviour
{
	private class AgentObject
	{
		public Agent obj;

		public Action<Agent> endAction;
	}

	public string behaviacDataRoot;

	private List<AgentObject> _listPureLogicAgent = new List<AgentObject>();

	private float _lastDramaOverTime;

	private bool _isBehaviacLegal;

	private List<string> _listWaitCreateSelectorName = new List<string>();

	private void Awake()
	{
		if (new CUFileManager() != null)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_SceneTaskLoadBegin>(callback_clearAllAgent);
			Singleton<SignalManager>.Get().Subscribe<Signal_BT__AgentEnd>(callback_agentEnd);
			Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadBegin>(callback_worldLoadBegin);
			Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(callback_worldLoadEnd);
		}
		Workspace.Instance.FileFormat = Workspace.EFileFormat.EFF_bson;
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneTaskLoadBegin>(callback_clearAllAgent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BT__AgentEnd>(callback_agentEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadBegin>(callback_worldLoadBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(callback_worldLoadEnd);
	}

	private void Update()
	{
		if (_listWaitCreateSelectorName.Count > 0)
		{
			string in_agentName = _listWaitCreateSelectorName.get_Item(0);
			_listWaitCreateSelectorName.RemoveAt(0);
			CreateDramaSelectorAgent(in_agentName);
		}
	}

	public void CreateDramaSelectorAgent(string in_agentName, Action<Agent> cb = null)
	{
		if (_isBehaviacLegal)
		{
			if (_listWaitCreateSelectorName.Count > 0)
			{
				_listWaitCreateSelectorName.Add(in_agentName);
			}
			else
			{
				createAgent<DramaSelectorAgent>(in_agentName, cb);
			}
		}
	}

	public Agent CreateDramaAgent(string in_agentName, Action<Agent> cb = null)
	{
		return createAgent<DramaAgent>(in_agentName, cb);
	}

	public bool IsOkToStartNewDrama(bool in_waitAWhile = true)
	{
		if (GetNowBTAgentCount() != 0)
		{
			return false;
		}
		if (in_waitAWhile && !isLastDramaOverAWhile())
		{
			return false;
		}
		if (MonoSingleton<UIMgr>.Get().IsOpenedUIsHasDisableTrigger())
		{
			return false;
		}
		return true;
	}

	private bool isLastDramaOverAWhile()
	{
		return Time.realtimeSinceStartup - _lastDramaOverTime > 1f;
	}

	public int GetNowBTAgentCount()
	{
		return _listPureLogicAgent.Count;
	}

	private void setBtLegalStaste(bool in_legal)
	{
		if (_isBehaviacLegal != in_legal)
		{
			_isBehaviacLegal = in_legal;
			if (!in_legal)
			{
				_listWaitCreateSelectorName.Clear();
				callback_clearAllAgent(-1);
			}
		}
	}

	private void callback_clearAllAgent(int in_id_noUse)
	{
		for (int num = _listPureLogicAgent.Count - 1; num >= 0; num--)
		{
			_listPureLogicAgent.get_Item(num).obj.gameObject.name += "-";
			UnityEngine.Object.Destroy(_listPureLogicAgent.get_Item(num).obj.gameObject);
			_listPureLogicAgent.RemoveAt(num);
		}
	}

	private void callback_agentEnd(Agent in_agent)
	{
		if (in_agent == null)
		{
			return;
		}
		for (int num = _listPureLogicAgent.Count - 1; num >= 0; num--)
		{
			if (in_agent == _listPureLogicAgent.get_Item(num).obj)
			{
				_listPureLogicAgent.get_Item(num).endAction?.Invoke(in_agent);
				UnityEngine.Object.Destroy(_listPureLogicAgent.get_Item(num).obj.gameObject);
				_listPureLogicAgent.RemoveAt(num);
				break;
			}
		}
		_lastDramaOverTime = Time.realtimeSinceStartup;
	}

	private Agent createAgent<T>(string in_name, Action<Agent> cb) where T : Agent
	{
		if (!_isBehaviacLegal)
		{
			return null;
		}
		for (int i = 0; i < _listPureLogicAgent.Count; i++)
		{
			if (_listPureLogicAgent.get_Item(i).obj.gameObject.name == in_name)
			{
				return _listPureLogicAgent.get_Item(i).obj;
			}
		}
		Agent agent = null;
		GameObject gameObject = new GameObject(in_name);
		gameObject.transform.parent = transform;
		agent = gameObject.AddComponent<T>();
		if (agent != null)
		{
			agent.btsetcurrent(in_name);
			agent.gameObject.name = in_name;
			_listPureLogicAgent.Add(new AgentObject
			{
				obj = agent,
				endAction = cb
			});
			UnityEngine.Debug.Log("start behaviac: " + in_name);
		}
		return agent;
	}

	private void callback_worldLoadBegin(int id)
	{
		setBtLegalStaste(in_legal: false);
	}

	private void callback_worldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		setBtLegalStaste(in_legal: true);
	}
}
