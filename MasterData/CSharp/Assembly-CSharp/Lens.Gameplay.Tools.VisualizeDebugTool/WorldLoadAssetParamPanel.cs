using System;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;
using YooAsset.RuntimeCache;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class WorldLoadAssetParamPanel : MonoBehaviour
{
	public InputField m_InputInstanceMaxTime;

	public InputField m_InputLoadMaxTime;

	public InputField m_InputCallBackMaxTime;

	public InputField m_InputUnloadMaxTime;

	public InputField m_InputLoadABMaxNum;

	public InputField m_InputLoadAssetMaxNum;

	public InputField m_InputCriticalPriorityValue;

	public InputField m_InputExtraPriorityValue;

	public InputField m_InputHighPriorityValue;

	public InputField m_InputMidPriorityValue;

	public InputField m_InputLowPriorityValue;

	public InputField m_InputCriticalFixedLoadValue;

	public InputField m_InputExtraFixedLoadValue;

	public InputField m_InputHighFixedLoadValue;

	public InputField m_InputMidFixedLoadValue;

	public InputField m_InputLowFixedLoadValue;

	public LButton m_ApplyBtn;

	private void Awake()
	{
		m_ApplyBtn.onClick.RemoveAllListeners();
		m_ApplyBtn.onClick.AddListener(OnClickApply);
	}

	private void OnEnable()
	{
		RefreshAllShow();
	}

	private void OnClickApply()
	{
		try
		{
			Converter.TryParseDouble(m_InputInstanceMaxTime.text, out var result);
			Converter.TryParseDouble(m_InputLoadMaxTime.text, out var result2);
			Converter.TryParseDouble(m_InputCallBackMaxTime.text, out var result3);
			Converter.TryParseDouble(m_InputUnloadMaxTime.text, out var result4);
			Converter.TryParseInt(m_InputLoadABMaxNum.text, out var result5);
			Converter.TryParseInt(m_InputLoadAssetMaxNum.text, out var result6);
			Converter.TryParseInt(m_InputCriticalPriorityValue.text, out var result7);
			Converter.TryParseInt(m_InputExtraPriorityValue.text, out var result8);
			Converter.TryParseInt(m_InputHighPriorityValue.text, out var result9);
			Converter.TryParseInt(m_InputMidPriorityValue.text, out var result10);
			Converter.TryParseInt(m_InputLowPriorityValue.text, out var result11);
			Converter.TryParseInt(m_InputCriticalFixedLoadValue.text, out var result12);
			Converter.TryParseInt(m_InputExtraFixedLoadValue.text, out var result13);
			Converter.TryParseInt(m_InputHighFixedLoadValue.text, out var result14);
			Converter.TryParseInt(m_InputMidFixedLoadValue.text, out var result15);
			Converter.TryParseInt(m_InputLowFixedLoadValue.text, out var result16);
			AzurAssets.SetOperationSystemMaxTimeSlice(result, result2, result3, result4);
			AzurAssets.SetOperationSystemLoadPriorityValues(result7, result8, result9, result10, result11);
			AzurAssets.SetOperationSystemFixedLoadNumbers(result12, result13, result14, result15, result16);
			AzurAssets.SetBundleLoadingMaxConcurrency(result5);
			AzurAssets.SetAssetLoadingMaxConcurrency(result6);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private void RefreshAllShow()
	{
		m_InputInstanceMaxTime.text = YooRecord.InstantiateOperationMaxTime.ToString();
		m_InputLoadMaxTime.text = YooRecord.LoadOperationMaxTime.ToString();
		m_InputCallBackMaxTime.text = YooRecord.InvokeOperationMaxTime.ToString();
		m_InputUnloadMaxTime.text = YooRecord.UnloadOperationMaxTime.ToString();
		m_InputCriticalPriorityValue.text = YooRecord.CriticalTimePriority.ToString();
		m_InputExtraPriorityValue.text = YooRecord.ExtraTimePriority.ToString();
		m_InputHighPriorityValue.text = YooRecord.HighTimePriority.ToString();
		m_InputMidPriorityValue.text = YooRecord.MidTimePriority.ToString();
		m_InputLowPriorityValue.text = YooRecord.LowTimePriority.ToString();
		m_InputCriticalFixedLoadValue.text = YooRecord.CriticalFixedLoadNum.ToString();
		m_InputExtraFixedLoadValue.text = YooRecord.ExtraFixedLoadNum.ToString();
		m_InputHighFixedLoadValue.text = YooRecord.HighFixedLoadNum.ToString();
		m_InputMidFixedLoadValue.text = YooRecord.MidFixedLoadNum.ToString();
		m_InputLowFixedLoadValue.text = YooRecord.LowFixedLoadNum.ToString();
		m_InputLoadABMaxNum.text = AzurAssets.GetBundleLoadingMaxConcurrencyInDefault().ToString();
		m_InputLoadAssetMaxNum.text = AzurAssets.GetAssetLoadingMaxConcurrencyInDefault().ToString();
	}
}
