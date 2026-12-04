using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using behaviac;

namespace IQIGame.Onigao.GamePlay;

public class BehaviacManager : IDisposable
{
	private List<Agent> _agents = new List<Agent>();

	private List<Agent> _tempUpdateAgents = new List<Agent>();

	private float _updateElapsedTime;

	private float _updateInterval;

	public int id { get; private set; }

	public BehaviacManager(int id, float updateInterval)
	{
		this.id = id;
		_updateInterval = ((updateInterval <= 0f) ? 0f : updateInterval);
	}

	public bool AddAgent<T_AG>(IBehaviourSubject subject, string btName) where T_AG : Agent, IBehaviourAgent, new()
	{
		if (string.IsNullOrEmpty(btName))
		{
			LogGame.LogError("btName is null.");
			return false;
		}
		if (subject.agent != null)
		{
			LogGame.LogError("Agent exists.");
			return false;
		}
		Singleton<BehaviacGlobal>.Instance.AddPath(id, PathConstant.GetBehaviacCfg(btName));
		Agent agent = new T_AG();
		Context.AddAgent(agent);
		IBehaviourAgent behaviourAgent = (IBehaviourAgent)agent;
		behaviourAgent.SetSubject(subject);
		subject.agent = behaviourAgent;
		if (agent.btload(btName))
		{
			behaviourAgent.btName = btName;
			agent.btsetcurrent(btName);
			_agents.Add(agent);
			return true;
		}
		LogGame.LogError("行为树 " + btName + " 加载失败，请检查是否删除了行为树，并重新导出相应配置（如关卡编辑器配置）以刷新相关引用。");
		Context.RemoveAgent(agent);
		GC.SuppressFinalize(agent);
		subject.agent = null;
		return false;
	}

	public void RemoveAgentFrom(IBehaviourSubject subject)
	{
		if (subject == null)
		{
			LogGame.LogError("Parameter is null.");
			return;
		}
		IBehaviourAgent agent = subject.agent;
		if (agent != null)
		{
			Agent agent2 = (Agent)agent;
			if (!string.IsNullOrEmpty(agent.btName))
			{
				agent2.btunload(agent.btName, unloadFromWorkspace: false);
			}
			_agents.Remove(agent2);
			Context.RemoveAgent(agent2);
			GC.SuppressFinalize(agent2);
			subject.agent = null;
		}
	}

	public bool ChangeAgent<NEW_AG>(IBehaviourSubject subject, string newBtName) where NEW_AG : Agent, IBehaviourAgent, new()
	{
		RemoveAgentFrom(subject);
		if (string.IsNullOrEmpty(newBtName))
		{
			return false;
		}
		return AddAgent<NEW_AG>(subject, newBtName);
	}

	public void OnUpdate(float deltaTime)
	{
		if (_updateInterval > 0f)
		{
			_updateElapsedTime += deltaTime;
		}
		if (!(_updateInterval <= 0f) && !(_updateElapsedTime >= _updateInterval))
		{
			return;
		}
		_updateElapsedTime -= _updateInterval;
		foreach (Agent agent in _agents)
		{
			_tempUpdateAgents.Add(agent);
		}
		foreach (Agent tempUpdateAgent in _tempUpdateAgents)
		{
			if ((tempUpdateAgent as IBehaviourAgent).subject.isBehavTreeActive && tempUpdateAgent.btexec() == EBTStatus.BT_INVALID)
			{
				LogGame.LogError("Agent " + tempUpdateAgent.GetName() + " execution invalid.");
			}
		}
		_tempUpdateAgents.Clear();
	}

	private void ClearAgents()
	{
		id = 0;
		while (_agents.Count > 0)
		{
			RemoveAgentFrom(((IBehaviourAgent)_agents.get_Item(0)).subject);
		}
	}

	public void Dispose()
	{
		ClearAgents();
	}
}
