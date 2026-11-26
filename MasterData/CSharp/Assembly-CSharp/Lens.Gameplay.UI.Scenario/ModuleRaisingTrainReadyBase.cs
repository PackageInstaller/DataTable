using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public abstract class ModuleRaisingTrainReadyBase<TCell> : UIModule, IRaisingTrainReadyModule where TCell : CellTrainItem
{
	protected const string AREA_SCENARIO_SHOW = "AreaScenarioShow";

	protected int curTrainID;

	private int m_curBondAddValue;

	private List<int> trainOptionID;

	private int m_curPercent = 100;

	private Tween m_percentTween;

	protected abstract Animation AnimPercent { get; }

	protected abstract Animation AnimArrow { get; }

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtExtra();

	protected abstract ref GameObjectBinderWrapBool GoAssists();

	protected abstract ref LListBinderModuleWrap<TCell> ListTrainItem();

	protected abstract ref LListBinderModuleWrap<CellTrainHelp> ListTrainHelp();

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtAssistNum();

	protected abstract ref GameObjectBinderWrapBool GoAssistNum();

	protected abstract ref LToggleBinderWrap<UnityAction<bool>> ToggleSpeedSwitch();

	public override void Created()
	{
		ListTrainItem().SetOnAddAction(OnAddTrainItem);
		ListTrainHelp().SetOnAddAction(OnAddTrainHelp);
		ToggleSpeedSwitch().Add = OnSpeedSwitch;
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReadyPreChoose);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainChoose, OnTrainChooseConfirmed);
	}

	public override void Destroy()
	{
		base.Destroy();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainReadyPreChoose, OnTrainReadyPreChoose);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainChoose, OnTrainChooseConfirmed);
	}

	public void OnTrainReady()
	{
		m_curBondAddValue = 0;
		trainOptionID = AzurWorld.scenarioManager.RuntimeData.trainOptionLV.Keys.ToList();
		ListTrainItem().Count = trainOptionID.Count;
		OnTrainItemClick(ListTrainItem().ModuleTable.GetCellByIndex(0));
	}

	public void SetTrainPercent(TrainingData trainingData)
	{
		m_percentTween?.Kill();
		int percent = trainingData.GetModifyPercent();
		if (percent == m_curPercent)
		{
			RefreshTxtExtra(percent);
			UpdatePercentVisual(percent);
		}
		else if (AnimPercent != null)
		{
			UpdatePercentVisual(percent);
			AnimPercent.Play("anim_moduleraisingtrainready_percent_change");
			float duration = 0.3f;
			AnimationState animationState = AnimPercent.get_Item("anim_moduleraisingtrainready_percent_change");
			if ((object)animationState != null)
			{
				duration = animationState.length;
			}
			int fromPercent = m_curPercent;
			m_percentTween = DOTween.To(() => fromPercent, (float x) =>
			{
				RefreshTxtExtra(Mathf.RoundToInt(x));
			}, percent, duration).OnComplete(() =>
			{
				RefreshTxtExtra(percent);
				m_percentTween = null;
			});
		}
		else
		{
			RefreshTxtExtra(percent);
			UpdatePercentVisual(percent);
		}
	}

	private void RefreshTxtExtra(int percent)
	{
		m_curPercent = percent;
		TxtExtra().Value = percent + "%";
	}

	private void OnTrainReadyPreChoose(EScenarioEvent id, VarList args)
	{
		m_curBondAddValue = (args.GetObject(0) as TrainingData)?.GetBondResult() ?? 0;
		RefreshTrainHelpBondAddValue();
	}

	private void OnTrainChooseConfirmed(EScenarioEvent id, VarList args)
	{
		UIPageAreaStateMachine.instance.RequireSwitchArea(GetParentPageName(), "AreaScenarioShow", isReplace: true);
	}

	private void RefreshTrainHelpBondAddValue()
	{
		foreach (KeyValuePair<GameObject, CellTrainHelp> cell in ListTrainHelp().ModuleTable.GetCells())
		{
			CellTrainHelp value = cell.Value;
			if (value != null && value.AssistID > 0)
			{
				value.SetHeroAssist(value.AssistID, m_curBondAddValue);
			}
		}
	}

	private void HandleTrainItemClick(CellTrainItem cell)
	{
		if (cell is TCell cell2)
		{
			OnTrainItemClick(cell2);
		}
	}

	protected abstract void UpdatePercentVisual(int percent);

	protected virtual bool CanConfirmTrain(TCell cell)
	{
		return true;
	}

	protected virtual void OnConfirmTrainRejected(TCell cell)
	{
	}

	protected virtual void OnTrainItemClick(TCell cell)
	{
		curTrainID = cell.trainID;
		foreach (KeyValuePair<GameObject, TCell> cell2 in ListTrainItem().ModuleTable.GetCells())
		{
			if (cell2.Value != cell)
			{
				continue;
			}
			if (cell.isSelection)
			{
				if (CanConfirmTrain(cell))
				{
					AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTrainChoose, VarList.Get().AddInt(curTrainID));
				}
				else
				{
					OnConfirmTrainRejected(cell);
				}
			}
			else
			{
				AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTrainReadyPreChoose, VarList.Get().AddInt(curTrainID));
				GoAssists().Value = false;
				GoAssists().Value = true;
			}
			break;
		}
		if (AzurWorld.scenarioManager.RuntimeData.trainOptionAssits.TryGetValue(curTrainID, out var value))
		{
			TxtAssistNum().Value = "x" + value.Length;
			ListTrainHelp().Count = value.Length;
			GoAssists().Value = true;
			GoAssistNum().Value = true;
		}
		else
		{
			ListTrainHelp().Count = 0;
			GoAssists().Value = false;
			GoAssistNum().Value = false;
		}
	}

	private void OnAddTrainItem(GameObject go, int index, bool _, TCell cell)
	{
		if (index >= 0 && index < trainOptionID.Count)
		{
			int num = trainOptionID.get_Item(index);
			AzurWorld.scenarioManager.RuntimeData.trainOptionLV.TryGetValue(num, out var value);
			cell.SetTrainOptions(num, value);
			cell.Reset();
			cell.onClickCallback = HandleTrainItemClick;
		}
	}

	private void OnAddTrainHelp(GameObject go, int index, bool _, CellTrainHelp cell)
	{
		if (AzurWorld.scenarioManager.RuntimeData.trainOptionAssits.TryGetValue(curTrainID, out var value) && index >= 0 && index < value.Length)
		{
			cell.SetHeroAssist((int)value[index], m_curBondAddValue);
		}
	}

	private void OnSpeedSwitch(bool on)
	{
	}

	public override void OnClose()
	{
		m_percentTween?.Kill();
		m_percentTween = null;
		base.OnClose();
	}
}
