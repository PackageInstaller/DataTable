using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalMissionUIController : UIControllerBase
{
	private int m_curMissionIndex = -1;

	private List<int> m_completeMission = new List<int>();

	private List<ILBGamePlayerProcessingMissionBase> m_goOnMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private GameObjectPool<CommonItemIconUIController> m_itemsPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ButtonGroup/RightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rightImage;

	[AutoBind("./ButtonGroup/LeftImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_leftImage;

	[AutoBind("./Detail/InfoGroup/DownGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_downGroup;

	[AutoBind("./Detail/InfoGroup/WishPacketGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_wishPacketGroup;

	[AutoBind("./Detail/InfoGroup/WishPacketGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_iconImage;

	[AutoBind("./Detail/InfoGroup/WishPacketGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_wishPackValueText;

	[AutoBind("./Detail/InfoGroup/UpGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_upTitleText;

	[AutoBind("./Detail/InfoGroup/UpGroup/DescText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noteText;

	[AutoBind("./Detail/InfoGroup/UpGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_upDescText;

	[AutoBind("./Detail/InfoGroup/UpGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_upIconImage;

	[AutoBind("./Detail/InfoGroup/UpGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_upGroup;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollView;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/ScrollView/Viewport/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroup;

	[AutoBind("./Detail/InfoGroup/DownGroup/GottenGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollView2;

	[AutoBind("./Detail/InfoGroup/DownGroup/GottenGroup/ScrollView/Viewport/DescGroup/DescText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_batchdescText;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionTitleText;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionContentText;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/ValueText/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionValueText;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/ScrollView/Viewport/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missonIconGroup;

	[AutoBind("./Detail/InfoGroup/DownGroup/CanGetGroup/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_getButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	public event Action EventOnRight;

	public event Action EventOnLeft;

	public event Action<int> EventOnGetReward;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<int> p1, List<ILBGamePlayerProcessingMissionBase> p2, int p3 = 0)
	{
		m_completeMission.Clear();
		m_completeMission.AddRange(p1);
		m_goOnMissions.Clear();
		m_goOnMissions.AddRange(p2);
		if (p3 != 0)
		{
			if (m_completeMission.Contains(p3))
			{
				m_curMissionIndex = m_completeMission.FindIndex((int num2) => num2 == p3);
			}
			else
			{
				int num = m_goOnMissions.FindIndex((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024Hje() == p3);
				if (num != -1)
				{
					m_curMissionIndex = m_completeMission.Count + num;
				}
			}
		}
		else if (m_curMissionIndex == -1)
		{
			if (m_goOnMissions.Count != 0)
			{
				m_curMissionIndex = m_completeMission.Count;
			}
			else
			{
				m_curMissionIndex = m_completeMission.Count - 1;
			}
		}
		ShowInternalView();
	}

	public void ShowInternalView()
	{
		ShowBoxInfo();
		ShowDetail();
	}

	public void ClearCache()
	{
		m_completeMission.Clear();
		m_goOnMissions.Clear();
		m_curMissionIndex = -1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rightImage.onClick.AddListener(OnRightCb);
		m_leftImage.onClick.AddListener(OnLeftCb);
		m_getButton.onClick.AddListener(OnWaitCb);
		m_itemsPool.Setup(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_iconGroup);
	}

	private void ShowBoxInfo()
	{
		if (!(GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestival) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase))
		{
			return;
		}
		int count = iLBSpringFestivalOperationalBase._0024IKe().Count;
		int num = iLBSpringFestivalOperationalBase._0024jKe();
		bool flag = iLBSpringFestivalOperationalBase._0024HKe();
		m_wishPacketGroup.SetActiveSafely(!flag);
		if (!flag)
		{
			CommonUIStateController component = m_wishPacketGroup.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra((count == num) ? "CanGet" : "Normal");
			}
		}
		m_wishPackValueText.text = count + "/" + num;
	}

	private void ShowDetail()
	{
		ConfigDataSpringFestivalMisson curMissionConf = GetCurMissionConf();
		if (curMissionConf == null)
		{
			Debug.LogError("in ShowNoteInfo, curConf is null !");
			return;
		}
		m_noteText.text = ConfigDataUtils._0024Shb(curMissionConf.MissionNoteStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(curMissionConf.DescStrKey);
		m_upDescText.text = ConfigDataUtils._0024Shb(curMissionConf.BatchDesStrKey);
		m_upTitleText.text = ConfigDataUtils._0024Shb(curMissionConf.TripodDesStrKey);
		bool flag = IsCurComplete();
		GameStaticVar.gamePlayer._0024oyD(curMissionConf.ID);
		int showCharId = curMissionConf.ShowCharId;
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(showCharId);
		if (configDataCharacterShowInfo != null)
		{
			m_upIconImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
			m_upGroup.SetToUIStateExtra(flag ? "WishIconNormal" : "WishIconMask");
		}
		m_downGroup.SetToUIStateExtra(flag ? "Gotten" : "CanGet");
		ILBGamePlayerProcessingMissionBase curMissionInfo = GetCurMissionInfo();
		if (!flag && curMissionInfo != null)
		{
			UpdateMissionItem(curMissionInfo);
		}
		m_leftImage.SetActiveSafely(m_curMissionIndex > 0);
		m_rightImage.SetActiveSafely(m_curMissionIndex < m_completeMission.Count + m_goOnMissions.Count - 1);
	}

	protected void UpdateMissionItem(ILBGamePlayerProcessingMissionBase p1)
	{
		float num = (float)p1._0024Gje()._0024zJb(0) * 1f;
		float num2 = ((p1 != null) ? ((float)p1._0024Ije() * 1f) : num);
		m_missionValueText.text = $"<size=32><color=#F19149FF>{num2}</color></size>/{num}";
		m_missionTitleText.text = ConfigDataUtils._0024Shb(p1._0024Gje().TitleStrKey);
		m_missionContentText.text = ConfigDataUtils._0024Shb(p1._0024Gje().DescStrKey);
		m_itemsPool.Deactive();
		int p2 = -1;
		if (GameStaticVar.gamePlayer != null)
		{
			p2 = GameStaticVar.gamePlayer._0024UYD(p1._0024Hje());
			if (GameStaticVar.gamePlayer._0024lkD())
			{
				_ = p1._0024Gje().NoviceSpeedReward;
			}
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2, out var p3);
		foreach (BagItem item in p3)
		{
			bool p4 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemsPool.Allocate(out p4);
			if (p4)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			commonItemIconUIController.SetItemInfo(item);
		}
		bool flag = p1._0024ije();
		CommonUIStateController component = m_getButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(flag ? "Normal" : "Gray");
		}
	}

	private int GetCurMissionId()
	{
		if (m_curMissionIndex < 0)
		{
			return 0;
		}
		if (m_curMissionIndex < m_completeMission.Count)
		{
			return m_completeMission.get_Item(m_curMissionIndex);
		}
		if (m_goOnMissions.Count > m_curMissionIndex - m_completeMission.Count)
		{
			return m_goOnMissions.get_Item(m_curMissionIndex - m_completeMission.Count)._0024Hje();
		}
		return 0;
	}

	private ConfigDataSpringFestivalMisson GetCurMissionConf()
	{
		int curMissionId = GetCurMissionId();
		return ConfigDataLoader.Instance.GetConfigDataSpringFestivalMisson(curMissionId);
	}

	private bool IsCurComplete()
	{
		return m_completeMission.Contains(GetCurMissionId());
	}

	public ILBGamePlayerProcessingMissionBase GetCurMissionInfo()
	{
		if (m_curMissionIndex < m_completeMission.Count)
		{
			return null;
		}
		return m_goOnMissions.get_Item(m_curMissionIndex - m_completeMission.Count);
	}

	private void OnRightCb()
	{
		if (m_curMissionIndex < m_completeMission.Count + m_goOnMissions.Count - 1)
		{
			m_curMissionIndex++;
			ShowInternalView();
		}
	}

	private void OnLeftCb()
	{
		if (m_curMissionIndex != 0)
		{
			m_curMissionIndex--;
			ShowInternalView();
		}
	}

	private void OnWaitCb()
	{
		if (EventOnGetReward != null)
		{
			ConfigDataSpringFestivalMisson curMissionConf = GetCurMissionConf();
			if (curMissionConf != null)
			{
				EventOnGetReward(curMissionConf.ID);
			}
		}
	}
}
