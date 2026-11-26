using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScenarioAttrDayChange : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_VALUE_L = "txt_valueL";

	protected const string TXT_VALUE_R = "txt_valueR";

	protected const string IMG_RANK = "img_rank";

	protected const string GO_IS_UP = "go_isUp";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtValueL;

	protected LTextMeshProUGUIBinderWrap<string> m_txtValueR;

	protected LImageBinderWrap<string> m_imgRank;

	protected GameObjectBinderWrapBool m_goIsUp;

	protected const string ANIM = "anim";

	protected Animation m_anim;

	private TimerComponent timerComponent;

	private int m_currentRank;

	private int m_targetRank;

	private string PathImgRank
	{
		get
		{
			if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60001)
			{
				return "ScenarioIcon/tex_cul104001_common_word_1{0}.png";
			}
			return "ScenarioIcon/tex_cul101010_common_word_1{0}.png";
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtValueL = new LTextMeshProUGUIBinderWrap<string>("txt_valueL", bind);
		m_txtValueR = new LTextMeshProUGUIBinderWrap<string>("txt_valueR", bind);
		m_imgRank = new LImageBinderWrap<string>("img_rank", bind);
		m_goIsUp = new GameObjectBinderWrapBool("go_isUp", bind);
	}

	public override void Created()
	{
		timerComponent = AddComponent<TimerComponent>();
	}

	public void Init(int attrId)
	{
		if (AzurWorld.scenarioManager.RuntimeData.DayStartSnapshot.TrainAttrs.TryGetValue(attrId, out var value))
		{
			m_txtValueL.Value = value.ToString();
		}
		if (AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(attrId, out var value2))
		{
			m_txtValueR.Value = value2.ToString();
		}
		TDGameEventsCulAttr data = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(attrId);
		if (data != null)
		{
			m_txtName.Value = data.name.value;
		}
		TDGameEventsCulAttrRate attrRankData = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(value);
		TDGameEventsCulAttrRate attrRankData2 = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(value2);
		m_currentRank = attrRankData.rating;
		m_targetRank = attrRankData2.rating;
		m_goIsUp.Value = attrRankData.rating != attrRankData2.rating;
		m_imgIcon.Value = ((data.icon.Length > 1) ? data.icon[1] : string.Empty);
		m_imgRank.Value = GetRankImg(attrRankData);
	}

	public void PlayAnimation(int index)
	{
		if (m_currentRank != m_targetRank)
		{
			PlayAnimation("anim_ScenarioDayChange_cell_levelup");
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Attribute_Upgrade");
			timerComponent.AddTimerOnce($"UpdateRank_{index}", (float _) =>
			{
				TDGameEventsCulAttrRate data = TDBaseTable<TDGameEventsCulAttrRateTable, TDGameEventsCulAttrRate, int>.GetInstance().GetData(AzurWorld.scenarioManager.RuntimeData.ActivityID, m_targetRank);
				m_imgRank.Value = GetRankImg(data);
			}, 0.666f);
		}
		else
		{
			PlayAnimation("anim_ScenarioDayChange_cell_in");
		}
	}

	private string GetRankImg(TDGameEventsCulAttrRate rankData)
	{
		string text = rankData.ratingText.value;
		if (AzurWorld.scenarioManager.RuntimeData.ActivityID != 60001)
		{
			text = text.ToLowerInvariant();
		}
		return string.Format(PathImgRank, text);
	}
}
