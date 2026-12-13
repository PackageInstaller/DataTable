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
			m_soulStoneCtrls[i].RegisterItemClickEvent((UIControllerBase uIControllerBase) =>
			{
				OnSoulStoneClick(idx, uIControllerBase);
			});
		}
		SetButtonClickListener("m_changeSoulStoneBtn", OnChangeSoulStoneBtnClick);
		SetButtonClickListener("m_changeAccessoriesBtn", OnChangeAccessoriesBtnClick);
		CloseActorEquipUI(_1: true);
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

	public void UpdateAndShowActorEquipInfo(StaticActor _1, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024SiC(_1._0024RiC());
		if (configDataWeaponGradeInfo != null)
		{
			int num = _1._0024QiC();
			m_equipLevelText.text = num.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(_1: true);
			m_equipIcon.SetActiveSafely(_1: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(_1: false);
			m_equipIcon.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(_1: false);
		}
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024gMd();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = array[j];
			if (keyValuePair.Key == WeaponSlotStatus.Inlayed)
			{
				m_soulStoneCtrls[j].SetActiveSafely(_1: true);
				m_soulStoneCtrls[j].SetItemInfo(keyValuePair.Value, _1: false, _1);
				m_soulStoneCtrls[j].SetLock(_1: false);
				m_soulStoneCtrls[j].SetInsertHero(_1._0024MIC());
			}
		}
		m_equipOfHead.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Cuirass));
		m_equipOfBody.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Helmet));
		m_equipOfBelt.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Hangings));
		m_equipOfHand.UpdateView(_1, _1._0024DLd(CharacterEquipType.CharacterEquipType_Utensil));
		UpdateCurrentSoulItems(_1);
		m_mainRootUIController.SetToUIStateExtra("Show", false, false);
	}

	public void UpdateAndShowActorEquipInfo(BattleActorInfo _1, StaticActor _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1.BattleActor._0024RiC();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1.BattleActor._0024SiC(num);
		if (configDataWeaponGradeInfo != null)
		{
			int num2 = _1.BattleActor._0024QiC();
			m_equipLevelText.text = num2.ToString();
			m_equipIcon.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_equipLevelGroup.SetActiveSafely(_1: true);
			m_equipIcon.SetActiveSafely(_1: true);
		}
		else
		{
			m_equipLevelGroup.SetActiveSafely(_1: false);
			m_equipIcon.SetActiveSafely(_1: false);
		}
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneCtrls[i].SetActiveSafely(_1: false);
		}
		SoulItemInfo[] array = _1.BattleActor._0024riC();
		for (int j = 0; j < array.Length && j < 3; j++)
		{
			SoulItemInfo soulItemInfo = array[j];
			if (soulItemInfo != null)
			{
				m_soulStoneCtrls[j].SetActiveSafely(_1: true);
				m_soulStoneCtrls[j].SetItemInfo(soulItemInfo, _1: false, _1);
				m_soulStoneCtrls[j].SetLock(_1: false);
				m_soulStoneCtrls[j].SetInsertHero(_1.CharacterId);
			}
		}
		CharInstanceInfo charInstanceInfo = _1.BattleActor._0024mI();
		if (charInstanceInfo != null && charInstanceInfo.m_equips != null)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Cuirass);
			m_equipOfHead.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo));
			CharacterEquipInstanceInfo characterEquipInstanceInfo2 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Helmet);
			m_equipOfBody.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo2));
			CharacterEquipInstanceInfo characterEquipInstanceInfo3 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Hangings);
			m_equipOfBelt.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo3));
			CharacterEquipInstanceInfo characterEquipInstanceInfo4 = charInstanceInfo.m_equips.Find((CharacterEquipInstanceInfo characterEquipInstanceInfo5) => characterEquipInstanceInfo5.m_equipType == CharacterEquipType.CharacterEquipType_Utensil);
			m_equipOfHand.UpdateView(_1, CharacterEquipInfo._0024Pgb(characterEquipInstanceInfo4));
		}
		UpdateCurrentSoulItems(_1);
		m_mainRootUIController.SetToUIStateExtra("Show", false, false);
	}

	public void CloseActorEquipUI(bool _1 = false, bool _1 = false)
	{
		m_mainRootUIController.SetToUIStateExtra("Close", _1, _1);
	}

	private void UpdateCurrentSoulItems(StaticActor _1)
	{
		m_soulItems.Clear();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024gMd();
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

	private void UpdateCurrentSoulItems(BattleActorInfo _1)
	{
		m_soulItems.Clear();
		if (_1 == null || _1.BattleActor == null)
		{
			return;
		}
		SoulItemInfo[] array = _1.BattleActor._0024riC();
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

	private void OnSoulStoneClick(int _1, UIControllerBase _1)
	{
		if (m_soulItems.Count > _1 && m_soulItems.get_Item(_1) != null && m_soulItems.get_Item(_1)._0024dhd() is SoulItemInfo soulItemInfo)
		{
			soulItemInfo.InstanceId = 0L;
			SoulStoneDesTask.StartTask(soulItemInfo, _1.gameObject);
		}
	}

	private void OnEquipClick(GameObject _1, CharacterEquipInfo _1, StaticActor _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.ScrollId) != null)
		{
			EnchantmentTipUITask.StartUITask(_1, EnchantmentTipMode.InBattleTipMode, _1, null, null, _1);
		}
	}

	private void OnChangeSoulStoneBtnClick(UIControllerBase _1)
	{
		if (EventOnChangeSoulStonePackBtnClick != null)
		{
			EventOnChangeSoulStonePackBtnClick();
		}
	}

	private void OnChangeAccessoriesBtnClick(UIControllerBase _1)
	{
		if (EventOnChangeAccessoriesBtnClick != null)
		{
			EventOnChangeAccessoriesBtnClick();
		}
	}
}
