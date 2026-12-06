using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_AttributeDescription : UIBase
{
	private static int POINT_SIZE_SMALL = 21;

	private static int POINT_SIZE_BIG = 28;

	private static float POINT_GREY_ALPHA = 89f / 255f;

	[Header("带按钮")]
	public Transform trans_panel1;

	public UILabel label_title;

	public UILabel label_name;

	public Transform trans_imgDesc;

	public UITexture texture_desc;

	public UILabel label_desc;

	public UILayoutTable layoutTable;

	[Header("无按钮")]
	public Transform trans_panel2;

	public UILabel label_name2;

	public Transform trans_imgDesc2;

	public UITexture texture_desc2;

	public UILabel label_desc2;

	public UILayoutTable layoutTable2;

	[Header("按钮组")]
	public Transform trans_pageGroup;

	public UIGrid grid_point;

	public UI2DSprite[] sprite_points = new UI2DSprite[4];

	private int _currPage;

	private List<GameData_AttributeDescription> _alldescList = new List<GameData_AttributeDescription>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_AttributeDescription_InitPanel>(InitPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_AttributeDescription_InitPanel>(InitPanel);
	}

	public void InitPanel(List<GameData_AttributeDescription> dataList)
	{
		_alldescList = dataList;
		if (_alldescList.Count == 0)
		{
			closeMe();
			return;
		}
		_currPage = 0;
		RefreshPanel();
	}

	private void RefreshPanel()
	{
		if (_currPage >= 0 && _currPage <= _alldescList.Count - 1)
		{
			GameData_AttributeDescription data = _alldescList.get_Item(_currPage);
			if (_alldescList.Count <= 1)
			{
				RefreshDesc2(data);
			}
			else
			{
				RefreshDesc(data);
			}
			InitPointGroup();
			RefreshPointGroup();
		}
	}

	public void RefreshDesc(GameData_AttributeDescription data)
	{
		GLMisc.SetActive(trans_panel1, in_enable: true);
		GLMisc.SetActive(trans_panel2, in_enable: false);
		if (data == null)
		{
			return;
		}
		if (data.AttributeId < 1000)
		{
			GLMisc.SetText(label_title, data.Title);
		}
		else
		{
			GameData_GuideBook data2 = Singleton<DataHub>.Get().GetData<GameData_GuideBook>(data.AttributeId);
			if (data2 != null)
			{
				GLMisc.SetText(label_title, data2.Name);
			}
		}
		if (!string.IsNullOrEmpty(data.Name))
		{
			GLMisc.SetActive(label_name, in_enable: true);
			GLMisc.SetText(label_name, data.Name);
		}
		else
		{
			GLMisc.SetActive(label_name, in_enable: false);
		}
		if (!string.IsNullOrEmpty(data.ImgDesc))
		{
			GLMisc.SetActive(trans_imgDesc, in_enable: true);
			GLMisc.SetUITexture(texture_desc, GLMisc.LoadUITexture(data.ImgDesc, "AttributeDescription"));
		}
		else
		{
			GLMisc.SetActive(trans_imgDesc, in_enable: false);
		}
		GLMisc.SetText(label_desc, data.Desc);
		layoutTable.Reposition();
	}

	public void RefreshDesc2(GameData_AttributeDescription data)
	{
		GLMisc.SetActive(trans_panel1, in_enable: false);
		GLMisc.SetActive(trans_panel2, in_enable: true);
		if (data == null)
		{
			return;
		}
		if (data.AttributeId < 1000)
		{
			GLMisc.SetText(label_title, data.Title);
		}
		else
		{
			GameData_GuideBook data2 = Singleton<DataHub>.Get().GetData<GameData_GuideBook>(data.AttributeId);
			if (data2 != null)
			{
				GLMisc.SetText(label_title, data2.Name);
			}
		}
		if (!string.IsNullOrEmpty(data.Name))
		{
			GLMisc.SetActive(label_name2, in_enable: true);
			GLMisc.SetText(label_name2, data.Name);
		}
		else
		{
			GLMisc.SetActive(label_name2, in_enable: false);
		}
		if (!string.IsNullOrEmpty(data.ImgDesc))
		{
			GLMisc.SetActive(trans_imgDesc2, in_enable: true);
			GLMisc.SetUITexture(texture_desc2, GLMisc.LoadUITexture(data.ImgDesc, "AttributeDescription"));
		}
		else
		{
			GLMisc.SetActive(trans_imgDesc2, in_enable: false);
		}
		GLMisc.SetText(label_desc2, data.Desc);
		layoutTable2.Reposition();
	}

	private void InitPointGroup()
	{
		int count = _alldescList.Count;
		if (count <= 1)
		{
			GLMisc.SetActive(trans_pageGroup, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_pageGroup, in_enable: true);
		for (int i = 0; i < sprite_points.Length; i++)
		{
			if (count <= i)
			{
				GLMisc.SetActive(sprite_points[i], in_enable: false);
			}
			else
			{
				GLMisc.SetActive(sprite_points[i], in_enable: true);
			}
		}
		grid_point.Reposition();
	}

	private void RefreshPointGroup()
	{
		for (int i = 0; i < sprite_points.Length; i++)
		{
			if (i == _currPage)
			{
				sprite_points[i].width = POINT_SIZE_BIG;
				sprite_points[i].height = POINT_SIZE_BIG;
				sprite_points[i].alpha = 1f;
			}
			else
			{
				sprite_points[i].width = POINT_SIZE_SMALL;
				sprite_points[i].height = POINT_SIZE_SMALL;
				sprite_points[i].alpha = POINT_GREY_ALPHA;
			}
		}
	}

	public void CallBack_ClickLeftBtn()
	{
		if (_currPage > 0)
		{
			_currPage--;
			RefreshPanel();
		}
	}

	public void CallBack_ClickRightBtn()
	{
		if (_currPage < _alldescList.Count - 1)
		{
			_currPage++;
			RefreshPanel();
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
