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

	public void ReloadAndRefreshEffectListUI4SkillEffect(CharacterShowInfo p1, bool p2, List<CharacterSkinUITask.SkillEffectData> p3)
	{
		m_characterShowInfo = p1;
		m_effectScrollRect.SetActiveSafely(p2: false);
		m_changeCharButton.SetActiveSafely(p2: false);
		ResetDescUI4SkillEffect();
		m_totalSkillEffectIdList = p3;
	}

	public void RefreshEffectListUI4SkillEffect()
	{
		int p = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024IJC() : 0);
		foreach (KillEffectItemUIController skillEffectItemUI in m_skillEffectItemUIList)
		{
			skillEffectItemUI.RefreshSkillEffectUI(skillEffectItemUI.m_killEffectId, p);
		}
	}

	public void SetSelectedChar4SkillEffect(CharacterShowInfo p1, bool p2)
	{
		m_characterShowInfo = p1;
		if (m_totalSkillEffectIdList == null || m_totalSkillEffectIdList.Count == 0)
		{
			m_selectedSkillEffectData = null;
		}
		else if (p2)
		{
			int num = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024KJC() : 0);
			SetSelectEffect4SkillEffect((num != 0) ? num : m_totalSkillEffectIdList.FirstOrDefault().ConfigId, p2: true);
		}
		else if (m_selectedSkillEffectData.HasValue && m_totalSkillEffectIdList.Any((CharacterSkinUITask.SkillEffectData skillEffectData) => skillEffectData.ConfigId == m_selectedSkillEffectData.Value.ConfigId))
		{
			SetSelectEffect4SkillEffect(m_selectedSkillEffectData.Value.ConfigId, p2: false);
		}
		else
		{
			int num2 = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024KJC() : 0);
			SetSelectEffect4SkillEffect((num2 != 0) ? num2 : m_totalSkillEffectIdList.First().ConfigId, p2: true);
		}
	}

	public void SetSelectEffect4SkillEffect(int p1, bool p2)
	{
		int num = -1;
		foreach (CharacterSkinUITask.SkillEffectData totalSkillEffectId in m_totalSkillEffectIdList)
		{
			num++;
			if (totalSkillEffectId.ConfigId == p1)
			{
				m_selectedSkillEffectData = totalSkillEffectId;
				break;
			}
		}
		if (num <= -1)
		{
			Debug.LogError($"cannot find effect {p1} in m_totalSkillEffectIdList");
			return;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(p1);
		m_effectNameText.text = configDataCharacterSkillEffectInfo.Name;
		ResetDescUI4SkillEffect();
		RefreshBottomUI4SkillEffect(p1: true);
	}

	public void RefreshBottomUI4SkillEffect(bool p1)
	{
		if (!m_selectedSkillEffectData.HasValue)
		{
			return;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(m_selectedSkillEffectData.Value.ConfigId);
		if (!m_selectedSkillEffectData.Value.HasOwned)
		{
			m_stateGroup.SetToUIStateExtra("GetPath01", p2: true);
			m_unlockText.text = configDataCharacterSkillEffectInfo.UnLockDesText;
			return;
		}
		m_stateGroup.SetToUIStateExtra("Wear01", p2: true);
		if (m_characterShowInfo != null)
		{
			if (m_characterShowInfo.m_info != null)
			{
				int num = m_characterShowInfo.m_info._0024KJC();
				m_skillEquipBtnUIState.SetToUIStateExtra((m_selectedSkillEffectData.Value.ConfigId == num) ? "Uninstall" : "Wear");
			}
			if (m_characterShowInfo.m_confInfo != null)
			{
				m_nameText.SetTextSafely(m_characterShowInfo.m_confInfo.Name);
			}
		}
	}

	public void RefreshUIOnStorePreview4SkillEffect(int p1, List<CharacterSkinUITask.SkillEffectData> p2)
	{
		m_totalSkillEffectIdList = p2;
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(p1);
		m_effectNameText.text = configDataCharacterSkillEffectInfo.Name;
		ResetDescUI4SkillEffect();
		m_stateGroup.SetToUIStateExtra("GetPath01", p2: true);
		m_getBtn.SetActiveSafely(p2: false);
		m_unlockText.text = configDataCharacterSkillEffectInfo.UnLockDesText;
		m_effectScrollRect.SetActiveSafely(p2: false);
		m_changeCharButton.SetActiveSafely(p2: false);
	}

	private void ResetDescUI4SkillEffect()
	{
		ClearDescText4SkillEffect(m_effectDescText1);
		ClearDescText4SkillEffect(m_effectDescText2);
		ClearDescText4SkillEffect(m_effectDescText3);
		ClearDescText4SkillEffect(m_effectDescText4);
		m_nameTextGroup.SetActiveSafely(p2: false);
		ClearDescText4SkillEffect(m_nameGrouptext1);
		ClearDescText4SkillEffect(m_nameGrouptext2);
		ClearDescText4SkillEffect(m_nameGrouptext3);
		ClearDescText4SkillEffect(m_nameGrouptext4);
	}

	private void ClearDescText4SkillEffect(Text p1)
	{
		if (!(p1 == null))
		{
			p1.SetTextSafely(string.Empty);
			p1.SetActiveSafely(p2: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_heroEffectItem_1.gameObject, m_itemContent);
		m_slotPool.Setup(m_bottomKillEffectSlotPrefab, m_bottomKillEffectSlotContent);
	}

	public void ReloadAndRefreshEffectListUI(CharacterShowInfo p1, bool p2)
	{
		m_characterShowInfo = p1;
		m_effectScrollRect.SetActiveSafely(p2: true);
		ProcessKillEffectIdList();
		m_itemPool.Deactive();
		m_killEffectItemUIList.Clear();
		foreach (int totalKillEffectId in m_totalKillEffectIdList)
		{
			bool p3 = false;
			KillEffectItemUIController itemUI = m_itemPool.Allocate(out p3);
			if (p3)
			{
				itemUI.m_btn.OnClick.AddListener(() =>
				{
					if (EventOnKillEffectItemClick != null)
					{
						EventOnKillEffectItemClick(itemUI.m_killEffectId);
					}
				});
			}
			int p4 = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024IJC() : 0);
			itemUI.RefreshUI(totalKillEffectId, p4);
			m_killEffectItemUIList.Add(itemUI);
		}
		if (p2)
		{
			m_effectScrollRect.ScrollToTop();
		}
	}

	public void RefreshEffectListUI()
	{
		int p = ((m_characterShowInfo != null) ? m_characterShowInfo.m_info._0024IJC() : 0);
		foreach (KillEffectItemUIController killEffectItemUI in m_killEffectItemUIList)
		{
			killEffectItemUI.RefreshUI(killEffectItemUI.m_killEffectId, p);
		}
	}

	public void SetSelectedChar(CharacterShowInfo p1, bool p2)
	{
		m_characterShowInfo = p1;
		if (p2)
		{
			int num = m_characterShowInfo.m_info._0024kJC();
			if (num != 0)
			{
				SetSelectEffect(num, p2: true);
			}
			else
			{
				SetSelectEffect(m_totalKillEffectIdList.FirstOrDefault(), p2: true);
			}
		}
		else
		{
			SetSelectEffect(m_selectedKillEffectId, p2: false);
		}
	}

	public void SetSelectEffect(int p1, bool p2)
	{
		if (!m_totalKillEffectIdList.Contains(p1))
		{
			Debug.LogError($"不存在killeffect id:{p1}");
			return;
		}
		m_selectedKillEffectId = p1;
		if (p2)
		{
			UIUtility.SetNormalizeOfScrollIndex(m_effectScrollRect, m_totalKillEffectIdList.IndexOf(p1), m_totalKillEffectIdList.Count);
		}
		foreach (KillEffectItemUIController killEffectItemUI in m_killEffectItemUIList)
		{
			killEffectItemUI.SetSelectUI(p1 == killEffectItemUI.m_killEffectId);
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1);
		m_effectNameText.text = configDataCharacterKillEffectInfo.Name;
		string[] p3 = configDataCharacterKillEffectInfo.VerticalLabel.Split('|');
		if (configDataCharacterKillEffectInfo.IsChampion == 0)
		{
			SetNormalDescVisable(p1: true);
			SetSingleText(m_effectDescText1, 0, p3);
			SetSingleText(m_effectDescText2, 1, p3);
			SetSingleText(m_effectDescText3, 2, p3);
			SetSingleText(m_effectDescText4, 3, p3);
		}
		else
		{
			SetNormalDescVisable(p1: false);
			SetSingleText(m_nameGrouptext1, 0, p3);
			SetSingleText(m_nameGrouptext2, 1, p3);
			SetSingleText(m_nameGrouptext3, 2, p3);
			SetSingleText(m_nameGrouptext4, 3, p3);
		}
		RefreshBottomUI(p1: true);
	}

	private void SetSingleText(Text p1, int p2, string[] p3)
	{
		if (p2 < p3.Length)
		{
			p1.SetTextSafely(p3[p2]);
			p1.SetActiveSafely(p2: true);
		}
		else
		{
			p1.SetTextSafely(string.Empty);
			p1.SetActiveSafely(p2: false);
		}
	}

	public void ClearCache()
	{
		m_itemPool.Destroy();
		m_killEffectItemUIList.Clear();
		m_totalKillEffectIdList.Clear();
	}

	public void RefreshBottomUI(bool p1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(m_selectedKillEffectId);
		bool flag = configDataCharacterKillEffectInfo.IsStoreOpen();
		m_characterShowInfo.m_info._0024kJC();
		bool flag2 = GameStaticVar.gamePlayer._0024Vvd(m_characterShowInfo.m_info._0024IJC(), m_selectedKillEffectId);
		bool flag3 = GameStaticVar.gamePlayer._0024wvd(m_selectedKillEffectId);
		int num = (flag3 ? GameStaticVar.gamePlayer._0024qoD(m_selectedKillEffectId).KillCount : 0);
		if (!flag3)
		{
			m_stateGroup.SetToUIStateExtra("Get Buy", p2: true);
			m_getBtn.SetActiveSafely(flag && configDataCharacterKillEffectInfo.SellInGiftInfos.Count > 0);
			m_unlockConditionText.text = configDataCharacterKillEffectInfo.UnLockDesText;
			return;
		}
		if (!flag2)
		{
			m_stateGroup.SetToUIStateExtra("Exclusive", p2: true);
			m_zhuanshuText.text = string.Format(StringTableId.StringTableId_EffectKillTip3.GetString(), GetKillEffectZhuanShuActorName());
			m_killValueText.text = num.ToString();
			m_killValueObj.SetActiveSafely(num > 0);
			return;
		}
		RefreshBottomSlotUI(p1);
		m_stateGroup.SetToUIStateExtra("Equipment", p2: true);
		m_killValueText.text = num.ToString();
		m_killValueObj.SetActiveSafely(num > 0);
		if (m_slotList.Contains(m_characterShowInfo.m_info._0024IJC()))
		{
			m_equipBtnUIState.SetToUIStateExtra("Disboard", p2: true);
		}
		else if (m_slotList.get_Item(m_selectedSlotIndex) == 0)
		{
			m_equipBtnUIState.SetToUIStateExtra("Wear", p2: true);
			m_equipBtntext.text = StringTableId.StringTableId_EffectKillTip4.GetString();
		}
		else
		{
			m_equipBtnUIState.SetToUIStateExtra("Wear", p2: true);
			m_equipBtntext.text = StringTableId.StringTableId_EffectKillTip5.GetString();
		}
	}

	public void RefreshUIOnStorePreview(int p1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1);
		m_effectNameText.text = configDataCharacterKillEffectInfo.Name;
		m_stateGroup.SetToUIStateExtra("Get Buy", p2: true);
		m_getBtn.SetActiveSafely(p2: false);
		m_unlockConditionText.text = configDataCharacterKillEffectInfo.UnLockDesText;
		m_effectScrollRect.SetActiveSafely(p2: false);
		m_changeCharButton.SetActiveSafely(p2: false);
		string[] p2 = configDataCharacterKillEffectInfo.VerticalLabel.Split('|');
		if (configDataCharacterKillEffectInfo.IsChampion == 0)
		{
			SetNormalDescVisable(p1: true);
			SetSingleText(m_effectDescText1, 0, p2);
			SetSingleText(m_effectDescText2, 1, p2);
			SetSingleText(m_effectDescText3, 2, p2);
			SetSingleText(m_effectDescText4, 3, p2);
		}
		else
		{
			SetNormalDescVisable(p1: false);
			SetSingleText(m_nameGrouptext1, 0, p2);
			SetSingleText(m_nameGrouptext2, 1, p2);
			SetSingleText(m_nameGrouptext3, 2, p2);
			SetSingleText(m_nameGrouptext4, 3, p2);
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
		m_totalKillEffectIdList.Sort((int p1, int p2) =>
		{
			ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1);
			ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p2);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCharacterKillEffectInfo.UnlockItemId);
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCharacterKillEffectInfo2.UnlockItemId);
			int num = Mathf.Clamp(((!GameStaticVar.gamePlayer._0024wvd(p1)) ? 1 : 0) - ((!GameStaticVar.gamePlayer._0024wvd(p2)) ? 1 : 0), -1, 1);
			int num2 = Mathf.Clamp(((configDataCharacterKillEffectInfo.OwnerCharIdList.Count <= 0) ? 1 : 0) - ((configDataCharacterKillEffectInfo2.OwnerCharIdList.Count <= 0) ? 1 : 0), -1, 1);
			int num3 = Mathf.Clamp(configDataItemInfo2.Rarity - configDataItemInfo.Rarity, -1, 1);
			int num4 = Mathf.Clamp(p1 - p2, -1, 1);
			int num5 = Mathf.Clamp(((GameStaticVar.gamePlayer._0024xvd(p1) == null || !GameStaticVar.gamePlayer._0024xvd(p1).Contains(m_characterShowInfo.m_info._0024IJC())) ? 1 : 0) - ((GameStaticVar.gamePlayer._0024xvd(p2) == null || !GameStaticVar.gamePlayer._0024xvd(p2).Contains(m_characterShowInfo.m_info._0024IJC())) ? 1 : 0), -1, 1);
			num5 <<= 5;
			num <<= 4;
			num2 <<= 3;
			num3 <<= 2;
			return Mathf.Clamp(num + num2 + num3 + num4 + num5, -1, 1);
		});
	}

	private void RefreshBottomSlotUI(bool p1)
	{
		m_slotPool.Deactive();
		if (!GameStaticVar.gamePlayer._0024wvd(m_selectedKillEffectId))
		{
			return;
		}
		int slotCount = GameStaticVar.gamePlayer._0024qoD(m_selectedKillEffectId).SlotCount;
		HashSet<int> hashSet = GameStaticVar.gamePlayer._0024xvd(m_selectedKillEffectId);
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
		m_charEquipedSlotIndex = m_slotList.IndexOf(m_characterShowInfo.m_info._0024IJC());
		m_selectedSlotIndex = (p1 ? GetInitSelectedSlotIndex() : m_selectedSlotIndex);
		bool p2 = false;
		for (int j = 0; j < m_slotList.Count; j++)
		{
			KillEffectBottomSlotUI slotUI = m_slotPool.Allocate(out p2);
			int p3 = m_slotList.get_Item(j);
			slotUI.RefreshUI(p3, j, j == m_selectedSlotIndex);
			if (p2)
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
		if (m_slotList.Contains(m_characterShowInfo.m_info._0024IJC()))
		{
			return m_slotList.IndexOf(m_characterShowInfo.m_info._0024IJC());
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

	private void SlotOnClick(KillEffectBottomSlotUI p1)
	{
		m_selectedSlotIndex = p1.m_index;
		foreach (KillEffectBottomSlotUI item in m_slotPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.SetSelect(item.m_index == m_selectedSlotIndex);
			}
		}
		RefreshBottomUI(p1: false);
	}

	public void SetNormalDescVisable(bool p1)
	{
		m_effectDescText1.SetActiveSafely(p1);
		m_effectDescText2.SetActiveSafely(p1);
		m_effectDescText3.SetActiveSafely(p1);
		m_effectDescText4.SetActiveSafely(p1);
		m_nameTextGroup.SetActiveSafely(!p1);
		m_nameGrouptext1.SetActiveSafely(!p1);
		m_nameGrouptext2.SetActiveSafely(!p1);
		m_nameGrouptext3.SetActiveSafely(!p1);
		m_nameGrouptext4.SetActiveSafely(!p1);
	}
}
