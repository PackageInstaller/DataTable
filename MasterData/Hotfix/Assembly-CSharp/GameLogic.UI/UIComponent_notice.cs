using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_notice : UIComponentBase
{
	[Header("公告节点")]
	public GameObject uiObj_nodeBanner;

	public GameObject uiObj_nodeText;

	[Header("背景")]
	public UIWidget uiWidget_collider;

	[Header("公告类型")]
	public UILabel uiLabel_title;

	[Header("Banner")]
	public UITexture uiTexture_banner;

	[Header("提要")]
	public UILabel uiLabel_brief;

	public UI2DSprite uiSprite_briefBg;

	[Header("图片加载")]
	public GameObject uiObj_fail;

	public GameObject uiObj_loading;

	private ProtoData_NoticeData _data;

	private List<ProtoData_NoticeItemData> _listCopyItems;

	public int ID
	{
		get
		{
			if (_data == null)
			{
				return 0;
			}
			return _data.noticeId;
		}
	}

	public byte Sort => (byte)((_data != null) ? _data.ID : 0);

	public bool HasBanner
	{
		get
		{
			if (_data == null)
			{
				return false;
			}
			return !string.IsNullOrEmpty(_data.banner);
		}
	}

	public int Height
	{
		get
		{
			if (HasBanner)
			{
				return uiTexture_banner.height;
			}
			return uiSprite_briefBg.height;
		}
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		_data = null;
	}

	public override void Reset()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		_data = null;
		uiTexture_banner.mainTexture = null;
		GLMisc.SetActive(uiObj_fail, in_enable: false);
		GLMisc.SetActive(uiObj_loading, in_enable: false);
		GLMisc.SetActive(uiTexture_banner, in_enable: true);
		GLMisc.SetActive(uiObj_nodeBanner, in_enable: false);
		GLMisc.SetActive(uiObj_nodeText, in_enable: false);
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_listCopyItems == null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_CheckDetail>()?.Invoke(_data, _data.items);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_CheckDetail>()?.Invoke(_data, _listCopyItems.ToArray());
		}
		if (Singleton<RedManager>.Get().CheckShowNoticeNotReadRed(_data.noticeId))
		{
			Singleton<RedManager>.Get().SetNoticeReaded(_data.noticeId);
			GLMisc.SetRedPoint(transform, active: false);
			Singleton<SignalManager>.Get().Find<RedUpdate_Notice_ReadNewNotice>()?.Invoke();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Notice>()?.Invoke();
		}
	}

	public void RefreshData(ProtoData_NoticeData data)
	{
		if (data != null)
		{
			_data = data;
			Flush();
		}
	}

	public void Flush()
	{
		if (_data != null)
		{
			uiLabel_title.text = _data.subtitle;
			uiLabel_brief.text = _data.subtitle;
			if (HasBanner)
			{
				RequestBanner(_data.banner);
				uiWidget_collider.height = uiTexture_banner.height;
				GLMisc.SetActive(uiObj_nodeBanner, in_enable: true);
				GLMisc.SetActive(uiObj_nodeText, in_enable: false);
			}
			else
			{
				uiTexture_banner.mainTexture = null;
				uiWidget_collider.height = uiSprite_briefBg.height;
				GLMisc.SetActive(uiObj_nodeBanner, in_enable: false);
				GLMisc.SetActive(uiObj_nodeText, in_enable: true);
			}
			RefreshReddot(HasBanner);
		}
	}

	public void RefreshNewSign(bool enabled)
	{
	}

	public void RefreshReddot(bool HasBanner)
	{
		if (HasBanner)
		{
			GLMisc.SetRedPoint(transform, Singleton<RedManager>.Get().CheckShowNoticeNotReadRed(_data.noticeId), 465, 139);
		}
		else
		{
			GLMisc.SetRedPoint(transform, Singleton<RedManager>.Get().CheckShowNoticeNotReadRed(_data.noticeId), 465, 49);
		}
	}

	public void EnterOrQuitEdit(ProtoData_NoticeData copy, List<ProtoData_NoticeItemData> listItem)
	{
		if (copy != null)
		{
			_data = copy;
			_listCopyItems = listItem;
		}
	}

	public void RefreshSubtitle()
	{
		uiLabel_title.text = _data.subtitle;
	}

	public void RefreshTypeColor()
	{
	}

	public void RefreshBrief()
	{
		uiLabel_brief.text = _data.subtitle;
	}

	public void RefreshBanner()
	{
		if (HasBanner)
		{
			RequestBanner(_data.banner);
			uiWidget_collider.height = uiTexture_banner.height;
			GLMisc.SetActive(uiObj_nodeBanner, in_enable: true);
			GLMisc.SetActive(uiObj_nodeText, in_enable: false);
		}
		else
		{
			uiTexture_banner.mainTexture = null;
			uiWidget_collider.height = uiSprite_briefBg.height;
			GLMisc.SetActive(uiObj_nodeBanner, in_enable: false);
			GLMisc.SetActive(uiObj_nodeText, in_enable: true);
		}
	}

	public void EnableTimestamp()
	{
	}

	private void RequestBanner(string path)
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		GLMisc.SetActive(uiObj_loading, in_enable: true);
		GLMisc.SetActive(uiTexture_banner, in_enable: false);
		MonoSingleton<UIMgr>.Get().LoadUITextureFromWeb("Notice", "Notice/" + path, uiTexture_banner);
	}

	private void CallBack_DownloadBanner(bool success, string res, UITexture uiTexture)
	{
		if (_data != null)
		{
			if (res == "Notice/" + _data.banner)
			{
				Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
				GLMisc.SetActive(uiObj_loading, in_enable: false);
				if (!success)
				{
					GLMisc.SetActive(uiObj_fail, in_enable: true);
				}
				else
				{
					GLMisc.SetActive(uiTexture_banner, in_enable: true);
				}
				Singleton<SignalManager>.Get().Find<Signal_NoticeEditor_FlushData_Reposition>()?.Invoke();
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		}
	}
}
