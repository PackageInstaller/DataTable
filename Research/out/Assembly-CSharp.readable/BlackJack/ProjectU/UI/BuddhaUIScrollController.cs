using System;
using BlackJack.BJFramework.Runtime.UI;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaUIScrollController : MonoBehaviour
{
	private ScrollRect m_bgScroll;

	private LoopScrollRect m_scroll;

	private BuddhaParameterComp m_parameter;

	private EasyObjectPool m_objectPool;

	private float m_speed;

	private float m_totalTowerHeight;

	private float m_scrollHeight;

	public void Init(ScrollRect p1, LoopScrollRect p2, BuddhaParameterComp p3)
	{
		m_bgScroll = p1;
		m_scroll = p2;
		m_parameter = p3;
		m_scroll.onValueChanged.AddListener(OnScrollValueChanged);
		m_objectPool = m_scroll.gameObject.GetComponent<EasyObjectPool>();
		m_objectPool.CreatePools();
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.GetPoolInfoByName(BuddhaUIScoreItem.m_sDecider).prefab.AddComponent<BuddhaUIScoreItem>();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		BuddhaUIScoreItem component = p2.GetComponent<BuddhaUIScoreItem>();
		if (!(null == component))
		{
			component.InitPool(m_objectPool);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		}
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		ScrollItemBaseUIController scrollItemBaseUIController = p1 as ScrollItemBaseUIController;
		if (!(scrollItemBaseUIController == null))
		{
			BuddhaUIScoreItem component = scrollItemBaseUIController.GetComponent<BuddhaUIScoreItem>();
			component.InitInfo(0, m_parameter);
			component.UpdateState(p1: true, m_parameter);
		}
	}

	public void CreateScoreItems(int p1)
	{
		m_speed = 0f;
		m_scroll.StopMovement();
		m_bgScroll.StopMovement();
		m_scroll.normalizedPosition = new Vector2(m_scroll.normalizedPosition.x, 0f);
		m_bgScroll.normalizedPosition = new Vector2(m_scroll.normalizedPosition.x, 0f);
		int levelMaxScore = m_parameter.m_levelMaxScore;
		m_totalTowerHeight = BuddhaUIUtil.Score2TowerHeight(m_objectPool, levelMaxScore, m_parameter.m_curLevelInfo);
		int totalScore2TotalItemNum = BuddhaUIUtil.GetTotalScore2TotalItemNum(levelMaxScore);
		m_scroll.normalizedPosition = new Vector2(m_scroll.normalizedPosition.x, 0f);
		m_scroll.totalCount = totalScore2TotalItemNum;
		m_scroll.RefillCells();
		if (levelMaxScore < 5 || totalScore2TotalItemNum < 5)
		{
			Debug.Log($"buddha totalscore={levelMaxScore}, totalTowerHeight={m_totalTowerHeight}, realItemNum={totalScore2TotalItemNum}, levelId={p1}, paramLevelId={m_parameter.m_curLevelInfo.ID}");
		}
	}

	public void Scroll2Score(int p1, bool p2)
	{
		m_scroll.StopMovement();
		m_bgScroll.StopMovement();
		m_speed = 0f;
		if (p2)
		{
			int totalCount = m_scroll.totalCount;
			m_scroll.ClearCells();
			m_scroll.content.anchoredPosition = new Vector2(m_scroll.content.anchoredPosition.x, 0f);
			m_scroll.totalCount = totalCount;
			m_scroll.RefillCells((p1 > 3) ? (p1 - 3) : 0);
			for (int i = 0; i < 6; i++)
			{
				_ = m_scroll.verticalNormalizedPosition;
			}
			if (totalCount < 5 || totalCount < p1)
			{
				Debug.Log($"buddha totalcount={totalCount}, toScore={p1}, levelId={m_parameter.m_curLevelInfo.ID}");
			}
			return;
		}
		int p3 = m_parameter.m_levelMaxScore - m_scroll.EndItemIndex;
		float num = 0f;
		float num2 = ((m_totalTowerHeight > m_scroll.viewport.rect.size.y) ? (m_scroll.viewport.rect.size.y - m_totalTowerHeight) : 0f);
		float num3 = BuddhaUIUtil.Score2TowerHeight(m_objectPool, p3, m_parameter.m_curLevelInfo) - m_scroll.content.anchoredPosition.y;
		num3 = 0f - num3;
		float num4 = BuddhaUIUtil.Score2TowerHeight(m_objectPool, p1, m_parameter.m_curLevelInfo);
		float num5 = BuddhaUIUtil.Score2Height(m_objectPool, p1, m_parameter.m_curLevelInfo);
		float num6 = 0f - (num4 - num5 / 2f - m_scroll.viewport.rect.size.y / 2f);
		if (num6 > num)
		{
			num6 = num;
		}
		else
		{
			num6 = ((num6 < num2) ? num2 : num6);
		}
		float num7 = num6 - num3;
		if (Mathf.Abs(num7) < 10f)
		{
			OnScrollingStop();
			return;
		}
		m_scrollHeight = num7;
		float scrollMinSpeed = m_parameter.m_scrollMinSpeed;
		m_speed = ((num7 < 0f) ? (0f - scrollMinSpeed) : scrollMinSpeed);
	}

	private void OnScrollValueChanged(Vector2 p1)
	{
		int p2 = m_parameter.m_levelMaxScore - m_scroll.EndItemIndex;
		float y = (BuddhaUIUtil.Score2TowerHeight(m_objectPool, p2, m_parameter.m_curLevelInfo) - m_scroll.content.anchoredPosition.y) / (m_totalTowerHeight - m_scroll.viewport.rect.size.y);
		m_bgScroll.normalizedPosition = new Vector2(m_bgScroll.normalizedPosition.x, y);
	}

	private void Update()
	{
		HandleScroll2Score();
	}

	private void HandleScroll2Score()
	{
		if (!(Mathf.Abs(m_speed) < 1f))
		{
			float deltaTime = Time.deltaTime;
			float num = m_speed * deltaTime;
			if (Mathf.Abs(num) > Mathf.Abs(m_scrollHeight))
			{
				num = m_scrollHeight;
			}
			m_scrollHeight -= num;
			float y = m_scroll.content.anchoredPosition.y + num;
			m_scroll.content.anchoredPosition = new Vector2(m_scroll.content.anchoredPosition.x, y);
			if (Mathf.Abs(m_scrollHeight) < 1f)
			{
				OnScrollingStop();
			}
		}
	}

	private void OnScrollingStop()
	{
		m_speed = 0f;
		for (int i = 0; i < m_scroll.content.childCount; i++)
		{
			BuddhaUIScoreItem component = m_scroll.content.GetChild(i).GetComponent<RectTransform>().GetComponent<BuddhaUIScoreItem>();
			component.ShowActiveLIZI(m_parameter.lastSelectScore, m_parameter.selectScore);
			component.UpdateSelectState(m_parameter);
		}
	}
}
