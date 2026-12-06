using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Notice : UIController<NoticeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Notice_CheckDetail>(CallBack_CheckDetail);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Notice_CheckDetail>(CallBack_CheckDetail);
	}

	public void RP_RequestNoticeList()
	{
		FlushData_UpdateNoticeCache();
		FlushData_RefreshGameNoticeList();
	}

	public void RP_RequestNoticeDetail()
	{
	}

	public void RP_RequestEditorNoticeList()
	{
		FlushData_UpdateNoticeEditorCache();
		FlushData_RefreshGameNoticeList();
	}

	public void RP_SwitchGameNotice()
	{
		FlushData_RefreshGameNoticeList();
	}

	public void RP_ClearAllGameNoticeRed()
	{
		if (!Singleton<RedManager>.Get().CheckNoticeNotReadRedByType(NoticeClassify.Activity))
		{
			return;
		}
		List<ProtoData_NoticeData> listGameNotice = Model.GetListGameNotice();
		for (int i = 0; i < listGameNotice.Count; i++)
		{
			ProtoData_NoticeData protoData_NoticeData = listGameNotice.get_Item(i);
			if (Singleton<RedManager>.Get().CheckShowNoticeNotReadRed(protoData_NoticeData.noticeId))
			{
				Singleton<RedManager>.Get().SetNoticeReaded(protoData_NoticeData.noticeId);
			}
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_Notice_ReadNewNotice>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Notice>()?.Invoke();
	}

	public void RP_SwitchSystemNotice()
	{
		FlushData_RefreshSystemNoticeList();
	}

	public void RP_ClearAllSystemNoticeRed()
	{
		if (!Singleton<RedManager>.Get().CheckNoticeNotReadRedByType(NoticeClassify.System))
		{
			return;
		}
		List<ProtoData_NoticeData> listSystemNotice = Model.GetListSystemNotice();
		for (int i = 0; i < listSystemNotice.Count; i++)
		{
			ProtoData_NoticeData protoData_NoticeData = listSystemNotice.get_Item(i);
			if (Singleton<RedManager>.Get().CheckShowNoticeNotReadRed(protoData_NoticeData.noticeId))
			{
				Singleton<RedManager>.Get().SetNoticeReaded(protoData_NoticeData.noticeId);
			}
		}
		Singleton<SignalManager>.Get().Find<RedUpdate_Notice_ReadNewNotice>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Notice>()?.Invoke();
	}

	private void CallBack_CheckDetail(ProtoData_NoticeData noticeData, ProtoData_NoticeItemData[] items)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_NoticeDetail });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_RefreshNoticeDetail>()?.Invoke(noticeData);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_RefreshItemList>()?.Invoke(items);
	}

	private void FlushData_RefreshGameNoticeList()
	{
		List<ProtoData_NoticeData> listGameNotice = Model.GetListGameNotice();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_RefreshNoticeList>()?.Invoke(listGameNotice);
	}

	private void FlushData_RefreshSystemNoticeList()
	{
		List<ProtoData_NoticeData> listSystemNotice = Model.GetListSystemNotice();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_RefreshNoticeList>()?.Invoke(listSystemNotice);
	}

	private void FlushData_UpdateNoticeCache()
	{
		List<ProtoData_NoticeData> commonData = Singleton<NoticeManager>.Get().GetCommonData();
		List<ProtoData_NoticeData> maintainData = Singleton<NoticeManager>.Get().GetMaintainData();
		Model.UpdateCommonNotices(commonData);
		Model.UpdateMaintainNotices(maintainData);
	}

	private void FlushData_UpdateNoticeEditorCache()
	{
		List<ProtoData_NoticeData> commonData = Singleton<NoticeEditorManager>.Get().GetCommonData();
		List<ProtoData_NoticeData> maintainData = Singleton<NoticeEditorManager>.Get().GetMaintainData();
		Model.UpdateCommonNotices(commonData);
		Model.UpdateMaintainNotices(maintainData);
	}
}
