using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalCiTiaoLibraryBasicItemUIController : UIControllerBase
{
	private int m_itemIndex;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./Icon01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleObj;

	[AutoBind("./IconImage02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotObj;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentTxt;

	public int ItemIndex => m_itemIndex;

	public event Action<HuanShouCrystalCiTiaoLibraryBasicItemUIController> EventOnItemUpdate;

	public event Action<HuanShouCrystalCiTiaoLibraryBasicItemUIController> EventOnItemClick;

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

	public void RefreshView(HuanShouCiTiaoLibraryUIType p1, ConfigDataSBSectHuanShouCrystalTermInfo p2, bool p3, bool p4, bool p5, bool p6, bool p7)
	{
		SetSelect(p3);
		if (p5)
		{
			m_rootStateCtrl.SetToUIStateExtra("Remove", p2: true);
		}
		else
		{
			m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true);
		}
		m_gotObj.SetActiveSafely(p4);
		if (p2 != null)
		{
			m_contentTxt.text = p2.Desc;
		}
		else
		{
			m_contentTxt.text = "";
		}
		m_toggleObj.SetActiveSafely((((p1 == HuanShouCiTiaoLibraryUIType.Optional) & p6) && !p5) & p7);
	}

	public void SetSelect(bool p1)
	{
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Unselect", p2: true);
	}

	private void SetQuality(Rarity p1)
	{
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
