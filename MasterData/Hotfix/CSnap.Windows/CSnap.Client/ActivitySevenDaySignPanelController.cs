using System.Collections.Generic;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivitySevenDaySignPanelController : ActivityPanelBase
{
	private MonoActivitySevenDaySignPanelController monoData;

	private ModelActivitySign _modelActivitySign;

	private SevenDaySignPreviewItem _previewItem;

	private List<int> _signList = new List<int>();

	private List<int> _rewardKeyFrame = new List<int>();

	private const float _cellWidth = 202f;

	private float _scrWidth;

	private float _scrollCellNum;

	private int _lastPreviewIndex;

	private int _closePreviewIndex;

	private int _nextPreviewIndex;

	private RectTransform _scrContent;

	protected override void OnInit()
	{
		base.OnInit();
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(2001006003);
		monoData.txtSkinName.SetTBText(roleSkin.Name);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_previewItem == null)
		{
			_previewItem = monoData.transSevenDaySignPreviewItem.GetComponent<SevenDaySignPreviewItem>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
		}
		_nextPreviewIndex = 0;
		monoData.scrollItem.InitScrollView();
		RectTransform component = monoData.scrollItem.GetComponent<RectTransform>();
		_scrWidth = component.rect.width;
		_scrContent = monoData.scrollItem.GetComponent<ScrollView>().content;
		RefreshUI();
		monoData.animationActivityComBg.Rewind("Ani_ActivityComBg_In");
		monoData.animationActivityComBg.Play("Ani_ActivityComBg_In");
		monoData.scrollItem.GetComponent<ScrollView>().onValueChanged.AddListener(OnScrollViewChange);
	}

	protected override void OnClose()
	{
		base.OnClose();
		monoData.scrollItem.GetComponent<ScrollView>().onValueChanged.RemoveListener(OnScrollViewChange);
	}

	protected override void __RefreshId(int id)
	{
		_actId = id;
		RefreshUI();
	}

	private void RefreshUI()
	{
		_rewardKeyFrame.Clear();
		_rewardKeyFrame.Add(0);
		if (_modelActivitySign.TryGetSignTBInfo(_actId, out _signList))
		{
			for (int i = 0; i < _signList.Count; i++)
			{
				if (PbConfigManager.GetTables().TbSignIn.Get(_signList.get_Item(i)).Type == 2)
				{
					_rewardKeyFrame.Add(i);
				}
			}
			_closePreviewIndex = _rewardKeyFrame.get_Item(_rewardKeyFrame.Count - 1) - 1;
			monoData.scrollItem.UpdateScrollView(_signList.GetRange(0, _signList.Count - 1));
			monoData.scrollItem.ScrollToBegin();
			OnScrollViewChange(Vector2.zero);
		}
		else
		{
			monoData.scrollItem.Clear();
		}
	}

	private void OnBtnHintClick()
	{
		_modelActivity.ShowActivityHintWindow(_actId);
	}

	private void OnScrollViewChange(Vector2 _)
	{
		float x = _scrContent.localPosition.x;
		float num = _scrWidth - x - monoData.scrollItem.spacing.x;
		_scrollCellNum = num / 202f;
		float num2 = 0.4f;
		_scrollCellNum -= num2;
		if (_scrollCellNum > (float)(_closePreviewIndex + 1))
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(_previewItem.gameObject, flag: true);
		if (_scrollCellNum > (float)(_nextPreviewIndex + 1))
		{
			RefreshPreviewReward();
		}
		else if (_scrollCellNum < (float)(_lastPreviewIndex + 1))
		{
			RefreshPreviewReward();
		}
	}

	private void RefreshPreviewReward()
	{
		bool flag = false;
		for (int i = 0; i < _rewardKeyFrame.Count; i++)
		{
			if ((float)(_rewardKeyFrame.get_Item(i) + 1) > _scrollCellNum)
			{
				_lastPreviewIndex = _rewardKeyFrame.get_Item(i - 1);
				_nextPreviewIndex = _rewardKeyFrame.get_Item(i);
				flag = true;
				break;
			}
		}
		if (flag && _signList.Count > 0)
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: true);
			int data = _signList.get_Item(_nextPreviewIndex);
			_previewItem.SetData(data);
		}
		else
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: false);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivitySevenDaySignPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnHint.onClick.AddListener(OnBtnHintClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnHint.onClick.RemoveListener(OnBtnHintClick);
	}
}
