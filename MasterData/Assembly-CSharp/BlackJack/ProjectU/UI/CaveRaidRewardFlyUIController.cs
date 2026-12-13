using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidRewardFlyUIController : UIControllerBase
{
	private class FlyObj
	{
		public RectTransform trans;

		public int startTick;

		public float curTime;

		public Vector2 startPos;

		public CanvasGroup canvasGroup;
	}

	public Action actionOnEnd;

	private RectTransform m_startPosTrans;

	private RectTransform m_targetPosTrans;

	private List<FlyObj> m_flyObjList = new List<FlyObj>();

	private bool m_isStart;

	private int m_curTick;

	private CaveRaidRewardFlyUIConfig m_config;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitCtrl();
	}

	public void InitCtrl()
	{
		m_config = GetComponent<CaveRaidRewardFlyUIConfig>();
		m_startPosTrans = transform.Find("StartPos") as RectTransform;
		m_targetPosTrans = transform.Find("TargetPos") as RectTransform;
	}

	public void UpdateView(List<BagItem> _1)
	{
		if (!m_isStart)
		{
			m_flyObjList.Clear();
			for (int i = 0; i < _1.Count; i++)
			{
				BagItem bagItem = _1.get_Item(i);
				CommonItemIconUIController commonItemIconUIController = UIUtility.AttachCommonItemIconCtrl(transform, false, false);
				commonItemIconUIController.SetItemInfo(bagItem);
				commonItemIconUIController.SetActiveSafely(_1: false);
				FlyObj flyObj = new FlyObj();
				flyObj.trans = commonItemIconUIController.transform as RectTransform;
				flyObj.startTick = (_1.Count - i - 1) * m_config.intervalFrame;
				flyObj.curTime = 0f;
				flyObj.startPos = m_startPosTrans.localPosition;
				flyObj.canvasGroup = commonItemIconUIController.gameObject.GetOrAddComponent<CanvasGroup>();
				m_flyObjList.Add(flyObj);
			}
			m_isStart = true;
			m_curTick = 0;
		}
	}

	private void Update()
	{
		if (!m_isStart)
		{
			return;
		}
		m_curTick++;
		if (m_flyObjList.Count <= 0)
		{
			return;
		}
		for (int num = m_flyObjList.Count - 1; num >= 0; num--)
		{
			FlyObj flyObj = m_flyObjList.get_Item(num);
			if (m_curTick >= flyObj.startTick)
			{
				flyObj.curTime += Time.deltaTime;
				float time = flyObj.curTime / m_config.showTime;
				flyObj.trans.localPosition = Vector2.Lerp(flyObj.startPos, m_targetPosTrans.localPosition, m_config.positionCurve.Evaluate(time));
				flyObj.trans.localScale = Vector3.one * m_config.scaleCurve.Evaluate(time);
				flyObj.canvasGroup.alpha = m_config.alphaCurve.Evaluate(time);
				if (flyObj.curTime > m_config.showTime)
				{
					flyObj.trans.SetActiveSafely(_1: false);
					m_flyObjList.RemoveAt(num);
				}
				else
				{
					flyObj.trans.SetActiveSafely(_1: true);
				}
			}
		}
		if (m_flyObjList.Count == 0)
		{
			m_isStart = false;
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
		}
	}
}
