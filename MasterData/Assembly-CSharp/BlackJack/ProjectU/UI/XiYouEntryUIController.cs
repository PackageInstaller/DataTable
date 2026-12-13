using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouEntryUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftButton;

	[AutoBind("./Root/ButtonGroup/ButtonL", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonLObj;

	[AutoBind("./Root/ButtonGroup/ButtonL/ZhaoHuanButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cardButton;

	[AutoBind("./Root/ButtonGroup/ButtonL/ZhaoHuanButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cardText;

	[AutoBind("./Root/ButtonGroup/ButtonL/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shopButton;

	[AutoBind("./Root/ButtonGroup/ButtonL/BossBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossBattleButton;

	[AutoBind("./Root/ButtonGroup/ButtonR/OpeningButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_openingButton;

	[AutoBind("./Root/Main/MainBodyGroup/LingYangBianButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lingYangBianButton;

	[AutoBind("./Root/Main/MainBodyGroup/LingYangBianButton/TalentRedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lingYangBianButtonRedPoint;

	[AutoBind("./Root/TurnOn/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./Root/TurnOn/TextImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_textImage;

	[AutoBind("./Root/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	[AutoBind("./Root/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_activityText;

	[AutoBind("./Root/Main/MainBodyGroup/PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_playButton;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		ILBOperationalActivityBase activityInfo = XiYouUtils.GetActivityInfo();
		if (activityInfo == null)
		{
			return;
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = null;
		if (ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(activityInfo._0024dCe(), out var value))
		{
			int startID = value.StartID;
			int endID = value.EndID;
			int  = 0;
			for (int i = startID; i <= endID; i++)
			{
				ConfigDataUnrealSeaInfo configDataUnrealSeaInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
				if (configDataUnrealSeaInfo2 != null)
				{
					bool flag = GameStaticVar.gamePlayer._0024yTD(activityInfo._0024dCe(), configDataUnrealSeaInfo2.ID, out );
					bool flag2 = GameStaticVar.gamePlayer._0024xTD(configDataUnrealSeaInfo2.ID);
					if (flag && (!flag2 || i == endID))
					{
						configDataUnrealSeaInfo = configDataUnrealSeaInfo2;
					}
				}
			}
		}
		if (configDataUnrealSeaInfo != null)
		{
			m_text.text = configDataUnrealSeaInfo.Scenario;
		}
		RefreshTimeGroup();
		CommonUIStateController component = m_bossBattleButton.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(XianJianChallengeUtils.CheckXianJianChallenge(_1: false) ? "Common" : "Grey");
		}
		CommonUIStateController component2 = m_lingYangBianButton.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component2.SetToUIStateExtra(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XiYouRogue, _1: false) ? "Common" : "Grey");
		}
		UIUtility.RefreshRedComp(m_buttonLObj);
		UpdateCardInfo(activityInfo);
	}

	private void UpdateCardInfo(ILBOperationalActivityBase _1)
	{
		m_cardButton.SetActiveSafely(_1: false);
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024ECe();
		int num = ((OperateActivityUIUtil.IsActivityOpen(_1) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(num);
		GameStaticVar.gamePlayer._0024LRD(num, out var _2);
		if (configDataCardPoolInfo.NeedManualUnlock && GameStaticVar.gamePlayer._0024LRD(num, out _2))
		{
			m_cardButton.SetActiveSafely(_1: true);
			return;
		}
		if (GameStaticVar.gamePlayer._0024HRD(num) <= GameStaticVar.playerContext.GetCurrServerTime())
		{
			m_cardButton.SetActiveSafely(_1: false);
			return;
		}
		m_cardButton.SetActiveSafely(_1: true);
		if (_2 == 3625)
		{
			m_cardText.SetTextSafely(configDataCardPoolInfo.Name);
		}
		else
		{
			m_cardText.SetTextSafely(StringTableId.StringTableId_CardPoolUnlock.GetString());
		}
	}

	public void RefreshTimeGroup()
	{
		string text = string.Empty;
		ILBOperationalActivityBase activityInfo = XiYouUtils.GetActivityInfo();
		if (activityInfo != null)
		{
			text = XiYouUtils.GetFormatDateTime(activityInfo._0024FCe(), activityInfo._0024gCe());
		}
		m_activityText.text = text;
		m_activityText.gameObject.SetActiveSafely(!string.IsNullOrEmpty(text));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Xiyou);
		});
		m_playButton.onClick.AddListener(OnPlayVideoCb);
	}

	private void OnPlayVideoCb()
	{
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_XiYouShowPv);
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(num);
		CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
	}
}
