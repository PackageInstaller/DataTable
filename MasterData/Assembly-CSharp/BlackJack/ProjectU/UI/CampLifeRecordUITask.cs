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

public sealed class CampLifeRecordUITask(string _1) : UITask(typeof(CampLifeRecordUITask).Name)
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

	public static CampLifeRecordUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CampLifeRecordUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CampLifeRecordUITask result))
		{
			Debug.LogError("start CampLifeRecordUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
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
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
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
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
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
		return base.OnNewIntent(_1, _1);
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
			m_mainCtrl.SetButtonClickListener("m_explainButton", delegate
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
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
			DelayPlayProcess(uIProcess, 1uL);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowShare) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeShare))
		{
			m_mainCtrl.ShowShareInfo(m_albumOpenInfo, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeShare));
		}
		else
		{
			m_mainCtrl.UpdateView(_1: true);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void PictureAlbumShare(int _1)
	{
		PictureAlbumShareNetTask pictureAlbumShareNetTask = new PictureAlbumShareNetTask(_1);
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
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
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
			CampBookUITask.Instance.SetBottomCtrlActive(_1: true);
		}
	}

	private void CampLiftRecordUIController_OnShowShareInfoCb(ConfigDataPictureAlbumOpenInfo _1, bool _1)
	{
		PlayerPrefs.SetInt(m_playerContext.GamePlayer._0024ojD() + "ConfigDataPictureAlbumOpenInfo" + _1.ID, 1);
		CampDiaryUtils.UpdateCampRecordRedPoint();
		m_albumOpenInfo = _1;
		if (_1)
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
			CampBookUITask.Instance.SetBottomCtrlActive(_1: false);
		}
	}

	private void CampLiftRecordUIController_OnShareCb(ConfigDataPictureAlbumOpenInfo _1)
	{
		ShareUITask.StartTask(null, null, ShareStart, CampLiftRecordUIController_BeforeShare, ShareEnd);
	}

	private void ShareStart()
	{
		m_mainCtrl.SetShareBtnActive(_1: false);
	}

	private void ShareEnd(int _1)
	{
		m_mainCtrl.SetShareBtnActive(_1: true);
		m_mainCtrl.UpdatePreAndNextBtn();
		m_mainCtrl.UpdateShareReward();
	}

	private void CampLiftRecordUIController_BeforeShare()
	{
		PictureAlbumShare(m_albumOpenInfo.ID);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
