using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_Help : UIBase
{
	private static readonly string HELP_PIC_PATH = "HelpPic";

	public UILabel uiLabel_title;

	public UILabel uiLabel_subTitle;

	public UITexture uiTexture_guide;

	public UILabel uiLabel_context;

	public UIWidget uiWidget_btnPre;

	public UIWidget uiWidget_noPre;

	public UIWidget uiWidget_btnNext;

	public UIWidget uiWidget_noNext;

	public UINode_page inst_page;

	public UIGrid uiGrid_page;

	private List<UINode_page> _listNodePage = new List<UINode_page>();

	private List<GameData_Help> _listData;

	private int _page;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Help_InitData>(CallBack_InitData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Help_InitData>(CallBack_InitData);
		_listData = null;
		for (int i = 0; i < _listNodePage.Count; i++)
		{
			Object.Destroy(_listNodePage.get_Item(i).gameObject);
		}
		_listNodePage.Clear();
		_listNodePage = null;
	}

	public void CB_Pre()
	{
		if (_page <= 0)
		{
			_page = 0;
		}
		else
		{
			_page--;
		}
		RefreshPage();
		RefreshSelect();
	}

	public void CB_Next()
	{
		if (_listData != null)
		{
			if (_page >= _listData.Count - 1)
			{
				_page = _listData.Count - 1;
			}
			else
			{
				_page++;
			}
			RefreshPage();
			RefreshSelect();
		}
	}

	private void CallBack_InitData(List<GameData_Help> listHelp)
	{
		_listData = listHelp;
		_page = 0;
		if (_listData != null)
		{
			if (_listNodePage.Count < _listData.Count)
			{
				for (int i = 0; i < _listData.Count; i++)
				{
					if (i < _listNodePage.Count)
					{
						GLMisc.SetActive(_listNodePage.get_Item(i).gameObject, in_enable: true);
						_listNodePage.get_Item(i).RefreshData(i);
						continue;
					}
					UINode_page uINode_page = Object.Instantiate(inst_page, uiGrid_page.gameObject.transform);
					GLMisc.SetActive(uINode_page.gameObject, in_enable: true);
					_listNodePage.Add(uINode_page);
					_listNodePage.get_Item(i).RefreshData(i);
				}
			}
			else
			{
				for (int j = 0; j < _listNodePage.Count; j++)
				{
					if (j < _listData.Count)
					{
						GLMisc.SetActive(_listNodePage.get_Item(j).gameObject, in_enable: true);
						_listNodePage.get_Item(j).RefreshData(j);
					}
					else
					{
						GLMisc.SetActive(_listNodePage.get_Item(j).gameObject, in_enable: false);
						_listNodePage.get_Item(j).RefreshData(-1);
					}
				}
			}
		}
		else
		{
			for (int k = 0; k < _listNodePage.Count; k++)
			{
				GLMisc.SetActive(_listNodePage.get_Item(k).gameObject, in_enable: false);
				_listNodePage.get_Item(k).RefreshData(-1);
			}
		}
		uiGrid_page.Reposition();
		RefreshPage();
		RefreshSelect();
	}

	private void RefreshPage()
	{
		if (_listData != null && _page < _listData.Count)
		{
			GameData_Help gameData_Help = _listData.get_Item(_page);
			uiLabel_title.text = gameData_Help.title;
			uiLabel_subTitle.text = gameData_Help.subTitle;
			uiLabel_context.text = GLMisc.ReplaceSpace(gameData_Help.context);
			uiTexture_guide.mainTexture = GLMisc.LoadUITexture(gameData_Help.pic, HELP_PIC_PATH);
			uiWidget_btnPre.alpha = ((_page > 0) ? 1 : 0);
			uiWidget_noPre.alpha = ((_page >= 0) ? 1 : 0);
			uiWidget_btnNext.alpha = ((_page < _listData.Count - 1) ? 1 : 0);
			uiWidget_noNext.alpha = ((_page >= _listData.Count - 1) ? 1 : 0);
		}
	}

	private void RefreshSelect()
	{
		if (_listNodePage != null)
		{
			for (int i = 0; i < _listNodePage.Count; i++)
			{
				_listNodePage.get_Item(i).Select(_page);
			}
		}
	}
}
