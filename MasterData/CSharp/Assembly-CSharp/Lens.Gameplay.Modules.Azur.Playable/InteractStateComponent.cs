using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class InteractStateComponent : BaseObjectComponent
{
	private Dictionary<int, BaseInteractStateHandler> m_HandlerDict = new Dictionary<int, BaseInteractStateHandler>();

	protected override void OnEntityCreated(PlayableObject playableObject)
	{
		foreach (BaseInteractStateHandler value in m_HandlerDict.Values)
		{
			value.AddInteract();
		}
	}

	protected override void OnEntityDestroy(PlayableObject playableObject, int entityId)
	{
		foreach (BaseInteractStateHandler value in m_HandlerDict.Values)
		{
			value.RemoveInteract();
		}
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		if (BelongObject.Cfg.blockDefaultInteract)
		{
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(BelongObject.SpawnerID);
		if (data == null)
		{
			MJLog.LogError("玩法子对象{0}找不到Spawner{1}的配置。", BelongObject.id, BelongObject.SpawnerID, ELogModule.Playable);
			return;
		}
		List<int> ineractOps = data.GetIneractOps();
		List<List<string>> ineractParams = data.GetIneractParams();
		for (int i = 0; i < ineractOps.Count; i++)
		{
			int num = ineractOps.get_Item(i);
			TDWorldInteract data2 = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(num);
			if (!(data2 == null))
			{
				string param = string.Empty;
				if (ineractParams.Count > i && ineractParams.get_Item(i).Count > 0)
				{
					param = ineractParams.get_Item(i).get_Item(ineractParams.get_Item(i).Count - 1);
				}
				if (data2.interactAction == 77)
				{
					AddChangeStateInteract(num, param);
				}
			}
		}
	}

	protected override void OnDispose()
	{
		foreach (BaseInteractStateHandler value in m_HandlerDict.Values)
		{
			ClassManager.Free(value);
		}
		m_HandlerDict.Clear();
		base.OnDispose();
	}

	public void AddTalkInteract(int interactId, string param, List<TalkInteractOptionInfo> options, Action<int> selectAction)
	{
		_ = BelongObject.entity;
		RemoveInteract(interactId);
		TalkInteractStateHandler talkInteractStateHandler = ClassManager.Get<TalkInteractStateHandler>();
		talkInteractStateHandler.Bind(this, interactId, param);
		talkInteractStateHandler.Init(options, selectAction);
		m_HandlerDict.Add(talkInteractStateHandler.ConfigID, talkInteractStateHandler);
		if (BelongObject.entity != null)
		{
			talkInteractStateHandler.AddInteract();
		}
	}

	public void AddChangeStateInteract(int interactId, string param)
	{
		_ = BelongObject.entity;
		RemoveInteract(interactId);
		ChangeStateInteractStateHandler changeStateInteractStateHandler = ClassManager.Get<ChangeStateInteractStateHandler>();
		changeStateInteractStateHandler.Bind(this, interactId, param);
		m_HandlerDict.Add(changeStateInteractStateHandler.ConfigID, changeStateInteractStateHandler);
		if (BelongObject.entity != null)
		{
			changeStateInteractStateHandler.AddInteract();
		}
	}

	public void AddBlueprintStepInteract(int interactId, Action OnEnd)
	{
		_ = BelongObject.entity;
		RemoveInteract(interactId);
		BlueprintStepInteractStateHandler blueprintStepInteractStateHandler = ClassManager.Get<BlueprintStepInteractStateHandler>();
		blueprintStepInteractStateHandler.Bind(this, interactId, string.Empty);
		blueprintStepInteractStateHandler.Init(OnEnd);
		m_HandlerDict.Add(blueprintStepInteractStateHandler.ConfigID, blueprintStepInteractStateHandler);
		if (BelongObject.entity != null)
		{
			blueprintStepInteractStateHandler.AddInteract();
		}
	}

	public void RemoveInteract(int interactID)
	{
		if (m_HandlerDict.TryGetValue(interactID, out var value))
		{
			ClassManager.Free(value);
			m_HandlerDict.Remove(interactID);
		}
	}

	public BaseInteractStateHandler GetInteractHandler(int interactConfigID)
	{
		if (!m_HandlerDict.TryGetValue(interactConfigID, out var value))
		{
			return null;
		}
		return value;
	}
}
