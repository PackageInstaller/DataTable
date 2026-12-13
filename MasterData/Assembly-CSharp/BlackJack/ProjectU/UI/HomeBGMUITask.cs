using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HomeBGMUITask(string _1) : UITask(typeof(HomeBGMUITask).Name)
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

	public static bool StartTask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(HomeBGMUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is HomeBGMUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[HomeBGMUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[HomeBGMUITask] {_1}");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshCards(m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
		RefreshDetail();
		PlaySelectedBGM();
	}

	protected override void PostUpdateView()
	{
	}

	public void OnCloseButtonClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnChooseButtonClick(UIControllerBase _1)
	{
		ConfigDataBgmSongInfo configDataBgmSongInfo = m_dataList.get_Item(m_selected);
		Log($"OnChooseButtonClick {configDataBgmSongInfo.ID}");
		SaveBGM(configDataBgmSongInfo, () =>
		{
			UpdateView();
			Quit();
		});
	}

	public void OnCardClick(UIControllerBase _1)
	{
		HomeBGMCard homeBGMCard = _1 as HomeBGMCard;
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

	public void InitData(UIIntent _1)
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
			Log("先前保存的BGM是未解锁的, id " + loadedBgmId, _1: true);
		}
		else
		{
			m_selected = -1;
			Log("找不到先前保存的BGM的静态配置, id " + loadedBgmId, _1: true);
		}
	}

	public void Quit()
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshCards(bool _1 = false)
	{
		m_uiCtrl.ShowCards(m_dataList, OnCardClick, m_selected);
		if (_1)
		{
			m_uiCtrl.m_scrollRect.ScrollToTop();
		}
	}

	public void RefreshDetail()
	{
		if (m_dataList.IsIndexValid(m_selected))
		{
			ConfigDataBgmSongInfo configDataBgmSongInfo = m_dataList.get_Item(m_selected);
			string text = (string.IsNullOrEmpty(configDataBgmSongInfo.DetailCompose) ? null : configDataBgmSongInfo.GetLocCompose());
			string text2 = (string.IsNullOrEmpty(configDataBgmSongInfo.DetailSinger) ? null : configDataBgmSongInfo.GetLocSinger());
			string text3 = (string.IsNullOrEmpty(configDataBgmSongInfo.DetailHero) ? null : configDataBgmSongInfo.GetLocHero());
			m_uiCtrl.RefreshDetail(text, text2, text3);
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

	public void SaveBGM(ConfigDataBgmSongInfo _1, Action _1)
	{
		if (_1 == null)
		{
			Log("SaveBGM failed, param is null!", _1: true);
			return;
		}
		HomeSetBGMNetTask homeSetBGMNetTask = new HomeSetBGMNetTask(_1.ID);
		homeSetBGMNetTask.EventOnStop += (Task task) =>
		{
			HomeSetBGMNetTask homeSetBGMNetTask2 = task as HomeSetBGMNetTask;
			if (homeSetBGMNetTask2.IsNetworkError)
			{
				Log("SaveBGM retTask.IsNetworkError!", _1: true);
			}
			else
			{
				int result = homeSetBGMNetTask2.Result;
				Log($"SaveBGM resultCode {result}");
				if (result == 0)
				{
					if (_1 != null)
					{
						_1();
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
		return m_playerContext.GamePlayer._0024QVD();
	}
}
