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

	public CommonUIStateControllerPool(CommonUIStateController _1, Transform _1, Action<CommonUIStateController> _1, int _1 = 8)
	{
		m_prefab = _1;
		m_root = _1;
		m_actionReset = _1;
		m_objList = new List<CommonUIStateControllerPoolObj>(_1);
		m_objList.Add(new CommonUIStateControllerPoolObj(_1, _1));
	}

	public CommonUIStateControllerPoolObj Pop()
	{
		CommonUIStateControllerPoolObj commonUIStateControllerPoolObj = m_objList.Find((CommonUIStateControllerPoolObj commonUIStateControllerPoolObj2) => commonUIStateControllerPoolObj2.IsFree);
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
			m_objList.ForEach((CommonUIStateControllerPoolObj commonUIStateControllerPoolObj) =>
			{
				commonUIStateControllerPoolObj.Reset();
			});
		}
	}
}
