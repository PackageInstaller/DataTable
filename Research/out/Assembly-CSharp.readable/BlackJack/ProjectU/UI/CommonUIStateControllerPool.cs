using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CommonUIStateControllerPool
{
	private CommonUIStateController m_prefab;

	private Transform m_root;

	private List<CommonUIStateControllerPoolObj> m_objList;

	private Action<CommonUIStateController> m_actionReset;

	public CommonUIStateControllerPool(CommonUIStateController p1, Transform p2, Action<CommonUIStateController> p3, int p4 = 8)
	{
		m_prefab = p1;
		m_root = p2;
		m_actionReset = p3;
		m_objList = new List<CommonUIStateControllerPoolObj>(p4);
		m_objList.Add(new CommonUIStateControllerPoolObj(p1, p3));
	}

	public CommonUIStateControllerPoolObj Pop()
	{
		CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = m_objList.Find((CommonUIStateControllerPoolObj p1) => p1.IsFree);
		if (commonUIStateControllerPoolObj == null)
		{
			CommonUIStateController commonUIStateController = UnityEngine.Object.Instantiate(m_prefab, m_root);
			commonUIStateController.name = $"{m_prefab.name}(pool)";
			commonUIStateControllerPoolObj = new CommonUIStateControllerPoolObj(commonUIStateController, m_actionReset);
			m_objList.Add(commonUIStateControllerPoolObj);
		}
		return commonUIStateControllerPoolObj;
	}

	public void ResetAll()
	{
		if (m_objList != null)
		{
			m_objList.ForEach((CommonUIStateControllerPoolObj p1) =>
			{
				p1.Reset();
			});
		}
	}
}
