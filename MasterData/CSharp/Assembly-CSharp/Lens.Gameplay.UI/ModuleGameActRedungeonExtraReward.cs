using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleGameActRedungeonExtraReward : UIModule
{
	private const string TXT_TITLE = "txtTittle";

	private const string TXT_TIMES_LEFT = "txtTimesLeft";

	private const string TXT_TIMES_RIGHT = "txtTimesRight";

	private const string TXT_SPLITE = "txtSplite";

	private LTextMeshProUGUI m_txtTitle;

	private LTextMeshProUGUI m_txtTimesLeft;

	private LTextMeshProUGUI m_txtTimesRight;

	private LTextMeshProUGUI m_txtSplite;

	private Color m_noTimeColor = new Color(239f / 255f, 97f / 255f, 97f / 255f);

	private Color m_hasTimeColor = new Color(1f, 1f, 1f);

	public override void Created()
	{
		m_txtTitle = bind.GetComponent<LTextMeshProUGUI>("txtTittle");
		m_txtTimesLeft = bind.GetComponent<LTextMeshProUGUI>("txtTimesLeft");
		m_txtTimesRight = bind.GetComponent<LTextMeshProUGUI>("txtTimesRight");
		m_txtSplite = bind.GetComponent<LTextMeshProUGUI>("txtSplite");
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, _OnEventDayChange);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, _OnEventDayChange);
		base.OnClose();
	}

	private void _OnEventDayChange(EPlayerEvent id, VarList args)
	{
		RefreshLevelTimes();
	}

	public void RefreshLevelTimes()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		int lastExtraDropNum = store.GetLastExtraDropNum();
		int extraDropNumMax = store.GetExtraDropNumMax();
		m_txtTimesLeft.text = lastExtraDropNum.ToString();
		m_txtTimesRight.text = extraDropNumMax.ToString();
		RefreshColor(lastExtraDropNum);
	}

	private void RefreshColor(int count)
	{
		if (count <= 0)
		{
			m_txtTimesLeft.color = m_noTimeColor;
			m_txtTimesRight.color = m_noTimeColor;
			m_txtTitle.color = m_noTimeColor;
			m_txtSplite.color = m_noTimeColor;
		}
		else
		{
			m_txtTimesLeft.color = m_hasTimeColor;
			m_txtTimesRight.color = m_hasTimeColor;
			m_txtTitle.color = m_hasTimeColor;
			m_txtSplite.color = m_hasTimeColor;
		}
	}
}
