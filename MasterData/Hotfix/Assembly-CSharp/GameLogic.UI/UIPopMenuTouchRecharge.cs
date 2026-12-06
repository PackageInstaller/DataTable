using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPopMenuTouchRecharge : UserTouchSensor
{
	public UIPanel uiPanel;

	public Transform trans_banner;

	public CommonLoopScrollList loopScroll_banner;

	public Transform trans_bannerIndexItem;

	public UILayoutTable uiLayout;

	private Ctrl_ActivityEntrance ctrl_ActivityEntrance;

	private float BannerAutoSpringTime;

	private float BannerAutoSpringInterval = 3f;

	private string TexturePath = "ActivityEntrance";

	private bool bannerInitialized;

	private bool _inManual;

	private bool _visible = true;

	private int _index;

	private List<CommonActivityData> _listAct;

	private void Start()
	{
		RegisterIdleAction(2f, () =>
		{
			_inManual = false;
		}, () =>
		{
			_inManual = true;
		});
		RegisterReleaseAction(() =>
		{
			if (!swipping)
			{
				AutoMediate();
			}
		});
		RegisterDragAction((Vector2 delta) =>
		{
			_inManual = true;
			SpringPanel.Stop(uiPanel.gameObject);
			Vector3 localPosition = uiPanel.transform.localPosition;
			localPosition.x += delta.x;
			uiPanel.transform.localPosition = localPosition;
			Vector2 clipOffset = uiPanel.clipOffset;
			clipOffset.x = 0f - localPosition.x;
			uiPanel.clipOffset = clipOffset;
			int num = IndexToCurBannerDataIndex(GetCurIndex());
			if (_index != num)
			{
				_index = num;
				RefreshBannerIndexList();
			}
		});
		RegisterClickAction(() =>
		{
			_inManual = true;
			if (_index < _listAct.Count && _index >= 0)
			{
				CommonActivityData commonActivityData = _listAct.get_Item(_index);
				if (commonActivityData != null)
				{
					HelperGotoUI.Go(commonActivityData.csvData.gotoUI);
				}
			}
		});
		RegisterSwipeAction((float swipeX) =>
		{
			_inManual = true;
			if (swipeX > 0f)
			{
				int index = GetCurIndex() - 1;
				SpringToIndex(index);
				_index = IndexToCurBannerDataIndex(index);
				RefreshBannerIndexList();
			}
			else
			{
				int index2 = GetCurIndex() + 1;
				SpringToIndex(index2);
				_index = IndexToCurBannerDataIndex(index2);
				RefreshBannerIndexList();
			}
			swipping = false;
		}, null);
		InitBanner();
	}

	protected override void Update()
	{
		base.Update();
		if (bannerInitialized && _listAct.Count > 1 && BannerAutoSpringTime < Time.realtimeSinceStartup && !_inManual && _visible)
		{
			RefreshBannerAutoSpringTime();
			BannerListSpringToNext();
		}
	}

	public void RefreshBanner()
	{
		if (_listAct.Count == 0)
		{
			GLMisc.SetActive(trans_banner, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_banner, in_enable: true);
		loopScroll_banner.RefreshList(_listAct.Count);
		_index = IndexToCurBannerDataIndex(GetCurIndex());
		RefreshBannerIndexList();
	}

	public void RestartBanner()
	{
		_visible = true;
		RefreshBannerAutoSpringTime();
	}

	public void PauseBanner()
	{
		_visible = false;
	}

	private void InitBanner()
	{
		ctrl_ActivityEntrance = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		_listAct = ctrl_ActivityEntrance.GetRechargeBannnerDataList();
		loopScroll_banner.uiComponent.gameObject.SetActive(value: false);
		loopScroll_banner.refreshFunc = (int dataIndex, Transform transform) =>
		{
			CommonActivityData commonActivityData = _listAct.get_Item(dataIndex);
			UITexture uITexture = GLMisc.GetUITexture(transform, "Texture");
			Texture texture = GLMisc.LoadUITexture(commonActivityData.csvData.route_mainbanner, TexturePath);
			GLMisc.SetUITexture(uITexture, texture);
		};
		RefreshBanner();
		RefreshBannerAutoSpringTime();
		bannerInitialized = true;
	}

	private int GetCurIndex()
	{
		float columnSpace = loopScroll_banner.columnSpace;
		return Mathf.RoundToInt(loopScroll_banner.uiPanel.clipOffset.x / columnSpace);
	}

	private void SpringToIndex(int index)
	{
		SpringPanel.Begin(loopScroll_banner.gameObject, new Vector3((float)(-index) * loopScroll_banner.columnSpace, 0f), 8f);
	}

	private int IndexToCurBannerDataIndex(int index)
	{
		int num = 0;
		if (loopScroll_banner.Count > 0)
		{
			num = index % loopScroll_banner.Count;
			if (num < 0)
			{
				num += loopScroll_banner.Count;
			}
		}
		return num;
	}

	private void RefreshBannerIndexList()
	{
		int count = _listAct.Count;
		if (count > 1)
		{
			GLMisc.SetActive(trans_bannerIndexItem.parent, in_enable: true);
			GLMisc.HideAllChild(trans_bannerIndexItem.parent);
			for (int i = 0; i < count; i++)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(trans_bannerIndexItem.parent, i.ToString(), trans_bannerIndexItem);
				GLMisc.SetActive(childWithClone, "UnSelect", i != _index);
				GLMisc.SetActive(childWithClone, "Select", i == _index);
			}
		}
		else
		{
			GLMisc.SetActive(trans_bannerIndexItem.parent, in_enable: false);
		}
		uiLayout.Reposition();
	}

	private void BannerListSpringToNext()
	{
		int index = GetCurIndex() + 1;
		SpringToIndex(index);
		_index = IndexToCurBannerDataIndex(index);
		RefreshBannerIndexList();
	}

	private void RefreshBannerAutoSpringTime()
	{
		BannerAutoSpringTime = Time.realtimeSinceStartup + BannerAutoSpringInterval;
	}

	private void AutoMediate()
	{
		SpringPanel.Stop(loopScroll_banner.gameObject);
		int curIndex = GetCurIndex();
		SpringToIndex(curIndex);
		_index = IndexToCurBannerDataIndex(curIndex);
		RefreshBannerIndexList();
	}
}
