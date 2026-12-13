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

	public void InitGameObjects(GameObject _1, GameObject _1, GameObject _1)
	{
		m_stepParent = _1;
		m_step = _1;
		m_hero = _1;
		m_heroState = m_hero.GetComponent<CommonUIStateController>();
		m_towerStepPool = new GameObjectPoolIns();
		m_towerStepPool.Setup(m_step, m_stepParent);
	}

	public void InitSteps(int _1)
	{
		if (m_totalSteps != _1)
		{
			m_totalSteps = _1;
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_stepParent, _1);
			while (m_stepParent.transform.childCount < _1)
			{
				m_towerStepPool.Allocate(out var _);
			}
			Canvas.ForceUpdateCanvases();
			SetToStartPos();
		}
	}

	public void UpdateHeroClimb(Vector3 _1)
	{
		if (!(null == m_hero))
		{
			UpdateHeroLocalPos(_1);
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

	private int Step2Index(int _1)
	{
		if (null == m_stepParent)
		{
			return 1;
		}
		int childCount = m_stepParent.transform.childCount;
		if (_1 < 1)
		{
			return childCount;
		}
		_1 = Mathf.Clamp(_1, 1, childCount);
		return childCount - _1;
	}

	private int Index2Step(int _1)
	{
		if (null == m_stepParent)
		{
			return 0;
		}
		int childCount = m_stepParent.transform.childCount;
		_1 = Mathf.Clamp(_1, 0, childCount);
		return childCount - _1;
	}

	public Vector3 Step2HeroLocal(int _1)
	{
		if (null == m_stepParent)
		{
			return Vector3.zero;
		}
		if (_1 < 1)
		{
			return m_hero0stepLocalPos;
		}
		int num = Step2Index(_1);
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
		int num = m_stepParent.transform.childCount;
		float num2 = -1f;
		for (int i = 0; i < m_stepParent.transform.childCount; i++)
		{
			float y = m_stepParent.transform.GetChild(i).localPosition.y;
			num2 = m_stepParent.transform.GetChild(i).GetComponent<RectTransform>().rect.height / 2f;
			if (y - num2 < vector.y && y + num2 > vector.y)
			{
				num = i;
				break;
			}
			float num3 = ((i > 0) ? m_stepParent.transform.GetChild(i - 1).localPosition.y : y);
			if (y < vector.y && vector.y < num3)
			{
				num = i;
				break;
			}
		}
		return Index2Step(num);
	}

	private void UpdateStepUIState(int _1)
	{
		if (null == m_stepParent)
		{
			return;
		}
		int num = Step2Index(_1);
		string text = "Normal";
		string text2 = "Light";
		for (int i = 0; i < num && i < m_stepParent.transform.childCount; i++)
		{
			CommonUIStateController component = m_stepParent.transform.GetChild(i).GetComponent<CommonUIStateController>();
			if (!component.CheckCurrentUIState(text) && component.gameObject.activeSelf)
			{
				component.SetToUIStateExtra(text, true, false);
			}
		}
		for (int j = num; j < m_stepParent.transform.childCount; j++)
		{
			CommonUIStateController component = m_stepParent.transform.GetChild(j).GetComponent<CommonUIStateController>();
			if (!component.CheckCurrentUIState(text2) && component.gameObject.activeSelf)
			{
				component.SetToUIStateExtra(text2, false, false);
			}
		}
	}

	private void UpdateHeroLocalPos(Vector3 _1)
	{
		if (!(null == m_hero))
		{
			m_hero.transform.localPosition = _1;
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
