using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustCondition : UIModule
{
	public struct CellData
	{
		public bool Finish;

		public string ConditionDesc;

		public string RewardIcon;

		public int RewardNum;
	}

	private const string IMG_STARBRIGHT = "img_starBright";

	private const string IMG_STARDARK = "img_starDark";

	private const string TXT_CONDITION = "txt_condition";

	private const string IMG_REWARDICON = "img_rewardIcon";

	private const string TXT_REWARDNUM = "txt_rewardNum";

	private const string IMG_FINISH = "img_finish";

	private const string m_ColorFinishHtml = "#d87500";

	private const string m_COlorNoFinishHtml = "#5f5952";

	private LImage m_imgStarBright;

	private LImage m_imgStarDark;

	private LImage m_imgRewardIcon;

	private LTextMeshProUGUI m_txtCondition;

	private LTextMeshProUGUI m_txtRewardNum;

	private LImage m_imgFinish;

	private Color m_finishColor;

	private Color m_noFinishColor;

	public override void Created()
	{
		m_imgStarBright = bind.GetComponent<LImage>("img_starBright");
		m_imgStarDark = bind.GetComponent<LImage>("img_starDark");
		m_imgRewardIcon = bind.GetComponent<LImage>("img_rewardIcon");
		m_txtCondition = bind.GetComponent<LTextMeshProUGUI>("txt_condition");
		m_txtRewardNum = bind.GetComponent<LTextMeshProUGUI>("txt_rewardNum");
		m_imgFinish = bind.GetComponent<LImage>("img_finish");
		ColorUtility.TryParseHtmlString("#d87500", out m_finishColor);
		ColorUtility.TryParseHtmlString("#5f5952", out m_noFinishColor);
	}

	public void SetData(CellData cellData)
	{
		_RefreshShow(cellData);
	}

	private void _RefreshShow(CellData cellData)
	{
		m_txtCondition.text = cellData.ConditionDesc;
		m_txtRewardNum.text = cellData.RewardNum.ToString();
		m_imgStarBright.SetActive(cellData.Finish);
		m_imgStarDark.SetActive(!cellData.Finish);
		m_imgFinish.SetActive(cellData.Finish);
		m_imgRewardIcon.LoadSprite(cellData.RewardIcon);
		m_txtCondition.color = (cellData.Finish ? m_finishColor : m_noFinishColor);
		m_txtRewardNum.color = (cellData.Finish ? m_finishColor : m_noFinishColor);
	}
}
