using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponSoulDesUIController : UIControllerBase
{
	private UIItemList<PropertyItemCtrl> m_PropItems = new UIItemList<PropertyItemCtrl>();

	public CharacterListUITask Belongtask;

	private WeaponInfo m_curWpInfo;

	private int m_slotIndex;

	private SoulBigIcon m_soulstoneItemCtrl;

	private SoulItemInfo m_curItemInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closebtn;

	[AutoBind("./Detail/ItemInfo/BGImages/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_locstate;

	[AutoBind("./Detail/ItemInfo/BGImages/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lockbtn;

	[AutoBind("./Detail/ItemInfo/BGImages/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refusestate;

	[AutoBind("./Detail/ItemInfo/BGImages/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refusebtn;

	[AutoBind("./Detail/ItemInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ItemInfo/ItemDummy/SoulItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Detail/ItemInfo/ItemDummy/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemLevel;

	[AutoBind("./Detail/ButtonGroup/SoulButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_forgeButton;

	[AutoBind("./Detail/ButtonGroup/SoulButton/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowImage;

	[AutoBind("./Detail/ButtonGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeButton;

	[AutoBind("./Detail/ButtonGroup/CondensedButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_condensedButton;

	[AutoBind("./Detail/ItemInfo/Porperty/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propDescObj;

	[AutoBind("./Detail/ItemInfo/Porperty/PropertyGroup/PropItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItem;

	[AutoBind("./Detail/Desc/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitRoot;

	[AutoBind("./Detail/ItemInfo/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityState;

	[AutoBind("./Detail/Desc/TitleGroup/TextSuit", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitActiveText;

	[AutoBind("./Detail/Desc/Content/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitItem1;

	[AutoBind("./Detail/Desc/Content/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitItem1State;

	[AutoBind("./Detail/Desc/Content/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitText1;

	[AutoBind("./Detail/Desc/Content/InfoItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitItem2;

	[AutoBind("./Detail/Desc/Content/InfoItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitItem2State;

	[AutoBind("./Detail/Desc/Content/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitText2;

	public void ShowSoulView(WeaponInfo _1, int _1, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		WeaponSlotStatus _2 = WeaponSlotStatus.Inlayed;
		SoulItemInfo soulItemInfoBySlotIndex = CharacterUtil.GetSoulItemInfoBySlotIndex(_1, _1, _1, ref _2);
		m_curWpInfo = _1;
		m_slotIndex = _1;
		UpdateSoulBasicInfo(soulItemInfoBySlotIndex, _1: false);
		UpdateLockState(soulItemInfoBySlotIndex);
		ShowSuitProp(_1, _1);
		UpdateForgeBtnState();
		m_panelState.SetToUIStateExtra("Show");
	}

	private void UpdateForgeBtnState()
	{
		if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lpD(GameFunctionType.GameFunctionType_SoulStarUp, out var _))
		{
			CommonUIStateController component = m_forgeButton.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra("Grey");
			}
		}
		else
		{
			CommonUIStateController component2 = m_forgeButton.GetComponent<CommonUIStateController>();
			if (component2 != null)
			{
				component2.SetToUIStateExtra("Normal");
			}
			m_arrowImage.SetActiveSafely(SoulIntensifyUITask.IsShowUpgrade(m_curItemInfo));
		}
		m_condensedButton.SetActiveSafely(CharacterUIUtility.IsSoulRefineOpen());
	}

	private void OnLockSwitch()
	{
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(m_curItemInfo.InstanceId, !m_curItemInfo.IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				if (itemLockNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState(m_curItemInfo);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("CharacterAddExpUIController_OnHeroAddExp is null or error !");
			}
		};
		itemLockNetTask.Start();
	}

	public void OnDiscardSwitch()
	{
		ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(m_curItemInfo.InstanceId, !m_curItemInfo.PreDiscard);
		itemDiscardNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemDiscardNetTask { IsNetworkError: false } itemDiscardNetTask2)
			{
				if (itemDiscardNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState(m_curItemInfo);
					}
					TipWindowUITask.ShowTipWindow(itemDiscardNetTask2.m_isDiscard ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip1) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip2));
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemDiscardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnDiscardSwith error!");
			}
		};
		itemDiscardNetTask.Start();
	}

	private void UpdateLockState(SoulItemInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogWarning("WeaponSoulDesUIController::UpdateLockState  slotInfos == null");
			return;
		}
		m_locstate.SetToUIStateExtra(_1.IsLocked ? "Lock" : "Unlock");
		bool flag = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ZCD(_1.InstanceId) > 0;
		bool flag2 = !_1.IsLocked && !flag;
		m_refusestate.gameObject.SetActiveSafely(flag2);
		if (flag2)
		{
			m_refusestate.SetToUIStateExtra(_1.PreDiscard ? "Lock" : "Unlock");
		}
	}

	private void UpdateSoulBasicInfo(SoulItemInfo _1, bool _1)
	{
		if (_1 == null)
		{
			Debug.LogError("UpdateSoulBasicInfo null");
			return;
		}
		m_soulstoneItemCtrl.ShowSoul(_1);
		m_curItemInfo = _1;
		_ = _1.Config;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		m_nameText.text = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
		m_itemLevel.text = _1.Level.ToString();
		switch (configDataItemInfo.Rarity)
		{
		case Rarity.Rarity_SSR:
			m_qualityState.SetToUIStateExtra("SSR");
			break;
		case Rarity.Rarity_SR:
			m_qualityState.SetToUIStateExtra("SR");
			break;
		case Rarity.Rarity_R:
			m_qualityState.SetToUIStateExtra("R");
			break;
		case Rarity.Rarity_N:
			m_qualityState.SetToUIStateExtra("N");
			break;
		}
		m_propDescObj.SetActiveSafely(_1: true);
		m_PropItems.ClearItem();
		RepeatedField<CommonPropertyInfo> baseProperties = _1.Config.BaseProperties;
		Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(_1.Config.BaseGrowGroupId);
		for (int i = 0; i < baseProperties.Count; i++)
		{
			PropertyItemCtrl propertyItemCtrl = m_PropItems.CreateItem();
			Fix64 fix = Fix64.One;
			if (dictionary.ContainsKey(_1.Level))
			{
				fix = (Fix64)dictionary.get_Item(_1.Level).GrowCoefficient / Formula.Fix64_100;
			}
			propertyItemCtrl.ShowProp(baseProperties.get_Item(i), fix, true, true);
		}
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(_1.Level);
		int redefineLockPropertyId = _1.RedefineLockPropertyId;
		if (configDataSoulLevelInfo == null)
		{
			return;
		}
		int j;
		for (j = 0; j < _1.AdvanceProperties.Count; j++)
		{
			PropertyItemCtrl propertyItemCtrl2 = m_PropItems.CreateItem();
			CommonPropertyInfo commonPropertyInfo = _1.AdvanceProperties.get_Item(j);
			int num = GameStaticVar.gamePlayer._0024ddD(_1, (int)commonPropertyInfo.Id);
			KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key).First((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > j);
			if (keyValuePair.Value != null)
			{
				propertyItemCtrl2.ShowProp(commonPropertyInfo, Fix64.One, j < configDataSoulLevelInfo.UnlockCount, _1: true, keyValuePair.Value.ID, redefineLockPropertyId, num);
			}
			else
			{
				propertyItemCtrl2.ShowProp(commonPropertyInfo, Fix64.One, j < configDataSoulLevelInfo.UnlockCount, _1: true, 0, redefineLockPropertyId, num);
			}
		}
	}

	public void ShowSuitProp(WeaponInfo _1, int _1, SoulItemInfo _1 = null)
	{
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ahD(_1.CharacterId)._0024Did();
		SoulItemInfo soulItemInfo = ((_1 != null) ? _1 : array[_1].Value);
		int _2 = 0;
		m_suitRoot.SetActiveSafely(_1: false);
		m_suitItem1.SetActiveSafely(_1: false);
		m_suitItem2.SetActiveSafely(_1: false);
		m_suitActiveText.text = "";
		m_suitText1.text = "";
		m_suitText2.text = "";
		List<SoulItemInfo> list = array.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList();
		if (_1 != null)
		{
			list.set_Item(_1, _1);
		}
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, soulItemInfo, ref _2);
		if (soulSuitProp <= 0)
		{
			return;
		}
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
		if (configDataSoulSuitInfo != null)
		{
			m_suitRoot.SetActiveSafely(_1: true);
			m_suitItem1.SetActiveSafely(_1: true);
			if (_2 <= 1)
			{
				m_suitActiveText.SetActiveSafely(_1: false);
			}
			else
			{
				m_suitActiveText.SetActiveSafely(_1: true);
				m_suitActiveText.text = "";
			}
			SoulUIUtil.ShowSuitText(m_suitItem1State, m_suitText1, ConfigDataUtils._0024kGb(configDataSoulSuitInfo.TweDesStrKey), _2 >= 2);
			SoulUIUtil.ShowSuitText(m_suitItem2State, m_suitText2, ConfigDataUtils._0024kGb(configDataSoulSuitInfo.ThreeDesStrKey), _2 >= 3);
		}
		else
		{
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DidNotFillIn);
			Text suitText = m_suitText1;
			string text2 = (m_suitText2.text = text + " " + soulSuitProp);
			suitText.text = text2;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_forgeButton.onClick.AddListener(OnForgeBtnCb);
		m_changeButton.onClick.AddListener(OnChangeBtnCb);
		m_soulstoneItemCtrl = GameObjectUtility.AddControllerToGameObject<SoulBigIcon>(m_itemDummy);
		m_PropItems.Create(m_propDescObj, m_propDescObj.transform, m_propItem, 10);
		m_lockbtn.onClick.AddListener(OnLockSwitch);
		m_refusebtn.onClick.AddListener(OnDiscardSwitch);
		m_closebtn.OnClick.AddListener(OnClose);
		m_condensedButton.onClick.AddListener(OnSoulPropRefineCb);
	}

	private void OnClose()
	{
		m_panelState.SetToUIStateExtra("Close");
	}

	private void OnForgeBtnCb()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulStarUp))
		{
			m_panelState.SetToUIStateExtra("Close", true);
			SoulIntensifyUITask.StartTask(m_curItemInfo, Belongtask.CurrentIntent);
		}
	}

	private void OnChangeBtnCb()
	{
		m_panelState.SetToUIStateExtra("Close", true);
		Belongtask.PauseCharacterUITask();
		SoulInsertUITask.StartTask(m_curWpInfo, m_slotIndex, Belongtask.CurrentIntent);
	}

	private void OnSoulPropRefineCb()
	{
		m_panelState.SetToUIStateExtra("Close", true);
		Belongtask.PauseCharacterUITask();
		SoulPropRefineUITask.StartTask(m_curItemInfo.InstanceId, Belongtask.CurrentIntent);
	}
}
