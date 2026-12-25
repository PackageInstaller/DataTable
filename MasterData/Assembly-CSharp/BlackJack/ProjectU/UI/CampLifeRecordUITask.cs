using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CampLifeRecordUITask(string p1) : UITask(typeof(CampLifeRecordUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		ShowList,
		ShowShare,
		ChangeShare
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "CampLiftRecordUI",
			m_layerResPath = ConstDefine.m_campLiftRecordUIResPath
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CampLiftRecordUI",
			m_attachPath = "/",
			m_ctrlName = "CampLiftRecordUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampLiftRecordUIController")
		}
	};

	private CampLiftRecordUIController m_mainCtrl;

	private ConfigDataPictureAlbumOpenInfo m_albumOpenInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampLifeRecordUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(CampLifeRecordUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is CampLifeRecordUITask result))
		{
			Debug.LogError("start CampLifeRecordUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(p1, p2);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowShare))
		{
			CollectSprite(m_assets, m_albumOpenInfo.ResourcePath);
		}
		else
		{
			foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
			{
				CollectSprite(m_assets, item.Value.Image);
			}
		}
		return m_assets;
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
		if (m_uiCtrlArray.Length == 0)
		{
			return;
		}
		m_mainCtrl = m_uiCtrlArray[0] as CampLiftRecordUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnCloseCb += CampLiftRecordUIController_OnEventOnCloseCb;
			m_mainCtrl.EventOnItemCb += CampLiftRecordUIController_OnShowShareInfoCb;
			m_mainCtrl.EventOnShareCb += CampLiftRecordUIController_OnShareCb;
			m_mainCtrl.EventOnCloseShareCb += CampLiftRecordUIController_OnCloseShareInfoCb;
			m_mainCtrl.SetButtonClickListener("m_explainButton", (UIControllerBase p1) =>
			{
				FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ShareBook);
			});
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnCloseCb -= CampLiftRecordUIController_OnEventOnCloseCb;
			m_mainCtrl.EventOnItemCb -= CampLiftRecordUIController_OnShowShareInfoCb;
			m_mainCtrl.EventOnShareCb -= CampLiftRecordUIController_OnShareCb;
			m_mainCtrl.EventOnCloseShareCb -= CampLiftRecordUIController_OnCloseShareInfoCb;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			UIProcess p = m_mainCtrl.CreateUIProcess(p1: true);
			DelayPlayProcess(p, 1uL);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowShare) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeShare))
		{
			m_mainCtrl.ShowShareInfo(m_albumOpenInfo, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeShare));
		}
		else
		{
			m_mainCtrl.UpdateView(p1: true);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void PictureAlbumShare(int p1)
	{
		PictureAlbumShareNetTask pictureAlbumShareNetTask = new PictureAlbumShareNetTask(p1);
		pictureAlbumShareNetTask.EventOnStop += (Task task) =>
		{
			PictureAlbumShareNetTask pictureAlbumShareNetTask2 = task as PictureAlbumShareNetTask;
			if (pictureAlbumShareNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(pictureAlbumShareNetTask2.Result);
			}
		};
		pictureAlbumShareNetTask.Start();
	}

	private void CampLiftRecordUIController_OnEventOnCloseCb()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
			if (CampBookUITask.Instance != null)
			{
				CampBookUITask.Instance.Pause();
			}
			ReturnPrevUITask();
		});
	}

	private void CampLiftRecordUIController_OnCloseShareInfoCb()
	{
		EnablePipelineStateMask(PipeLineStateMaskType.ShowList);
		m_mainCtrl.CloseShareInfo();
		m_mainCtrl.UpdateView();
		if (CampBookUITask.Instance != null)
		{
			CampBookUITask.Instance.SetBottomCtrlActive(p1: true);
		}
	}

	private void CampLiftRecordUIController_OnShowShareInfoCb(ConfigDataPictureAlbumOpenInfo p1, bool p2)
	{
		PlayerPrefs.SetInt(m_playerContext.GamePlayer._0024qkD() + "ConfigDataPictureAlbumOpenInfo" + p1.ID, 1);
		CampDiaryUtils.UpdateCampRecordRedPoint();
		m_albumOpenInfo = p1;
		if (p2)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeShare);
		}
		else
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ShowShare);
		}
		StartUpdatePipeLine();
		if (CampBookUITask.Instance != null)
		{
			CampBookUITask.Instance.SetBottomCtrlActive(p1: false);
		}
	}

	private void CampLiftRecordUIController_OnShareCb(ConfigDataPictureAlbumOpenInfo p1)
	{
		ShareUITask.StartTask(null, null, ShareStart, CampLiftRecordUIController_BeforeShare, ShareEnd);
	}

	private void ShareStart()
	{
		m_mainCtrl.SetShareBtnActive(p1: false);
	}

	private void ShareEnd(int p1)
	{
		m_mainCtrl.SetShareBtnActive(p1: true);
		m_mainCtrl.UpdatePreAndNextBtn();
		m_mainCtrl.UpdateShareReward();
	}

	private void CampLiftRecordUIController_BeforeShare()
	{
		PictureAlbumShare(m_albumOpenInfo.ID);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
