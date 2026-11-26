using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HeroHpBarBlock : MonoBehaviour, IBlock
{
	public LImage[] skillCD;

	public LText[] skillCDText;

	public LText spText;

	public Sprite[] heroHP;

	public LImage hpBar;

	public LImage hpBarBG;

	public LText currentHp;

	public LText totalHp;

	private EntityHandle m_hero;

	private MyFloat m_lastHp;

	private int m_heroHPState;

	public Transform buffNode;

	public Transform buffPoolNode;

	public BuffComponent oriBuffPrefab;

	public Transform gridLayout;

	private Queue<BuffComponent> m_buffQueue = new Queue<BuffComponent>();

	private List<BuffComponent> m_currentBuff = new List<BuffComponent>();

	private bool inited;

	private MyFloat m_targetHP;

	private MyFloat m_currentHP;

	private MyFloat m_hpAmount = 0;

	private float m_lastHPChangeTime;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		m_lastHPChangeTime = -1111111f;
		m_targetHP = 0;
		m_currentHP = 0;
		m_lastHp = -1;
		m_heroHPState = -1;
		m_buffQueue.Clear();
		inited = false;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
		if (WorldProxy.IsInitDone())
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && (m_hero == null || m_hero != controllingHeroEntity))
			{
				m_hero = controllingHeroEntity;
			}
			Refresh(force: false);
		}
	}

	public void OnReset()
	{
		inited = false;
	}

	void IBlock.Dispose()
	{
	}

	public void OnSwitchHero(int index)
	{
		Refresh(force: true);
	}

	public void Refresh(bool force)
	{
		RefreshHero(force);
		RefreshBuff(force);
	}

	private void RefreshHero(bool force)
	{
		if (m_hero == null)
		{
			return;
		}
		float hp = m_hero.GetEntity<AliveEntity>().data.aliveProperty.hp;
		float maxHp = m_hero.GetEntity<AliveEntity>().data.aliveProperty.maxHp;
		if (Time.time - m_lastHPChangeTime > 0.5f && m_currentHP != m_targetHP)
		{
			m_hpAmount += (Time.deltaTime * 1.25f).ToFloat();
			if (m_hpAmount >= 1)
			{
				m_currentHP = m_targetHP;
			}
			else
			{
				m_currentHP = MyMath.Lerp(m_currentHP, m_targetHP, m_hpAmount);
			}
			MyFloat myFloat = m_currentHP / maxHp;
			Mathf.Min(1, myFloat);
			Mathf.Max(0, myFloat);
			hpBarBG.fillAmount = myFloat;
		}
		if (!(m_lastHp == hp) || force)
		{
			m_lastHp = hp;
			int hPState = GetHPState(hp, maxHp);
			if (hPState != m_heroHPState)
			{
				hpBar.sprite = heroHP[hPState];
				m_heroHPState = hPState;
			}
			if (force)
			{
				m_targetHP = hp;
				m_currentHP = hp;
			}
			m_lastHPChangeTime = Time.time;
			m_hpAmount = 0;
			m_targetHP = hp;
			float num = hp / maxHp;
			Mathf.Min(1f, num);
			Mathf.Max(0f, num);
			hpBar.fillAmount = num;
			hp = Mathf.Max(Mathf.RoundToInt(hp), 0);
			currentHp.text = Mathf.RoundToInt(hp).ToString();
			totalHp.text = Mathf.RoundToInt(maxHp).ToString();
			if (force)
			{
				hpBarBG.fillAmount = num;
			}
		}
	}

	private void RefreshBuff(bool change)
	{
		if (m_hero == null)
		{
			return;
		}
		if (change)
		{
			for (int i = 0; i < m_currentBuff.Count; i++)
			{
				ReturnToPool(m_currentBuff.get_Item(i));
			}
			m_currentBuff.Clear();
			List<BaseElement> existElements = m_hero.GetEntity<AliveEntity>().data.elementProperty.existElements;
			for (int j = 0; j < existElements.Count; j++)
			{
				BaseElement baseElement = existElements.get_Item(j);
				if (baseElement != null && !(baseElement.config == null))
				{
					_ = baseElement.elementType;
					_ = 8;
				}
			}
		}
		for (int num = m_currentBuff.Count - 1; num >= 0; num--)
		{
			if (m_currentBuff.get_Item(num).Free())
			{
				BuffComponent buff = m_currentBuff.get_Item(num);
				ReturnToPool(buff);
				m_currentBuff.RemoveAt(num);
			}
		}
	}

	public void OnAddElement(BaseElement ele)
	{
		if (ele != null)
		{
			_ = ele.elementType;
			_ = 8;
		}
	}

	public BuffComponent GetBuffComponentFromPool()
	{
		if (m_buffQueue.Count > 0)
		{
			BuffComponent buffComponent = m_buffQueue.Dequeue();
			buffComponent.DoReset();
			buffComponent.transform.SetParent(buffNode);
			return buffComponent;
		}
		BuffComponent buffComponent2 = Object.Instantiate(oriBuffPrefab);
		buffComponent2.transform.localScale = Vector3.one;
		buffComponent2.DoReset();
		buffComponent2.transform.SetParent(buffNode);
		return buffComponent2;
	}

	private void ReturnToPool(BuffComponent buff)
	{
		buff.DoReset();
		buff.transform.SetParent(buffPoolNode);
		m_buffQueue.Enqueue(buff);
	}

	private int GetHPState(MyFloat current, MyFloat max)
	{
		if ((double)(float)current >= (double)(float)max * 0.8)
		{
			return 2;
		}
		if ((double)(float)current >= (double)(float)max * 0.2)
		{
			return 1;
		}
		return 0;
	}
}
