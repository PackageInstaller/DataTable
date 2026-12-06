using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_noticeBanner : UIComponent_noticeItem
{
	public GameObject uiObj_banner;

	public UILabel uiLabel_title;

	public UITexture uiTexture_banner;

	public UILabel uiLabel_brief;

	public UILabel uiLabel_endings;

	public GameObject uiObj_fail;

	public GameObject uiObj_loading;

	public Animation anim;

	public UILayoutTable uiLayout_content;

	public override void RefreshData(int sort, ProtoData_NoticeItemData data)
	{
		base.RefreshData(sort, data);
		RefreshTitle();
		RefreshBanner();
		RefreshBrief();
		RefreshEndings();
		Reposition();
	}

	public override void Reset()
	{
		uiTexture_banner.mainTexture = null;
		uiLabel_brief.text = string.Empty;
		uiLabel_title.text = string.Empty;
		GLMisc.SetActive(uiObj_fail, in_enable: false);
		GLMisc.SetActive(uiObj_loading, in_enable: false);
		GLMisc.SetActive(uiTexture_banner, in_enable: true);
		GLMisc.SetActive(uiObj_banner, in_enable: true);
		anim.Stop();
	}

	public void CB_Click()
	{
		string urlAtPosition = uiLabel_brief.GetUrlAtPosition(UICamera.lastWorldPosition);
		if (!string.IsNullOrEmpty(urlAtPosition))
		{
			ChannelSDKBridge.OpenURL(urlAtPosition);
		}
	}

	public override void RefreshBanner()
	{
		if (_item == null || string.IsNullOrEmpty(_item.banner))
		{
			GLMisc.SetActive(uiObj_loading, in_enable: false);
			GLMisc.SetActive(uiObj_banner, in_enable: false);
			anim.Stop();
			return;
		}
		Singleton<SignalManager>.Get().Subscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		GLMisc.SetActive(uiObj_loading, in_enable: true);
		anim.Play();
		GLMisc.SetActive(uiTexture_banner, in_enable: false);
		GLMisc.SetActive(uiObj_banner, in_enable: true);
		MonoSingleton<UIMgr>.Get().LoadUITextureFromWeb("Notice", "Notice/" + _item.banner, uiTexture_banner);
	}

	public void RefreshTitle()
	{
		if (_item != null)
		{
			uiLabel_title.text = _item.title;
			GLMisc.SetActive(uiLabel_title.gameObject, !string.IsNullOrEmpty(uiLabel_title.text));
		}
		else
		{
			uiLabel_title.text = string.Empty;
			GLMisc.SetActive(uiLabel_title.gameObject, in_enable: false);
		}
	}

	public override void RefreshBrief()
	{
		if (_item != null)
		{
			uiLabel_brief.text = _item.context;
			GLMisc.SetActive(uiLabel_brief.gameObject, !string.IsNullOrEmpty(uiLabel_brief.text));
		}
		else
		{
			uiLabel_brief.text = string.Empty;
			GLMisc.SetActive(uiLabel_brief.gameObject, in_enable: false);
		}
	}

	public override void RefreshEndings()
	{
		if (_item != null)
		{
			uiLabel_endings.text = _item.endings;
			GLMisc.SetActive(uiLabel_endings.gameObject, !string.IsNullOrEmpty(uiLabel_endings.text));
		}
		else
		{
			uiLabel_endings.text = string.Empty;
			GLMisc.SetActive(uiLabel_endings.gameObject, in_enable: false);
		}
	}

	public void Reposition()
	{
		uiLayout_content.Reposition();
	}

	private void CallBack_DownloadBanner(bool success, string res, UITexture uiTexture)
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__DownLoadTextureResult>(CallBack_DownloadBanner);
		if (_item != null && res == "Notice/" + _item.banner)
		{
			GLMisc.SetActive(uiObj_loading, in_enable: false);
			anim.Stop();
			if (!success)
			{
				GLMisc.SetActive(uiObj_fail, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiTexture_banner, in_enable: true);
			}
		}
	}
}
