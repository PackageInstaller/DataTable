using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordMainBgUIController : UIControllerBase
{
	private bool m_isNeedSpin;

	private float m_beginningAngle;

	private float m_targetAngle;

	private float m_time;

	private bool m_isBreakingChains;

	private List<int> m_needBreakChainList = new List<int>();

	private List<int> m_chainBreakFinnishList = new List<int>();

	private List<XuanYuanSwordBGChainController> m_chainCtrlList = new List<XuanYuanSwordBGChainController>();

	[AutoBind("./WangZuo/XuanYuanSword_Chair_Stc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_wangZuoObj;

	[AutoBind("./WangZuo/XuanYuanSword_Chair_Stc/Monster310987Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public WangZuoParam m_wangZuoParam;

	[AutoBind("./Suolian", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chainRoot;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private event Action EventOnChainBreakEnd;

	public void SetWangZuoAngleImmediately(bool p1)
	{
		m_monsterObj.SetActiveSafely(!p1);
		Vector3 eulerAngles = m_wangZuoObj.transform.eulerAngles;
		eulerAngles.y = (p1 ? m_wangZuoParam.frontAngle : m_wangZuoParam.backAngle);
		m_wangZuoObj.transform.eulerAngles = eulerAngles;
	}

	public void InitChainList(int p1)
	{
		m_chainCtrlList.Clear();
		List<int> endingIdList = XuanYuanSwordMainUtil.GetEndingIdList(p1);
		List<GameObject> list = new List<GameObject>(m_chainRoot.GetChildren());
		for (int i = 0; i < Enumerable.Count(list); i++)
		{
			if (i < endingIdList.Count)
			{
				XuanYuanSwordBGChainController xuanYuanSwordBGChainController = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordBGChainController>(list.get_Item(i));
				xuanYuanSwordBGChainController.EndingId = endingIdList.get_Item(i);
				m_chainCtrlList.Add(xuanYuanSwordBGChainController);
			}
			else
			{
				list.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	public void InitObjState(Dictionary<int, bool> p1)
	{
		bool wangZuoAngleImmediately = false;
		foreach (XuanYuanSwordBGChainController chainCtrl in m_chainCtrlList)
		{
			if (p1.ContainsKey(chainCtrl.EndingId) && p1.get_Item(chainCtrl.EndingId) && PlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_ClimbTower, chainCtrl.EndingId))
			{
				chainCtrl.SetActive(p1: false);
				continue;
			}
			chainCtrl.SetActive(p1: true);
			wangZuoAngleImmediately = true;
		}
		SetWangZuoAngleImmediately(wangZuoAngleImmediately);
	}

	public int GetChainCount()
	{
		return m_chainCtrlList.Count;
	}

	public void PlaySingleChainBreakForEditor(int p1)
	{
		m_chainCtrlList.get_Item(p1).SetActive(p1: true);
		m_chainCtrlList.get_Item(p1).PlayDisappearEffect(m_wangZuoParam, OnSingleChainBreakEnd);
	}

	public void PlayChainBreakEffect(List<int> p1, Action p2)
	{
		if (m_isBreakingChains)
		{
			return;
		}
		m_isBreakingChains = true;
		EventOnChainBreakEnd = p2;
		m_needBreakChainList.Clear();
		m_chainBreakFinnishList.Clear();
		foreach (XuanYuanSwordBGChainController chainCtrl in m_chainCtrlList)
		{
			if (p1.Contains(chainCtrl.EndingId))
			{
				m_needBreakChainList.Add(chainCtrl.EndingId);
				chainCtrl.PlayDisappearEffect(m_wangZuoParam, OnSingleChainBreakEnd);
				PlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_ClimbTower, chainCtrl.EndingId);
			}
		}
	}

	public void WangZuoTurnToBack()
	{
		if (m_wangZuoParam == null)
		{
			Debug.LogError("XuanYuanSwordMainBgUIController.WangZuoTurnToBack need WangZuoParam");
			return;
		}
		AudioPlayUtility.PlayUISound("EFT_Throne_of_rotating");
		SetWangZuoAngleImmediately(p1: true);
		m_monsterObj.SetActiveSafely(p2: true);
		m_targetAngle = m_wangZuoParam.backAngle;
		m_beginningAngle = m_wangZuoParam.frontAngle;
		m_isNeedSpin = true;
		m_time = 0f;
	}

	public void OnTick()
	{
		if (m_isNeedSpin)
		{
			Vector3 eulerAngles = m_wangZuoObj.transform.eulerAngles;
			m_time += Time.deltaTime;
			float num = Mathf.Clamp01(m_time / m_wangZuoParam.time);
			float t = m_wangZuoParam.functionCurve.Evaluate(num);
			float y = Mathf.Lerp(m_beginningAngle, m_targetAngle, t);
			eulerAngles.y = y;
			m_wangZuoObj.transform.eulerAngles = eulerAngles;
			if (num >= 1f)
			{
				m_isNeedSpin = false;
			}
		}
	}

	private void OnSingleChainBreakEnd(int p1)
	{
		m_chainBreakFinnishList.Add(p1);
		if (m_chainBreakFinnishList.Count >= m_needBreakChainList.Count)
		{
			if (EventOnChainBreakEnd != null)
			{
				EventOnChainBreakEnd();
				EventOnChainBreakEnd = null;
			}
			m_isBreakingChains = false;
			m_chainBreakFinnishList.Clear();
			m_needBreakChainList.Clear();
		}
	}
}
