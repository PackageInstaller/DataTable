using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactInnerTipUIController : UIControllerBase
{
	private float x_offset = 0.5f;

	private int m_charId;

	private List<WeaponItemBtnUIController> m_itemBtnLst = new List<WeaponItemBtnUIController>();

	private GameObjectPool<WeaponManualPropUIController> m_propItemCtrl = new GameObjectPool<WeaponManualPropUIController>();

	private GameObjectPool<ArtifactInnerTipLockUIController> m_unLockItemCtrl = new GameObjectPool<ArtifactInnerTipLockUIController>();

	private CharacterMode m_mode;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotCenter", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotCenter;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotCenter/SlotCenter/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_centerIconImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotCenter/SlotCenter/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_centerIconGrayImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_smallIconImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall/BorderImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_smallIconText;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotBig/Slot1/LockImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bigLockImage;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotBig/Slot1/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bigImage2;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotSmall;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotSmall", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_slotSmallCtrl;

	[AutoBind("./Detail/ItemInfoGroup/IconGroup/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_slotBig;

	[AutoBind("./Detail/RsualtGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rsualtGroupNew;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_quenchGroup;

	[AutoBind("./Detail/RsualtGroupNew/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./Detail/RsualtGroupNew/Text_Locked", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text_Locked;

	[AutoBind("./Detail/RsualtGroupNew/LvGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lvGroup;

	[AutoBind("./Detail/RsualtGroupNew/LvGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/RsualtGroupNew/DoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_doneGroup;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton1;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton2;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton3;

	[AutoBind("./Detail/RsualtGroupNew/QuenchGroup/ItemButton4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton4;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText1;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText2;

	[AutoBind("./Detail/ItemInfoGroup/ScrollRect/ViewPort/Content/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText3;

	[AutoBind("./Detail/RsualtGroupNew/TitlePatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_titlePatternImage;

	[AutoBind("./Detail/RsualtGroupNew/DoneGroup/Button/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_goStarCryButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public StaticActor StaticActor { get; set; }

	public CharacterDivineWeaponEnhanceUnitInfo DivineWeaponEnhanceUnitInfo => StaticActor._0024Vmd(UnitInfoConf.ID);

	public bool IsLock => !StaticActor._0024Xmd(DivineWeaponEnhanceUnitInfo);

	public ConfigDataDivineWeaponEnhanceUnitInfo UnitInfoConf { get; protected set; }

	public event Action<ItemType, int, int> EventWeaponShowMat;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(StaticActor p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, GameObject p3, CharacterMode p4)
	{
		StaticActor = p1;
		m_charId = p1._0024IJC();
		UnitInfoConf = p2;
		m_mode = p4;
		ShowInternal(p2);
		UpdatePos(p3);
		ShowMySelf();
	}

	public void SetPropLevelUpAni(Action p1)
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_slotSmallCtrl.SetToUIStateExtra("Light", p2: false, p3: true, (bool flag) =>
		{
			LockUITask.HideLockUI();
			if (p1 != null)
			{
				p1();
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Button[] array = new Button[4] { m_itemButton1, m_itemButton2, m_itemButton3, m_itemButton4 };
		for (int i = 0; i < array.Length; i++)
		{
			WeaponItemBtnUIController weaponItemBtnUIController = GameObjectUtility.AddControllerToGameObject<WeaponItemBtnUIController>(array[i].gameObject);
			weaponItemBtnUIController.EventOnItemClick += OnMatClick;
			m_itemBtnLst.Add(weaponItemBtnUIController);
		}
		m_hp.SetActiveSafely(p2: false);
		m_propItemCtrl.Setup(m_hp, m_content);
		m_item1.SetActiveSafely(p2: false);
		m_unLockItemCtrl.Setup(m_item1, m_lvGroup);
	}

	private void ShowInternal(ConfigDataDivineWeaponEnhanceUnitInfo p1)
	{
		IStaticActorCompDivineWeapon staticActorCompDivineWeapon = StaticActor._0024vOd();
		staticActorCompDivineWeapon._0024wmd();
		int p2 = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = DivineWeaponEnhanceUnitInfo.GetLevelConf(p2);
		if (levelConf == null)
		{
			Debug.LogError("in ShowInternal, levelConf error!，UnitId is " + p1.ID + "   level is " + p2);
			return;
		}
		m_nameText.text = ConfigDataUtils._0024Shb(levelConf.NameStrKey);
		m_scrollRect.normalizedPosition = Vector2.one;
		m_slotSmall.SetActiveSafely(p2: false);
		m_slotCenter.SetActiveSafely(p2: false);
		m_slotBig.SetActiveSafely(p2: false);
		m_slotCenter.SetActiveSafely(p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit);
		if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			m_slotSmall.SetActiveSafely(p2: true);
			m_smallIconImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_smallIconText.text = DivineWeaponEnhanceUnitInfo.Level + "/" + DivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count;
			CommonUIStateController component = m_slotSmall.GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				component.SetToUIStateExtra((DivineWeaponEnhanceUnitInfo.Level > 0) ? "Normal" : "Gray");
			}
		}
		else if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
		{
			m_slotBig.SetActiveSafely(p2: true);
			m_bigImage2.sprite = AssetUtility.GetSprite(levelConf.Icon);
			CommonUIStateController component2 = m_slotBig.GetComponent<CommonUIStateController>();
			if ((bool)component2)
			{
				if (DivineWeaponEnhanceUnitInfo.Level > 0)
				{
					component2.SetToUIStateExtra("Normal");
				}
				else
				{
					component2.SetToUIStateExtra(IsLock ? "Lock" : "CanOpen");
				}
			}
		}
		else
		{
			m_slotCenter.SetActiveSafely(p2: true);
			m_centerIconImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			m_centerIconGrayImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
			CommonUIStateController component3 = m_slotCenter.GetComponent<CommonUIStateController>();
			if ((bool)component3)
			{
				component3.SetToUIStateExtra((StaticActor._0024ApC() == 0) ? "Gray" : "Normal");
			}
		}
		m_quenchGroup.SetActiveSafely(p2: false);
		m_buttonGroup.SetActiveSafely(p2: false);
		m_lvGroup.SetActiveSafely(p2: false);
		m_doneGroup.SetActiveSafely(p2: false);
		m_titlePatternImage.SetActiveSafely(p2: false);
		ShowProp(p1);
		if (IsLock)
		{
			m_text_Locked.SetActiveSafely(p2: false);
			ShowUnLock(p1);
		}
		else if (StaticActor._0024Ymd(staticActorCompDivineWeapon._0024Vmd(p1.ID)))
		{
			string p3 = ((p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit) ? "Done" : "Finish");
			m_rsualtGroupNew.SetToUIStateExtra(p3, p2: true);
		}
		else
		{
			ShowMat();
		}
	}

	private void ShowMat()
	{
		m_quenchGroup.SetActiveSafely(p2: true);
		m_buttonGroup.SetActiveSafely(p2: true);
		m_titlePatternImage.SetActiveSafely(p2: true);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = DivineWeaponEnhanceUnitInfo.GetLevelConf(DivineWeaponEnhanceUnitInfo.Level + 1);
		if (levelConf == null)
		{
			Debug.LogError("in ShowMat, mat is null !");
			return;
		}
		RepeatedField<ItemInfo> needItems = levelConf.NeedItems;
		for (int i = 0; i < m_itemBtnLst.Count; i++)
		{
			WeaponItemBtnUIController weaponItemBtnUIController = m_itemBtnLst.get_Item(i);
			if (i < needItems.Count)
			{
				weaponItemBtnUIController.ShowView(needItems.get_Item(i), m_charId);
			}
			else
			{
				weaponItemBtnUIController.ShowView(null);
			}
		}
		DivineWeaponEnhanceGroupType p = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
		int p2 = 0;
		ArtifactUtils.GetEnhanceGroupTypAndIndex(StaticActor, UnitInfoConf, ref p, ref p2);
		int p3 = 0;
		bool flag = GameStaticVar.gamePlayer._0024tND(m_charId, p, p2, out p3);
		CommonUIStateController component = m_confirmButton.GetComponent<CommonUIStateController>();
		if ((bool)component)
		{
			component.SetToUIStateExtra(flag ? "Normal" : "Grey");
		}
	}

	private void ShowMySelf()
	{
		if (m_mode == CharacterMode.ShowOther)
		{
			m_confirmButton.SetActiveSafely(p2: false);
			m_goStarCryButton.SetActiveSafely(p2: false);
		}
	}

	private void ShowUnLock(ConfigDataDivineWeaponEnhanceUnitInfo p1)
	{
		m_lvGroup.SetActiveSafely(p2: true);
		m_unLockItemCtrl.Deactive();
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in p1.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = StaticActor._0024Vmd(unlockCondition.UnitId);
			bool p2 = false;
			if (characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level >= unlockCondition.Level)
			{
				p2 = true;
			}
			bool p3 = false;
			m_unLockItemCtrl.Allocate(out p3).ShowItem(configDataDivineWeaponEnhanceUnitInfo, p2);
		}
	}

	private void OnMatClick(ItemInfo p1)
	{
		if (EventWeaponShowMat != null)
		{
			EventWeaponShowMat(p1.ItemType, p1.ItemId, p1.Count);
		}
	}

	private void ShowProp(ConfigDataDivineWeaponEnhanceUnitInfo p1)
	{
		m_propItemCtrl.Deactive();
		m_descText1.SetActiveSafely(p2: false);
		m_descText2.SetActiveSafely(p2: false);
		if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit)
		{
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = DivineWeaponEnhanceUnitInfo.GetLevelConf(DivineWeaponEnhanceUnitInfo.Level);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf2 = DivineWeaponEnhanceUnitInfo.GetLevelConf(DivineWeaponEnhanceUnitInfo.Level + 1);
			ShowPropList(levelConf, levelConf2);
		}
		else if (p1.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
		{
			int num = (IsLock ? 1 : StaticActor._0024ApC());
			num = ((num <= 0) ? 1 : num);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf3 = DivineWeaponEnhanceUnitInfo.GetLevelConf(num);
			m_descText1.SetActiveSafely(p2: true);
			m_descText1.text = ConfigDataUtils._0024Shb(levelConf3.DescStrKey);
		}
		else
		{
			int p2 = ((DivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : DivineWeaponEnhanceUnitInfo.Level);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf4 = DivineWeaponEnhanceUnitInfo.GetLevelConf(p2);
			m_descText1.SetActiveSafely(p2: true);
			m_descText1.text = ConfigDataUtils._0024Shb(levelConf4.DescStrKey);
		}
	}

	private void ShowPropList(ConfigDataDivineWeaponEnhanceUnitLevelInfo p1, ConfigDataDivineWeaponEnhanceUnitLevelInfo p2)
	{
		int num = p1?.Properties.Count ?? 0;
		num = p2?.Properties.Count ?? num;
		for (int i = 0; i < num; i++)
		{
			bool p3 = false;
			WeaponManualPropUIController weaponManualPropUIController = m_propItemCtrl.Allocate(out p3);
			PropertiesId p4 = PropertiesId.PropertiesId_Level;
			int p5 = 0;
			int num2 = 0;
			if (p1 != null && i < p1.Properties.Count)
			{
				p4 = p1.Properties.get_Item(i).Id;
				p5 = p1.Properties.get_Item(i).Value;
			}
			if (p2 != null && i < p2.Properties.Count)
			{
				p4 = p2.Properties.get_Item(i).Id;
				num2 = p2.Properties.get_Item(i).Value;
			}
			weaponManualPropUIController.ShowProp(p1: true, p4, num2, p5, num2 != 0);
		}
	}

	private void UpdatePos(GameObject p1)
	{
		Vector3 position = p1.transform.position;
		m_detail.transform.position = position;
		RectTransform rectTransform = m_detail.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		float height = p1.GetComponent<RectTransform>().rect.height;
		float x = 0f;
		float num = 0f;
		RectTransform obj = gameObject.transform.parent.transform as RectTransform;
		float num2 = obj.rect.width / 2f;
		float height2 = obj.rect.height;
		if (rectTransform.anchoredPosition.x < 0f && rectTransform.anchoredPosition.x - GetBgTramsform().rect.width * 0.5f < 0f - num2)
		{
			x = 0f - num2 - (rectTransform.anchoredPosition.x - GetBgTramsform().rect.width * 0.5f);
		}
		else if (rectTransform.anchoredPosition.x > 0f && rectTransform.anchoredPosition.x + GetBgTramsform().rect.width * 0.5f > num2)
		{
			x = num2 - (rectTransform.anchoredPosition.x + GetBgTramsform().rect.width * 0.5f);
		}
		float num3 = height2 / 2f;
		if (position.y > 0f)
		{
			num = (0f - height) / 2f - GetBgTramsform().rect.height * x_offset;
			if ((double)(0f - rectTransform.anchoredPosition.y - num) + (double)GetBgTramsform().rect.height * 0.5 > (double)num3)
			{
				num = GetBgTramsform().rect.height / 2f - (0f - rectTransform.anchoredPosition.y) - num3 + 20f;
			}
		}
		else
		{
			num = GetBgTramsform().rect.height * x_offset + height / 2f;
			if ((double)(rectTransform.anchoredPosition.y + num) + (double)GetBgTramsform().rect.height * 0.5 > (double)num3)
			{
				num = num3 - rectTransform.anchoredPosition.y - GetBgTramsform().rect.height / 2f - 20f;
			}
		}
		rectTransform.anchoredPosition += new Vector2(x, num);
	}

	public RectTransform GetBgTramsform()
	{
		return m_detail.transform as RectTransform;
	}
}
