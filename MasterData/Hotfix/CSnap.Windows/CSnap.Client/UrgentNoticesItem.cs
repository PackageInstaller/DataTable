using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class UrgentNoticesItem : AUIItemView
{
	private class NoticeGoInfo
	{
		public bool isInit;

		public bool isUse;

		public GameObject go;

		public UITextMeshPro textTitle;

		public UITextMeshPro textContent;

		public void SetGo(GameObject NoticeGo)
		{
			go = NoticeGo;
			MonoUrgentNoticesItemCell component = go.GetComponent<MonoUrgentNoticesItemCell>();
			if (component != null)
			{
				textTitle = component.txtTitle;
				textContent = component.txtContent;
			}
			isInit = true;
		}

		public void SetUse(bool use)
		{
			isUse = use;
		}

		public void Clear()
		{
			Object.Destroy(go);
			isInit = false;
		}
	}

	private MonoUrgentNoticesItem _monoData;

	private ModelUrgentNotices _modelUrgentNotices;

	private UIPopMaskBlocker _uiPopMaskBlocker;

	private List<NoticeGoInfo> _noticesGoList;

	private List<NoticeGoInfo> _useNoticesGoList;

	protected override void OnOpen()
	{
		base.OnOpen();
		_noticesGoList = new List<NoticeGoInfo>();
		_useNoticesGoList = new List<NoticeGoInfo>();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoUrgentNoticesItem>();
		}
		if (_modelUrgentNotices == null)
		{
			_modelUrgentNotices = ModelFacade4All.GetModel<ModelUrgentNotices>();
		}
		if (_uiPopMaskBlocker == null)
		{
			_uiPopMaskBlocker = _monoData.transUIPopMaskBlocker.GetComponent<UIPopMaskBlocker>();
		}
		_uiPopMaskBlocker.SetOnClickFunc(OnBtnShowClick);
		UIUtils.SetActive(_monoData.goHide, flag: false);
		UIUtils.SetActive(_monoData.transNoticesList.gameObject, flag: false);
		RefreshNotices();
		SetListActive(isShowList: false);
		_monoData.btnShow.onClick.AddListener(OnBtnShowClick);
		Signals.Get<UpdateUrgentNoticesSignal>().AddListener(OnUpdateUrgentNoticesSignal);
		Signals.Get<LanguageSwitchSignal>().AddListener(OnLanguageSwitchSignal);
	}

	protected override void OnClose()
	{
		base.OnClose();
		for (int i = 0; i < _noticesGoList.Count; i++)
		{
			_noticesGoList.get_Item(i).Clear();
		}
		_noticesGoList.Clear();
		_useNoticesGoList.Clear();
		_monoData.btnShow.onClick.RemoveListener(OnBtnShowClick);
		Signals.Get<UpdateUrgentNoticesSignal>().RemoveListener(OnUpdateUrgentNoticesSignal);
		Signals.Get<LanguageSwitchSignal>().RemoveListener(OnLanguageSwitchSignal);
	}

	private void RefreshNotices()
	{
		GiveBackAllNoticeGo();
		_useNoticesGoList.Clear();
		List<UrgentNotice> urgentNotices = _modelUrgentNotices.GetUrgentNotices();
		UIUtils.SetActive(_monoData.gameObject, urgentNotices.Count > 0);
		if (urgentNotices.Count == 0)
		{
			SetListActive(isShowList: false);
		}
		for (int i = 0; i < urgentNotices.Count; i++)
		{
			UrgentNotice urgentNotice = urgentNotices.get_Item(i);
			NoticeGoInfo noticeGo = GetNoticeGo();
			noticeGo.go.transform.SetParent(_monoData.transNoticesList, worldPositionStays: false);
			UIUtils.SetActive(noticeGo.go, flag: true);
			noticeGo.go.transform.localRotation = Quaternion.identity;
			noticeGo.go.transform.localScale = UnityEngine.Vector3.one;
			if (noticeGo.textTitle != null)
			{
				noticeGo.textTitle.SetText(urgentNotice.Title);
			}
			if (noticeGo.textContent != null)
			{
				noticeGo.textContent.SetText(urgentNotice.Content);
				RectTransform component = noticeGo.textContent.GetComponent<RectTransform>();
				component.anchoredPosition = new Vector2(component.anchoredPosition.x, 0f);
			}
			_useNoticesGoList.Add(noticeGo);
		}
	}

	private NoticeGoInfo GetNoticeGo()
	{
		for (int i = 0; i < _noticesGoList.Count; i++)
		{
			NoticeGoInfo noticeGoInfo = _noticesGoList.get_Item(i);
			if (noticeGoInfo.isInit && !noticeGoInfo.isUse)
			{
				noticeGoInfo.SetUse(use: true);
				return noticeGoInfo;
			}
		}
		NoticeGoInfo noticeGoInfo2 = new NoticeGoInfo();
		noticeGoInfo2.SetGo(Object.Instantiate(_monoData.goNotice));
		noticeGoInfo2.SetUse(use: true);
		_noticesGoList.Add(noticeGoInfo2);
		return noticeGoInfo2;
	}

	private void GiveBackNoticeGo(NoticeGoInfo info)
	{
		info.SetUse(use: false);
		UIUtils.SetActive(info.go, flag: false);
	}

	private void GiveBackAllNoticeGo()
	{
		for (int i = 0; i < _noticesGoList.Count; i++)
		{
			NoticeGoInfo noticeGoInfo = _noticesGoList.get_Item(i);
			noticeGoInfo.SetUse(use: false);
			UIUtils.SetActive(noticeGoInfo.go, flag: false);
		}
	}

	private void SetListActive(bool isShowList)
	{
		Animation component = _monoData.goHide.GetComponent<Animation>();
		if (isShowList)
		{
			UIUtils.SetActive(_monoData.transNoticesList.gameObject, flag: true);
			_uiPopMaskBlocker.CreateMaskBlocker();
			for (int i = 0; i < _useNoticesGoList.Count; i++)
			{
				RectTransform component2 = _useNoticesGoList.get_Item(i).textContent.GetComponent<RectTransform>();
				component2.anchoredPosition = new Vector2(component2.anchoredPosition.x, 0f);
			}
			component?.Play("Ani_CommonTips_Alpha_In");
		}
		else
		{
			_uiPopMaskBlocker.ClearMaskBlocker();
			component?.Play("Ani_CommonTips_Alpha_Out");
			MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				UIUtils.SetActive(_monoData.transNoticesList.gameObject, flag: false);
			}, component.GetClip("Ani_CommonTips_Alpha_Out"));
		}
	}

	private void OnUpdateUrgentNoticesSignal()
	{
		RefreshNotices();
	}

	private void OnLanguageSwitchSignal()
	{
		RefreshNotices();
	}

	private void OnBtnShowClick()
	{
		bool listActive = !_monoData.transNoticesList.gameObject.activeSelf;
		SetListActive(listActive);
	}
}
