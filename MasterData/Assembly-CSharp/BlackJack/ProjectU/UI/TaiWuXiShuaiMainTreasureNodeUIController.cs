using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainTreasureNodeUIController : TaiWuXiShuaiMainNodeUIControllerBase
{
	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_redMark;

	protected override bool IsVisible(TaiWuXiShuaiMainNodeViewData _1, TaiWuXiShuaiMainNodeDisplayState _1)
	{
		if (_1 != TaiWuXiShuaiMainNodeDisplayState.Locked)
		{
			return _1 != TaiWuXiShuaiMainNodeDisplayState.Completed;
		}
		return false;
	}

	protected override bool IsInteractable(TaiWuXiShuaiMainNodeDisplayState _1)
	{
		return _1 == TaiWuXiShuaiMainNodeDisplayState.Receivable;
	}

	protected override void RefreshInternal(TaiWuXiShuaiMainNodeViewData _1, TaiWuXiShuaiMainNodeDisplayState _1, bool _1)
	{
		if (m_redMark != null)
		{
			m_redMark.SetActiveSafely(_1 == TaiWuXiShuaiMainNodeDisplayState.Receivable);
		}
	}
}
