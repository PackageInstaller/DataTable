using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMonthlyCardBuff : UIModule
{
	private const string ROOT_MONTH_CARD_BUFF = "root_monthCardBuff";

	private const string TXT_MONTH_CARD_BUFF = "txt_monthCardBuff";

	private const string TXT_MONTH_CARD_REMAIN_TIME = "txt_monthCardRemainTime";

	private const string BTN_QUESTION = "btn_question";

	private GameObjectBinderWrapBool m_rootMonthCardBuff;

	private LTextMeshProUGUIBinderWrap<string> m_txtMonthCardBuff;

	private LTextMeshProUGUIBinderWrap<string> m_txtMonthCardRemainTime;

	private LButtonBinderWrap<UnityAction> m_btnQuestion;

	private TimerComponent m_TimerComponent;

	private bool m_hasMonthCard;

	private MonthCardStore m_MonthCardStore => StoreManager.GetStore<MonthCardStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rootMonthCardBuff = new GameObjectBinderWrapBool("root_monthCardBuff", bind);
		m_txtMonthCardBuff = new LTextMeshProUGUIBinderWrap<string>("txt_monthCardBuff", bind);
		m_txtMonthCardRemainTime = new LTextMeshProUGUIBinderWrap<string>("txt_monthCardRemainTime", bind);
		m_btnQuestion = new LButtonBinderWrap<UnityAction>("btn_question", bind);
	}

	public override void Created()
	{
		RefreshMonthCardBuff();
		m_TimerComponent = AddComponent<TimerComponent>();
		m_btnQuestion.Add = OnClickQuestion;
		InitTimer();
	}

	private void InitTimer()
	{
		m_TimerComponent.AddTimer("ModuleMonthlyCardBuff", (float SetTime) =>
		{
			RefreshMonthCardBuff();
		}, 1f);
	}

	public void RefreshMonthCardBuff()
	{
		bool hasMonthCard = m_MonthCardStore.GetHasMonthCard();
		if (!hasMonthCard && m_hasMonthCard)
		{
			string value = TDWordsTable.GetValue("ui_monthlycard_homeexchange_expired");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			m_TimerComponent.RemoveTimer("ModuleMonthlyCardBuff");
		}
		m_hasMonthCard = hasMonthCard;
		m_rootMonthCardBuff.Value = m_hasMonthCard;
		if (m_hasMonthCard)
		{
			m_txtMonthCardBuff.Value = TDWordsTable.GetValue("ui_monthlycard_homeexchange_takeeffect");
			m_txtMonthCardRemainTime.Value = m_MonthCardStore.GetMonthCardRemainBuffTime();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_TimerComponent.RemoveTimer("ModuleMonthlyCardBuff");
		m_btnQuestion.Remove = OnClickQuestion;
	}

	private void OnClickQuestion()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("groupId", 116);
		UIManager.Open("pageCommonIntroduction", luaOptions);
	}
}
