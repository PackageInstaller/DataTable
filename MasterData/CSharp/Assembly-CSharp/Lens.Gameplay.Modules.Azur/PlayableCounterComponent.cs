using System;
using Azur.Gameplay.CommonCounter;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableCounterComponent : PlayableUnitUIComponent
{
	private PlayableCommonCounterInitData m_CounterData;

	private string m_BindedblueprintParamName;

	protected override EPlayableUIModule UIModule => EPlayableUIModule.Counter;

	public override bool removeWhenPlayableNodeDispose => true;

	public PlayableCommonCounter counter { get; private set; }

	protected override void OnCreate()
	{
		base.OnCreate();
		m_CounterData = ClassManager.Get<PlayableCommonCounterInitData>();
		m_CounterData.belongPlayableId = playableUnit.id;
		if (counter == null)
		{
			PlayableCommonCounter playableCommonCounter = (counter = ClassManager.Get<PlayableCommonCounter>());
		}
		counter.onDispatchInitUI = (PlayableCommonCounterUIOptions options) =>
		{
			UpdateModuleData(options);
		};
		counter.onDispatchUpdateUI = (int currentValue, int comboValue, int bestComboValue) =>
		{
			PlayableCommonCounterUIOptions playableCommonCounterUIOptions = ClassManager.Get<PlayableCommonCounterUIOptions>();
			playableCommonCounterUIOptions.updateOnly = true;
			playableCommonCounterUIOptions.currentValue = currentValue;
			playableCommonCounterUIOptions.comboValue = comboValue;
			playableCommonCounterUIOptions.bestComboValue = bestComboValue;
			UpdateModuleData(playableCommonCounterUIOptions);
		};
		counter.onDispatchSetVisible = (bool visible) =>
		{
			PlayableCommonCounterUIOptions playableCommonCounterUIOptions = ClassManager.Get<PlayableCommonCounterUIOptions>();
			playableCommonCounterUIOptions.setVisible = true;
			playableCommonCounterUIOptions.visible = visible;
			UpdateModuleData(playableCommonCounterUIOptions);
		};
		counter.onDispatchComboStart = (int currentValue) =>
		{
		};
		counter.onDispatchComboEnd = (int currentValue) =>
		{
			PlayableCommonCounterUIOptions playableCommonCounterUIOptions = ClassManager.Get<PlayableCommonCounterUIOptions>();
			playableCommonCounterUIOptions.updateOnly = true;
			playableCommonCounterUIOptions.comboEnd = true;
			playableCommonCounterUIOptions.currentValue = currentValue;
			UpdateModuleData(playableCommonCounterUIOptions);
		};
		RegisterBlackboardParamEvents();
	}

	protected override void OnDispose()
	{
		if (counter != null)
		{
			counter.onDispatchInitUI = null;
			counter.onDispatchUpdateUI = null;
			counter.onDispatchSetVisible = null;
			counter.onDispatchComboStart = null;
			counter.onDispatchComboEnd = null;
			ClassManager.Free(counter);
			counter = null;
		}
		if (m_CounterData != null)
		{
			ClassManager.Free(m_CounterData);
			m_CounterData = null;
		}
		UnregisterBlackboardParamEvents();
		base.OnDispose();
	}

	public override void OnPlayableStop()
	{
		counter?.SetUIVisible(visible: false);
		base.OnPlayableStop();
	}

	public void InitCounter(int currentValue, int targetValue, int comboValue, int bestComboValue, int bestHistoryValue, EPlayableCommonCounterMode mode, float comboInterval = 0f, string tipLangKey = null, bool isNewCounter = false, string bindBlueprintParamName = null)
	{
		if (counter == null)
		{
			MJLog.LogError("玩法默认UI计数器组件初始化失败,计数器实例为空", ELogModule.Playable);
			return;
		}
		m_CounterData.currentValue = currentValue;
		m_CounterData.targetValue = targetValue;
		m_CounterData.comboValue = comboValue;
		m_CounterData.bestComboValue = bestComboValue;
		m_CounterData.bestHistoryValue = bestHistoryValue;
		m_CounterData.mode = mode;
		m_CounterData.comboInterval = comboInterval;
		m_CounterData.tipLangKey = tipLangKey;
		m_CounterData.isNewCounter = isNewCounter;
		m_BindedblueprintParamName = bindBlueprintParamName;
		counter.Init(m_CounterData);
		Graph graph = playableUnit?.node?.blueprint?.graph;
		if (graph == null)
		{
			return;
		}
		foreach (BBParameter allParameter in graph.GetAllParameters())
		{
			if (!string.IsNullOrEmpty(allParameter.name) && allParameter.name == m_BindedblueprintParamName && allParameter is BBParameter<int> bBParameter)
			{
				m_BindedblueprintParamName = bindBlueprintParamName;
				RegisterBlackboardParamEvents();
				bBParameter.value = currentValue;
				break;
			}
		}
	}

	public void SetCounterValue(int value)
	{
		counter?.SetValue(value);
	}

	public void AddOrSubstractCounter(int delta)
	{
		counter?.AddOrSubstract(delta);
	}

	public void ResetCounter()
	{
		counter?.Reset();
	}

	public void SetCounterUIVisible(bool visible)
	{
		counter?.SetUIVisible(visible);
	}

	public void RegisterOnCounterReachTarget(Action action)
	{
		if (counter != null)
		{
			counter.OnCounterReachTarget -= action;
			counter.OnCounterReachTarget += action;
		}
	}

	public void UnregisterOnCounterReachTarget(Action action)
	{
		if (counter != null)
		{
			counter.OnCounterReachTarget -= action;
		}
	}

	public void RegisterOnCounterComboStart(Action action)
	{
		if (counter != null)
		{
			counter.OnCounterComboStart -= action;
			counter.OnCounterComboStart += action;
		}
	}

	public void UnregisterOnCounterComboStart(Action action)
	{
		if (counter != null)
		{
			counter.OnCounterComboStart -= action;
		}
	}

	public void RegisterOnCounterComboEnd(Action action)
	{
		if (counter != null)
		{
			counter.OnCounterComboEnd -= action;
			counter.OnCounterComboEnd += action;
		}
	}

	public void UnregisterOnCounterComboEnd(Action action)
	{
		if (counter != null)
		{
			counter.OnCounterComboEnd -= action;
		}
	}

	private void RegisterBlackboardParamEvents()
	{
		if (playableUnit?.node != null)
		{
			playableUnit.node.OnBlueprintParamChanged -= OnPlayableUnitblueprintParamChanged;
			playableUnit.node.OnBlueprintParamChanged += OnPlayableUnitblueprintParamChanged;
		}
	}

	private void UnregisterBlackboardParamEvents()
	{
		if (playableUnit?.node != null)
		{
			playableUnit.node.OnBlueprintParamChanged -= OnPlayableUnitblueprintParamChanged;
		}
	}

	private void OnPlayableUnitblueprintParamChanged(PlayableUnit pUnit, string blueprintParamName)
	{
		if (string.IsNullOrEmpty(m_BindedblueprintParamName) || string.IsNullOrEmpty(blueprintParamName) || m_BindedblueprintParamName != blueprintParamName)
		{
			return;
		}
		Graph graph = playableUnit?.node?.blueprint?.graph;
		if (graph == null)
		{
			return;
		}
		BBParameter<int> bBParameter = null;
		foreach (BBParameter allParameter in graph.GetAllParameters())
		{
			if (allParameter.name == m_BindedblueprintParamName && allParameter is BBParameter<int> bBParameter2)
			{
				bBParameter = bBParameter2;
				break;
			}
		}
		if (bBParameter != null && counter.currentValue != bBParameter.value)
		{
			counter.SetValue(bBParameter.value);
		}
	}
}
