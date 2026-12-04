using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine.Events;
using cfg.common;

namespace CSnap.Client;

public class ComHeroHeadFrameItem : AUIItemView
{
	private MonoComHeroHeadFrameItem _monoData;

	private bool _isSelected;

	private UserBaseSimpleShow _baseInfo;

	public bool Selected => _isSelected;

	protected override void OnOpen()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComHeroHeadFrameItem>();
		}
		DoSelect(isSelected: false);
	}

	protected override void OnClose()
	{
	}

	public void ShowSelfHeadInfo(bool showLevel = false, bool isGrey = false)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		RefreshHeadIcon(model.UserData.head.headId);
		RefreshFrameIcon(model.UserData.head.frameId);
		if (showLevel)
		{
			SetLevelShow(showLevel);
			RefreshLevel(model.UserData.Level);
		}
		SetGrey(isGrey);
	}

	public void InitHeadInfo(int headId = 0, int frameId = 0, int level = 0, UnityAction onClickCb = null, bool isGrey = false)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComHeroHeadFrameItem>();
		}
		RefreshHeadIcon(headId);
		RefreshFrameIcon(frameId);
		SetLevelShow(level != 0);
		if (level != 0)
		{
			RefreshLevel(level);
		}
		SetGrey(isGrey);
		if (onClickCb != null)
		{
			_monoData.btnHead.onClick.RemoveAllListeners();
			_monoData.btnHead.onClick.AddListener(onClickCb);
		}
	}

	public void InitHeadInfo(UserBaseSimpleShow baseInfo, bool enableClick = true, bool showLevel = false, bool isGrey = false)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComHeroHeadFrameItem>();
		}
		if (baseInfo != null)
		{
			_baseInfo = baseInfo;
			if (baseInfo.Head != null)
			{
				RefreshHeadIcon(baseInfo.Head.HeadId);
				RefreshFrameIcon(baseInfo.Head.FrameId);
			}
			if (showLevel)
			{
				RefreshLevel(baseInfo.Level);
			}
			SetGrey(isGrey);
			if (enableClick)
			{
				_monoData.btnHead.onClick.RemoveAllListeners();
				_monoData.btnHead.onClick.AddListener(OnClick);
			}
		}
	}

	public void InitHeadIconInfo(int iconId, UnityAction onClickCb = null, bool isGrey = false)
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComHeroHeadFrameItem>();
		}
		UIUtils.SetActive(_monoData.imgHead.gameObject, flag: true);
		UIUtils.SetActive(_monoData.imgHeadFrame.gameObject, flag: true);
		UIUtils.SetImageAsync(iconId, _monoData.imgHead);
		if (onClickCb != null)
		{
			_monoData.btnHead.interactable = true;
			_monoData.btnHead.onClick.RemoveAllListeners();
			_monoData.btnHead.onClick.AddListener(onClickCb);
		}
		else
		{
			_monoData.btnHead.interactable = false;
		}
		SetGrey(isGrey);
		DoSelect(isSelected: false);
	}

	public void DoSelect(bool isSelected)
	{
		_isSelected = isSelected;
		UIUtils.SetActive(_monoData.imgSelected.gameObject, isSelected);
	}

	public void RefreshHeadIcon(int headId)
	{
		_monoData.imgHead.gameObject.SetActive(headId != 0);
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(headId);
		if (decorationConfig != null)
		{
			UIUtils.SetImageAsync(decorationConfig.Icon, _monoData.imgHead);
		}
	}

	public void RefreshFrameIcon(int frameId)
	{
		_monoData.imgHeadFrame.gameObject.SetActive(frameId != 0);
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(frameId);
		if (decorationConfig != null)
		{
			UIUtils.SetImageAsync(decorationConfig.Icon, _monoData.imgHeadFrame);
		}
	}

	public void SetLevelShow(bool show, int level = 0)
	{
		_monoData.transLv.gameObject.SetActive(show);
		RefreshLevel(level);
	}

	public void RefreshLevel(int level)
	{
		_monoData.txtLvNum.SetText(IntToStringCache.ToStringCached(level));
	}

	public void SetGrey(bool grey)
	{
		_monoData.transGrey.gameObject.SetActive(grey);
	}

	public void OnClick()
	{
		if (_baseInfo != null)
		{
			ModelFacade4All.GetModel<ModelFriend>().OpenFriendInfoWindow(_baseInfo, _monoData.btnHead.transform);
		}
	}
}
