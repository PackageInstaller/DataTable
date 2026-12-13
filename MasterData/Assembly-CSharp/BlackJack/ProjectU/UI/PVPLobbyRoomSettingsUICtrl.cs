using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomSettingsUICtrl : UIControllerBase
{
	private ConfigDataPVPLobbySetupInfo m_pvpConf;

	public PVPLobbyRoomInitInfo m_roomInitInfo;

	private PVPLobbyettingsType m_panleType;

	private List<int> m_mapIdList;

	private const string ItemPoolName = "Map";

	private GameObjectPool<PVPLobbyRoomSettingsMapItemCtrl> m_mapPool = new GameObjectPool<PVPLobbyRoomSettingsMapItemCtrl>();

	private bool m_mapInit;

	public List<PVPLobbyRoomSettingsMapItemCtrl> m_mapItemList = new List<PVPLobbyRoomSettingsMapItemCtrl>();

	private List<Button> m_roundTimeBtnList;

	private List<Button> m_backUpTimeBtnList;

	private List<Button> m_roundNumBtnList;

	private List<Button> m_charNumBtnList;

	[AutoBind("./Detail/MapGroup/MapScrollView/Viewport/Content/MapItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapItemObj;

	[AutoBind("./Detail/MapGroup/MapScrollView/Viewport/Content/", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapContent;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ToggleState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panleStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./Detail/DownGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmBtn;

	[AutoBind("./Detail/BGImages/ToggleGroup/BattleToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mapPanleBtn;

	[AutoBind("./Detail/BGImages/ToggleGroup/BattleToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mapPanleBtnState;

	[AutoBind("./Detail/BGImages/ToggleGroup/SetUpToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_normalPanleBtn;

	[AutoBind("./Detail/BGImages/ToggleGroup/SetUpToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_normalPanleBtnState;

	[AutoBind("./Detail/DownGroup/NameGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_roomNameInput;

	[AutoBind("./Detail/DownGroup/PwdGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_roomPwdInput;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel/Detail/RankGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_rankSlider;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel/Detail/RankGroup/Slider/Handle Slide Area/Handle/DuanWei/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankSliderText;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/MoShiGroup/ZhuLuToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhuLuBtn;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/MoShiGroup/QunXiongToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qunXiongBtn;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/BANGroup/QiYongToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bpOpenBtn;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/BANGroup/GuanToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bpCloseBtn;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/ShangZhenGroup/5Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_CharNumBtn_5;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/ShangZhenGroup/6Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_CharNumBtn_6;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/ShangZhenGroup/7Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_CharNumBtn_7;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/BeiYongTimeGroup/0Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backUpTimeBtn_0;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/BeiYongTimeGroup/180Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backUpTimeBtn_180;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/BeiYongTimeGroup/300Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backUpTimeBtn_300;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/HuiHeGroup/6Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_roundNumBtn_6;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/HuiHeGroup/10Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_roundNumBtn_10;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/HuiHeGroup/15Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_roundNumBtn_15;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/HuiHeTimeGroup/10MiaoToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_roundTimeBtn_10;

	[AutoBind("./Detail/GuiZeGroup/BasicPanel1/BasicPanelScrollView/Viewport/Content/Detail/HuiHeTimeGroup/30MiaoToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_roundTimeBtn_30;

	public string RoomName => m_roomNameInput.text;

	public string RoomPwd
	{
		get
		{
			return m_roomPwdInput.text;
		}
		set
		{
			m_roomPwdInput.text = value;
		}
	}

	public event Action EventOnQuitBtnClick;

	public event Action EventOnConfirmBtnClick;

	public event Action<PVPLobbyettingsType> EventOnPanleTypeBtnClick;

	public event Action<int> EventOnRankSliderChange;

	public event Action<int> EventOnMapSelectBtnClick;

	public event Action<PVPLobbyBattleModeType> EventOnSetBattleMode;

	public event Action<bool> EventOnSetBanPick;

	public event Action<int> EventOnSetFormationCharNum;

	public event Action<GameInitParamType, int> EventOnSetOtherSetting;

	public event Action<int> EventOnSetDanAtLeast;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mapItemObj.SetActiveSafely(_1: false);
		m_mapPool.Setup(m_mapItemObj, m_mapContent);
		m_mapIdList = ConfigDataPVPLobbySetupInfo.Default.BattleSceneIds;
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClick);
		m_mapPanleBtn.onClick.AddListener(OnMapPanleTypeBtnClick);
		m_normalPanleBtn.onClick.AddListener(OnNormalPanleTypeBtnClick);
		m_rankSlider.onValueChanged.AddListener(OnRankSliderChange);
		m_zhuLuBtn.onClick.AddListener(() =>
		{
			OnSetBattleMode(PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic);
		});
		m_qunXiongBtn.onClick.AddListener(() =>
		{
			OnSetBattleMode(PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus);
		});
		m_bpOpenBtn.onClick.AddListener(() =>
		{
			OnSetBanPick(_1: true);
		});
		m_bpCloseBtn.onClick.AddListener(() =>
		{
			OnSetBanPick(_1: false);
		});
		m_roomNameInput.characterLimit = PVPLobbyUtils.m_roomNameLength;
		m_roomPwdInput.characterLimit = PVPLobbyUtils.m_roomPwdLength;
		m_roomNameInput.onValueChanged.AddListener(OnRoomNameValueChanged);
		m_pvpConf = ConfigDataPVPLobbySetupInfo.Default;
		m_roundTimeBtnList = new List<Button> { m_roundTimeBtn_10, m_roundTimeBtn_30 };
		m_backUpTimeBtnList = new List<Button> { m_backUpTimeBtn_0, m_backUpTimeBtn_180, m_backUpTimeBtn_300 };
		m_roundNumBtnList = new List<Button> { m_roundNumBtn_6, m_roundNumBtn_10, m_roundNumBtn_15 };
		m_charNumBtnList = new List<Button> { m_CharNumBtn_5, m_CharNumBtn_6, m_CharNumBtn_7 };
		if (m_pvpConf == null)
		{
			Debug.LogError("ConfigDataPVPLobbySetupInfo Is NULL");
			return;
		}
		for (int num = 0; num < m_pvpConf.RoundTotals.Count; num++)
		{
			if (m_roundNumBtnList.Count <= num)
			{
				break;
			}
			Button button = m_roundNumBtnList.get_Item(num);
			Text componentInChildren = button.GetComponentInChildren<Text>();
			int value = m_pvpConf.RoundTotals.get_Item(num);
			componentInChildren.SetTextSafely(string.Format(StringTableId.StringTableId_MoziEndTurn.GetString(), value));
			button.onClick.AddListener(() =>
			{
				OnSetOtherSetting(GameInitParamType.PVPLobby_RoundNumMax, value);
			});
		}
		for (int num2 = 0; num2 < m_pvpConf.FormationChars.Count; num2++)
		{
			if (m_charNumBtnList.Count <= num2)
			{
				break;
			}
			Button button2 = m_charNumBtnList.get_Item(num2);
			Text componentInChildren2 = button2.GetComponentInChildren<Text>();
			int value2 = m_pvpConf.FormationChars.get_Item(num2);
			componentInChildren2.SetTextSafely(string.Format(StringTableId.StringTableId_MoziEndSurvive.GetString(), value2));
			button2.onClick.AddListener(() =>
			{
				OnSetFormationCharNum(value2);
			});
		}
		for (int num3 = 0; num3 < m_pvpConf.RoundTimes.Count; num3++)
		{
			if (m_roundTimeBtnList.Count <= num3)
			{
				break;
			}
			Button button3 = m_roundTimeBtnList.get_Item(num3);
			Text componentInChildren3 = button3.GetComponentInChildren<Text>();
			int value3 = m_pvpConf.RoundTimes.get_Item(num3);
			componentInChildren3.SetTextSafely(string.Format(StringTableId.StringTableId_PVPLobbyRoundSecondSetting.GetString(), value3));
			button3.onClick.AddListener(() =>
			{
				OnSetOtherSetting(GameInitParamType.PVPLobby_RoundTime, value3);
			});
		}
		for (int num4 = 0; num4 < m_pvpConf.BackupTimes.Count; num4++)
		{
			if (m_backUpTimeBtnList.Count > num4)
			{
				Button button4 = m_backUpTimeBtnList.get_Item(num4);
				Text componentInChildren4 = button4.GetComponentInChildren<Text>();
				int value4 = m_pvpConf.BackupTimes.get_Item(num4);
				componentInChildren4.SetTextSafely(string.Format(StringTableId.StringTableId_PVPLobbyRoundSecondSetting.GetString(), value4));
				button4.onClick.AddListener(() =>
				{
					OnSetOtherSetting(GameInitParamType.PVPLobby_BackupTime, value4);
				});
				continue;
			}
			break;
		}
	}

	public UIProcess CreateShowUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(PVPLobbyRoomInitInfo _1, PVPLobbyettingsType _1)
	{
		m_roomInitInfo = _1;
		m_panleType = _1;
		if (m_panleType == PVPLobbyettingsType.Normal)
		{
			m_panleStateCtrl.SetToUIStateExtra("GuiZe");
			m_normalPanleBtnState.SetToUIStateExtra("Select");
			m_mapPanleBtnState.SetToUIStateExtra("Unselect");
			UpdataButtonState();
		}
		else
		{
			if (m_panleType != PVPLobbyettingsType.Map)
			{
				return;
			}
			m_panleStateCtrl.SetToUIStateExtra("DiTu");
			m_normalPanleBtnState.SetToUIStateExtra("Unselect");
			m_mapPanleBtnState.SetToUIStateExtra("Select");
			if (m_mapIdList != null && m_mapIdList.Count != 0)
			{
				if (!m_mapInit)
				{
					m_mapPool.Deactive();
					foreach (int mapId in m_mapIdList)
					{
						if (ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleSceneInfo(mapId) == null)
						{
							Debug.LogError("PVPLobbyRoomSettingsUICtrl MAP UpdateView Id:" + mapId);
							continue;
						}
						PVPLobbyRoomSettingsMapItemCtrl pVPLobbyRoomSettingsMapItemCtrl = m_mapPool.Allocate();
						pVPLobbyRoomSettingsMapItemCtrl.EventOnMapSelectBtnClick += OnMapSelectBtnClick;
						pVPLobbyRoomSettingsMapItemCtrl.UpdateItem(mapId, mapId == m_roomInitInfo.BattleSceneId);
						m_mapItemList.Add(pVPLobbyRoomSettingsMapItemCtrl);
					}
					m_mapInit = true;
				}
				{
					foreach (PVPLobbyRoomSettingsMapItemCtrl mapItem in m_mapItemList)
					{
						mapItem.SetSelectState(mapItem.m_battleSceneId == m_roomInitInfo.BattleSceneId);
					}
					return;
				}
			}
			Debug.LogError("PVPLobbyRoomSettingsUICtrl MapIdList Is Null");
		}
	}

	public void UpdataButtonState()
	{
		m_rankSlider.value = m_roomInitInfo.DanAtLeast;
		if (m_roomInitInfo.DanAtLeast == 0)
		{
			m_rankSliderText.SetTextSafely(StringTableId.StringTableId_PVPLobbyNoRank.GetString());
		}
		else
		{
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo((int)m_rankSlider.value);
			if (configDataPeakArenaDanInfo == null)
			{
				Debug.LogError("PeakArenaDanInfo Error id:" + m_rankSlider.value);
				return;
			}
			m_rankSliderText.SetTextSafely(configDataPeakArenaDanInfo.Name);
		}
		PVPLobbyBattleModeType pVPLobbyBattleModeType = m_roomInitInfo._0024ikb();
		SetBtnSel(m_zhuLuBtn, pVPLobbyBattleModeType == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal || pVPLobbyBattleModeType == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic);
		SetBtnSel(m_qunXiongBtn, pVPLobbyBattleModeType == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus);
		bool flag = pVPLobbyBattleModeType == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic || pVPLobbyBattleModeType == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus;
		SetBtnSel(m_bpOpenBtn, flag);
		SetBtnSel(m_bpCloseBtn, !flag);
		int num = m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_FormationCharNum);
		for (int i = 0; i < m_pvpConf.FormationChars.Count && m_charNumBtnList.Count > i; i++)
		{
			Button button = m_charNumBtnList.get_Item(i);
			SetBtnSel(button, num == m_pvpConf.FormationChars.get_Item(i));
		}
		int num2 = m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_RoundNumMax);
		for (int j = 0; j < m_pvpConf.RoundTotals.Count && m_roundNumBtnList.Count > j; j++)
		{
			Button button2 = m_roundNumBtnList.get_Item(j);
			SetBtnSel(button2, num2 == m_pvpConf.RoundTotals.get_Item(j));
		}
		int num3 = m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BackupTime);
		for (int k = 0; k < m_pvpConf.BackupTimes.Count && m_backUpTimeBtnList.Count > k; k++)
		{
			Button button3 = m_backUpTimeBtnList.get_Item(k);
			SetBtnSel(button3, num3 == m_pvpConf.BackupTimes.get_Item(k));
		}
		int num4 = m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_RoundTime);
		for (int l = 0; l < m_pvpConf.RoundTimes.Count && m_roundTimeBtnList.Count > l; l++)
		{
			Button button4 = m_roundTimeBtnList.get_Item(l);
			SetBtnSel(button4, num4 == m_pvpConf.RoundTimes.get_Item(l));
		}
	}

	private void SetBtnSel(Button _1, bool _1)
	{
		CommonUIStateController componentInChildren = _1.GetComponentInChildren<CommonUIStateController>();
		if ((bool)componentInChildren)
		{
			componentInChildren.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
		}
	}

	public void ClearInputFile(string _1, string _1)
	{
		if (_1 == null || _1.Length == 0)
		{
			m_roomNameInput.text = string.Format(StringTableId.StringTableId_PVPLobbyRoomNameSetting.GetString(), GameStaticVar.gamePlayer._0024gyD().Name);
		}
		else
		{
			m_roomNameInput.text = _1;
		}
		m_roomPwdInput.text = _1;
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnConfirmBtnClick()
	{
		if (EventOnConfirmBtnClick != null)
		{
			EventOnConfirmBtnClick();
		}
	}

	private void OnNormalPanleTypeBtnClick()
	{
		if (EventOnPanleTypeBtnClick != null)
		{
			EventOnPanleTypeBtnClick(PVPLobbyettingsType.Normal);
		}
	}

	private void OnMapPanleTypeBtnClick()
	{
		if (EventOnPanleTypeBtnClick != null)
		{
			EventOnPanleTypeBtnClick(PVPLobbyettingsType.Map);
		}
	}

	private void OnRankSliderChange(float _1)
	{
		if (EventOnRankSliderChange != null)
		{
			EventOnRankSliderChange((int)_1);
		}
	}

	private void OnMapSelectBtnClick(int _1)
	{
		if (EventOnMapSelectBtnClick != null)
		{
			EventOnMapSelectBtnClick(_1);
		}
	}

	private void OnSetBattleMode(PVPLobbyBattleModeType _1)
	{
		if (EventOnSetBattleMode != null)
		{
			EventOnSetBattleMode(_1);
		}
	}

	private void OnSetBanPick(bool _1)
	{
		if (EventOnSetBanPick != null)
		{
			EventOnSetBanPick(_1);
		}
	}

	private void OnSetFormationCharNum(int _1)
	{
		if (EventOnSetFormationCharNum != null)
		{
			EventOnSetFormationCharNum(_1);
		}
	}

	private void OnSetOtherSetting(GameInitParamType _1, int _1)
	{
		if (EventOnSetOtherSetting != null)
		{
			EventOnSetOtherSetting(_1, _1);
		}
	}

	private void OnSetDanAtLeast(int _1)
	{
		if (EventOnSetDanAtLeast != null)
		{
			EventOnSetDanAtLeast(_1);
		}
	}

	private void OnRoomNameValueChanged(string _1)
	{
		string text = CommonUtility.FilterEmoji(_1);
		text = CommonUtility.FilterUnvalidChar(text);
		if (text != _1)
		{
			m_roomNameInput.text = text;
			m_roomNameInput.MoveTextEnd(shift: false);
		}
	}
}
