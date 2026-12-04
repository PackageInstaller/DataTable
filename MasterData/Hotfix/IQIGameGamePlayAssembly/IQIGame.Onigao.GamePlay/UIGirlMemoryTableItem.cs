using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlMemoryTableItem : MonoBehaviour
{
	public int chapterId;

	public ExButton btn;

	public ExText[] title;

	public ExText[] Name;

	public DynamicRedDotComponent redDot;

	public GameObject lockItem;

	public GameObject unlockItem;

	private Action<int> _onClick;

	private void Awake()
	{
		if ((bool)btn)
		{
			btn.onClick.AddListener(OnClick);
		}
	}

	public void RegisterOnClick(Action<int> onClick)
	{
		_onClick = (Action<int>)Delegate.Combine(_onClick, onClick);
	}

	public void ClearRegister()
	{
		_onClick = null;
	}

	public void RefreshData(bool isLock)
	{
		CfgSoulMemoryChapter cfgSoulMemoryChapter = TableCenter.soulMemoryChapter.Get(chapterId);
		for (int i = 0; i < title.Length; i++)
		{
			if (title[i] != null)
			{
				title[i].text = cfgSoulMemoryChapter.Order;
			}
		}
		for (int j = 0; j < Name.Length; j++)
		{
			if (Name[j] != null)
			{
				Name[j].text = cfgSoulMemoryChapter.Name;
			}
		}
		if (lockItem != null)
		{
			lockItem.SetActive(isLock);
		}
		if (unlockItem != null)
		{
			unlockItem.SetActive(!isLock);
		}
	}

	private void OnClick()
	{
		_onClick?.Invoke(chapterId);
	}

	public void RefreshRedDot()
	{
		if (redDot != null)
		{
			redDot.Refresh(RedDotId.GirlMemoryChapter, chapterId);
		}
	}
}
