using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AccumulateSelectCardJumpUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_jumpButton;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rewardBgImage;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rewardIcon;

	[AutoBind("./Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rewardCountText;

	public ILBAccumulateSelectCardOperationalActivityBase ActivityInfo => ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_AccumulateSelectCard).FirstOrDefault() : null) as ILBAccumulateSelectCardOperationalActivityBase;

	public void UpdateView()
	{
		if (ActivityInfo == null || ActivityInfo._0024QJe() || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OperationalActivity, p2: false))
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		int num = AccumulateSelectCardHelper.ReceivableNewRewardDropIdGet(ActivityInfo);
		if (num == 0)
		{
			SetRewardItemActive(p1: false);
			return;
		}
		SetRewardItemActive(p1: true);
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var p);
		if (p.Count > 0)
		{
			UIUtility.SetItemIcon(m_rewardIcon, p.get_Item(0).m_itemId, p.get_Item(0).m_type);
			m_rewardCountText.SetTextSafely(p.get_Item(0).m_count.ToString());
		}
	}

	private void SetRewardItemActive(bool p1)
	{
		m_rewardBgImage.SetActiveSafely(p1);
		m_rewardIcon.SetActiveSafely(p1);
		m_rewardCountText.SetActiveSafely(p1);
	}
}
