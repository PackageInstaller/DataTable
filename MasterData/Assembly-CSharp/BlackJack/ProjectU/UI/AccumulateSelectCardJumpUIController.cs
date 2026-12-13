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

	public ILBAccumulateSelectCardOperationalActivityBase ActivityInfo => ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_AccumulateSelectCard).FirstOrDefault() : null) as ILBAccumulateSelectCardOperationalActivityBase;

	public void UpdateView()
	{
		if (ActivityInfo == null || ActivityInfo._0024BIe() || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OperationalActivity, _1: false))
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		int num = AccumulateSelectCardHelper.ReceivableNewRewardDropIdGet(ActivityInfo);
		if (num == 0)
		{
			SetRewardItemActive(_1: false);
			return;
		}
		SetRewardItemActive(_1: true);
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var );
		if (.Count > 0)
		{
			UIUtility.SetItemIcon(m_rewardIcon, .get_Item(0).m_itemId, .get_Item(0).m_type);
			m_rewardCountText.SetTextSafely(.get_Item(0).m_count.ToString());
		}
	}

	private void SetRewardItemActive(bool _1)
	{
		m_rewardBgImage.SetActiveSafely(_1);
		m_rewardIcon.SetActiveSafely(_1);
		m_rewardCountText.SetActiveSafely(_1);
	}
}
