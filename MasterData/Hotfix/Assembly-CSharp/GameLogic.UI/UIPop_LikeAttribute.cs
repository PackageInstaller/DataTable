using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_LikeAttribute : UIBase
{
	public UINode_attr inst_attr;

	public GameObject uiObj_full;

	public GameObject uiObj_nextTitle;

	public GameObject uiObj_next;

	public GameObject uiObj_end;

	public UIGrid uiGrid_next;

	public UIGrid uiGrid_total;

	public UILayoutTable uiLayout;

	private List<UINode_attr> _listNext = new List<UINode_attr>();

	private List<UINode_attr> _listTotal = new List<UINode_attr>();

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LikeAttribute_RefreshData>(CallBack_RefreshData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LikeAttribute_RefreshData>(CallBack_RefreshData);
		for (int i = 0; i < _listNext.Count; i++)
		{
			Object.Destroy(_listNext.get_Item(i));
		}
		_listNext.Clear();
		for (int j = 0; j < _listTotal.Count; j++)
		{
			Object.Destroy(_listTotal.get_Item(j));
		}
		_listTotal.Clear();
	}

	private void CallBack_RefreshData(List<VecInt2> listNext, List<VecInt2> listTotal, bool full)
	{
		if ((listNext == null || listNext.Count == 0) & full)
		{
			GLMisc.SetActive(uiObj_full, in_enable: true);
			GLMisc.SetActive(uiObj_next, in_enable: false);
			GLMisc.SetActive(uiObj_nextTitle, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_full, in_enable: false);
			GLMisc.SetActive(uiObj_next, in_enable: true);
			GLMisc.SetActive(uiObj_nextTitle, in_enable: true);
		}
		if (listNext != null)
		{
			if (_listNext.Count < listNext.Count)
			{
				for (int i = 0; i < listNext.Count; i++)
				{
					if (i < _listNext.Count)
					{
						_listNext.get_Item(i).RefreshData(listNext.get_Item(i));
						GLMisc.SetActive(_listNext.get_Item(i).gameObject, in_enable: true);
						continue;
					}
					UINode_attr uINode_attr = Object.Instantiate(inst_attr, uiGrid_next.gameObject.transform);
					uINode_attr.RefreshData(listNext.get_Item(i));
					GLMisc.SetActive(uINode_attr.gameObject, in_enable: true);
					_listNext.Add(uINode_attr);
				}
			}
			else
			{
				for (int j = 0; j < _listNext.Count; j++)
				{
					if (j < listNext.Count)
					{
						_listNext.get_Item(j).RefreshData(listNext.get_Item(j));
						GLMisc.SetActive(_listNext.get_Item(j).gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(_listNext.get_Item(j).gameObject, in_enable: false);
					}
				}
			}
		}
		else
		{
			for (int k = 0; k < _listNext.Count; k++)
			{
				GLMisc.SetActive(_listNext.get_Item(k).gameObject, in_enable: false);
			}
		}
		if (listTotal != null)
		{
			if (_listTotal.Count < listTotal.Count)
			{
				for (int l = 0; l < listTotal.Count; l++)
				{
					if (l < _listTotal.Count)
					{
						_listTotal.get_Item(l).RefreshData(listTotal.get_Item(l));
						GLMisc.SetActive(_listTotal.get_Item(l).gameObject, in_enable: true);
						continue;
					}
					UINode_attr uINode_attr2 = Object.Instantiate(inst_attr, uiGrid_total.gameObject.transform);
					uINode_attr2.RefreshData(listTotal.get_Item(l));
					GLMisc.SetActive(uINode_attr2.gameObject, in_enable: true);
					_listTotal.Add(uINode_attr2);
				}
			}
			else
			{
				for (int m = 0; m < _listTotal.Count; m++)
				{
					if (m < listTotal.Count)
					{
						_listTotal.get_Item(m).RefreshData(listTotal.get_Item(m));
						GLMisc.SetActive(_listTotal.get_Item(m).gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(_listTotal.get_Item(m).gameObject, in_enable: false);
					}
				}
			}
		}
		else
		{
			for (int n = 0; n < _listTotal.Count; n++)
			{
				GLMisc.SetActive(_listTotal.get_Item(n).gameObject, in_enable: false);
			}
		}
		uiGrid_next.Reposition();
		uiObj_end.transform.SetAsLastSibling();
		uiGrid_total.Reposition();
		uiLayout.Reposition();
	}
}
