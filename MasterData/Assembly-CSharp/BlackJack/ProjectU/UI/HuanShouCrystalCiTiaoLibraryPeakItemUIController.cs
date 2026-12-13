using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalCiTiaoLibraryPeakItemUIController : UIControllerBase
{
	private int m_itemIndex;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleObj;

	[AutoBind("./IconGroup01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotObj;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentTxt;

	public int ItemIndex => m_itemIndex;

	public event Action<HuanShouCrystalCiTiaoLibraryPeakItemUIController> EventOnItemUpdate;

	public event Action<HuanShouCrystalCiTiaoLibraryPeakItemUIController> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemClick);
		PoolObject component = GetComponent<PoolObject>();
		if (component != null)
		{
			component.EventOnScrollCellIndex += ScrollCellIndex;
		}
	}

	public override void Clear()
	{
		base.Clear();
		EventOnItemUpdate = null;
		EventOnItemClick = null;
	}

	public void RefreshView(HuanShouCiTiaoLibraryUIType _1, ConfigDataSBSectHuanShouCrystalTermInfo _1, bool _1, bool _1, bool _1, bool _1, bool _1)
	{
		SetSelect(_1);
		if (_1)
		{
			m_rootStateCtrl.SetToUIStateExtra("Remove", true);
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Normal", true);
		}
		m_gotObj.SetActiveSafely(_1);
		if (_1 != null)
		{
			m_contentTxt.text = _1.Desc;
		}
		else
		{
			m_contentTxt.text = "";
		}
		m_toggleObj.SetActiveSafely((((_1 == HuanShouCiTiaoLibraryUIType.Optional) & _1) && !_1) & _1);
	}

	public void SetSelect(bool _1)
	{
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
	}

	private void SetQuality(Rarity _1)
	{
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
