using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class WorldBasePlayUpdateDebugPanel : MonoBehaviour
{
	public InputField updatePercentInputField;

	public InputField azurPlayUpdateInputField;

	public LButton applyBtn;

	public LToggle enableAsyncLoad;

	public LButton openAll;

	public InputField updateSourceInput;

	public TextMeshProUGUI curUpdateCount;

	public LButton applyCountBtn;

	private void Awake()
	{
		applyBtn.onClick.RemoveAllListeners();
		applyBtn.onClick.AddListener(OnClickApply);
		applyCountBtn.onClick.RemoveAllListeners();
		applyCountBtn.onClick.AddListener(RefreshUpdateCount);
		RefreshAllShow();
		enableAsyncLoad.onValueChanged.AddListener(OnToggleAsyncLoad);
		openAll.onClick.AddListener(OnClickOpenAll);
	}

	private void OnEnable()
	{
		RefreshAllShow();
	}

	private void OnClickApply()
	{
		Converter.TryParseFloat(updatePercentInputField.text, out var result);
		LogicUpdateCtrl.Instance.SetLogicUpdateLimit(result);
		Converter.TryParseFloat(azurPlayUpdateInputField.text, out var result2);
		AzurPlay.SetAzurPlayUpdateLimit(result2);
		RefreshAzurPlayUpdateTime();
	}

	public void RefreshUpdateCount()
	{
		Converter.TryParseInt(updateSourceInput.text, out var result);
		UpdateSource.updatePercent = (float)result * 0.01f;
		curUpdateCount.text = $"当前值：{UpdateSource.UpdateCount} / {UpdateSource.TotalUpdateCount}";
	}

	private void RefreshUpdatePercentValue(string newValue)
	{
	}

	private void RefreshAsyncLoadShow()
	{
		enableAsyncLoad.isOn = Macro.ASYNC_INST_TIMELINE && Macro.ASYNC_LOAD_TIMELINE && Macro.EFFECT_ASYNC_INSTANTIATE;
	}

	private void RefreshLogicUpdateTime()
	{
		updatePercentInputField.text = LogicUpdateCtrl.Instance.GetLogicUpdateLimit().ToString();
	}

	private void RefreshAzurPlayUpdateTime()
	{
		azurPlayUpdateInputField.text = AzurPlay.GetAzurPlayUpdateLimit().ToString();
	}

	private void RefreshAllShow()
	{
		RefreshAsyncLoadShow();
		RefreshLogicUpdateTime();
		RefreshAzurPlayUpdateTime();
	}

	private void OnToggleAsyncLoad(bool arg0)
	{
		Macro.ASYNC_INST_TIMELINE = arg0;
		Macro.ASYNC_LOAD_TIMELINE = arg0;
		Macro.EFFECT_ASYNC_INSTANTIATE = arg0;
	}

	private void OnClickOpenAll()
	{
		OnToggleAsyncLoad(arg0: true);
		LogicUpdateCtrl.Instance.SetLogicUpdateLimit(2f);
		RefreshAllShow();
	}
}
