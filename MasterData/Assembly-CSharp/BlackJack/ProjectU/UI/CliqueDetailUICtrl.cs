using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CliqueDetailUICtrl : UIControllerBase
{
	private List<int> mSortedList = new List<int>();

	public const string s_strCliqueEventItemName = "CliqueEvtItem";

	private UIItemList<CliqueEventItemUICtrl> m_EvtItemCtrls = new UIItemList<CliqueEventItemUICtrl>();

	public CampSectManualUIController rootCtrl;

	public ConfigDataCliqueManual m_CliqueCfg;

	[AutoBind("./InfoScrollViewPanel/Viewport/Content/ShortLineItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueEventItemObj;

	[AutoBind("./InfoScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CliqueEventContent;

	public CommonUIStateController m_uiState;

	[AutoBind("./LeftPanel/SecrettButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSecret;

	[AutoBind("./LeftPanel/SecrettButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_secretrdMark;

	[AutoBind("./LeftPanel/ManImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgPortrait;

	[AutoBind("./LeftPanel/PoetryGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoetry1;

	[AutoBind("./LeftPanel/PoetryGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoetry2;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void Show(ConfigDataCliqueManual _1)
	{
		gameObject.SetActiveSafely(_1: true);
		ClearItem();
		mSortedList.Clear();
		mSortedList.AddRange(_1.EventIDs);
		mSortedList.Sort((int num2, int num3) =>
		{
			CliqueMissionInfo cliqueMissionInfo2 = PlayerContext.GamePlayer._0024avd(num2);
			CliqueMissionInfo cliqueMissionInfo3 = PlayerContext.GamePlayer._0024avd(num3);
			if (cliqueMissionInfo2 != null && cliqueMissionInfo3 != null)
			{
				if (cliqueMissionInfo2.State == cliqueMissionInfo3.State)
				{
					return num2 - num3;
				}
				if (cliqueMissionInfo2.State == CliqueMissionState.Completed)
				{
					return -1;
				}
				if (cliqueMissionInfo3.State == CliqueMissionState.Completed)
				{
					return 1;
				}
			}
			if (cliqueMissionInfo2 != null && cliqueMissionInfo2.State == CliqueMissionState.Completed)
			{
				return -1;
			}
			return (cliqueMissionInfo3 != null && cliqueMissionInfo3.State == CliqueMissionState.Completed) ? 1 : (num2 - num3);
		});
		for (int num = 0; num < mSortedList.Count; num++)
		{
			CliqueEventItemUICtrl cliqueEventItemUICtrl = m_EvtItemCtrls.CreateItem();
			cliqueEventItemUICtrl.MainCtrl = rootCtrl;
			CliqueMissionInfo cliqueMissionInfo = PlayerContext.GamePlayer._0024avd(mSortedList.get_Item(num));
			cliqueEventItemUICtrl.ShowEvent(mSortedList.get_Item(num), cliqueMissionInfo);
		}
		m_txtPoetry1.text = ConfigDataUtils._0024MGb(_1.Poetry1StrKey);
		m_txtPoetry2.text = ConfigDataUtils._0024MGb(_1.Poetry2StrKey);
		m_imgPortrait.sprite = AssetUtility.GetSprite(_1.Portrait);
		m_CliqueCfg = _1;
		UpdateSecretRd();
	}

	public void ClearItem()
	{
		m_EvtItemCtrls.ClearItem();
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_EvtItemCtrls.Create(gameObject, m_CliqueEventContent.transform, m_CliqueEventItemObj, 16);
		m_btnSecret.onClick.AddListener(OnShowSecret);
	}

	private void OnShowSecret()
	{
		rootCtrl.ShowCliqueSecret(m_CliqueCfg);
	}

	public void UpdateSecretRd()
	{
		bool flag = false;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (int secretID in m_CliqueCfg.SecretIDs)
		{
			ConfigDataCliqueSecret configDataCliqueSecret = ConfigDataLoader.Instance.GetConfigDataCliqueSecret(secretID);
			bool flag2 = false;
			for (int i = 0; i < configDataCliqueSecret.EventIDs.Count; i++)
			{
				CliqueMissionInfo cliqueMissionInfo = projectUPlayerContext.GamePlayer._0024avd(configDataCliqueSecret.EventIDs.get_Item(i));
				if (cliqueMissionInfo == null || cliqueMissionInfo.State != CliqueMissionState.GainReward)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2 && CliqueSecretItemUICtrl.IsNew(secretID))
			{
				flag = true;
				break;
			}
		}
		m_secretrdMark.SetActiveSafely(flag);
	}
}
