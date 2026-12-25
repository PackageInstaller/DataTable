using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HomeBGMUITask(string p1) : UITask(typeof(HomeBGMUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeBGMUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/BGMChangeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeBGMUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeBGMUIController"),
			m_ctrlName = "HomeBGMUIController"
		}
	};

	private HomeBGMUIController m_uiCtrl;

	private List<ConfigDataBgmSongInfo> m_dataList;

	private int m_selected = -1;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(UIIntent p1, Action p2 = null)
	{
		string name = typeof(HomeBGMUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is HomeBGMUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[HomeBGMUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[HomeBGMUITask] {p1}");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		HomeMainUITask.PlayBgMusic();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as HomeBGMUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnChoose", OnChooseButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshCards(m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
		RefreshDetail();
		PlaySelectedBGM();
	}

	protected override void PostUpdateView()
	{
	}

	public void OnCloseButtonClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnChooseButtonClick(UIControllerBase p1)
	{
		ConfigDataBgmSongInfo configDataBgmSongInfo = m_dataList.get_Item(m_selected);
		Log($"OnChooseButtonClick {configDataBgmSongInfo.ID}");
		SaveBGM(configDataBgmSongInfo, () =>
		{
			UpdateView();
			Quit();
		});
	}

	public void OnCardClick(UIControllerBase p1)
	{
		HomeBGMCard homeBGMCard = p1 as HomeBGMCard;
		ConfigDataBgmSongInfo configDataBgmSongInfo = m_dataList.get_Item(homeBGMCard.DataIndex);
		Log($"OnCardClick: index {homeBGMCard.DataIndex}, bgm id {configDataBgmSongInfo.ID}");
		if (!HomeBGMHelper.IsBGMUnlock(configDataBgmSongInfo))
		{
			HomeBGMHelper.ShowTip1();
		}
		else if (homeBGMCard.DataIndex != m_selected)
		{
			m_selected = homeBGMCard.DataIndex;
			UpdateView();
		}
	}

	public void InitData(UIIntent p1)
	{
		if (m_dataList == null)
		{
			m_dataList = new List<ConfigDataBgmSongInfo>();
		}
		else
		{
			m_dataList.Clear();
		}
		foreach (ConfigDataBgmSongInfo item in ConfigDataLoader.Instance.GetAllConfigDataBgmSongInfoEx())
		{
			m_dataList.Add(item);
		}
		if (m_dataList.IsNullOrEmpty())
		{
			m_selected = -1;
			return;
		}
		int loadedBgmId = LoadBGM();
		int num = m_dataList.FindIndex((ConfigDataBgmSongInfo configDataBgmSongInfo) => configDataBgmSongInfo.ID == loadedBgmId);
		if (num >= 0)
		{
			if (HomeBGMHelper.IsBGMUnlock(m_dataList.get_Item(num)))
			{
				m_selected = num;
				return;
			}
			m_selected = -1;
			Log("先前保存的BGM是未解锁的, id " + loadedBgmId, p2: true);
		}
		else
		{
			m_selected = -1;
			Log("找不到先前保存的BGM的静态配置, id " + loadedBgmId, p2: true);
		}
	}

	public void Quit()
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshCards(bool p1 = false)
	{
		m_uiCtrl.ShowCards(m_dataList, OnCardClick, m_selected);
		if (p1)
		{
			m_uiCtrl.m_scrollRect.ScrollToTop();
		}
	}

	public void RefreshDetail()
	{
		if (m_dataList.IsIndexValid(m_selected))
		{
			ConfigDataBgmSongInfo configDataBgmSongInfo = m_dataList.get_Item(m_selected);
			string p = (string.IsNullOrEmpty(configDataBgmSongInfo.DetailCompose) ? null : configDataBgmSongInfo.GetLocCompose());
			string p2 = (string.IsNullOrEmpty(configDataBgmSongInfo.DetailSinger) ? null : configDataBgmSongInfo.GetLocSinger());
			string p3 = (string.IsNullOrEmpty(configDataBgmSongInfo.DetailHero) ? null : configDataBgmSongInfo.GetLocHero());
			m_uiCtrl.RefreshDetail(p, p2, p3);
		}
		else
		{
			m_uiCtrl.RefreshDetail(string.Empty, string.Empty, string.Empty);
		}
	}

	public void PlaySelectedBGM()
	{
		if (m_dataList.IsIndexValid(m_selected))
		{
			HomeBGMHelper.PlayBGM(m_dataList.get_Item(m_selected));
		}
	}

	public void SaveBGM(ConfigDataBgmSongInfo p1, Action p2)
	{
		if (p1 == null)
		{
			Log("SaveBGM failed, param is null!", p2: true);
			return;
		}
		HomeSetBGMNetTask homeSetBGMNetTask = new HomeSetBGMNetTask(p1.ID);
		homeSetBGMNetTask.EventOnStop += (Task task) =>
		{
			HomeSetBGMNetTask homeSetBGMNetTask2 = task as HomeSetBGMNetTask;
			if (homeSetBGMNetTask2.IsNetworkError)
			{
				Log("SaveBGM retTask.IsNetworkError!", p2: true);
			}
			else
			{
				int result = homeSetBGMNetTask2.Result;
				Log($"SaveBGM resultCode {result}");
				if (result == 0)
				{
					if (p2 != null)
					{
						p2();
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(result);
				}
			}
		};
		homeSetBGMNetTask.Start();
	}

	public int LoadBGM()
	{
		return m_playerContext.GamePlayer._0024kce();
	}
}
