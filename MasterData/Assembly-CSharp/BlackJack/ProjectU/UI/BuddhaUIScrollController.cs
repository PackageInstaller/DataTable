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

	public void Init(ScrollRect _1, LoopScrollRect _1, BuddhaParameterComp _1)
	{
		m_bgScroll = _1;
		m_scroll = _1;
		m_parameter = _1;
		m_scroll.onValueChanged.AddListener(OnScrollValueChanged);
		m_objectPool = m_scroll.gameObject.GetComponent<EasyObjectPool>();
		m_objectPool.CreatePools();
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.GetPoolInfoByName(BuddhaUIScoreItem.m_sDecider).prefab.AddComponent<BuddhaUIScoreItem>();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		BuddhaUIScoreItem component = _1.GetComponent<BuddhaUIScoreItem>();
		if (!(null == component))
		{
			component.InitPool(m_objectPool);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		}
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		ScrollItemBaseUIController scrollItemBaseUIController = _1 as ScrollItemBaseUIController;
		if (!(scrollItemBaseUIController == null))
		{
			BuddhaUIScoreItem component = scrollItemBaseUIController.GetComponent<BuddhaUIScoreItem>();
			component.InitInfo(0, m_parameter);
			component.UpdateState(_1: true, m_parameter);
		}
	}

	public void CreateScoreItems(int _1)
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
			Debug.Log($"buddha totalscore={levelMaxScore}, totalTowerHeight={m_totalTowerHeight}, realItemNum={totalScore2TotalItemNum}, levelId={_1}, paramLevelId={m_parameter.m_curLevelInfo.ID}");
		}
	}

	public void Scroll2Score(int _1, bool _1)
	{
		m_scroll.StopMovement();
		m_bgScroll.StopMovement();
		m_speed = 0f;
		if (_1)
		{
			int totalCount = m_scroll.totalCount;
			m_scroll.ClearCells();
			m_scroll.content.anchoredPosition = new Vector2(m_scroll.content.anchoredPosition.x, 0f);
			m_scroll.totalCount = totalCount;
			m_scroll.RefillCells((_1 > 3) ? (_1 - 3) : 0);
			for (int i = 0; i < 6; i++)
			{
				_ = m_scroll.verticalNormalizedPosition;
			}
			if (totalCount < 5 || totalCount < _1)
			{
				Debug.Log($"buddha totalcount={totalCount}, toScore={_1}, levelId={m_parameter.m_curLevelInfo.ID}");
			}
			return;
		}
		int num = m_parameter.m_levelMaxScore - m_scroll.EndItemIndex;
		float num2 = 0f;
		float num3 = ((m_totalTowerHeight > m_scroll.viewport.rect.size.y) ? (m_scroll.viewport.rect.size.y - m_totalTowerHeight) : 0f);
		float num4 = BuddhaUIUtil.Score2TowerHeight(m_objectPool, num, m_parameter.m_curLevelInfo) - m_scroll.content.anchoredPosition.y;
		num4 = 0f - num4;
		float num5 = BuddhaUIUtil.Score2TowerHeight(m_objectPool, _1, m_parameter.m_curLevelInfo);
		float num6 = BuddhaUIUtil.Score2Height(m_objectPool, _1, m_parameter.m_curLevelInfo);
		float num7 = 0f - (num5 - num6 / 2f - m_scroll.viewport.rect.size.y / 2f);
		if (num7 > num2)
		{
			num7 = num2;
		}
		else
		{
			num7 = ((num7 < num3) ? num3 : num7);
		}
		float num8 = num7 - num4;
		if (Mathf.Abs(num8) < 10f)
		{
			OnScrollingStop();
			return;
		}
		m_scrollHeight = num8;
		float scrollMinSpeed = m_parameter.m_scrollMinSpeed;
		m_speed = ((num8 < 0f) ? (0f - scrollMinSpeed) : scrollMinSpeed);
	}

	private void OnScrollValueChanged(Vector2 _1)
	{
		int num = m_parameter.m_levelMaxScore - m_scroll.EndItemIndex;
		float y = (BuddhaUIUtil.Score2TowerHeight(m_objectPool, num, m_parameter.m_curLevelInfo) - m_scroll.content.anchoredPosition.y) / (m_totalTowerHeight - m_scroll.viewport.rect.size.y);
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
