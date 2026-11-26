using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableCounterChallengeTargetItem : ChallengeItem<PlayableChallengeItemCounterInitData, PlayableChallengeItemCounterUpdateData>
{
	private bool m_FailWhenReachTarget;

	private LangString m_MsgString;

	private string m_MsgKey;

	public int currentNum { get; private set; }

	public int targetNum { get; private set; }

	public override bool IsComplete()
	{
		if (!m_FailWhenReachTarget)
		{
			return currentNum >= targetNum;
		}
		return false;
	}

	public override bool IsFail()
	{
		if (m_FailWhenReachTarget)
		{
			return currentNum >= targetNum;
		}
		return false;
	}

	protected override void OnInit(PlayableChallengeItemCounterInitData myData)
	{
		targetNum = myData.targetValue;
		currentNum = myData.startValue;
		m_MsgKey = myData.showMsgKey;
		m_FailWhenReachTarget = myData.failWhenReachTarget;
		m_MsgString = TDWordsTable.GetData(myData.showMsgKey).words;
		if (m_MsgString == null)
		{
			MJLog.LogError("玩法计数挑战目标初始化失败,给定的msgKey {0}找不到对应word!", myData.showMsgKey, ELogModule.ChallengeTarget);
		}
		RefreshSingleTextContent();
	}

	protected override void OnRefreshData(PlayableChallengeItemCounterUpdateData myData)
	{
		if (myData != null)
		{
			int num = currentNum;
			currentNum = myData.newValue;
			currentNum = Mathf.Clamp(currentNum, 0, targetNum);
			RefreshSingleTextContent();
			if (num < targetNum)
			{
				_ = currentNum;
				_ = targetNum;
			}
		}
	}

	protected override void OnDispose()
	{
		currentNum = 0;
		targetNum = 0;
		m_FailWhenReachTarget = false;
		m_MsgString = null;
		m_MsgKey = null;
	}

	private void RefreshSingleTextContent()
	{
		if (m_MsgString == null)
		{
			singleTextContent = m_MsgKey;
		}
		else
		{
			singleTextContent = ZString.Format(m_MsgString.value, currentNum, targetNum);
		}
	}
}
