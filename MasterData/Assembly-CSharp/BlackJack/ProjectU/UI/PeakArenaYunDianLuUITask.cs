using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaYunDianLuUITask(string _1) : UITask(typeof(PeakArenaYunDianLuUITask).Name)
{
	private static readonly Comparison<PeakArenaYunDianLuItemData> s_compareItemDataDesc = CompareItemDataDesc;

	private readonly Dictionary<int, PeakArenaChampionInfo> m_championInfoMap = new Dictionary<int, PeakArenaChampionInfo>();

	private readonly List<PeakArenaYunDianLuItemData> m_itemDatas = new List<PeakArenaYunDianLuItemData>();

	private readonly Dictionary<int, PeakArenaYunDianLuItemData> m_itemDataCache = new Dictionary<int, PeakArenaYunDianLuItemData>();

	private PeakArenaYunDianLuUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaYunDianLuUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaYunDianLuUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaYunDianLuUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaYunDianLuUIController"),
			m_ctrlName = "PeakArenaYunDianLuUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaYunDianLuUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "PeakArenaYunDianLuUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as PeakArenaYunDianLuUITask;
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			PeakArenaYunDianLuUIController mainCtrl = m_mainCtrl;
			mainCtrl.ActionOnSkinClick = (Action<int>)Delegate.Remove(mainCtrl.ActionOnSkinClick, new Action<int>(OnSkinClick));
			PeakArenaYunDianLuUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.ActionOnChampionClick = (Action<PeakArenaChampionInfo>)Delegate.Remove(mainCtrl2.ActionOnChampionClick, new Action<PeakArenaChampionInfo>(OnChampionClick));
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as PeakArenaYunDianLuUIController;
		}
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackClick);
			PeakArenaYunDianLuUIController mainCtrl = m_mainCtrl;
			mainCtrl.ActionOnSkinClick = (Action<int>)Delegate.Combine(mainCtrl.ActionOnSkinClick, new Action<int>(OnSkinClick));
			PeakArenaYunDianLuUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.ActionOnChampionClick = (Action<PeakArenaChampionInfo>)Delegate.Combine(mainCtrl2.ActionOnChampionClick, new Action<PeakArenaChampionInfo>(OnChampionClick));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		RequestAllSeasonChampions();
	}

	protected override void UpdateView()
	{
		RefreshView(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		if (m_mainCtrl != null && (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume))
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}

	private void RequestAllSeasonChampions()
	{
		new PeakArenaAllSeasonChampionsReqNetTask().Send((PeakArenaAllSeasonChampionsReqNetTask peakArenaAllSeasonChampionsReqNetTask) =>
		{
			if (peakArenaAllSeasonChampionsReqNetTask != null && peakArenaAllSeasonChampionsReqNetTask.Result == 0)
			{
				m_championInfoMap.Clear();
				if (peakArenaAllSeasonChampionsReqNetTask.Champions != null)
				{
					for (int i = 0; i < peakArenaAllSeasonChampionsReqNetTask.Champions.Count; i++)
					{
						PeakArenaChampionInfo peakArenaChampionInfo = peakArenaAllSeasonChampionsReqNetTask.Champions.get_Item(i);
						if (peakArenaChampionInfo != null)
						{
							m_championInfoMap.set_Item(peakArenaChampionInfo.SeasonId, peakArenaChampionInfo);
						}
					}
				}
				Debug.LogWarning("PeakArenaYunDianLuUITask RequestAllSeasonChampions success, champion count: " + m_championInfoMap.Count);
				RefreshView(_1: false);
			}
		});
	}

	private void RefreshView(bool _1)
	{
		m_mainCtrl?.UpdatePanel(BuildItemDatas(), _1);
	}

	private List<PeakArenaYunDianLuItemData> BuildItemDatas()
	{
		m_itemDatas.Clear();
		Dictionary<int, ConfigDataPeakArenaSeasonInfo> allConfigDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo();
		if (allConfigDataPeakArenaSeasonInfo == null)
		{
			return m_itemDatas;
		}
		DateTime currServerTime = PeakArenaDataUtils.GetCurrServerTime();
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in allConfigDataPeakArenaSeasonInfo)
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value != null && value.PlayOffSeasonNum > 0)
			{
				m_championInfoMap.TryGetValue(value.ID, out var value2);
				PeakArenaYunDianLuItemData orCreateItemData = GetOrCreateItemData(value.ID);
				orCreateItemData.SeasonId = value.ID;
				orCreateItemData.PlayOffSeasonNum = value.PlayOffSeasonNum;
				orCreateItemData.SeasonSkin = value.SeasonSkin;
				orCreateItemData.IsSeasonFinished = value.FinishDate <= currServerTime;
				orCreateItemData.ChampionInfo = value2;
				orCreateItemData.ConsecutiveWinCount = 0;
				m_itemDatas.Add(orCreateItemData);
			}
		}
		m_itemDatas.Sort(s_compareItemDataDesc);
		UpdateConsecutiveWinCount();
		return m_itemDatas;
	}

	private PeakArenaYunDianLuItemData GetOrCreateItemData(int _1)
	{
		if (!m_itemDataCache.TryGetValue(_1, out var value))
		{
			value = new PeakArenaYunDianLuItemData();
			m_itemDataCache.Add(_1, value);
		}
		return value;
	}

	private void UpdateConsecutiveWinCount()
	{
		string text = null;
		int num = 0;
		int num2 = 0;
		for (int num3 = m_itemDatas.Count - 1; num3 >= 0; num3--)
		{
			PeakArenaYunDianLuItemData peakArenaYunDianLuItemData = m_itemDatas.get_Item(num3);
			if (!CanJoinConsecutiveWin(peakArenaYunDianLuItemData))
			{
				peakArenaYunDianLuItemData.ConsecutiveWinCount = 0;
				text = null;
				num = 0;
				num2 = 0;
			}
			else
			{
				string userId = peakArenaYunDianLuItemData.ChampionInfo.UserId;
				num2 = ((!(text == userId) || peakArenaYunDianLuItemData.PlayOffSeasonNum != num + 1) ? 1 : (num2 + 1));
				peakArenaYunDianLuItemData.ConsecutiveWinCount = ((num2 >= 2) ? num2 : 0);
				text = userId;
				num = peakArenaYunDianLuItemData.PlayOffSeasonNum;
			}
		}
	}

	private bool CanJoinConsecutiveWin(PeakArenaYunDianLuItemData _1)
	{
		if (_1 == null || !_1.IsSeasonFinished || _1.ChampionInfo == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(_1.ChampionInfo.UserId))
		{
			return _1.ChampionInfo.UserId != "0";
		}
		return false;
	}

	private static int CompareItemDataDesc(PeakArenaYunDianLuItemData _1, PeakArenaYunDianLuItemData _1)
	{
		if (_1 == null)
		{
			if (_1 != null)
			{
				return 1;
			}
			return 0;
		}
		return _1?.PlayOffSeasonNum.CompareTo(_1.PlayOffSeasonNum) ?? (-1);
	}

	private void OnBackClick(UIControllerBase _1)
	{
		UIProcess uIProcess = m_mainCtrl?.CreateUIProcess(_1: false);
		if (uIProcess == null)
		{
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, (UIProcess uIProcess2, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnSkinClick(int _1)
	{
		if (_1 > 0)
		{
			ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(_1);
			if (configDataCharacterSkinInfo != null)
			{
				CharacterSkinUITask.StartTask(configDataCharacterSkinInfo, CurrentIntent, null, CharacterSkinShowMode.SkinShow, null, _1: false);
			}
		}
	}

	private void OnChampionClick(PeakArenaChampionInfo _1)
	{
		if (_1 == null || GameStaticVar.gamePlayer == null || string.IsNullOrEmpty(_1.UserId) || _1.UserId == "0" || _1.UserId == GameStaticVar.gamePlayer._0024PeD())
		{
			return;
		}
		PlayerSimpleInfoUITask.ShowPlayerSimpleInfoWithNet(_1.UserId, Vector3.zero, PostionType.Left, CurrentIntent, PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Friend, () =>
		{
			if (UIManager.Instance.FindUITaskWithName(typeof(PlayerSimpleInfoUITask).Name) is PlayerSimpleInfoUITask playerSimpleInfoUITask)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		});
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		if (_1 != null)
		{
			PlayerCardUITask.GetBussinessCardAndStartUITask(CurrentIntent, _1.UserId);
		}
	}
}
