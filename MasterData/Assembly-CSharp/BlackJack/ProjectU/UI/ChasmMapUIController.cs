using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Client;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChasmMapUIController : UIControllerBase
{
	private int m_openCount;

	private int m_openEffectCount;

	private float m_duratin = 2.5f;

	private float m_sliderMax = 0.75f;

	private float m_time;

	private List<ConfigDataChasmNodeInfo> m_mapNodes;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapCtrl;

	[AutoBind("./Detail/RemindTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapTextCtrl;

	[AutoBind("./Detail/RemindTextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_openTimeTxt;

	[AutoBind("./Detail/Bg/Map/Map1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_map1;

	[AutoBind("./Detail/Bg/Map/Map2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_map2;

	[AutoBind("./Detail/Bg/Map/Map3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_map3;

	[AutoBind("./Detail/Bg/Map/Map4", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_map4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
	}

	public void Show()
	{
		m_closeBtn.interactable = false;
		UpdateOpenCount();
		SetMapCtrl(m_openCount - m_openEffectCount);
		m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, OnShowStateEnd);
	}

	private void OnShowStateEnd(bool p1)
	{
		m_closeBtn.interactable = true;
		if (m_openEffectCount > 0)
		{
			PlayMapOpenEffectSerial(m_openCount - m_openEffectCount, m_openEffectCount);
		}
		else
		{
			PlayMapOpenEffectEnd();
		}
	}

	private void PlayMapOpenEffectSerial(int p1, int p2)
	{
		Image[] array = new Image[4] { m_map1, m_map2, m_map3, m_map4 };
		List<UIPlayingEffectInfo> list = new List<UIPlayingEffectInfo>();
		for (int i = p1; i < p2 + p1 && i < 4; i++)
		{
			_ = array[i];
			ConfigDataChasmNodeInfo configDataChasmNodeInfo = ((m_mapNodes != null && i >= 0 && m_mapNodes.Count > i) ? m_mapNodes.get_Item(i) : null);
			string p3 = "Map" + (i + 1);
			list.Add(new UIPlayingEffectInfo(m_mapCtrl, p3, p3: false, p4: true));
			if (configDataChasmNodeInfo != null)
			{
				ChasmUIUtil.SetMapOpenEffectRedPoint(configDataChasmNodeInfo.ID);
			}
		}
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, list.ToArray()).Start((UIProcess uIProcess, bool flag) =>
		{
			PlayMapOpenEffectEnd();
		});
	}

	private void PlayMapOpenEffectEnd()
	{
		if (m_openCount >= m_mapNodes.Count)
		{
			if (ChasmUIUtil.NeedpPlayMapAllOpenEffect())
			{
				ChasmUIUtil.SetMapOpenEffectRedPoint(0, p2: true);
				m_mapCtrl.SetToUIStateExtra("AllOpen");
				m_mapTextCtrl.SetToUIStateExtra("Open");
				SetOldRegionOpenTimeTxt(p1: true);
			}
			else
			{
				SetMapCtrl(4);
			}
		}
		else
		{
			SetMapCtrl(m_openCount);
		}
	}

	private void SetMapCtrl(int p1)
	{
		m_mapCtrl.SetToUIStateExtra(p1 switch
		{
			3 => "Map3", 
			2 => "Map2", 
			1 => "Map1", 
			4 => "Map4", 
			_ => "NotOpen", 
		}, p2: false, p3: false);
		m_mapTextCtrl.SetToUIStateExtra((p1 >= 4) ? "Open" : "NotOpen", p2: false, p3: false);
		SetOldRegionOpenTimeTxt(p1 >= 4);
	}

	private void SetOldRegionOpenTimeTxt(bool p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGlobalEventOfChasm chasm = ChasmUIUtil.GetChasm();
		DateTime dateTime = projectUPlayerContext?.GetCurrServerTime() ?? DateTime.Now;
		bool flag = projectUPlayerContext != null && chasm != null && chasm._0024fId(dateTime);
		DateTime? dateTime2 = ((chasm != null && projectUPlayerContext != null) ? chasm._0024FId() : new DateTime?(dateTime));
		DateTime dateTime3 = (dateTime2.HasValue ? dateTime2.Value : dateTime);
		m_openTimeTxt.SetActiveSafely(p1 && !flag);
		m_openTimeTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock), UIUtility.TimeSpanToString3(dateTime3 - dateTime, "00:00:00"));
	}

	private void UpdateOpenCount()
	{
		m_openEffectCount = 0;
		m_openCount = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGlobalEventOfChasm chasm = ChasmUIUtil.GetChasm();
		if (chasm == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (m_mapNodes == null)
		{
			m_mapNodes = new List<ConfigDataChasmNodeInfo>();
			ConfigDataChasmClientInfo configDataChasmClientInfo = ConfigDataLoader.Instance.GetConfigDataChasmClientInfo(chasm._0024gId());
			int num = configDataChasmClientInfo?.MapNodes.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				m_mapNodes.Add(ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(configDataChasmClientInfo.MapNodes.get_Item(i)));
			}
		}
		if (m_mapNodes.Count > 0)
		{
			for (int j = 0; j < m_mapNodes.Count; j++)
			{
				IChasmNodeBase chasmNodeBase = chasm._0024bId(m_mapNodes.get_Item(j).ID);
				bool flag = chasmNodeBase != null && ChasmUIUtil.NeedPlayMapOpenEffect(chasmNodeBase._0024uid());
				m_openCount += ((chasmNodeBase != null && chasmNodeBase._0024Uid()) ? 1 : 0);
				m_openEffectCount += ((flag && chasmNodeBase._0024Uid()) ? 1 : 0);
			}
		}
	}

	private void OnCloseBtnClick()
	{
		m_closeBtn.interactable = false;
		m_stateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			m_closeBtn.interactable = true;
		});
	}
}
