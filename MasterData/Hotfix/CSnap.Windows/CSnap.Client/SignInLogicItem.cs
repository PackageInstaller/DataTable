#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SignInLogicItem : ActivityMouldBase
{
	private MonoSignInLogicItem monoData;

	private ModelActivitySign _modelActivitySign;

	private SignInPreviewModelItem _previewItem;

	private List<int> _signList = new List<int>();

	private List<int> _rewardKeyFrame = new List<int>();

	private const float _cellWidth = 202f;

	private float _scrWidth;

	private float _scrollCellNum;

	private int _lastPreviewIndex;

	private int _closePreviewIndex;

	private int _nextPreviewIndex;

	private RectTransform _scrContent;

	private static readonly string[] BGQUALITYImage = new string[2] { "Assets/GameRes/UI/Lobby/Atlas/ActivityMould/IconActivityComTag/Icon_Activity_Tag01.png", "Assets/GameRes/UI/Lobby/Atlas/ActivityMould/IconActivityComTag/Icon_Activity_Tag02.png" };

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoSignInLogicItem>();
		}
		if (_modelActivitySign == null)
		{
			_modelActivitySign = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		}
		if (_previewItem == null)
		{
			_previewItem = monoData.transSignInPreviewModelItem.GetComponent<SignInPreviewModelItem>();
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
			List<ActivityMouldSignInData> list = new List<ActivityMouldSignInData>();
			for (int j = 0; j < _signList.Count - 1; j++)
			{
				list.Add(new ActivityMouldSignInData(_signList.get_Item(j), _actId));
			}
			monoData.scrollItem.UpdateScrollView(list);
			monoData.scrollItem.ScrollToBegin();
			OnScrollViewChange(Vector2.zero);
		}
		else
		{
			monoData.scrollItem.Clear();
		}
	}

	private void OnScrollViewChange(Vector2 _)
	{
		float x = _scrContent.localPosition.x;
		float num = _scrWidth - x - monoData.scrollItem.spacing.x;
		_scrollCellNum = num / 202f;
		float num2 = 0.4f;
		_scrollCellNum -= num2;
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
			int signId = _signList.get_Item(_nextPreviewIndex);
			_previewItem.SetData(signId, _actId);
		}
		else
		{
			UIUtils.SetActive(_previewItem.gameObject, flag: false);
		}
		foreach (int sign in _signList)
		{
			SignIn signIn = PbConfigManager.GetTables().TbSignIn.Get(sign);
			if (signIn.Type == 3)
			{
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(signIn.Rewards.First().Key);
				if (itemsBase == null)
				{
					CSnapLogInstance.Error("配置错误");
					break;
				}
				if (itemsBase.Type == 105 || itemsBase.Type == 106)
				{
					Sprite sprite = AssetFacadeAdapter.LoadSprite(BGQUALITYImage[0]);
					monoData.imgShowIcon.sprite = sprite;
				}
				else
				{
					Sprite sprite2 = AssetFacadeAdapter.LoadSprite(BGQUALITYImage[1]);
					monoData.imgShowIcon.sprite = sprite2;
				}
				monoData.txtShowName.SetTBText(itemsBase.Name);
			}
		}
	}

	public override void __RefreshUI()
	{
		RefreshUI();
	}
}
