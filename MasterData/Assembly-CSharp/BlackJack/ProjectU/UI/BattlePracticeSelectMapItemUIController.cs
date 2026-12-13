using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePracticeSelectMapItemUIController : UIControllerBase
{
	private int m_itemIndex;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./BattlefieldImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImg;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	public int ItemIndex => m_itemIndex;

	public event Action<BattlePracticeSelectMapItemUIController> EventOnItemUpdate;

	public event Action<BattlePracticeSelectMapItemUIController> EventOnItemClick;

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

	public void RefreshView(PracticeMapUIData _1)
	{
		if (_1 != null)
		{
			m_nameTxt.text = _1.name;
			m_descTxt.text = _1.desc;
			m_mapImg.sprite = AssetUtility.GetSprite(_1.minMap);
		}
	}

	public void SetSelect(bool _1)
	{
		m_selectObj.SetActiveSafely(_1);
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
