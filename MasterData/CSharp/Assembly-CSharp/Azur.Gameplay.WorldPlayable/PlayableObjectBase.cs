using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Scan;
using Azur.Gameplay.Units;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public abstract class PlayableObjectBase : AzurUnit, IGraphTarget, IPlayableObject, ICheckScan
{
	private PlayableObjectConfig m_Cfg;

	private bool m_OnCreateComponentInitFinish;

	public int id { get; private set; }

	public Vector3 Pos { get; private set; }

	public PlayableObjectConfig Cfg => m_Cfg;

	public bool isForceReset => m_Cfg.forceReset;

	public string tag { get; private set; }

	public bool ignoreAOI { get; private set; }

	public PlayableUnit belongUnit { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int StateStep { get; private set; }

	public bool StateComplete { get; private set; }

	public event Action<PlayableObjectBase> OnPlayableObjectComplete;

	public void SetObjectComplete()
	{
		if (!StateComplete)
		{
			StateComplete = true;
			OnPlayableObjectComplete?.Invoke(this);
		}
	}

	public void SetStep(int step)
	{
		StateStep = step;
	}

	protected override void OnCreate(VarList varlist = null)
	{
		if (varlist == null)
		{
			MJLog.LogError("创建玩法子对象缺少创建参数！", ELogModule.Playable);
			return;
		}
		id = varlist.GetInt(0);
		belongUnit = (PlayableUnit)varlist.GetObject(1);
		m_Cfg = (PlayableObjectConfig)varlist.GetObject(2);
		tag = m_Cfg.tag;
		Pos = belongUnit.Pos + m_Cfg.bornPos;
		InitConfigDataOnCreate();
		AddComponentsOnCreate();
		PlayableSubInfo playableSubInfo = (PlayableSubInfo)varlist.GetObject(3);
		if (playableSubInfo != null)
		{
			SetStep((int)playableSubInfo.finishStep);
			if (playableSubInfo.complete)
			{
				SetObjectComplete();
			}
		}
		InitComponentsOnCreate();
	}

	protected override void OnDispose(VarList varlist = null)
	{
		id = 0;
		m_Cfg = null;
		tag = null;
		Pos.Set(0f, 0f, 0f);
		belongUnit = null;
		StateStep = 0;
		StateComplete = false;
		OnPlayableObjectComplete = null;
		m_OnCreateComponentInitFinish = false;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public override T AddComponent<T>()
	{
		T val = base.AddComponent<T>();
		if (val == null)
		{
			return null;
		}
		if (val is PlayableObjectComponent playableObjectComponent && m_OnCreateComponentInitFinish)
		{
			playableObjectComponent.Init();
		}
		return val;
	}

	public virtual void OnPlayableReset()
	{
	}

	public virtual void SetIgnoreAoi(bool ignore)
	{
		if (ignoreAOI != ignore)
		{
			ignoreAOI = ignore;
			OnSetIgnoreAoi();
		}
	}

	protected abstract void OnSetIgnoreAoi();

	public abstract bool CheckScan();

	public bool IsEnemyGroup()
	{
		PlayableObjectConfig cfg = m_Cfg;
		if (cfg == null)
		{
			return false;
		}
		return cfg.dynamicsPropertyType == EPlayableObjectDynamicsPropertyType.EnemyGroup;
	}

	public virtual Vector3 GetWorldPosition()
	{
		if (Cfg != null)
		{
			return Cfg.bornPos + belongUnit.Pos;
		}
		return Vector3.zero;
	}

	public virtual Quaternion GetWorldRotation()
	{
		if (Cfg != null)
		{
			return Cfg.bornRot;
		}
		return Quaternion.identity;
	}

	public T GetTarget<T>() where T : class, IGraphTarget
	{
		return this as T;
	}

	protected virtual void InitConfigDataOnCreate()
	{
	}

	protected virtual void AddComponentsOnCreate()
	{
		AddComponent<PlayableObjectCreateDependencyComponent>();
		AddComponent<TriggerAreaComponent>();
	}

	protected virtual void InitComponentsOnCreate()
	{
		foreach (AzurUnitComponent component in m_Components)
		{
			if (component is PlayableObjectComponent playableObjectComponent)
			{
				playableObjectComponent.Init();
			}
		}
		m_OnCreateComponentInitFinish = true;
	}

	public string GetBlueprintStringParam()
	{
		return m_Cfg?.overrideBlueprintStringParam;
	}

	public string GetBlueprintIntParam()
	{
		return m_Cfg?.overrideBlueprintIntParam;
	}

	public string GetBlueprintFloatParam()
	{
		return m_Cfg?.overrideBlueprintFloatParam;
	}

	public string GetBlueprintBoolParam()
	{
		return m_Cfg?.overrideBlueprintBoolParam;
	}
}
