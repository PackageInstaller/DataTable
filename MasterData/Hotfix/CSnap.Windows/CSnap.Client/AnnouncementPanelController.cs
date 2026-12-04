using System.Collections;
using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class AnnouncementPanelController : APanelController
{
	private enum LanguageID
	{
		Activity = 282,
		System
	}

	private MonoAnnouncementPanelController monoData;

	private ModelAnnouncement modelData;

	private AnnouncementType _annoType;

	private int firstSelectIndex;

	private const int CONST_LIST_IS_NULL = -1;

	private List<AnnouncementData> _ls_AnnoAct;

	private List<AnnouncementData> _LS_AnnoSys;

	private AnnouncementData _curAnnoData;

	private Texture2D _curTexture;

	private float _lookTime;

	private Dictionary<string, AnnTextureComponentData> _dc_LoadingTextures = new Dictionary<string, AnnTextureComponentData>();

	private bool _isActivityTab;

	private RectTransform _rectContentR;

	private RectTransform _rectAnnounceInfoItem;

	private RectTransform _rectTransImg;

	private RectTransform _rectContentL;

	protected override void OnInit()
	{
		_rectContentR = monoData.contentR.GetComponent<RectTransform>();
		_rectAnnounceInfoItem = monoData.AnnounceInfoItem.GetComponent<RectTransform>();
		_rectTransImg = monoData.transImg.GetComponent<RectTransform>();
		_rectContentL = monoData.contentL.GetComponent<RectTransform>();
	}

	protected override void OnOpen()
	{
		Signals.Get<RefreshAnnouncementRedDotSignal>().AddListener(OnRefreshRedDot);
		Signals.Get<RefreshAnnouncementSignal>().AddListener(OnAnnouncementRefresh);
		Signals.Get<RefreshAnnouncementTextureSignal>().AddListener(OnLoadedTexture);
		if (modelData == null)
		{
			modelData = ModelFacade4Lobby.GetModel<ModelAnnouncement>();
		}
		if (string.IsNullOrEmpty(modelData.AnnouncementUrl))
		{
			string annoUrl = ModelFacade4All.GetModel<ModelLogin>().AnnoUrl;
			if (!string.IsNullOrEmpty(annoUrl))
			{
				modelData.SetUrl(annoUrl);
			}
		}
		if (!modelData.IsLoading)
		{
			OnAnnouncementRefresh();
			return;
		}
		UIUtils.SetActive(monoData.scrollL.gameObject, !modelData.IsLoading);
		UIUtils.SetActive(monoData.InforPanelR.gameObject, !modelData.IsLoading);
		UIUtils.SetActive(monoData.goWait, modelData.IsLoading);
		_lookTime = Time.realtimeSinceStartup;
	}

	protected override void OnClose()
	{
		Signals.Get<RefreshAnnouncementSignal>().RemoveListener(OnAnnouncementRefresh);
		Signals.Get<RefreshAnnouncementTextureSignal>().RemoveListener(OnLoadedTexture);
		Signals.Get<RefreshAnnouncementRedDotSignal>().RemoveListener(OnRefreshRedDot);
		_ls_AnnoAct = null;
		_LS_AnnoSys = null;
		Object.Destroy(_curTexture);
		_curTexture = null;
		ClearLoadingTextureDc();
		StopAllCoroutines();
	}

	private void RefreshAnno(int LIndex)
	{
		monoData.listContent.Clear();
		ClearLoadingTextureDc();
		if (LIndex <= -1)
		{
			UIUtils.SetActive(monoData.InforPanelR.gameObject, flag: false);
			UIUtils.SetActive(monoData.scrollL.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.InforPanelR.gameObject, flag: true);
		UIUtils.SetActive(monoData.scrollL.gameObject, flag: true);
		_curAnnoData = ((_annoType == AnnouncementType.Activity) ? _ls_AnnoAct.get_Item(LIndex) : _LS_AnnoSys.get_Item(LIndex));
		if (string.IsNullOrEmpty(_curAnnoData.title))
		{
			UIUtils.SetActive(monoData.transTitle.gameObject, flag: false);
		}
		else
		{
			UIUtils.SetActive(monoData.transTitle.gameObject, flag: true);
			monoData.txtAnnounce.text = _curAnnoData.title;
		}
		if (_curAnnoData.type == FileType.Text)
		{
			UIUtils.SetActive(monoData.transImg.gameObject, flag: false);
			UIUtils.SetActive(monoData.AnnounceInfoItem.gameObject, flag: true);
			if (!string.IsNullOrEmpty(_curAnnoData.titleImage))
			{
				UIUtils.SetActive(monoData.rawimgTitle.gameObject, flag: false);
				UIUtils.SetActive(monoData.waitTitleImg.gameObject, flag: true);
				AddLoadingTexture(_curAnnoData.titleImage, monoData.rawimgTitle, monoData.waitTitleImg, AnnounceImageType.TitleImage);
			}
			else
			{
				UIUtils.SetActive(monoData.rawimgTitle.gameObject, flag: false);
				UIUtils.SetActive(monoData.waitTitleImg.gameObject, flag: false);
			}
			bool flag = _curAnnoData.contentGroup != null && _curAnnoData.contentGroup.Count > 0;
			UIUtils.SetActive(monoData.listContent.gameObject, flag);
			if (flag)
			{
				foreach (ContentGroup item in _curAnnoData.contentGroup)
				{
					SetContent(item);
				}
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(_rectAnnounceInfoItem);
		}
		else if (_curAnnoData.type == FileType.Image)
		{
			UIUtils.SetActive(monoData.transImg.gameObject, flag: true);
			UIUtils.SetActive(monoData.waitImg.gameObject, flag: true);
			UIUtils.SetActive(monoData.transTitle.gameObject, flag: false);
			UIUtils.SetActive(monoData.rawimgAnnounce.gameObject, flag: false);
			UIUtils.SetActive(monoData.AnnounceInfoItem.gameObject, flag: false);
			AddLoadingTexture(_curAnnoData.imageContent, monoData.rawimgAnnounce, monoData.waitImg, AnnounceImageType.ContentImage);
		}
		UIUtils.SetActive(monoData.uibtnJump.gameObject, _curAnnoData.jumpId != 0);
		_rectContentR.anchoredPosition = Vector2.zero;
		StartCoroutine(DelayRebuild());
	}

	private IEnumerator DelayRebuild()
	{
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(_rectContentR);
	}

	private void SetContent(ContentGroup contentInfo)
	{
		MonoAnnounceContentItem component = monoData.listContent.AddListItem().GetComponent<MonoAnnounceContentItem>();
		if (!string.IsNullOrEmpty(contentInfo.content))
		{
			UIUtils.SetActive(component.txtAnnounceDes.gameObject, flag: true);
			component.txtAnnounceDes.SetText(contentInfo.content);
		}
		else
		{
			UIUtils.SetActive(component.txtAnnounceDes.gameObject, flag: false);
		}
		if (!string.IsNullOrEmpty(contentInfo.contentImage))
		{
			UIUtils.SetActive(component.rawimgContent.gameObject, flag: false);
			UIUtils.SetActive(component.waitContentImg.gameObject, flag: true);
			AddLoadingTexture(contentInfo.contentImage, component.rawimgContent, component.waitContentImg, AnnounceImageType.GroupImage);
		}
		else
		{
			UIUtils.SetActive(component.rawimgContent.gameObject, flag: false);
			UIUtils.SetActive(component.waitContentImg.gameObject, flag: false);
		}
	}

	private void RefreshTopTab()
	{
		_isActivityTab = _LS_AnnoSys.Count <= 0 && _ls_AnnoAct.Count > 0;
		DoRefreshTopTab();
		AnnouncementType type = (_isActivityTab ? AnnouncementType.Activity : AnnouncementType.System);
		OnSelectAnnoType(type);
	}

	private void DoRefreshTopTab()
	{
		UIUtils.SetActive(monoData.normalRootSys.gameObject, _isActivityTab);
		UIUtils.SetActive(monoData.normalRootAct.gameObject, !_isActivityTab);
		UIUtils.SetActive(monoData.isOnRootSys.gameObject, !_isActivityTab);
		UIUtils.SetActive(monoData.isOnRootAct.gameObject, _isActivityTab);
	}

	private void OnSelectAnnoType(AnnouncementType type)
	{
		_annoType = type;
		List<AnnouncementData> list = ((_annoType != AnnouncementType.Activity) ? _LS_AnnoSys : _ls_AnnoAct);
		monoData.scrollL.ClearSelect();
		_rectContentL.anchoredPosition = Vector2.zero;
		if (list == null || list.Count == 0)
		{
			RefreshAnno(-1);
			return;
		}
		monoData.scrollL.SetSelectChangeCallback(OnClickAnnoTab);
		monoData.scrollL.UpdateScrollView(list);
		monoData.scrollL.SetSelect(firstSelectIndex);
	}

	private void OnClickAnnoTab(int oldIndex, int newIndex)
	{
		RefreshAnno(newIndex);
	}

	private void AddLoadingTexture(string url, RawImage img, Transform waiting, AnnounceImageType type)
	{
		if (_dc_LoadingTextures.TryGetValue(url, out var value))
		{
			value.AddData(new AnnTextureComponent(img, waiting, type));
			return;
		}
		AnnTextureComponentData annTextureComponentData = new AnnTextureComponentData();
		annTextureComponentData.AddData(new AnnTextureComponent(img, waiting, type));
		_dc_LoadingTextures.Add(url, annTextureComponentData);
		modelData.GetTextureByUrl(url);
	}

	private void OnLoadedTexture(string url, bool success)
	{
		if (!_dc_LoadingTextures.TryGetValue(url, out var value))
		{
			return;
		}
		Texture2D loadedTextureByUrl = modelData.GetLoadedTextureByUrl(url);
		foreach (AnnTextureComponent lstDatum in value.lstData)
		{
			UIUtils.SetActive(lstDatum.rawImg.gameObject, success);
			UIUtils.SetActive(lstDatum.waitingTrans.gameObject, flag: false);
			if (success)
			{
				lstDatum.rawImg.texture = loadedTextureByUrl;
				lstDatum.rawImg.SetNativeSize();
				switch (lstDatum.annType)
				{
				case AnnounceImageType.ContentImage:
					LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransImg);
					break;
				case AnnounceImageType.GroupImage:
					LayoutRebuilder.ForceRebuildLayoutImmediate(lstDatum.rawImg.transform.parent.GetComponent<RectTransform>());
					LayoutRebuilder.ForceRebuildLayoutImmediate(_rectAnnounceInfoItem);
					LayoutRebuilder.ForceRebuildLayoutImmediate(_rectContentR);
					break;
				case AnnounceImageType.TitleImage:
					LayoutRebuilder.ForceRebuildLayoutImmediate(_rectContentR);
					break;
				}
			}
		}
		value.Clear();
		_dc_LoadingTextures.Remove(url);
	}

	private void ClearLoadingTextureDc()
	{
		foreach (KeyValuePair<string, AnnTextureComponentData> dc_LoadingTexture in _dc_LoadingTextures)
		{
			dc_LoadingTexture.Value.Clear();
		}
		_dc_LoadingTextures.Clear();
	}

	private void OnAnnouncementRefresh()
	{
		UIUtils.SetActive(monoData.scrollL.gameObject, !modelData.IsLoading);
		UIUtils.SetActive(monoData.InforPanelR.gameObject, !modelData.IsLoading);
		UIUtils.SetActive(monoData.goWait.gameObject, modelData.IsLoading);
		_ls_AnnoAct = modelData.GetActAnno();
		_LS_AnnoSys = modelData.GetSysAnno();
		RefreshTopTab();
		OnRefreshRedDot();
		modelData.RefreshRedDot();
	}

	private void OnSystemTogClick()
	{
		if (_isActivityTab)
		{
			_isActivityTab = false;
			DoRefreshTopTab();
			OnSelectAnnoType(AnnouncementType.System);
		}
	}

	private void OnActivityTogClick()
	{
		if (!_isActivityTab)
		{
			_isActivityTab = true;
			DoRefreshTopTab();
			OnSelectAnnoType(AnnouncementType.Activity);
		}
	}

	private void OnJumpBtnClick()
	{
		Debug.Log($"Jump to Id{_curAnnoData.jumpId}!");
		CloseUI();
		NavigateController.Instance.DoNavigateByCustom((ENavigate)_curAnnoData.JumpType, _curAnnoData.jumpId, _curAnnoData.jumpId2);
	}

	private void OnRefreshRedDot()
	{
		UIUtils.SetActive(monoData.contentRedPotSys.gameObject, modelData.SysRedDotNum > 0);
		UIUtils.SetActive(monoData.contentRedPotAct.gameObject, modelData.ActRedDotNum > 0);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoAnnouncementPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.uibtnJump.GetComponent<Button>().onClick.AddListener(OnJumpBtnClick);
		monoData.btnSystemToggle.GetComponent<Button>().onClick.AddListener(OnSystemTogClick);
		monoData.btnActivityToggle.GetComponent<Button>().onClick.AddListener(OnActivityTogClick);
	}

	protected override void RemoveListeners()
	{
		monoData.uibtnJump.GetComponent<Button>().onClick.RemoveListener(OnJumpBtnClick);
		monoData.btnSystemToggle.GetComponent<Button>().onClick.RemoveListener(OnSystemTogClick);
		monoData.btnActivityToggle.GetComponent<Button>().onClick.RemoveListener(OnActivityTogClick);
	}
}
