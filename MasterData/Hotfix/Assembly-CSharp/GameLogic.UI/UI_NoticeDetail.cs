using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_NoticeDetail : UIBase
{
	[Header("条目列表")]
	[Header("通用节点")]
	public GameObject uiObj_normal;

	public UIComponent_noticeBanner uiCom_bannerNormal;

	[Header("特殊节点")]
	public GameObject uiObj_special;

	public UIComponent_noticeBanner uiCom_bannerSpecial;

	public UITexture uiTexture_banner;

	public GameObject uiObj_loading;

	private ProtoData_NoticeData _data;

	private ProtoData_NoticeItemData _item;

	private Ctrl_Notice _ctrl;

	private float _openTime;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Notice_RefreshNoticeDetail>(CallBack_RefreshNoticeDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Notice_RefreshItemList>(CallBack_RefreshItems);
		Singleton<SignalManager>.Get().Subscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Notice>();
		_openTime = Time.realtimeSinceStartup;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestNoticeDetail();
	}

	public void InitEditor()
	{
	}

	public void RequestEditorData()
	{
	}

	public void TermEditor()
	{
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Notice_RefreshNoticeDetail>(CallBack_RefreshNoticeDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Notice_RefreshItemList>(CallBack_RefreshItems);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		_data = null;
		_item = null;
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
	}

	private void CallBack_RefreshNoticeDetail(ProtoData_NoticeData noticeData)
	{
		if (noticeData != null)
		{
			_data = noticeData;
			if (string.IsNullOrEmpty(_data.banner))
			{
				GLMisc.SetActive(uiObj_normal, in_enable: true);
				GLMisc.SetActive(uiObj_special, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_normal, in_enable: false);
				GLMisc.SetActive(uiObj_special, in_enable: true);
				RequestBanner(_data.banner);
			}
		}
	}

	private void CallBack_RefreshItems(ProtoData_NoticeItemData[] items)
	{
		if (items == null || items.Length == 0)
		{
			_item = null;
		}
		else
		{
			_item = items[0];
		}
		if (GLMisc.GetActive(uiObj_normal))
		{
			uiCom_bannerNormal.RefreshData(1, _item);
		}
		else
		{
			uiCom_bannerSpecial.RefreshData(1, _item);
		}
	}

	private void CallBack_AddNoticeItem(ProtoData_NoticeItemData item)
	{
	}

	private void CallBack_DeleteNoticeItem(int sort)
	{
		if (sort == 1)
		{
			_item = null;
			if (GLMisc.GetActive(uiObj_normal))
			{
				uiCom_bannerNormal.RefreshData(1, _item);
			}
			else
			{
				uiCom_bannerSpecial.RefreshData(1, _item);
			}
		}
	}

	private void CallBack_FixNoticeItem(NoticeEditUnit unit, int sort)
	{
		UIComponent_noticeBanner uIComponent_noticeBanner = null;
		uIComponent_noticeBanner = ((!GLMisc.GetActive(uiObj_normal)) ? uiCom_bannerSpecial : uiCom_bannerNormal);
		switch (unit)
		{
		case NoticeEditUnit.Banner:
			uIComponent_noticeBanner.RefreshBanner();
			uIComponent_noticeBanner.Reposition();
			break;
		case NoticeEditUnit.Context:
			uIComponent_noticeBanner.RefreshBrief();
			uIComponent_noticeBanner.Reposition();
			break;
		case NoticeEditUnit.Endings:
			uIComponent_noticeBanner.RefreshEndings();
			uIComponent_noticeBanner.Reposition();
			break;
		}
	}

	private void CallBack_SetItemSort(int sort, int offset)
	{
	}

	private void CallBack_DownloadBanner(bool success, string res, UITexture uiTexture)
	{
		if (_data != null && !string.IsNullOrEmpty(_data.banner))
		{
			string text = _data.banner.Split(".png")[0];
			if (!(res == "Notice/" + text + "_inner.png.rtex"))
			{
				return;
			}
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
			if (!success)
			{
				return;
			}
			GLMisc.SetActive(uiTexture_banner, in_enable: true);
			if (!string.IsNullOrEmpty(_data.brief))
			{
				string[] array = _data.brief.Split(';');
				if (array.Length >= 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
				{
					uiTexture_banner.width = result;
					uiTexture_banner.height = result2;
				}
			}
			GLMisc.SetActive(uiObj_loading, in_enable: false);
		}
		else
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		}
	}

	private void RequestBanner(string path)
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		GLMisc.SetActive(uiObj_loading, in_enable: true);
		GLMisc.SetActive(uiTexture_banner, in_enable: false);
		string text = path.Split(".png")[0];
		MonoSingleton<UIMgr>.Get().LoadUITextureFromWeb("Notice", "Notice/" + text + "_inner.png.rtex", uiTexture_banner);
	}
}
