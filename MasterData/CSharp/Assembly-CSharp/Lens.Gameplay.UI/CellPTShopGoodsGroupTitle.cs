using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellPTShopGoodsGroupTitle : UIModule
{
	private const string TEXT_STAGE = "text_stage";

	private const string TEXT_LIMIT = "text_limit";

	private const string ACTIVE_LOCK = "active_lock";

	private const string IMG_BANNER = "img_banner";

	private const string IMG_STAR = "img_star";

	private const string ALPHA_GROUP = "alpha_group";

	private LTextMeshProUGUIBinderWrap<string> m_txtStage;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	private GameObjectBinderWrapBool m_activeLock;

	private LImageBinderWrap<string> m_imgBanner;

	private LImageBinderWrap<string> m_imgStar;

	protected CanvasGroupBinderWrapFloat m_alphaGroup;

	private const string STATE_CONTROLLER = "state_controller";

	private LStatusCtrl m_uiStateController;

	private int m_shopId;

	private bool m_isUnlock;

	private bool m_isHide;

	private int m_unlockCountdownTimerId = -1;

	private ulong m_needCountDownTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtStage = new LTextMeshProUGUIBinderWrap<string>("text_stage", bind);
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("text_limit", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_imgBanner = new LImageBinderWrap<string>("img_banner", bind);
		m_imgStar = new LImageBinderWrap<string>("img_star", bind);
		m_alphaGroup = new CanvasGroupBinderWrapFloat("alpha_group", bind);
		m_uiStateController = bind.GetComponent<LStatusCtrl>("state_controller");
	}

	public override void Created()
	{
		m_uiStateController.Bind(bind);
	}

	public override void OnClose()
	{
		StopUnLockCountdown();
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_isHide)
		{
			m_alphaGroup.Value = 1f;
		}
		m_isHide = false;
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isHide = true;
	}

	public int GetShopId()
	{
		return m_shopId;
	}

	public void OnRefreshData(int index, int shopId)
	{
		m_shopId = shopId;
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(m_shopId);
		m_txtStage.Value = data.shopName.value;
		int num = index + 2;
		if (num > 5)
		{
			num = 5;
		}
		m_imgBanner.Value = $"UI/Texture/PtShop/tex_pointexchange_bg_title_0{num}.png";
		int num2 = index + 2;
		if (num2 > 5)
		{
			num2 = 5;
		}
		m_imgStar.Value = $"UI/Atlas/PtShop/tex_pointexchange_dectitle_star_0{num2}.png";
		m_uiStateController.ChangeStatus(index);
		OnCheckLockStatus(data);
	}

	private void OnCheckLockStatus(TDShop tdShop)
	{
		m_isUnlock = true;
		string desc = string.Empty;
		ulong startTime2;
		if (!string.IsNullOrEmpty(tdShop.unlockCondition))
		{
			m_isUnlock = WorldAdapter.CheckConditionIsComplete(tdShop.unlockCondition, isGroup: true);
			ulong startTime;
			if (!m_isUnlock)
			{
				if (tdShop.unlockConditionDesc != null)
				{
					desc = tdShop.unlockConditionDesc.value;
				}
			}
			else if (AzurWorld.CommonTimeManager.TryGetStartTime(tdShop.timelimit, out startTime) && (double)startTime > TimeUtility.NowServer)
			{
				m_needCountDownTime = startTime;
				desc = TimeUtility.LeftCountdownShow(m_needCountDownTime);
				m_isUnlock = false;
			}
		}
		else if (AzurWorld.CommonTimeManager.TryGetStartTime(tdShop.timelimit, out startTime2) && (double)startTime2 > TimeUtility.NowServer)
		{
			m_isUnlock = false;
			if (tdShop.unlockConditionDesc != null)
			{
				desc = tdShop.unlockConditionDesc.value;
			}
			else
			{
				m_needCountDownTime = startTime2;
				desc = TimeUtility.LeftCountdownShow(m_needCountDownTime);
			}
		}
		StopUnLockCountdown();
		OnRefreshUnlockDesc(desc);
		OnRefreshUnlockStatus();
		if (m_isUnlock || m_needCountDownTime == 0)
		{
			return;
		}
		m_unlockCountdownTimerId = TimerMgr.instance.Repeat((float _) =>
		{
			if (TimeUtility.NowServer >= (double)m_needCountDownTime)
			{
				StopUnLockCountdown();
				m_isUnlock = true;
				OnRefreshUnlockStatus();
			}
			else
			{
				OnRefreshUnlockDesc(TimeUtility.LeftCountdownShow(m_needCountDownTime));
			}
		}, 1f);
	}

	public bool GetIsUnock()
	{
		return m_isUnlock;
	}

	private void OnRefreshUnlockDesc(string desc)
	{
		m_txtLimit.Value = desc;
	}

	private void OnRefreshUnlockStatus()
	{
		m_activeLock.Value = !m_isUnlock;
	}

	private void StopUnLockCountdown()
	{
		if (m_unlockCountdownTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_unlockCountdownTimerId);
			m_unlockCountdownTimerId = -1;
		}
	}
}
