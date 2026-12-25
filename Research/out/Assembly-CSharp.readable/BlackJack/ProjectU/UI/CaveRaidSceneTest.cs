using System.Collections.Generic;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSceneTest : MonoBehaviour
{
	public float speed = 3f;

	private List<CaveRaidScrollBackground> m_bgList = new List<CaveRaidScrollBackground>();

	private float m_curPos;

	private void Start()
	{
		GameObjectInventory component = GetComponent<GameObjectInventory>();
		Animator[] componentsInChildren = component.Get(1).GetComponentsInChildren<Animator>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetBool("Move", value: true);
			componentsInChildren[i].Play("Move");
		}
		m_bgList.AddRange(component.Get(2).GetComponentsInChildren<CaveRaidScrollBackground>());
		for (int j = 0; j < m_bgList.Count; j++)
		{
			m_bgList.get_Item(j).Init();
		}
	}

	private void Update()
	{
		m_curPos += speed * Time.deltaTime;
		for (int i = 0; i < m_bgList.Count; i++)
		{
			m_bgList.get_Item(i).SetPos(m_curPos);
		}
	}
}
