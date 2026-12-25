using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[ExecuteInEditMode]
public class RiftMapSectionDesc : MonoBehaviour
{
	[Header("时轮宫节点ID")]
	public HashSet<int> m_idLst = new HashSet<int>();

	public void AddId(int p1)
	{
		m_idLst.Add(p1);
	}

	public bool HasId(int p1)
	{
		return m_idLst.Contains(p1);
	}
}
