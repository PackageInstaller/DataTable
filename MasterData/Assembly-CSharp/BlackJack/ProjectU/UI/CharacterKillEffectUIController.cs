using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterKillEffectUIController : UIControllerBase
{
	public List<CharacterSkinUITask.SkillEffectData> m_totalSkillEffectIdList;

	public List<KillEffectItemUIController> m_skillEffectItemUIList = new List<KillEffectItemUIController>();

	public CharacterSkinUITask.SkillEffectData? m_selectedSkillEffectData;

	[AutoBind("./StateGroup/GetPath01/Button", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_previewBtn2;

	[AutoBind("./StateGroup/GetPath01/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unlockText;

	[AutoBind("./StateGroup/Wear01", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillEquipBtnUIState;

	[AutoBind("./StateGroup/Wear01/Image", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_previewBtn;

	[AutoBind("./StateGroup/Wear01/ButtonWear", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_skillEquipBtn;

	[AutoBind("./StateGroup/Wear01/ButtonUninstall", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_skillUninstallBtn;

	[AutoBind("./StateGroup/Wear01/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	public int m_charEquipedSlotIndex;

	public int m_selectedSlotIndex;

	public List<int> m_slotList = new List<int>();

	public CharacterShowInfo m_characterShowInfo;

	public List<int> m_totalKillEffectIdList = new List<int>();

	public List<KillEffectItemUIController> m_killEffectItemUIList = new List<KillEffectItemUIController>();

	public int m_selectedKillEffectId;

	public GameObjectPool<KillEffectItemUIController> m_itemPool = new GameObjectPool<KillEffectItemUIController>();

	public GameObjectPool<KillEffectBottomSlotUI> m_slotPool = new GameObjectPool<KillEffectBottomSlotUI>();

	[AutoBind("./Margin_Effect/SkinChoosePanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_effectScrollRect;

	[AutoBind("./Margin_Effect/SkinChoosePanel/Viewport/ItemList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemContent;

	[AutoBind("./Margin_Effect/SkinDescPanel/TitleTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectNameText;

	[AutoBind("./Margin_Effect/SkinDescPanel/DescText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDescText1;

	[AutoBind("./Margin_Effect/SkinDescPanel/DescText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDescText2;

	[AutoBind("./Margin_Effect/SkinDescPanel/DescText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDescText3;

	[AutoBind("./Margin_Effect/SkinDescPanel/DescText4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDescText4;

	[AutoBind("./Margin_Effect/SkinDescPanel/NameTextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext1;

	[AutoBind("./Margin_Effect/SkinDescPanel/NameTextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext2;

	[AutoBind("./Margin_Effect/SkinDescPanel/NameTextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext3;

	[AutoBind("./Margin_Effect/SkinDescPanel/NameTextGroup/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext4;

	[AutoBind("./Margin_Effect/SkinDescPanel/NameTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTextGroup;

	[AutoBind("./Margin_Effect/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeCharButton;

	[AutoBind("./StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateGroup;

	[AutoBind("./StateGroup/KillValueButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_equipBtnUIState;

	[AutoBind("./StateGroup/KillValueButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipBtn;

	[AutoBind("./StateGroup/KillValue/ChangeSkinGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_killValueText;

	[AutoBind("./StateGroup/KillValue", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_killValueObj;

	[AutoBind("./StateGroup/BuyButton02", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_getBtn;

	[AutoBind("./StateGroup/GetPath/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockConditionText;

	[AutoBind("./StateGroup/UnlockConditionGroup/UnlockButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_UnlockButtonText;

	[AutoBind("./StateGroup/ExclusiveGroup/UnlockCondition/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_zhuanshuText;

	[AutoBind("./Margin_Effect/SkinChoosePanel/Viewport/ItemList/HeroEffectItem_1", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_heroEffectItem_1;

	[AutoBind("./StateGroup/KillValueButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equipBtntext;

	[AutoBind("./StateGroup/EquipmentGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bottomKillEffectScrollView;

	[AutoBind("./StateGroup/EquipmentGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomKillEffectSlotContent;

	[AutoBind("./StateGroup/EquipmentGroup/ScrollView/Viewport/Content/HeroItem01", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_bottomKillEffectSlotPrefab;

	public event Action<int> EventOnKillEffectItemClick;

	public void ReloadAndRefreshEffectListUI4SkillEffect(CharacterShowInfo _1, bool _1, List<CharacterSkinUITask.SkillEffectData> _1)
	{
		m_characterShowInfo = _1;
		m_effectScrollRect.SetActiveSafely(_1: false);
		m_changeCharButton.SetActiveSafely(_1: false);
		ResetDescUI4SkillEffect();
		m_totalSkillEffectIdList = _1;
	}

	public void RefreshEffectListUI4SkillEffect()
	{
		int num = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024QeC() : 0);
		foreach (KillEffectItemUIController skillEffectItemUI in m_skillEffectItemUIList)
		{
			skillEffectItemUI.RefreshSkillEffectUI(skillEffectItemUI.m_killEffectId, num);
		}
	}

	public void SetSelectedChar4SkillEffect(CharacterShowInfo _1, bool _1)
	{
		m_characterShowInfo = _1;
		if (m_totalSkillEffectIdList == null || m_totalSkillEffectIdList.Count == 0)
		{
			m_selectedSkillEffectData = null;
		}
		else if (_1)
		{
			int num = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024SeC() : 0);
			SetSelectEffect4SkillEffect((num != 0) ? num : m_totalSkillEffectIdList.FirstOrDefault().ConfigId, _1: true);
		}
		else if (m_selectedSkillEffectData.HasValue && m_totalSkillEffectIdList.Any((CharacterSkinUITask.SkillEffectData skillEffectData) => skillEffectData.ConfigId == m_selectedSkillEffectData.Value.ConfigId))
		{
			SetSelectEffect4SkillEffect(m_selectedSkillEffectData.Value.ConfigId, _1: false);
		}
		else
		{
			int num2 = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024SeC() : 0);
			SetSelectEffect4SkillEffect((num2 != 0) ? num2 : m_totalSkillEffectIdList.First().ConfigId, _1: true);
		}
	}

	public void SetSelectEffect4SkillEffect(int _1, bool _1)
	{
		int num = -1;
		foreach (CharacterSkinUITask.SkillEffectData totalSkillEffectId in m_totalSkillEffectIdList)
		{
			num++;
			if (totalSkillEffectId.ConfigId == _1)
			{
				m_selectedSkillEffectData = totalSkillEffectId;
				break;
			}
		}
		if (num <= -1)
		{
			Debug.LogError($"cannot find effect {_1} in m_totalSkillEffectIdList");
			return;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(_1);
		m_effectNameText.text = configDataCharacterSkillEffectInfo.Name;
		ResetDescUI4SkillEffect();
		RefreshBottomUI4SkillEffect(_1: true);
	}

	public void RefreshBottomUI4SkillEffect(bool _1)
	{
		if (!m_selectedSkillEffectData.HasValue)
		{
			return;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(m_selectedSkillEffectData.Value.ConfigId);
		if (!m_selectedSkillEffectData.Value.HasOwned)
		{
			m_stateGroup.SetToUIStateExtra("GetPath01", true);
			m_unlockText.text = configDataCharacterSkillEffectInfo.UnLockDesText;
			return;
		}
		m_stateGroup.SetToUIStateExtra("Wear01", true);
		if (m_characterShowInfo != null)
		{
			if (m_characterShowInfo.m_info != null)
			{
				int num = m_characterShowInfo.m_info._0024SeC();
				m_skillEquipBtnUIState.SetToUIStateExtra((m_selectedSkillEffectData.Value.ConfigId == num) ? "Uninstall" : "Wear");
			}
			if (m_characterShowInfo.m_confInfo != null)
			{
				m_nameText.SetTextSafely(m_characterShowInfo.m_confInfo.Name);
			}
		}
	}

	public void RefreshUIOnStorePreview4SkillEffect(int _1, List<CharacterSkinUITask.SkillEffectData> _1)
	{
		m_totalSkillEffectIdList = _1;
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(_1);
		m_effectNameText.text = configDataCharacterSkillEffectInfo.Name;
		ResetDescUI4SkillEffect();
		m_stateGroup.SetToUIStateExtra("GetPath01", true);
		m_getBtn.SetActiveSafely(_1: false);
		m_unlockText.text = configDataCharacterSkillEffectInfo.UnLockDesText;
		m_effectScrollRect.SetActiveSafely(_1: false);
		m_changeCharButton.SetActiveSafely(_1: false);
	}

	private void ResetDescUI4SkillEffect()
	{
		ClearDescText4SkillEffect(m_effectDescText1);
		ClearDescText4SkillEffect(m_effectDescText2);
		ClearDescText4SkillEffect(m_effectDescText3);
		ClearDescText4SkillEffect(m_effectDescText4);
		m_nameTextGroup.SetActiveSafely(_1: false);
		ClearDescText4SkillEffect(m_nameGrouptext1);
		ClearDescText4SkillEffect(m_nameGrouptext2);
		ClearDescText4SkillEffect(m_nameGrouptext3);
		ClearDescText4SkillEffect(m_nameGrouptext4);
	}

	private void ClearDescText4SkillEffect(Text _1)
	{
		if (!(_1 == null))
		{
			_1.SetTextSafely(string.Empty);
			_1.SetActiveSafely(_1: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_heroEffectItem_1.gameObject, m_itemContent);
		m_slotPool.Setup(m_bottomKillEffectSlotPrefab, m_bottomKillEffectSlotContent);
	}

	public void ReloadAndRefreshEffectListUI(CharacterShowInfo _1, bool _1)
	{
		m_characterShowInfo = _1;
		m_effectScrollRect.SetActiveSafely(_1: true);
		ProcessKillEffectIdList();
		m_itemPool.Deactive();
		m_killEffectItemUIList.Clear();
		foreach (int totalKillEffectId in m_totalKillEffectIdList)
		{
			bool _2 = false;
			KillEffectItemUIController itemUI = m_itemPool.Allocate(out _2);
			if (_2)
			{
				itemUI.m_btn.OnClick.AddListener(() =>
				{
					if (EventOnKillEffectItemClick != null)
					{
						EventOnKillEffectItemClick(itemUI.m_killEffectId);
					}
				});
			}
			int num = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024QeC() : 0);
			itemUI.RefreshUI(totalKillEffectId, num);
			m_killEffectItemUIList.Add(itemUI);
		}
		if (_1)
		{
			m_effectScrollRect.ScrollToTop();
		}
	}

	public void RefreshEffectListUI()
	{
		int num = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024QeC() : 0);
		foreach (KillEffectItemUIController killEffectItemUI in m_killEffectItemUIList)
		{
			killEffectItemUI.RefreshUI(killEffectItemUI.m_killEffectId, num);
		}
	}

	public void SetSelectedChar(CharacterShowInfo _1, bool _1)
	{
		m_characterShowInfo = _1;
		if (_1)
		{
			int num = m_characterShowInfo.m_info._0024seC();
			if (num != 0)
			{
				SetSelectEffect(num, _1: true);
			}
			else
			{
				SetSelectEffect(m_totalKillEffectIdList.FirstOrDefault(), _1: true);
			}
		}
		else
		{
			SetSelectEffect(m_selectedKillEffectId, _1: false);
		}
	}

	public void SetSelectEffect(int _1, bool _1)
	{
		if (!m_totalKillEffectIdList.Contains(_1))
		{
			Debug.LogError($"不存在killeffect id:{_1}");
			return;
		}
		m_selectedKillEffectId = _1;
		if (_1)
		{
			UIUtility.SetNormalizeOfScrollIndex(m_effectScrollRect, m_totalKillEffectIdList.IndexOf(_1), m_totalKillEffectIdList.Count);
		}
		foreach (KillEffectItemUIController killEffectItemUI in m_killEffectItemUIList)
		{
			killEffectItemUI.SetSelectUI(_1 == killEffectItemUI.m_killEffectId);
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		m_effectNameText.text = configDataCharacterKillEffectInfo.Name;
		string[] array = configDataCharacterKillEffectInfo.VerticalLabel.Split('|');
		if (configDataCharacterKillEffectInfo.IsChampion == 0)
		{
			SetNormalDescVisable(_1: true);
			SetSingleText(m_effectDescText1, 0, array);
			SetSingleText(m_effectDescText2, 1, array);
			SetSingleText(m_effectDescText3, 2, array);
			SetSingleText(m_effectDescText4, 3, array);
		}
		else
		{
			SetNormalDescVisable(_1: false);
			SetSingleText(m_nameGrouptext1, 0, array);
			SetSingleText(m_nameGrouptext2, 1, array);
			SetSingleText(m_nameGrouptext3, 2, array);
			SetSingleText(m_nameGrouptext4, 3, array);
		}
		RefreshBottomUI(_1: true);
	}

	private void SetSingleText(Text _1, int _1, string[] _1)
	{
		if (_1 < _1.Length)
		{
			_1.SetTextSafely(_1[_1]);
			_1.SetActiveSafely(_1: true);
		}
		else
		{
			_1.SetTextSafely(string.Empty);
			_1.SetActiveSafely(_1: false);
		}
	}

	public void ClearCache()
	{
		m_itemPool.Destroy();
		m_killEffectItemUIList.Clear();
		m_totalKillEffectIdList.Clear();
	}

	public void RefreshBottomUI(bool _1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(m_selectedKillEffectId);
		bool flag = configDataCharacterKillEffectInfo.IsStoreOpen();
		m_characterShowInfo.m_info._0024seC();
		bool flag2 = GameStaticVar.gamePlayer._0024PPd(m_characterShowInfo.m_info._0024QeC(), m_selectedKillEffectId);
		bool flag3 = GameStaticVar.gamePlayer._0024qPd(m_selectedKillEffectId);
		int num = (flag3 ? GameStaticVar.gamePlayer._0024yHD(m_selectedKillEffectId).KillCount : 0);
		if (!flag3)
		{
			m_stateGroup.SetToUIStateExtra("Get Buy", true);
			m_getBtn.SetActiveSafely(flag && configDataCharacterKillEffectInfo.SellInGiftInfos.Count > 0);
			m_unlockConditionText.text = configDataCharacterKillEffectInfo.UnLockDesText;
			return;
		}
		if (!flag2)
		{
			m_stateGroup.SetToUIStateExtra("Exclusive", true);
			m_zhuanshuText.text = string.Format(StringTableId.StringTableId_EffectKillTip3.GetString(), GetKillEffectZhuanShuActorName());
			m_killValueText.text = num.ToString();
			m_killValueObj.SetActiveSafely(num > 0);
			return;
		}
		RefreshBottomSlotUI(_1);
		m_stateGroup.SetToUIStateExtra("Equipment", true);
		m_killValueText.text = num.ToString();
		m_killValueObj.SetActiveSafely(num > 0);
		if (m_slotList.Contains(m_characterShowInfo.m_info._0024QeC()))
		{
			m_equipBtnUIState.SetToUIStateExtra("Disboard", true);
		}
		else if (m_slotList.get_Item(m_selectedSlotIndex) == 0)
		{
			m_equipBtnUIState.SetToUIStateExtra("Wear", true);
			m_equipBtntext.text = StringTableId.StringTableId_EffectKillTip4.GetString();
		}
		else
		{
			m_equipBtnUIState.SetToUIStateExtra("Wear", true);
			m_equipBtntext.text = StringTableId.StringTableId_EffectKillTip5.GetString();
		}
	}

	public void RefreshUIOnStorePreview(int _1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		m_effectNameText.text = configDataCharacterKillEffectInfo.Name;
		m_stateGroup.SetToUIStateExtra("Get Buy", true);
		m_getBtn.SetActiveSafely(_1: false);
		m_unlockConditionText.text = configDataCharacterKillEffectInfo.UnLockDesText;
		m_effectScrollRect.SetActiveSafely(_1: false);
		m_changeCharButton.SetActiveSafely(_1: false);
		string[] array = configDataCharacterKillEffectInfo.VerticalLabel.Split('|');
		if (configDataCharacterKillEffectInfo.IsChampion == 0)
		{
			SetNormalDescVisable(_1: true);
			SetSingleText(m_effectDescText1, 0, array);
			SetSingleText(m_effectDescText2, 1, array);
			SetSingleText(m_effectDescText3, 2, array);
			SetSingleText(m_effectDescText4, 3, array);
		}
		else
		{
			SetNormalDescVisable(_1: false);
			SetSingleText(m_nameGrouptext1, 0, array);
			SetSingleText(m_nameGrouptext2, 1, array);
			SetSingleText(m_nameGrouptext3, 2, array);
			SetSingleText(m_nameGrouptext4, 3, array);
		}
	}

	private string GetKillEffectZhuanShuActorName()
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(m_selectedKillEffectId);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < configDataCharacterKillEffectInfo.OwnerCharIdList.Count; i++)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCharacterKillEffectInfo.OwnerCharIdList.get_Item(i));
			if (configDataCharacterInfo != null)
			{
				if (i != 0)
				{
					stringBuilder.Append("、");
				}
				stringBuilder.Append(configDataCharacterInfo.Name);
			}
		}
		return stringBuilder.ToString();
	}

	private void ProcessKillEffectIdList()
	{
		m_totalKillEffectIdList.Clear();
		foreach (KeyValuePair<int, ConfigDataCharacterKillEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterKillEffectInfo())
		{
			m_totalKillEffectIdList.Add(item.Key);
		}
		m_totalKillEffectIdList.Sort((int num, int num2) =>
		{
			ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(num);
			ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(num2);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCharacterKillEffectInfo.UnlockItemId);
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCharacterKillEffectInfo2.UnlockItemId);
			int num3 = Mathf.Clamp(((!GameStaticVar.gamePlayer._0024qPd(num)) ? 1 : 0) - ((!GameStaticVar.gamePlayer._0024qPd(num2)) ? 1 : 0), -1, 1);
			int num4 = Mathf.Clamp(((configDataCharacterKillEffectInfo.OwnerCharIdList.Count <= 0) ? 1 : 0) - ((configDataCharacterKillEffectInfo2.OwnerCharIdList.Count <= 0) ? 1 : 0), -1, 1);
			int num5 = Mathf.Clamp(configDataItemInfo2.Rarity - configDataItemInfo.Rarity, -1, 1);
			int num6 = Mathf.Clamp(num - num2, -1, 1);
			int num7 = Mathf.Clamp(((GameStaticVar.gamePlayer._0024rPd(num) == null || !GameStaticVar.gamePlayer._0024rPd(num).Contains(m_characterShowInfo.m_info._0024QeC())) ? 1 : 0) - ((GameStaticVar.gamePlayer._0024rPd(num2) == null || !GameStaticVar.gamePlayer._0024rPd(num2).Contains(m_characterShowInfo.m_info._0024QeC())) ? 1 : 0), -1, 1);
			num7 <<= 5;
			num3 <<= 4;
			num4 <<= 3;
			num5 <<= 2;
			return Mathf.Clamp(num3 + num4 + num5 + num6 + num7, -1, 1);
		});
	}

	private void RefreshBottomSlotUI(bool _1)
	{
		m_slotPool.Deactive();
		if (!GameStaticVar.gamePlayer._0024qPd(m_selectedKillEffectId))
		{
			return;
		}
		int slotCount = GameStaticVar.gamePlayer._0024yHD(m_selectedKillEffectId).SlotCount;
		HashSet<int> hashSet = GameStaticVar.gamePlayer._0024rPd(m_selectedKillEffectId);
		m_slotList.Clear();
		if (hashSet != null)
		{
			m_slotList.AddRange(hashSet);
		}
		m_slotList.Sort();
		for (int i = m_slotList.Count; i < slotCount; i++)
		{
			m_slotList.Add(0);
		}
		m_charEquipedSlotIndex = m_slotList.IndexOf(m_characterShowInfo.m_info._0024QeC());
		m_selectedSlotIndex = (_1 ? GetInitSelectedSlotIndex() : m_selectedSlotIndex);
		bool _2 = false;
		for (int j = 0; j < m_slotList.Count; j++)
		{
			KillEffectBottomSlotUI slotUI = m_slotPool.Allocate(out _2);
			int num = m_slotList.get_Item(j);
			slotUI.RefreshUI(num, j, j == m_selectedSlotIndex);
			if (_2)
			{
				slotUI.m_btn.OnClick.AddListener(() =>
				{
					SlotOnClick(slotUI);
				});
			}
		}
		m_bottomKillEffectScrollView.ScrollToTop();
	}

	private int GetInitSelectedSlotIndex()
	{
		if (m_slotList.Contains(m_characterShowInfo.m_info._0024QeC()))
		{
			return m_slotList.IndexOf(m_characterShowInfo.m_info._0024QeC());
		}
		for (int i = 0; i < m_slotList.Count; i++)
		{
			if (m_slotList.get_Item(i) == 0)
			{
				return i;
			}
		}
		return 0;
	}

	private void SlotOnClick(KillEffectBottomSlotUI _1)
	{
		m_selectedSlotIndex = _1.m_index;
		foreach (KillEffectBottomSlotUI item in m_slotPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.SetSelect(item.m_index == m_selectedSlotIndex);
			}
		}
		RefreshBottomUI(_1: false);
	}

	public void SetNormalDescVisable(bool _1)
	{
		m_effectDescText1.SetActiveSafely(_1);
		m_effectDescText2.SetActiveSafely(_1);
		m_effectDescText3.SetActiveSafely(_1);
		m_effectDescText4.SetActiveSafely(_1);
		m_nameTextGroup.SetActiveSafely(!_1);
		m_nameGrouptext1.SetActiveSafely(!_1);
		m_nameGrouptext2.SetActiveSafely(!_1);
		m_nameGrouptext3.SetActiveSafely(!_1);
		m_nameGrouptext4.SetActiveSafely(!_1);
	}
}
