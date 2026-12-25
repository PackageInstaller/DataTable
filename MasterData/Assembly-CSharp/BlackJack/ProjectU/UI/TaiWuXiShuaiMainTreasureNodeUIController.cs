using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainTreasureNodeUIController : TaiWuXiShuaiMainNodeUIControllerBase
{
	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_redMark;

	protected override bool IsVisible(TaiWuXiShuaiMainNodeViewData p1, TaiWuXiShuaiMainNodeDisplayState p2)
	{
		if (p2 != TaiWuXiShuaiMainNodeDisplayState.Locked)
		{
			return p2 != TaiWuXiShuaiMainNodeDisplayState.Completed;
		}
		return false;
	}

	protected override bool IsInteractable(TaiWuXiShuaiMainNodeDisplayState p1)
	{
		return p1 == TaiWuXiShuaiMainNodeDisplayState.Receivable;
	}

	protected override void RefreshInternal(TaiWuXiShuaiMainNodeViewData p1, TaiWuXiShuaiMainNodeDisplayState p2, bool p3)
	{
		if (m_redMark != null)
		{
			m_redMark.SetActiveSafely(p2 == TaiWuXiShuaiMainNodeDisplayState.Receivable);
		}
	}
}
