using System;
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

	public void Show(ConfigDataCardPoolInfo _1)
	{
		m_poolCardCfg = _1;
		if (m_txtTime != null)
		{
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			DateTime dateTime = playerContext.GamePlayer._0024zWD(_1.ID);
			DateTime dateTime2 = playerContext.GamePlayer._0024YWD(_1.ID);
			if (dateTime != DateTime.MinValue && dateTime2 != DateTime.MinValue && dateTime != DateTime.MaxValue && dateTime2 != DateTime.MaxValue)
			{
				m_txtTime.text = $"{UIUtility.DateTimeToStringNoYear(dateTime2)}-{UIUtility.DateTimeToStringNoYear(dateTime)}";
			}
			else
			{
				m_txtTime.text = "";
			}
		}
		m_collectionBoxGroup.SetActiveSafely(_1: false);
		m_descButton.SetActiveSafely(_1: false);
		if (m_poolCardCfg.PoolType == CardPoolType.CardPoolType_Activity)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024Yae(m_poolCardCfg.ID);
			if (iLBOperationalActivityBase != null && ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024pIe()) != null)
			{
				m_descButton.SetActiveSafely(_1: true);
			}
		}
	}

	public void OnPreview()
	{
		OnPreviewChr(0);
	}

	public override void EnableWatch(bool _1)
	{
		if (m_btnWatch != null)
		{
			m_btnWatch.SetActiveSafely(_1);
		}
	}

	private void OnTipBtnClick()
	{
		if (m_poolCardCfg != null && !string.IsNullOrEmpty(m_poolCardCfg.CardPoolDescExtraTip))
		{
			TipWindowUITask.ShowTipWindow(m_poolCardCfg.CardPoolDescExtraTip);
		}
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024Yae(m_poolCardCfg.ID);
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase?._0024pIe() ?? 0);
		if (configDataOperationalActivityDescription != null)
		{
			FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
		}
	}

	private void OnExplainCb()
	{
	}
}
