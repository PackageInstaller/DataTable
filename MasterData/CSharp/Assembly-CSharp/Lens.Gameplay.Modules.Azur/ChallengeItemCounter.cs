using System.Text;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemCounter : ChallengeItem<ChallengeItemCounterInitData, ChallengeItemCounterUpdateData>
{
	private string m_Content;

	private StringBuilder m_Builder;

	private string m_Space = "  ";

	private string m_Split = " / ";

	public int CurrentNum { get; private set; }

	public int MaxNum { get; private set; }

	public override StringBuilder singleTextBuilder => m_Builder;

	public override bool IsComplete()
	{
		return CurrentNum >= MaxNum;
	}

	public override bool IsFail()
	{
		return false;
	}

	protected override void OnInit(ChallengeItemCounterInitData data)
	{
		itemGroup = data.itemGroup;
		MaxNum = data.MaxNum;
		CurrentNum = data.StartNum;
		m_Content = data.Content;
		singleTextContent = m_Content;
		RefreshSingleTextContent();
	}

	protected override void OnRefreshData(ChallengeItemCounterUpdateData data)
	{
		int currentNum = CurrentNum;
		if (data.UseNewNum)
		{
			CurrentNum = data.NewNum;
		}
		else
		{
			CurrentNum += data.DeltaNum;
		}
		CurrentNum = Mathf.Clamp(CurrentNum, 0, MaxNum);
		RefreshSingleTextContent();
		if (CurrentNum >= MaxNum)
		{
			_ = MaxNum;
		}
	}

	protected override void OnDispose()
	{
		m_Builder.Clear();
		m_Builder = null;
	}

	private void RefreshSingleTextContent()
	{
		if (m_Builder == null)
		{
			m_Builder = new StringBuilder();
		}
		m_Builder.Clear();
		m_Builder.Append(m_Content);
		m_Builder.Append(m_Space);
		if (MaxNum > 0 && CurrentNum <= MaxNum)
		{
			m_Builder.Append(CurrentNum);
			m_Builder.Append(m_Split);
			m_Builder.Append(MaxNum);
		}
	}
}
