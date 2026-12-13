using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleDanmakuUIController : UIControllerBase
{
	private bool m_tempFlag;

	private Coroutine m_danmakuCoroutine;

	private readonly List<int> m_danmakuYPosList = new List<int>();

	[AutoBind("./Main/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_parentRectTransform;

	[AutoBind("./Main/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_parentContent;

	[AutoBind("./Main/SelfText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_selfText;

	[AutoBind("./Main/OtherText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_otherText;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.SetActive(value: true);
	}

	public void ShowCurTurnDanmaku(int _1)
	{
		if (BattleHelper._0024KUb())
		{
			if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
			{
				List<DanmakuEntry> list = BattleHelper._0024lUb(Singleton<BattleManager>.Instance.mainBattle._0024gdd(), _1);
				if (list != null && list.Count > 0)
				{
					ShowDanmakus(list);
				}
			}
			return;
		}
		LevelDanmaku levelDanmaku = PlayerContext.GamePlayer._0024Rvd();
		if (levelDanmaku == null)
		{
			return;
		}
		TurnDanmaku turnDanmaku = levelDanmaku.TurnDanmakus.Find((TurnDanmaku turnDanmaku2) => turnDanmaku2.Turn == _1);
		if (turnDanmaku != null)
		{
			LinkedList<DanmakuEntry> entries = turnDanmaku.Entries;
			if (entries != null && entries.Count != 0)
			{
				List<DanmakuEntry> list2 = new List<DanmakuEntry>();
				list2.AddRange(entries);
				ShowDanmakus(list2);
			}
		}
	}

	public void CloseDanmaku()
	{
		if (m_danmakuCoroutine != null)
		{
			StopCoroutine(m_danmakuCoroutine);
		}
		GameObjectUtility.DestroyChildren(m_parentContent);
	}

	public void ShowDanmakus(List<DanmakuEntry> _1)
	{
		m_danmakuCoroutine = StartCoroutine(Co_ShowDanmakus(_1));
	}

	private IEnumerator Co_ShowDanmakus(List<DanmakuEntry> _1)
	{
		GameObjectUtility.DestroyChildren(m_parentContent);
		m_danmakuYPosList.Clear();
		foreach (DanmakuEntry item in _1)
		{
			ShowOneDanmaku(item);
			yield return new WaitForSeconds(1f);
		}
	}

	public void ShowOneDanmaku(DanmakuEntry _1)
	{
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MaxLevelDanmakuEntryNumsPerTurn);
		if (m_parentContent.transform.childCount > num)
		{
			return;
		}
		Text newTxt = GameObjectInstanteUtil.Instantiate((PlayerContext.GamePlayer._0024ojD() == _1.UserId) ? m_selfText : m_otherText);
		newTxt.text = _1.Content;
		newTxt.SetActiveSafely(_1: true);
		newTxt.transform.SetParent(m_parentContent.transform, worldPositionStays: false);
		RectTransform component = m_parentContent.GetComponent<RectTransform>();
		TweenPos2 component2 = newTxt.GetComponent<TweenPos2>();
		int num2 = 15;
		int num3 = 10;
		if (GetRandomYPosition(out var y))
		{
			float duration = (float)new System.Random().Next((num2 - num3) * 10) / 10f + (float)num3;
			component2.duration = duration;
		}
		else
		{
			component2.duration = num2;
		}
		component2.from = new Vector3(component.rect.width, y, 0f);
		component2.to = new Vector3(-1000f, y, 0f);
		newTxt.GetComponent<CommonUIStateController>().SetToUIStateExtra("Play", _1: false, _1: true, delegate
		{
			UnityEngine.Object.Destroy(newTxt.gameObject);
			if (m_danmakuYPosList.Contains(y))
			{
				m_danmakuYPosList.Remove(y);
			}
		});
	}

	private bool GetRandomYPosition(out int _1)
	{
		bool result = true;
		System.Random random = new System.Random();
		_1 = GetRandomY(random);
		if (m_danmakuYPosList.Count > 8)
		{
			m_danmakuYPosList.RemoveAt(0);
		}
		int num = 0;
		while (!IsYPositionAvailable(_1))
		{
			_1 = GetRandomY(random);
			if (num++ > 50)
			{
				result = false;
				break;
			}
		}
		if (!m_danmakuYPosList.Contains(_1))
		{
			m_danmakuYPosList.Add(_1);
		}
		return result;
	}

	private int GetRandomY(System.Random _1)
	{
		m_tempFlag = !m_tempFlag;
		float height = m_parentRectTransform.rect.height;
		if (m_tempFlag)
		{
			return _1.Next(0, Mathf.CeilToInt(height * 0.2f));
		}
		return _1.Next(Mathf.CeilToInt(height * 0.8f), Mathf.CeilToInt(height)) - Mathf.CeilToInt(m_otherText.rectTransform.rect.height);
	}

	private bool IsYPositionAvailable(int _1)
	{
		int num = 0;
		foreach (int danmakuYPos in m_danmakuYPosList)
		{
			if (Math.Abs(_1 - danmakuYPos) < 50)
			{
				num++;
			}
		}
		if (num == 0 || num >= m_danmakuYPosList.Count)
		{
			return true;
		}
		return false;
	}
}
