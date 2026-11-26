using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleRaisingTrainReady_Qiandai : ModuleRaisingTrainReadyBase<CellTrainItem_Qiandai>
{
	protected const string TXT_EXTRA = "txt_extra";

	protected const string GO_ASSISTS = "go_assists";

	protected const string LIST_TRAIN_ITEM = "list_train_item";

	protected const string LIST_TRAIN_HELP = "list_train_help";

	protected const string TXT_ASSIST_NUM = "txt_assist_num";

	protected const string GO_ASSIST_NUM = "go_assist_num";

	protected const string TOGGLE_SPEED_SWITCH = "toggle_speedSwitch";

	protected const string IMG_ARROW = "img_arrow";

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtra;

	protected GameObjectBinderWrapBool m_goAssists;

	protected LListBinderModuleWrap<CellTrainItem_Qiandai> m_listTrainItem;

	protected LListBinderModuleWrap<CellTrainHelp> m_listTrainHelp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAssistNum;

	protected GameObjectBinderWrapBool m_goAssistNum;

	protected LToggleBinderWrap<UnityAction<bool>> m_toggleSpeedSwitch;

	protected LImageBinderWrap<string> m_imgArrow;

	protected const string COLOR_GRADIENT_PERCENT = "colorGradientPercent";

	protected const string ANIM_PERCENT = "anim_Percent";

	protected const string ANIM_ARROW = "anim_Arrow";

	protected LUIGradient m_colorGradientPercent;

	protected Animation m_animPercent;

	protected Animation m_animArrow;

	protected override Animation AnimPercent => m_animPercent;

	protected override Animation AnimArrow => m_animArrow;

	public override void BindComponent()
	{
		base.BindComponent();
		m_colorGradientPercent = bind.GetComponent<LUIGradient>("colorGradientPercent");
		m_animPercent = bind.GetComponent<Animation>("anim_Percent");
		m_animArrow = bind.GetComponent<Animation>("anim_Arrow");
		m_txtExtra = new LTextMeshProUGUIBinderWrap<string>("txt_extra", bind);
		m_goAssists = new GameObjectBinderWrapBool("go_assists", bind);
		m_listTrainItem = new LListBinderModuleWrap<CellTrainItem_Qiandai>("list_train_item", bind, this);
		m_listTrainHelp = new LListBinderModuleWrap<CellTrainHelp>("list_train_help", bind, this);
		m_txtAssistNum = new LTextMeshProUGUIBinderWrap<string>("txt_assist_num", bind);
		m_goAssistNum = new GameObjectBinderWrapBool("go_assist_num", bind);
		m_toggleSpeedSwitch = new LToggleBinderWrap<UnityAction<bool>>("toggle_speedSwitch", bind);
		m_imgArrow = new LImageBinderWrap<string>("img_arrow", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTrainItem.Dispose();
		m_listTrainHelp.Dispose();
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtExtra()
	{
		return ref m_txtExtra;
	}

	protected override ref GameObjectBinderWrapBool GoAssists()
	{
		return ref m_goAssists;
	}

	protected override ref LListBinderModuleWrap<CellTrainItem_Qiandai> ListTrainItem()
	{
		return ref m_listTrainItem;
	}

	protected override ref LListBinderModuleWrap<CellTrainHelp> ListTrainHelp()
	{
		return ref m_listTrainHelp;
	}

	protected override ref LTextMeshProUGUIBinderWrap<string> TxtAssistNum()
	{
		return ref m_txtAssistNum;
	}

	protected override ref GameObjectBinderWrapBool GoAssistNum()
	{
		return ref m_goAssistNum;
	}

	protected override ref LToggleBinderWrap<UnityAction<bool>> ToggleSpeedSwitch()
	{
		return ref m_toggleSpeedSwitch;
	}

	protected override bool CanConfirmTrain(CellTrainItem_Qiandai cell)
	{
		TDGameEventsCulTrain data = TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetData(cell.trainID);
		if (data == null)
		{
			return true;
		}
		return AzurWorld.scenarioManager.RuntimeData.Currency > data.cost;
	}

	protected override void OnConfirmTrainRejected(CellTrainItem_Qiandai cell)
	{
		string text = TDWordsTable.Get("Cul104001_pageScenarioTravel_cul104001_1088");
		if (text != null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(text);
		}
	}

	protected override void UpdatePercentVisual(int percent)
	{
		string text = null;
		Color white = Color.white;
		if (percent < 120)
		{
			text = "UI/Page/Scenario_Cul104001/tex_cul104001_bouns_percentage_low";
			white = new Color(216f / 255f, 1f, 220f / 255f, 1f);
		}
		else if (percent < 160)
		{
			text = "UI/Page/Scenario_Cul104001/tex_cul104001_bouns_percentage_mid";
			white = new Color(180f / 255f, 231f / 255f, 1f, 1f);
		}
		else if (percent < 240)
		{
			text = "UI/Page/Scenario_Cul104001/tex_cul104001_bouns_percentage_good";
			white = new Color(1f, 218f / 255f, 139f / 255f, 1f);
		}
		else
		{
			text = "UI/Page/Scenario_Cul104001/tex_cul104001_bouns_percentage_great";
			white = new Color(1f, 169f / 255f, 175f / 255f, 1f);
		}
		if (m_imgArrow.Value != text)
		{
			AnimArrow.Play("anim_moduleraisingtrainready_arrow_in");
		}
		m_imgArrow.Value = text;
		m_colorGradientPercent.LinearColor2 = white;
	}
}
