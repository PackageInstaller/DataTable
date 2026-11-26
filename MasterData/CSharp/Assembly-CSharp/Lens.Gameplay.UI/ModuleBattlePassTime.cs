using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.BattlePass;
using Unity.Mathematics;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleBattlePassTime : UIModule
{
	private const string TXT_BATTLE_PASS_NAME = "txtBattlePassName";

	private const string TXT_REMAIN_TIME = "txtRemainTime";

	private const string ON_CLICK_TIP = "onClickTip";

	private LTextMeshProUGUIBinderWrap<string> m_txtBattlePassName;

	private LTextMeshProUGUIBinderWrap<string> m_txtRemainTime;

	private LButtonBinderWrap<UnityAction> m_onClickTip;

	private TimerComponent timerComp;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtBattlePassName = new LTextMeshProUGUIBinderWrap<string>("txtBattlePassName", bind);
		m_txtRemainTime = new LTextMeshProUGUIBinderWrap<string>("txtRemainTime", bind);
		m_onClickTip = new LButtonBinderWrap<UnityAction>("onClickTip", bind);
	}

	public override void Created()
	{
		timerComp = AddComponent<TimerComponent>();
		m_txtBattlePassName.Value = TDWordsTable.GetValue("ui_battlepass_title");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		timerComp.AddTimer("BattlePassRemainTime", UpdateRemainTime, 1f);
		RegisterEvents();
		RefreshInfo();
	}

	public override void OnClose()
	{
		timerComp.ClearTimer();
		UnRegisterEvents();
		base.OnClose();
	}

	private void RegisterEvents()
	{
	}

	private void UnRegisterEvents()
	{
	}

	private void UpdateRemainTime(float delta)
	{
		double nowServer = TimeUtility.NowServer;
		int num = (int)math.floor(store.GetCurBattlePassTaskEndTimeStamp() - nowServer);
		string value = store.FormatTimeStr(num);
		if (num <= 0)
		{
			UIManager.BackToRoot();
		}
		m_txtRemainTime.Value = value;
	}

	public void RefreshInfo()
	{
		UpdateRemainTime(0f);
	}
}
