using System.Collections.Generic;
using System.Linq;
using Model;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldSignIItem : ActivityMouldBase
{
	private MonoActivityMouldSignIItem monoData;

	private ModelActivitySign _modelActivitySign;

	private ActivityMouldSignPreviewCellIItem _previewItem;

	private RectMask2D _previewMask;

	private List<int> _signList = new List<int>();

	private List<int> _rewardKeyFrame = new List<int>();

	private const float _cellWidth = 236f;

	private float _scrWidth;

	private float _scrollCellNum;

	private int _lastPreviewIndex;

	private int _closePreviewIndex;

	private int _nextPreviewIndex;

	private RectTransform _scrContent;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityMouldSignIItem>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_previewItem == null)
		{
			_previewItem = monoData.transSevenDaySignPreviewItem.GetComponent<ActivityMouldSignPreviewCellIItem>();
		}
		if (_previewMask == null)
		{
			_previewMask = monoData.transPreviewMask.GetComponent<RectMask2D>();
		}
		_nextPreviewIndex = 0;
		monoData.scrollItem.InitScrollView();
		RectTransform component = monoData.scrollItem.GetComponent<RectTransform>();
		_scrWidth = component.rect.width;
		_scrContent = monoData.scrollItem.GetComponent<ScrollView>().content;
		RefreshUI();
		monoData.scrollItem.GetComponent<ScrollView>().onValueChanged.AddListener(OnScrollViewChange);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		monoData.scrollItem.GetComponent<ScrollView>().onValueChanged.RemoveListener(OnScrollViewChange);
	}

	public override void __RefreshUI()
	{
		RefreshActivity();
		RefreshUI();
	}

	private void RefreshActivity()
	{
		ActivityTable actTableInfo = _modelActivity.GetActTableInfo(_actId);
		monoData.txtSubTitle.SetTBText(actTableInfo.SubTitleId);
	}

	private void RefreshUI()
	{
		int num = 0;
		_rewardKeyFrame.Clear();
		_rewardKeyFrame.Add(0);
		if (_modelActivitySign.TryGetSignTBInfo(_actId, out _signList))
		{
			for (int i = 0; i < _signList.Count; i++)
			{
				SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(_signList.get_Item(i));
				if (signIn.Type >= 2)
				{
					_rewardKeyFrame.Add(i);
				}
				if (num == 0 && signIn.Type > 2 && signIn.Rewards.Count > 0)
				{
					num = signIn.Rewards.First().Key;
				}
			}
			List<ActivityMouldSignInData> list = new List<ActivityMouldSignInData>();
			for (int j = 0; j < _signList.Count; j++)
			{
				list.Add(new ActivityMouldSignInData(_signList.get_Item(j), _actId, FuncIndex));
			}
			_closePreviewIndex = _rewardKeyFrame.get_Item(_rewardKeyFrame.Count - 1) - 1;
			monoData.scrollItem.UpdateScrollView(list);
			monoData.scrollItem.ScrollToBegin();
			OnScrollViewChange(Vector2.zero);
		}
		else
		{
			monoData.scrollItem.Clear();
		}
		if (num > 0)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
			monoData.txtSkinName.SetTBText(itemsBase.Name);
		}
	}

	private void OnScrollViewChange(Vector2 _)
	{
		float x = _scrContent.localPosition.x;
		float num = _scrWidth - x - monoData.scrollItem.spacing.x;
		_scrollCellNum = num / 236f;
		float num2 = 0.4f;
		_scrollCellNum -= num2;
		if (_scrollCellNum > (float)(_closePreviewIndex + 1))
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: false);
			_previewMask.enabled = false;
			return;
		}
		UIUtils.SetActive(_previewItem.gameObject, flag: true);
		_previewMask.enabled = true;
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
			_previewMask.enabled = true;
			int signId = _signList.get_Item(_nextPreviewIndex);
			_previewItem.SetData(signId, _actId, FuncIndex);
		}
		else
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: false);
			_previewMask.enabled = false;
		}
	}
}
