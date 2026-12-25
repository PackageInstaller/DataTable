using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerHeroClimb
{
	private Vector3 m_hero0stepLocalPos;

	private GameObject m_stepParent;

	private GameObject m_step;

	private GameObject m_hero;

	private CommonUIStateController m_heroState;

	private GameObjectPoolIns m_towerStepPool;

	public Vector3 m_heroPos
	{
		get
		{
			if (null == m_hero)
			{
				return Vector3.zero;
			}
			return m_hero.transform.localPosition;
		}
	}

	public int m_heroStep { get; private set; }

	public int m_totalSteps { get; private set; }

	public void InitGameObjects(GameObject p1, GameObject p2, GameObject p3)
	{
		m_stepParent = p1;
		m_step = p2;
		m_hero = p3;
		m_heroState = m_hero.GetComponent<CommonUIStateController>();
		m_towerStepPool = new GameObjectPoolIns();
		m_towerStepPool.Setup(m_step, m_stepParent);
	}

	public void InitSteps(int p1)
	{
		if (m_totalSteps != p1)
		{
			m_totalSteps = p1;
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_stepParent, p1);
			while (m_stepParent.transform.childCount < p1)
			{
				m_towerStepPool.Allocate(out var _);
			}
			Canvas.ForceUpdateCanvases();
			SetToStartPos();
		}
	}

	public void UpdateHeroClimb(Vector3 p1)
	{
		if (!(null == m_hero))
		{
			UpdateHeroLocalPos(p1);
			UpdateStepUIState(m_heroStep);
		}
	}

	public void Run()
	{
		UIStateDesc currentUIState = m_heroState.GetCurrentUIState();
		if (currentUIState == null || currentUIState.StateName != "Paobu")
		{
			m_heroState.SetToUIStateExtra("Paobu");
		}
	}

	public void Idle()
	{
		if (m_heroStep >= 1)
		{
			UIStateDesc currentUIState = m_heroState.GetCurrentUIState();
			if (currentUIState == null || currentUIState.StateName != "Daiji")
			{
				m_heroState.SetToUIStateExtra("Daiji");
			}
		}
	}

	private int Step2Index(int p1)
	{
		if (null == m_stepParent)
		{
			return 1;
		}
		int childCount = m_stepParent.transform.childCount;
		if (p1 < 1)
		{
			return childCount;
		}
		p1 = Mathf.Clamp(p1, 1, childCount);
		return childCount - p1;
	}

	private int Index2Step(int p1)
	{
		if (null == m_stepParent)
		{
			return 0;
		}
		int childCount = m_stepParent.transform.childCount;
		p1 = Mathf.Clamp(p1, 0, childCount);
		return childCount - p1;
	}

	public Vector3 Step2HeroLocal(int p1)
	{
		if (null == m_stepParent)
		{
			return Vector3.zero;
		}
		if (p1 < 1)
		{
			return m_hero0stepLocalPos;
		}
		int num = Step2Index(p1);
		Transform transform = ((num >= 0 && num < m_stepParent.transform.childCount) ? m_stepParent.transform.GetChild(num) : null);
		if (null == transform)
		{
			return m_hero0stepLocalPos;
		}
		Vector3 position = transform.position;
		return m_hero.transform.parent.worldToLocalMatrix.MultiplyPoint3x4(position);
	}

	private int HeroLocal2Step()
	{
		if (null == m_hero || null == m_stepParent)
		{
			return 1;
		}
		Vector3 position = m_hero.transform.position;
		Vector3 vector = m_stepParent.transform.worldToLocalMatrix.MultiplyPoint3x4(position);
		int p = m_stepParent.transform.childCount;
		float num = -1f;
		for (int i = 0; i < m_stepParent.transform.childCount; i++)
		{
			float y = m_stepParent.transform.GetChild(i).localPosition.y;
			num = m_stepParent.transform.GetChild(i).GetComponent<RectTransform>().rect.height / 2f;
			if (y - num < vector.y && y + num > vector.y)
			{
				p = i;
				break;
			}
			float num2 = ((i > 0) ? m_stepParent.transform.GetChild(i - 1).localPosition.y : y);
			if (y < vector.y && vector.y < num2)
			{
				p = i;
				break;
			}
		}
		return Index2Step(p);
	}

	private void UpdateStepUIState(int p1)
	{
		if (null == m_stepParent)
		{
			return;
		}
		int num = Step2Index(p1);
		string p2 = "Normal";
		string p3 = "Light";
		for (int i = 0; i < num && i < m_stepParent.transform.childCount; i++)
		{
			CommonUIStateController component = m_stepParent.transform.GetChild(i).GetComponent<CommonUIStateController>();
			if (!component.CheckCurrentUIState(p2) && component.gameObject.activeSelf)
			{
				component.SetToUIStateExtra(p2, p2: true, p3: false);
			}
		}
		for (int j = num; j < m_stepParent.transform.childCount; j++)
		{
			CommonUIStateController component = m_stepParent.transform.GetChild(j).GetComponent<CommonUIStateController>();
			if (!component.CheckCurrentUIState(p3) && component.gameObject.activeSelf)
			{
				component.SetToUIStateExtra(p3, p2: false, p3: false);
			}
		}
	}

	private void UpdateHeroLocalPos(Vector3 p1)
	{
		if (!(null == m_hero))
		{
			m_hero.transform.localPosition = p1;
			m_heroStep = HeroLocal2Step();
			if (!m_hero.activeSelf && m_heroStep > 0)
			{
				m_hero.SetActive(value: true);
			}
			else if (m_hero.activeSelf && m_heroStep < 1)
			{
				m_hero.SetActive(value: false);
			}
		}
	}

	private void SetToStartPos()
	{
		m_heroStep = 0;
		m_hero.SetActive(value: false);
		UpdateStepUIState(m_heroStep);
		RectTransform component = m_stepParent.transform.GetComponent<RectTransform>();
		int childCount = m_stepParent.transform.childCount;
		RectTransform rectTransform = ((childCount > 0) ? m_stepParent.transform.GetChild(childCount - 1).GetComponent<RectTransform>() : null);
		RectTransform component2 = m_hero.GetComponent<RectTransform>();
		if (!(null == rectTransform))
		{
			component2.anchoredPosition = new Vector2(0f, rectTransform.anchoredPosition.y + component.rect.height / 2f - component2.rect.height - rectTransform.rect.height);
			m_hero0stepLocalPos = m_hero.transform.localPosition;
		}
	}
}
