using System.Collections.Generic;
using GameLogic.Helper;
using Unity.Mathematics;
using UnityEngine;

public class UIPage_MallRecommend : MonoBehaviour
{
	public PageBase[] allPages;

	public DEffect_Toggle dEffect_Toggle;

	public GameObject[] uiObj_points;

	public UIGrid grid_point;

	public Animation _anim;

	public GameObject uiObj_bg;

	private int _nowPage;

	private int _maxPage;

	private List<PageBase> activePageList = new List<PageBase>();

	public void ShowPage(bool isShow)
	{
		GLMisc.SetActive(transform, isShow);
		GLMisc.SetActive(uiObj_bg, isShow);
		if (isShow)
		{
			_nowPage = 0;
			for (int i = 0; i < allPages.Length; i++)
			{
				GLMisc.SetActive(allPages[i], in_enable: false);
			}
			InitPoints();
			dEffect_Toggle.SwitchTo(_nowPage, null, noSlideAnim: true);
			dEffect_Toggle.ResetSliderPos();
			SwitchPage(_nowPage, isAnim: true, isOpen: true);
		}
	}

	public void RefreshPage()
	{
		for (int i = 0; i < activePageList.Count; i++)
		{
			GLMisc.SetActive(activePageList.get_Item(i), in_enable: false);
		}
		InitPoints();
		if (_nowPage >= _maxPage)
		{
			_nowPage = 0;
		}
		dEffect_Toggle.SwitchTo(_nowPage, null, noSlideAnim: true);
		dEffect_Toggle.ResetSliderPos();
		GLMisc.SetActive(activePageList.get_Item(_nowPage), in_enable: true);
		SwitchPage(_nowPage, isAnim: false);
	}

	public void SwitchPage(int page, bool isAnim = true, bool isOpen = false)
	{
		if (page < activePageList.Count && activePageList.get_Item(page).IsActive())
		{
			if (isOpen)
			{
				PlayOpenAnim();
			}
			else if (isAnim)
			{
				PlayPageAnim(page > _nowPage);
			}
			_nowPage = page;
			activePageList.get_Item(_nowPage).RefreshData();
		}
	}

	public void SweepLeft()
	{
		int nowPage = _nowPage;
		nowPage--;
		nowPage = math.max(nowPage, 0);
		if (nowPage != _nowPage)
		{
			SwitchPage(nowPage);
			dEffect_Toggle.SwitchTo(nowPage);
		}
	}

	public void SweepRight()
	{
		int nowPage = _nowPage;
		nowPage++;
		nowPage = math.min(_maxPage - 1, nowPage);
		if (_nowPage != nowPage)
		{
			SwitchPage(nowPage);
			dEffect_Toggle.SwitchTo(nowPage);
		}
	}

	private void InitPoints()
	{
		_maxPage = 0;
		activePageList.Clear();
		for (int i = 0; i < allPages.Length; i++)
		{
			if (allPages[i].IsActive())
			{
				activePageList.Add(allPages[i]);
				_maxPage++;
			}
		}
		for (int j = 0; j < uiObj_points.Length; j++)
		{
			GLMisc.SetActive(uiObj_points[j], _maxPage > j);
		}
		grid_point.Reposition();
	}

	private void PlayPageAnim(bool isLeft)
	{
		if (isLeft)
		{
			_anim.Play("UI_Mall_Close_Left");
			_anim.PlayQueued("UI_Mall_Open_Right");
		}
		else
		{
			_anim.Play("UI_Mall_Close_Right");
			_anim.PlayQueued("UI_Mall_Open_Left");
		}
		activePageList.get_Item(_nowPage).PlayCloseAnim();
	}

	private void PlayOpenAnim()
	{
		_anim.Play("UI_Mall_Open_Left");
		activePageList.get_Item(_nowPage).PlayOpenAnim();
		GLMisc.SetActive(activePageList.get_Item(_nowPage), in_enable: true);
	}

	public void CallBack_CloseAnimComplete()
	{
		for (int i = 0; i < activePageList.Count; i++)
		{
			GLMisc.SetActive(activePageList.get_Item(i), i == _nowPage);
		}
		activePageList.get_Item(_nowPage).PlayOpenAnim();
	}
}
