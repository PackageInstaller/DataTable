using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CinemachineSmoothPathContainer : MonoBehaviour
{
	public List<CinemachineSmoothPath> m_smoothPaths = new List<CinemachineSmoothPath>();

	public CinemachineSmoothPath this[int p1]
	{
		get
		{
			if (p1 >= m_smoothPaths.Count)
			{
				return m_smoothPaths.get_Item(0);
			}
			return m_smoothPaths.get_Item(p1);
		}
	}

	public void Awake()
	{
		if (m_smoothPaths.Count == 0)
		{
			CinemachineSmoothPath[] componentsInChildren = GetComponentsInChildren<CinemachineSmoothPath>();
			foreach (CinemachineSmoothPath item in componentsInChildren)
			{
				m_smoothPaths.Add(item);
			}
		}
		if (m_smoothPaths.Count == 0)
		{
			throw new NotAssignmentValueException(" Cinemachine Smooth Path 不存在！");
		}
	}
}
