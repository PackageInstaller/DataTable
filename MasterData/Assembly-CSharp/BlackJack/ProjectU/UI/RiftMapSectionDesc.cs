using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[ExecuteInEditMode]
public class RiftMapSectionDesc : MonoBehaviour
{
	[Header("时轮宫节点ID")]
	public HashSet<int> m_idLst = new HashSet<int>();

	public void AddId(int _1)
	{
		m_idLst.Add(_1);
	}

	public bool HasId(int _1)
	{
		return m_idLst.Contains(_1);
	}
}
