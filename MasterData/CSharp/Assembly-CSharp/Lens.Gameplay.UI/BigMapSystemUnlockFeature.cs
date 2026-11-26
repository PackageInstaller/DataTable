using System.Collections.Generic;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

internal sealed class BigMapSystemUnlockFeature
{
	private const string R_TRANS_MAP_COLLECTION = "rTransMapCollection";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private readonly Dictionary<int, List<RectTransform>> m_SystemToTrans = new Dictionary<int, List<RectTransform>>();

	private readonly Dictionary<int, SystemLocker> m_SystemToFunc = new Dictionary<int, SystemLocker>();

	private RectTransform m_MapCollectionTrans;

	public BigMapSystemUnlockFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindComponents()
	{
		m_MapCollectionTrans = m_Context.GetRectTransform("rTransMapCollection");
	}

	public void InitSystem()
	{
		int key = 102;
		m_SystemToTrans.Clear();
		m_SystemToFunc.Clear();
		List<RectTransform> list = new List<RectTransform>();
		list.Add(m_MapCollectionTrans);
		m_SystemToTrans.Add(key, list);
		foreach (KeyValuePair<int, List<RectTransform>> systemToTran in m_SystemToTrans)
		{
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.tryGenerateLocker(systemToTran.Key);
			if (systemLocker != null)
			{
				m_SystemToFunc.Add(systemToTran.Key, systemLocker);
				RefreshSystem(systemToTran.Key, bUnlock: false);
			}
		}
	}

	public void DestroyAllLocker()
	{
		foreach (SystemLocker value in m_SystemToFunc.Values)
		{
			AzurWorld.IntegrateMgr.SystemUnlockModule.removeLocker(value);
		}
		m_SystemToFunc.Clear();
		m_SystemToTrans.Clear();
	}

	private void RefreshSystem(int systemId, bool bUnlock)
	{
		List<RectTransform> list = m_SystemToTrans.get_Item(systemId);
		SystemLocker systemLocker = m_SystemToFunc.get_Item(systemId);
		foreach (RectTransform item in list)
		{
			systemLocker.tryShowOrHide(item, bUnlock);
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_MapCollectionTrans.gameObject.SetActive(value: false);
		}
	}
}
