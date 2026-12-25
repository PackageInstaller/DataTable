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

public class FormationActorEquipInfoUIController : UIControllerBase
{
	private const int SoulCount = 3;

	private readonly List<SoulItemInfo> m_soulItems = new List<SoulItemInfo>();

	private CommonItemIconUIController[] m_soulStoneCtrls;

	private EquipItemUIController m_equipOfHead;

	private EquipItemUIController m_equipOfBody;

	private EquipItemUIController m_equipOfBelt;

	private EquipItemUIController m_equipOfHand;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainRootUIController;

	[AutoBind("./CloseArrow", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeArrow;

	[AutoBind("./EquipRoot/WeaponGroup/Equip/Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_equipIcon;

	[AutoBind("./EquipRoot/WeaponGroup/Equip/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipLevelGroup;

	[AutoBind("./EquipRoot/WeaponGroup/Equip/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_equipLevelText;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_stoneItemDummy1;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_stoneItemDummy2;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_stoneItemDummy3;

	[AutoBind("./EquipRoot/WeaponGroup/StoneContainer/ChangeSkillBtn", AutoBindAttribute.InitState.NotInit, true)]
	protected ButtonEx m_changeSoulStoneBtn;

	[AutoBind("./EquipRoot/EquipGroup/Container/ItemDummy1/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem1;

	[AutoBind("./EquipRoot/EquipGroup/Container/ItemDummy2/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem2;

	[AutoBind("./EquipRoot/EquipGroup/Container/ItemDummy3/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem3;

	[AutoBind("./EquipRoot/EquipGroup/Container/ItemDummy4/EquipItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipItem4;

	[AutoBind("./EquipRoot/EquipGroup/Container/ChangeSkillBtn", AutoBindAttribute.InitState.NotInit, true)]
	protected ButtonEx m_changeAccessoriesBtn;

	public event Action EventOnChangeSoulStonePackBtnClick;

	public event Action EventOnChangeAccessoriesBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_equipOfHead = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem1);
		m_equipOfHead.m_onClickEquip = OnEquipClick;
		m_equipOfBody = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem2);
		m_equipOfBody.m_onClickEquip = OnEquipClick;
		m_equipOfBelt = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem3);
		m_equipOfBelt.m_onClickEquip = OnEquipClick;
		m_equipOfHand = GameObjectUtility.AddControllerToGameObject<EquipItemUIController>(m_equipItem4);
		m_equipOfHand.m_onClickEquip = OnEquipClick;
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		Transform[] array = new Transform[3] { m_stoneItemDummy1, m_stoneItemDummy2, m_stoneItemDummy3 };
		m_soulStoneCtrls = new CommonItemIconUIController[array.Length];
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i] = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, array[i]));
			m_soulStoneCtrls[i].Init();
			int idx = i;
			m_soulStoneCtrls[i].RegisterItemClickEvent((UIControllerBase p1) =>
			{
				OnSoulStoneClick(idx, p1);
			});
		}
		SetButtonClickListener("m_changeSoulStoneBtn", OnChangeSoulStoneBtnClick);
		SetButtonClickListener("m_changeAccessoriesBtn", OnChangeAccessoriesBtnClick);
		CloseActorEquipUI(p1: true);
	}

	public override void Clear()
	{
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].Clear();
			m_soulStoneCtrls[i] = null;
		}
		m_equipOfHead.Clear();
		m_equipOfHead = null;
		m_equipOfBody.Clear();
		m_equipOfBody = null;
		m_equipOfBelt.Clear();
		m_equipOfBelt = null;
		m_equipOfHand.Clear();
		m_equipOfHand = null;
	}

	public void UpdateAndShowActorEquipInfo(StaticActor p1, CharacterDetailDataType p2 = CharacterDetailDataType.Normal)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1._0024OjC(p1._0024NjC());
		if (configDataWeaponGradeInfo != null)
		{
			int num = p1._0024MjC();
			m_equipLevelText.text = num.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(p2: true);
			m_equipIcon.SetActiveSafely(p2: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(p2: false);
			m_equipIcon.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(p2: false);
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024iNd();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[j];
			if (keyValuePair.Key == WeaponSlotStatus.Inlayed)
			{
				m_soulStoneCtrls[j].SetActiveSafely(p2: true);
				m_soulStoneCtrls[j].SetItemInfo(keyValuePair.Value, p2: false, p2);
				m_soulStoneCtrls[j].SetLock(p1: false);
				m_soulStoneCtrls[j].SetInsertHero(p1._0024IJC());
			}
		}
		m_equipOfHead.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass));
		m_equipOfBody.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Helmet));
		m_equipOfBelt.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Hangings));
		m_equipOfHand.UpdateView(p1, p1._0024FMd(CharacterEquipType.CharacterEquipType_Utensil));
		UpdateCurrentSoulItems(p1);
		m_mainRootUIController.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	public void UpdateAndShowActorEquipInfo(BattleActorInfo p1, StaticActor p2 = null, CharacterDetailDataType p3 = CharacterDetailDataType.Normal)
	{
		if (p1 == null)
		{
			return;
		}
		int p4 = p1.BattleActor._0024NjC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1.BattleActor._0024OjC(p4);
		if (configDataWeaponGradeInfo != null)
		{
			int num = p1.BattleActor._0024MjC();
			m_equipLevelText.text = num.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(p2: true);
			m_equipIcon.SetActiveSafely(p2: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(p2: false);
			m_equipIcon.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(p2: false);
		}
		SoulItemInfo[] array = p1.BattleActor._0024njC();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			SoulItemInfo soulItemInfo = array[j];
			if (soulItemInfo != null)
			{
				m_soulStoneCtrls[j].SetActiveSafely(p2: true);
				m_soulStoneCtrls[j].SetItemInfo(soulItemInfo, p2: false, p3);
				m_soulStoneCtrls[j].SetLock(p1: false);
				m_soulStoneCtrls[j].SetInsertHero(p1.CharacterId);
			}
		}
		CharInstanceInfo charInstanceInfo = p1.BattleActor._0024mI();
		if (charInstanceInfo != null && charInstanceInfo.m_equips != null)
		{
			CharacterEquipInstanceInfo p5 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Cuirass);
			m_equipOfHead.UpdateView(p2, CharacterEquipInfo._0024VGb(p5));
			CharacterEquipInstanceInfo p6 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Helmet);
			m_equipOfBody.UpdateView(p2, CharacterEquipInfo._0024VGb(p6));
			CharacterEquipInstanceInfo p7 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Hangings);
			m_equipOfBelt.UpdateView(p2, CharacterEquipInfo._0024VGb(p7));
			CharacterEquipInstanceInfo p8 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo) => characterEquipInstanceInfo.m_equipType == CharacterEquipType.CharacterEquipType_Utensil);
			m_equipOfHand.UpdateView(p2, CharacterEquipInfo._0024VGb(p8));
		}
		UpdateCurrentSoulItems(p1);
		m_mainRootUIController.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	public void CloseActorEquipUI(bool p1 = false, bool p2 = false)
	{
		m_mainRootUIController.SetToUIStateExtra("Close", p1, p2);
	}

	private void UpdateCurrentSoulItems(StaticActor p1)
	{
		m_soulItems.Clear();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024iNd();
		for (int i = 0; i < 3; i++)
		{
			SoulItemInfo item = null;
			if (array.Length > i && array[i].Key == WeaponSlotStatus.Inlayed)
			{
				item = array[i].Value;
			}
			m_soulItems.Add(item);
		}
	}

	private void UpdateCurrentSoulItems(BattleActorInfo p1)
	{
		m_soulItems.Clear();
		if (p1 == null || p1.BattleActor == null)
		{
			return;
		}
		SoulItemInfo[] array = p1.BattleActor._0024njC();
		for (int i = 0; i < 3; i++)
		{
			SoulItemInfo item = null;
			if (array.Length > i)
			{
				item = array[i];
			}
			m_soulItems.Add(item);
		}
	}

	private void OnSoulStoneClick(int p1, UIControllerBase p2)
	{
		if (m_soulItems.Count > p1 && m_soulItems.get_Item(p1) != null && m_soulItems.get_Item(p1)._0024fid() is SoulItemInfo soulItemInfo)
		{
			soulItemInfo.InstanceId = 0L;
			SoulStoneDesTask.StartTask(soulItemInfo, p2.gameObject);
		}
	}

	private void OnEquipClick(GameObject p1, CharacterEquipInfo p2, StaticActor p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p2.ScrollId) != null)
		{
			EnchantmentTipUITask.StartUITask(p2, EnchantmentTipMode.InBattleTipMode, p1, null, null, p3);
		}
	}

	private void OnChangeSoulStoneBtnClick(UIControllerBase p1)
	{
		if (EventOnChangeSoulStonePackBtnClick != null)
		{
			EventOnChangeSoulStonePackBtnClick();
		}
	}

	private void OnChangeAccessoriesBtnClick(UIControllerBase p1)
	{
		if (EventOnChangeAccessoriesBtnClick != null)
		{
			EventOnChangeAccessoriesBtnClick();
		}
	}
}
