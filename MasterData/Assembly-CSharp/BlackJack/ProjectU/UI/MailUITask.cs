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

namespace BlackJack.ProjectU.UI;

public sealed class MailUITask(string _1) : UITask(typeof(MailUITask).Name)
{
	public enum PipeLineStateMaskType
	{
		AllRefresh,
		ForUIClick,
		IsReadGetMailAttachment
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MailListUILayer",
			m_layerResPath = ConstDefine.m_mailResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MailListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MailListUIController"),
			m_ctrlName = "MailListUIController"
		}
	};

	private MailListUIController m_mailListUICtrl;

	private List<Mail> m_mailInfoCache = new List<Mail>();

	private Mail m_currentSelectedMail;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MailUITask StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MailUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is MailUITask result))
		{
			Debug.LogError("start MailUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		bool result = base.OnStart(_1, _1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		EnablePipelineStateMask(PipeLineStateMaskType.AllRefresh);
		m_currentSelectedMail = null;
		return result;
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
		m_currentSelectedMail = null;
		EnablePipelineStateMask(PipeLineStateMaskType.AllRefresh);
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

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		_1(obj: true);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ForUIClick))
		{
			return false;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.IsReadGetMailAttachment))
		{
			return;
		}
		List<Mail> list = new List<Mail>();
		List<Mail> list2 = new List<Mail>();
		foreach (Mail item in m_playerContext.GamePlayer._0024fxD())
		{
			if (item._0024mjb())
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		list2.Sort(MailCompare);
		list.Sort(MailCompare);
		m_mailInfoCache.Clear();
		m_mailInfoCache.AddRange(list2);
		m_mailInfoCache.AddRange(list);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (Mail item in m_mailInfoCache)
		{
			List<ItemInfo> list2 = item._0024sHd();
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			foreach (ItemInfo item2 in list2)
			{
				list.Add(UIUtility.GetItemIcon(item2.ItemId, item2.ItemType));
			}
		}
		return list;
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
		if (m_mailListUICtrl == null)
		{
			if (m_uiCtrlArray.Length != 0)
			{
				m_mailListUICtrl = m_uiCtrlArray[0] as MailListUIController;
			}
			m_mailListUICtrl.EventOnMailItemButtonClick += MailListUIController_OnMailItemButtonClick;
			m_mailListUICtrl.EventOnCloseButtonClick += MailListUIController_OnCloseButtonClick;
			m_mailListUICtrl.EventOnGetAllAttachments += MailListUIController_OnGetAllAttachments;
			m_mailListUICtrl.EventOnDeleteAll += MailListUIController_OnGetAllDelete;
			m_mailListUICtrl.m_mailDetailUICtrl.EventOnGetAttachmentButtonClick += MailDetailUIController_OnGetAttachmentButtonClick;
			m_mailListUICtrl.m_mailDetailUICtrl.EventOnGotoButtonClick += MailDetailUIController_GotoButtonClick;
			m_playerContext.EventOnMailReadAck += OnMailReadAck;
			m_playerContext.GamePlayer._0024jOd(OnMailRemoved);
		}
		else
		{
			Debug.LogError("MailListUIController is null");
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_mailListUICtrl.EventOnMailItemButtonClick -= MailListUIController_OnMailItemButtonClick;
		m_mailListUICtrl.EventOnCloseButtonClick -= MailListUIController_OnCloseButtonClick;
		m_mailListUICtrl.EventOnGetAllAttachments -= MailListUIController_OnGetAllAttachments;
		m_mailListUICtrl.EventOnDeleteAll -= MailListUIController_OnGetAllDelete;
		m_mailListUICtrl.m_mailDetailUICtrl.EventOnGetAttachmentButtonClick -= MailDetailUIController_OnGetAttachmentButtonClick;
		m_mailListUICtrl.m_mailDetailUICtrl.EventOnGotoButtonClick -= MailDetailUIController_GotoButtonClick;
		m_playerContext.EventOnMailReadAck -= OnMailReadAck;
		m_playerContext.GamePlayer._0024JOd(OnMailRemoved);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mailListUICtrl.Open();
		}
		if (!m_mailInfoCache.Contains(m_currentSelectedMail))
		{
			m_currentSelectedMail = null;
		}
		m_mailListUICtrl.UpdateMailInfoList(m_mailInfoCache, m_currentSelectedMail, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.AllRefresh));
		m_mailListUICtrl.UpdateCurrentSelectedMailDetail(m_currentSelectedMail, m_mailInfoCache.Count <= 0);
		LocalUserConfig.Instance.Data.MailEnterTime = m_playerContext.GetCurrServerTime();
		LocalUserConfig.Instance.Save();
	}

	protected override void PostUpdateView()
	{
	}

	private void MailListUIController_OnMailItemButtonClick(Mail _1)
	{
		m_currentSelectedMail = _1;
		EnablePipelineStateMask(PipeLineStateMaskType.ForUIClick);
		if (!_1._0024mjb())
		{
			MailReadNetTask mailReadNetTask = new MailReadNetTask(m_currentSelectedMail.InstanceId);
			mailReadNetTask.EventOnStop += (Task task) =>
			{
				MailReadNetTask mailReadNetTask2 = task as MailReadNetTask;
				if (mailReadNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(mailReadNetTask2.Result);
				}
				else
				{
					m_currentSelectedMail._0024Mjb();
				}
			};
			mailReadNetTask.Start();
		}
		StartUpdatePipeLine();
	}

	private void MailListUIController_OnGetAllAttachments()
	{
		int  = 0;
		m_playerContext.GamePlayer._0024uXd(out );
		if ( == 0)
		{
			MailAttachmentsAutoGetNetTask mailAttachmentsAutoGetNetTask = new MailAttachmentsAutoGetNetTask();
			mailAttachmentsAutoGetNetTask.EventOnStop += (Task task) =>
			{
				MailAttachmentsAutoGetNetTask mailAttachmentsAutoGetNetTask2 = task as MailAttachmentsAutoGetNetTask;
				if (mailAttachmentsAutoGetNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(mailAttachmentsAutoGetNetTask2.Reward);
					if (m_currentSelectedMail != null && m_currentSelectedMail._0024tHd())
					{
						m_currentSelectedMail = null;
					}
					EnablePipelineStateMask(PipeLineStateMaskType.AllRefresh);
					StartUpdatePipeLine();
				}
				else
				{
					HandleGetMailError(mailAttachmentsAutoGetNetTask2.Result);
				}
			};
			mailAttachmentsAutoGetNetTask.Start();
		}
		else
		{
			HandleGetMailError();
		}
	}

	private void MailListUIController_OnGetAllDelete()
	{
		if (HasUnReadMail(m_mailInfoCache))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MailDelete), () =>
			{
				MailListUIController_OnRemoveAllReadNet();
			}, null);
		}
		else
		{
			MailListUIController_OnRemoveAllReadNet();
		}
	}

	private bool HasUnReadMail(List<Mail> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return false;
		}
		return true;
	}

	private void MailListUIController_OnRemoveAllReadNet()
	{
		MaildRemoveAllReadMailNetTask maildRemoveAllReadMailNetTask = new MaildRemoveAllReadMailNetTask();
		maildRemoveAllReadMailNetTask.EventOnStop += (Task task) =>
		{
			MaildRemoveAllReadMailNetTask maildRemoveAllReadMailNetTask2 = task as MaildRemoveAllReadMailNetTask;
			if (maildRemoveAllReadMailNetTask2.Result == 0)
			{
				if (m_currentSelectedMail != null && m_currentSelectedMail._0024tHd())
				{
					m_currentSelectedMail = null;
				}
				EnablePipelineStateMask(PipeLineStateMaskType.AllRefresh);
				StartUpdatePipeLine();
			}
			else
			{
				HandleGetMailError(maildRemoveAllReadMailNetTask2.Result);
			}
		};
		maildRemoveAllReadMailNetTask.Start();
	}

	private void MailListUIController_OnCloseButtonClick()
	{
		UIProcess uIProcess = m_mailListUICtrl.CreateUIProcess(_1: false);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			MailListUIController_OnClose();
		});
	}

	private void MailListUIController_OnClose()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		Pause();
		ReturnPrevUITask();
	}

	private void HandleGetMailError(int _1)
	{
		switch (_1)
		{
		case 3801:
		case 3802:
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Mail_IsExpired));
			break;
		case 3804:
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Mail_IsExpired));
			break;
		default:
			CommonUtility.ShowErrorCodeStringInfo(_1);
			break;
		case 0:
			break;
		}
	}

	private void MailDetailUIController_OnGetAttachmentButtonClick(Mail _1)
	{
		int _2 = 0;
		m_playerContext.GamePlayer._0024GxD(_1.InstanceId, out _2);
		if (_2 == 0)
		{
			MailAttachmentsGetNetTask mailAttachmentsGetNetTask = new MailAttachmentsGetNetTask(m_currentSelectedMail.InstanceId);
			mailAttachmentsGetNetTask.EventOnStop += (Task task) =>
			{
				MailAttachmentsGetNetTask mailAttachmentsGetNetTask2 = task as MailAttachmentsGetNetTask;
				if (mailAttachmentsGetNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(mailAttachmentsGetNetTask2.Reward);
					m_currentSelectedMail._0024Ljb();
					if (_1._0024tHd())
					{
						Mail mail = m_mailInfoCache.Find((Mail mail2) => mail2 == _1);
						if (mail != null)
						{
							m_mailInfoCache.Remove(mail);
						}
						m_currentSelectedMail = null;
					}
					EnablePipelineStateMask(PipeLineStateMaskType.IsReadGetMailAttachment);
					StartUpdatePipeLine();
				}
				else
				{
					HandleGetMailError(mailAttachmentsGetNetTask2.Result);
				}
			};
			mailAttachmentsGetNetTask.Start();
		}
		else
		{
			HandleGetMailError(_2);
		}
	}

	private void MailDetailUIController_GotoButtonClick(Mail _1)
	{
		GameFunctionType gameFunctionType = _1._0024uHd();
		switch (gameFunctionType)
		{
		case GameFunctionType.GameFunctionType_None:
			return;
		case GameFunctionType.GameFunctionType_InformationCenter:
		{
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam("userInfo");
			WindowJump.JumpTo(WindowJump.JumpType.WebAction, windowJumpIntent);
			return;
		}
		}
		if (WindowJump.CanOpenJumpFunction(gameFunctionType, 0, 0, _1: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			Pause();
			WindowJumpIntent windowJumpIntent2 = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(gameFunctionType, windowJumpIntent2, true);
		}
	}

	private void OnMailRemoved(List<ulong> _1)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.AllRefresh);
		StartUpdatePipeLine();
	}

	private void OnMailReadAck(int _1)
	{
		if (_1 == 0)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.IsReadGetMailAttachment);
			StartUpdatePipeLine();
		}
		else
		{
			Debug.LogError("OnMailReadAck Result:" + _1);
		}
	}

	private int MailCompare(Mail _1, Mail _1)
	{
		bool flag = _1._0024sHd() != null && _1._0024sHd().Count > 0;
		bool flag2 = _1._0024sHd() != null && _1._0024sHd().Count > 0;
		if ((!flag && !flag2) || (flag & flag2))
		{
			long ticks = (_1.SendTime - _1.SendTime).Ticks;
			if (ticks == 0L)
			{
				return 0;
			}
			if (ticks > 0)
			{
				return 1;
			}
			if (ticks < 0)
			{
				return -1;
			}
		}
		else
		{
			if (flag)
			{
				return -1;
			}
			if (flag2)
			{
				return 1;
			}
		}
		return 0;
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
