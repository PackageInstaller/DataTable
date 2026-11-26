using System.Text;
using Azur.Gameplay.Core.Misc;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemHp : ChallengeItem<ChallengeItemHpInitData, ChallengeItemHpUpdateData>
{
	public enum EHpShowMode
	{
		Percentage,
		Ratio,
		ContentFormat
	}

	private bool m_Complete;

	private bool m_Fail;

	private string m_Content;

	private StringBuilder m_Builder;

	private string m_Space = "  ";

	private string m_Split = " / ";

	private string m_PercentStr = " %";

	public EHpShowMode showMode { get; private set; }

	public int currentHp { get; private set; }

	public int maxHp { get; private set; }

	public override StringBuilder singleTextBuilder => m_Builder;

	public override bool IsComplete()
	{
		return m_Complete;
	}

	public override bool IsFail()
	{
		return m_Fail;
	}

	protected override void OnInit(ChallengeItemHpInitData myData)
	{
		maxHp = myData.maxHp;
		currentHp = myData.startHp;
		m_Content = myData.Content;
		showMode = myData.showMode;
		singleTextContent = m_Content;
		RefreshSingleTextContent();
	}

	protected override void OnRefreshData(ChallengeItemHpUpdateData myData)
	{
		currentHp = Mathf.Max(0, myData.curHp);
		bool complete = m_Complete;
		bool fail = m_Fail;
		m_Fail = myData.failFlag;
		m_Complete = myData.sucFlag;
		RefreshSingleTextContent();
		if (!complete)
		{
			_ = m_Complete;
		}
		if (!fail)
		{
			_ = m_Fail;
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
		if (showMode == EHpShowMode.ContentFormat)
		{
			float num = (float)currentHp / (float)maxHp;
			num = Mathf.Floor(num * 100f);
			m_Builder.Append(StringTool.Format(m_Content, string.Empty, num));
			return;
		}
		m_Builder.Append(m_Content);
		m_Builder.Append(m_Space);
		if (showMode == EHpShowMode.Percentage)
		{
			float num2 = (float)currentHp / (float)maxHp;
			num2 = Mathf.Floor(num2 * 100f);
			m_Builder.Append(num2);
			m_Builder.Append(m_PercentStr);
		}
		else
		{
			m_Builder.Append(currentHp);
			m_Builder.Append(m_Split);
			m_Builder.Append(maxHp);
		}
	}
}
