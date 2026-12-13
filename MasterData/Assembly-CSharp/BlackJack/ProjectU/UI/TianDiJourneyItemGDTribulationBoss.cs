using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemGDTribulationBoss : TianDiJourneyUIDetailItemBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconUp/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./IconUp/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./IconUp/TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./IconUp/Tag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonTxt;

	[AutoBind("./IconUp/MagnifyinGlass", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailBtn;

	[AutoBind("./Completion", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeGroup;

	[AutoBind("./Completion/ItemRank", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeRankGroup;

	[AutoBind("./Completion/ItemRank/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completeRankText;

	[AutoBind("./Completion/ItemPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completeScoreGroup;

	[AutoBind("./Completion/ItemPoint/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completeScoreText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_detailBtn.OnClick.AddListener(OnDetailBtnClick);
	}

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		UpdateTimeText(_1, m_timeTxt);
		TianDiJourneyMilestoneItem_GDTribulationBoss tianDiJourneyMilestoneItem_GDTribulationBoss = _1 as TianDiJourneyMilestoneItem_GDTribulationBoss;
		string text = "Normal";
		m_stateCtrl.SetToUIStateExtra(text);
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1.KeyId);
		if (configDataGDTribulationEntryInfo != null)
		{
			string text2 = configDataGDTribulationEntryInfo.Name;
			string arg = ((text2.Length > 0) ? text2.Substring(0, 1) : string.Empty);
			string arg2;
			if (text2.Length > 2)
			{
				arg2 = text2.Substring(1, text2.Length - 2);
			}
			else
			{
				arg2 = ((text2.Length > 1) ? text2.Substring(1, text2.Length - 1) : text2);
			}
			string arg3 = ((text2.Length > 2) ? text2.Substring(text2.Length - 1, 1) : string.Empty);
			m_text1.text = $"{arg}<size=45>{arg2}</size>{arg3}";
			m_icon.sprite = AssetUtility.GetSprite(configDataGDTribulationEntryInfo.TianDiJourneyIcon2);
			m_seasonTxt.text = configDataGDTribulationEntryInfo.ID.ToString();
		}
		m_completeRankText.text = ((tianDiJourneyMilestoneItem_GDTribulationBoss != null && tianDiJourneyMilestoneItem_GDTribulationBoss.Rank != int.MaxValue && tianDiJourneyMilestoneItem_GDTribulationBoss.Rank != 0) ? tianDiJourneyMilestoneItem_GDTribulationBoss.Rank.ToString() : ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeNoCondition));
		m_completeScoreText.text = ((tianDiJourneyMilestoneItem_GDTribulationBoss != null) ? tianDiJourneyMilestoneItem_GDTribulationBoss.Score.ToString() : "0");
	}

	private void OnDetailBtnClick()
	{
		m_completeGroup.SetActiveSafely(!m_completeGroup.gameObject.activeSelf);
	}
}
