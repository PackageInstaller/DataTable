using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NormalBannerUICtrl : BaseBannerUICtrl
{
	private ConfigDataCardPoolInfo m_poolCardCfg;

	private BannerExplainPanelCtrl m_explainPanelCtrl;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_btnWatch;

	[AutoBind("./TimeImage/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTime;

	[AutoBind("./MiddleImage/TipsImage", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_tipBtn;

	[AutoBind("./CollectionBoxGroup", AutoBindAttribute.InitState.NotInit, true)]
	private Button m_collectionBoxGroup;

	[AutoBind("./ExplainPanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_explainPanel;

	[AutoBind("./MiddleImage/ExplainButton", AutoBindAttribute.InitState.NotInit, true)]
	private ButtonEx m_descButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_btnWatch != null)
		{
			m_btnWatch.OnClick.AddListener(OnPreview);
		}
		m_tipBtn.AddClickListener(OnTipBtnClick);
		if (m_descButton != null)
		{
			SetButtonClickListener("m_descButton", OnDescButtonClick);
		}
		if (m_collectionBoxGroup != null)
		{
			m_collectionBoxGroup.onClick.AddListener(OnExplainCb);
		}
		if (m_explainPanel != null)
		{
			m_explainPanelCtrl = GameObjectUtility.AddControllerToGameObject<BannerExplainPanelCtrl>(m_explainPanel.gameObject);
		}
	}

	public void Show(ConfigDataCardPoolInfo p1)
	{
		m_poolCardCfg = p1;
		if (m_txtTime != null)
		{
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			DateTime dateTime = playerContext.GamePlayer._0024byD(p1.ID);
			DateTime dateTime2 = playerContext.GamePlayer._0024AyD(p1.ID);
			if (dateTime != DateTime.MinValue && dateTime2 != DateTime.MinValue && dateTime != DateTime.MaxValue && dateTime2 != DateTime.MaxValue)
			{
				m_txtTime.text = $"{UIUtility.DateTimeToStringNoYear(dateTime2)}-{UIUtility.DateTimeToStringNoYear(dateTime)}";
			}
			else
			{
				m_txtTime.text = "";
			}
		}
		m_collectionBoxGroup.SetActiveSafely(p2: false);
		m_descButton.SetActiveSafely(p2: false);
		if (m_poolCardCfg.PoolType == CardPoolType.CardPoolType_Activity)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024ABe(m_poolCardCfg.ID);
			if (iLBOperationalActivityBase != null && ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024eke()) != null)
			{
				m_descButton.SetActiveSafely(p2: true);
			}
		}
		else if (m_descButton != null && GetSpecialConditionPoolDescription() != null)
		{
			m_descButton.SetActiveSafely(p2: true);
		}
	}

	public void OnPreview()
	{
		OnPreviewChr(0);
	}

	public override void EnableWatch(bool p1)
	{
		if (m_btnWatch != null)
		{
			m_btnWatch.SetActiveSafely(p1);
		}
	}

	private void OnTipBtnClick()
	{
		if (m_poolCardCfg != null && !string.IsNullOrEmpty(m_poolCardCfg.CardPoolDescExtraTip))
		{
			TipWindowUITask.ShowTipWindow(m_poolCardCfg.CardPoolDescExtraTip);
		}
	}

	private ConfigDataOperationalActivityDescription GetSpecialConditionPoolDescription()
	{
		if (m_poolCardCfg.PoolType != CardPoolType.CardPoolType_Condition || m_poolCardCfg.PoolUpType != CardPoolUpType.CardPoolUpType_GuaranteeSP)
		{
			return null;
		}
		int num = m_poolCardCfg.UnLockCondition.FirstOrDefault((ConditionInfo p1) => p1.CondType == ConditionType.ConditionType_OperationalActivity)?.P1 ?? 0;
		if (num <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(num);
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription;
		if (m_poolCardCfg.PoolType == CardPoolType.CardPoolType_Condition)
		{
			configDataOperationalActivityDescription = GetSpecialConditionPoolDescription();
		}
		else
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024ABe(m_poolCardCfg.ID);
			configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase?._0024eke() ?? 0);
		}
		if (configDataOperationalActivityDescription != null)
		{
			FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
		}
	}

	private void OnExplainCb()
	{
	}
}
