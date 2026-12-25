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

public class TipWindowUITask(string p1) : UITaskBase(p1)
{
	private class TipInfoData
	{
		public readonly string m_content;

		public readonly TipType m_tipType;

		public TipInfoData(string p1, TipType p2)
		{
			m_content = p1;
			m_tipType = p2;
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

	public static void ShowTipWindow(string p1, TipType p2 = TipType.Normal)
	{
		StartTask(new TipInfoData(p1, p2));
	}

	public static void ShowTipWindow(int p1, TipType p2 = TipType.Normal, params object[] p3)
	{
		string text = ConfigDataUtils._0024Thb(p1);
		if (p1 == 5009)
		{
			text = string.Format(text, p3);
		}
		StartTask(new TipInfoData(text, p2));
	}

	public static void ShowTipWindow(StringTableId p1, TipType p2 = TipType.Normal)
	{
		ShowTipWindow(ConfigDataUtils._0024thb(p1), p2);
	}

	public static void ShowTipWindow(StringTableId p1, TipType p2 = TipType.Normal, params object[] p3)
	{
		ShowTipWindow(string.Format(ConfigDataUtils._0024thb(p1), p3), p2);
	}

	private static void StartTask(TipInfoData p1)
	{
		Debug.Log($"ShowTipWindow: {p1.m_content ?? string.Empty}");
		if (UIManager.Instance.FindUITaskWithName(typeof(TipWindowUITask).Name) is TipWindowUITask tipWindowUITask && (tipWindowUITask.State == TaskState.Running || tipWindowUITask.State == TaskState.Init))
		{
			tipWindowUITask.BringTipWindowToTop();
			tipWindowUITask.PushTipInfo(p1);
			return;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom("TipWindowUITask", m_normalMode);
		uIIntentCustom.SetParam(m_paramKeyTipInfoData, p1);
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
				StartUpdatePipeLine(m_currIntent, p2: true);
			}
		}
		else if (tipInfoData.m_tipType == TipType.Normal)
		{
			m_tipInfoList.RemoveFirst();
			UpdateTipWindowInfo(tipInfoData);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2 = null)
	{
		if (MainLayer != null && MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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

	private void UpdateTipWindowInfo(TipInfoData p1)
	{
		if (p1 != null && m_mainCtrl != null)
		{
			m_mainCtrl.UpdateTipWindowInfo(p1.m_content, p1.m_tipType);
		}
	}

	private void BringTipWindowToTop()
	{
		if (MainLayer != null)
		{
			SceneManager.Instance.BringLayerToTop(MainLayer as UISceneLayer);
		}
	}

	private void PushTipInfo(TipInfoData p1)
	{
		if (p1.m_tipType == TipType.Loop)
		{
			m_tipInfoList.AddLast(p1);
		}
		else
		{
			UpdateTipWindowInfo(p1);
		}
	}
}
