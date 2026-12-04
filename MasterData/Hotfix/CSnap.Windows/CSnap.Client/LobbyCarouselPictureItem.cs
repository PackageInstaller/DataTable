using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public class LobbyCarouselPictureItem : AUIItemView
{
	private MonoLobbyCarouselPictureItem _monoData;

	private ModelCarouselPicture _modelCarouselPicture;

	private LobbyCarouselPictureCell _lobbyCarouselPictureCell;

	private CarouselIndicatorItem _carouselIndicatorItem;

	private List<int> _infoList = new List<int>();

	private int _curIndex;

	private uint _timerId;

	private int _timeCount;

	private const int AutoPageTime = 3;

	public float _swipeThreshold = 50f;

	private Vector2 _startPosition;

	private bool _isDarg;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLobbyCarouselPictureItem>();
		}
		if (_lobbyCarouselPictureCell == null)
		{
			_lobbyCarouselPictureCell = _monoData.LobbyCarouselPictureCell.GetComponent<LobbyCarouselPictureCell>();
		}
		if (_carouselIndicatorItem == null)
		{
			_carouselIndicatorItem = _monoData.CarouselIndicatorItem.GetComponent<CarouselIndicatorItem>();
		}
		if (_modelCarouselPicture == null)
		{
			_modelCarouselPicture = ModelFacade4Lobby.GetModel<ModelCarouselPicture>();
		}
		_carouselIndicatorItem.SetMaxCount(8);
		RefreshUI();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		_timeCount = 0;
		Signals.Get<CarouselPictureUpdateSignal>().AddListener(OnCarouselPictureUpdateSignal);
		UIButton btnMain = _monoData.btnMain;
		btnMain.onPointerDown = (Action<PointerEventData>)Delegate.Combine(btnMain.onPointerDown, new Action<PointerEventData>(onBtnBgPointerDown));
		UIButton btnMain2 = _monoData.btnMain;
		btnMain2.onPointerUp = (Action<PointerEventData>)Delegate.Combine(btnMain2.onPointerUp, new Action<PointerEventData>(onBtnBgPointerUp));
		Signals.Get<LanguageSwitchSignal>().AddListener(OnLanguageSwitchSignal);
		_isDarg = false;
		_timeCount = 0;
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<CarouselPictureUpdateSignal>().RemoveListener(OnCarouselPictureUpdateSignal);
		UIButton btnMain = _monoData.btnMain;
		btnMain.onPointerDown = (Action<PointerEventData>)Delegate.Remove(btnMain.onPointerDown, new Action<PointerEventData>(onBtnBgPointerDown));
		UIButton btnMain2 = _monoData.btnMain;
		btnMain2.onPointerUp = (Action<PointerEventData>)Delegate.Remove(btnMain2.onPointerUp, new Action<PointerEventData>(onBtnBgPointerUp));
		Signals.Get<LanguageSwitchSignal>().RemoveListener(OnLanguageSwitchSignal);
	}

	private void RefreshUI()
	{
		_infoList = _modelCarouselPicture.GetInfoList();
		if (_infoList.Count > 0)
		{
			RefreshCell();
		}
	}

	private void ExpiredRefreshUI()
	{
		_infoList = _modelCarouselPicture.GetInfoList();
		if (_infoList.Count > 0)
		{
			_curIndex = Mathf.Clamp(_curIndex, 0, _infoList.Count - 1);
			RefreshCell();
		}
	}

	private void RefreshIndex(int diff)
	{
		_curIndex += diff;
		if (_curIndex > _infoList.Count - 1)
		{
			_curIndex -= _infoList.Count;
		}
		if (_curIndex < 0)
		{
			_curIndex += _infoList.Count;
		}
		_curIndex = Mathf.Clamp(_curIndex, 0, _infoList.Count - 1);
		RefreshCell();
	}

	private void RefreshCell()
	{
		if (_infoList.Count < _curIndex + 1)
		{
			return;
		}
		int num = _infoList.get_Item(_curIndex);
		if (!_modelCarouselPicture.CheckTextureLegal(num))
		{
			ExpiredRefreshUI();
			return;
		}
		CarouselPictureInfo info = _modelCarouselPicture.GetInfo(num);
		if (info != null)
		{
			_carouselIndicatorItem.SetData(_curIndex, _infoList.Count, isOneShow: true);
			if (info.Id < 0)
			{
				_monoData.txtTitle.SetText(_modelCarouselPicture.GetLocalTitle(info.Id));
				UIUtils.SetActive(_monoData.goNew, flag: false);
				UIUtils.SetActive(_monoData.goHot, flag: false);
			}
			else
			{
				_monoData.txtTitle.SetText(_modelCarouselPicture.GetContent(num));
				CarouselPictureTagState showTag = _modelCarouselPicture.GetShowTag(num);
				UIUtils.SetActive(_monoData.goNew, showTag == CarouselPictureTagState.New);
				UIUtils.SetActive(_monoData.goHot, showTag == CarouselPictureTagState.Hot);
			}
			_lobbyCarouselPictureCell.SetData(num);
		}
	}

	private void OnRefreshTime()
	{
		if (_infoList.Count <= 1)
		{
			return;
		}
		if (_isDarg)
		{
			_timeCount = 0;
			return;
		}
		_timeCount++;
		if (_timeCount >= 3)
		{
			_timeCount = 0;
			RefreshIndex(1);
		}
	}

	private void OnLanguageSwitchSignal()
	{
		RefreshCell();
	}

	private void OnCarouselPictureUpdateSignal()
	{
		RefreshUI();
	}

	private void OnBtnGotoClick()
	{
		int id = _infoList.get_Item(_curIndex);
		CarouselPictureInfo info = _modelCarouselPicture.GetInfo(id);
		if (info == null)
		{
			return;
		}
		if (!_modelCarouselPicture.CheckTextureLegal(id))
		{
			ExpiredRefreshUI();
		}
		else if (info.JumpType != 0)
		{
			if (info.JumpType == 10014)
			{
				NavigateController.Instance.DoNavigateByCustom((ENavigate)info.JumpType, info.Id, 0);
			}
			else
			{
				NavigateController.Instance.DoNavigateByCustom((ENavigate)info.JumpType, info.JumpId, info.JumpId2);
			}
		}
	}

	private void onBtnBgPointerDown(PointerEventData eventData)
	{
		_startPosition = eventData.position;
		_isDarg = true;
		_timeCount = 0;
	}

	private void onBtnBgPointerUp(PointerEventData eventData)
	{
		_isDarg = false;
		_timeCount = 0;
		if (_infoList.Count <= 0)
		{
			return;
		}
		float num = eventData.position.x - _startPosition.x;
		if (Mathf.Abs(num) < _swipeThreshold)
		{
			num = eventData.position.y - _startPosition.y;
			if (Mathf.Abs(num) < _swipeThreshold)
			{
				OnBtnGotoClick();
			}
		}
		else if (_infoList.Count > 1)
		{
			if (num < 0f)
			{
				RefreshIndex(1);
			}
			else
			{
				RefreshIndex(-1);
			}
		}
	}
}
