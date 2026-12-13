using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TipWindowUITask(string _1) : UITaskBase(_1)
{
	private class TipInfoData
	{
		public readonly string m_content;

		public readonly TipType m_tipType;

		public TipInfoData(string _1, TipType _1)
		{
			m_content = _1;
			m_tipType = _1;
		}
	}

	public enum TipType
	{
		Normal,
		Loop
	}

	private TipWindowUIController m_mainCtrl;

	private float m_lastTime;

	private readonly LinkedList<TipInfoData> m_tipInfoList = new LinkedList<TipInfoData>();

	private TipInfoData m_currTipInfo;

	private static string m_normalMode = "NormalMode";

	private static string m_paramKeyTipInfoData = "TipInfo";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TipWindowUILayer",
			m_layerResPath = ConstDefine.m_tipWindowUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TipWindowUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("Assembly-CSharp@BlackJack.ProjectU.UI.TipWindowUIController"),
			m_ctrlName = "TipWindowUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void ShowTipWindow(string _1, TipType _1 = TipType.Normal)
	{
		StartTask(new TipInfoData(_1, _1));
	}

	public static void ShowTipWindow(int _1, TipType _1 = TipType.Normal, params object[] _1)
	{
		string text = ConfigDataUtils._0024lGb(_1);
		if (_1 == 5009)
		{
			text = string.Format(text, _1);
		}
		StartTask(new TipInfoData(text, _1));
	}

	public static void ShowTipWindow(StringTableId _1, TipType _1 = TipType.Normal)
	{
		ShowTipWindow(ConfigDataUtils._0024KGb(_1), _1);
	}

	public static void ShowTipWindow(StringTableId _1, TipType _1 = TipType.Normal, params object[] _1)
	{
		ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(_1), _1), _1);
	}

	private static void StartTask(TipInfoData _1)
	{
		Debug.Log($"ShowTipWindow: {_1.m_content ?? string.Empty}");
		if (UIManager.Instance.FindUITaskWithName(typeof(TipWindowUITask).Name) is TipWindowUITask tipWindowUITask && (tipWindowUITask.State == TaskState.Running || tipWindowUITask.State == TaskState.Init))
		{
			tipWindowUITask.BringTipWindowToTop();
			tipWindowUITask.PushTipInfo(_1);
			return;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom("TipWindowUITask", m_normalMode);
		uIIntentCustom.SetParam(m_paramKeyTipInfoData, _1);
		if (UIManager.Instance.StartUITask(uIIntentCustom) == null)
		{
			Debug.LogError("ShowTipWindow failed!");
		}
	}

	public override void InitlizeBeforeManagerStartIt()
	{
		base.InitlizeBeforeManagerStartIt();
		RegisterModesDefine(m_normalMode);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 202);
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if ((double)(Time.unscaledTime - m_lastTime) < 0.3)
		{
			return;
		}
		m_lastTime = Time.unscaledTime;
		TipInfoData tipInfoData = null;
		while (m_tipInfoList.Count > 0)
		{
			tipInfoData = m_tipInfoList.First.Value;
			if (tipInfoData != null)
			{
				break;
			}
			m_tipInfoList.RemoveFirst();
		}
		if (!(m_mainCtrl != null) || tipInfoData == null)
		{
			return;
		}
		if (tipInfoData.m_tipType == TipType.Loop)
		{
			if (m_mainCtrl.IsAnyLoopTipItemEmpty())
			{
				m_tipInfoList.RemoveFirst();
				m_currTipInfo = tipInfoData;
				m_currPipeLineCtx.m_blockGlobalUIInput = false;
				StartUpdatePipeLine(m_currIntent, true);
			}
		}
		else if (tipInfoData.m_tipType == TipType.Normal)
		{
			m_tipInfoList.RemoveFirst();
			UpdateTipWindowInfo(tipInfoData);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1 = null)
	{
		if (MainLayer != null && MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_currTipInfo = uIIntentCustom.GetClassParam<TipInfoData>(m_paramKeyTipInfoData);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as TipWindowUIController;
		}
	}

	protected override void UpdateView()
	{
		if (m_currMode == m_normalMode)
		{
			UpdateTipWindowInfo(m_currTipInfo);
		}
	}

	protected override void ClearContextOnUpdateViewEnd()
	{
		base.ClearContextOnUpdateViewEnd();
		m_currTipInfo = null;
	}

	private void UpdateTipWindowInfo(TipInfoData _1)
	{
		if (_1 != null && m_mainCtrl != null)
		{
			m_mainCtrl.UpdateTipWindowInfo(_1.m_content, _1.m_tipType);
		}
	}

	private void BringTipWindowToTop()
	{
		if (MainLayer != null)
		{
			SceneManager.Instance.BringLayerToTop(MainLayer as UISceneLayer);
		}
	}

	private void PushTipInfo(TipInfoData _1)
	{
		if (_1.m_tipType == TipType.Loop)
		{
			m_tipInfoList.AddLast(_1);
		}
		else
		{
			UpdateTipWindowInfo(_1);
		}
	}
}
