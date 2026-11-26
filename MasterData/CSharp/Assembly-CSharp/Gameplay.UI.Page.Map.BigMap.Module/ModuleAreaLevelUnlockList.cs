using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleAreaLevelUnlockList : UIModule
{
	private const string LIST_UNLOCK = "listUnlock";

	private LListBinderModuleWrap<CellAreaLevelUnlock> m_listUnlock;

	private readonly List<CellAreaLevelUnlockOptions> m_unlockDatas = new List<CellAreaLevelUnlockOptions>();

	private KiBoDuelStore m_store;

	private Action<int, RectTransform> m_clickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listUnlock = new LListBinderModuleWrap<CellAreaLevelUnlock>("listUnlock", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listUnlock.Dispose();
	}

	public override void Created()
	{
		m_store = StoreManager.GetStore<KiBoDuelStore>();
		m_listUnlock.SetOnAddAction(OnAddUnlockItem);
	}

	public void SetClickCallbackFunc(Action<int, RectTransform> callback)
	{
		m_clickCallback = callback;
	}

	public bool SetAreaLevelData(int areaType, int level)
	{
		m_unlockDatas.Clear();
		m_listUnlock.Count = 0;
		TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel = m_store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, level);
		if (kiboDuelArealLevelConfigByAreaTypeAndLevel == default(TDKiboDuelAreaLevel))
		{
			return false;
		}
		bool isUnLock = m_store.GetAreaLevelStatus(areaType, level) != 2;
		bool result = false;
		string text = kiboDuelArealLevelConfigByAreaTypeAndLevel.kiboDuelDecs.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions = ClassManager.Get<CellAreaLevelUnlockOptions>();
			cellAreaLevelUnlockOptions.desc = text;
			cellAreaLevelUnlockOptions.isUnLock = isUnLock;
			m_unlockDatas.Add(cellAreaLevelUnlockOptions);
			result = true;
		}
		List<int> levelUnLockSkill = m_store.GetLevelUnLockSkill(areaType, level);
		if (levelUnLockSkill != null)
		{
			foreach (int item in levelUnLockSkill)
			{
				CellAreaLevelUnlockOptions cellAreaLevelUnlockOptions2 = ClassManager.Get<CellAreaLevelUnlockOptions>();
				cellAreaLevelUnlockOptions2.skillId = item;
				cellAreaLevelUnlockOptions2.isUnLock = isUnLock;
				m_unlockDatas.Add(cellAreaLevelUnlockOptions2);
				result = true;
			}
		}
		m_listUnlock.Count = m_unlockDatas.Count;
		return result;
	}

	public override void OnClose()
	{
		m_clickCallback = null;
		m_unlockDatas.Clear();
		m_listUnlock.Count = 0;
		base.OnClose();
	}

	private void OnAddUnlockItem(GameObject go, int index, bool isReload, CellAreaLevelUnlock cell)
	{
		if (cell != null && index >= 0 && index < m_unlockDatas.Count)
		{
			cell.SetOptions(m_unlockDatas.get_Item(index));
			cell.OnClickItem = OnClickUnlockItem;
		}
	}

	private void OnClickUnlockItem(int skillId, RectTransform rect)
	{
		m_clickCallback?.Invoke(skillId, rect);
	}
}
