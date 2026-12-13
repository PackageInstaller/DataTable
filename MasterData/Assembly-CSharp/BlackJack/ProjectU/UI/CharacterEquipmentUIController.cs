using System;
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

public sealed class CharacterEquipmentUIController : UIControllerBase
{
	private CharacterMode m_characterMode;

	public CharacterShowInfo m_characterShowInfo;

	private EnchantingDescUIController m_enchantingDescUICtrl;

	private CharacterEquipmentListItemUIController m_curEquiptLstItemCtrl;

	private List<CharacterEquipmentListItemUIController> m_equipList = new List<CharacterEquipmentListItemUIController>();

	private GameObjectPool<CharacterEquipmentSuitItemUiController> m_suitIetmPool = new GameObjectPool<CharacterEquipmentSuitItemUiController>();

	[AutoBind("./EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equiptGroup;

	[AutoBind("./EquipGroup/Helmet", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipt1;

	[AutoBind("./EquipGroup/Armour", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipt2;

	[AutoBind("./EquipGroup/Belt", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipt3;

	[AutoBind("./EquipGroup/Jewelry", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipt4;

	[AutoBind("./SuitEffectGroup/InfoScrollView/Viewport/EffectInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitGroup;

	[AutoBind("./SuitEffectGroup/InfoScrollView/Viewport/EffectInfoGroup/EffectInfo", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitDescItem;

	[AutoBind("./EnchantingDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enchantingDescDummy;

	[AutoBind("./RecommandButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_recommandButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<CharacterEquipInfo, CharacterEquipForgeUITask.ForgePanelMode> EventOnItemCb;

	public event Action<CharacterEquipInfo> EventOnEquiptEchantingCb;

	public void UpdateView(CharacterShowInfo _1, CharacterMode _1 = CharacterMode.MyCharacter)
	{
		m_characterShowInfo = _1;
		m_characterMode = _1;
		ShowEquiptList();
		UpdateSuitInfo();
		UpdateMyChar();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_suitIetmPool.Setup(m_suitDescItem, m_suitGroup);
	}

	private void ShowEquiptList()
	{
		IEnumerable<CharacterEquipInfo> enumerable = m_characterShowInfo.m_info._0024Bhd();
		if (enumerable == null)
		{
			Debug.LogError("in ShowEquiptList, equiptInfos is null ! ");
			return;
		}
		int num = 0;
		GameObject[] array = new GameObject[4] { m_equipt1, m_equipt2, m_equipt3, m_equipt4 };
		foreach (CharacterEquipInfo item in enumerable)
		{
			CharacterEquipmentListItemUIController characterEquipmentListItemUIController = null;
			CharacterEquipInfo characterEquipInfo = item;
			if (num < m_equipList.Count)
			{
				characterEquipmentListItemUIController = m_equipList.get_Item(num);
			}
			else
			{
				characterEquipmentListItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentListItemUIController>(array[num]);
				m_equipList.Add(characterEquipmentListItemUIController);
				characterEquipmentListItemUIController.EventEquiptItemClick += EquiptListItemCb;
				characterEquipmentListItemUIController.EventeEchantingCb += EquiptEchantingCb;
			}
			num++;
			characterEquipmentListItemUIController.Initialize(characterEquipInfo, m_characterMode);
		}
		if (m_enchantingDescUICtrl != null)
		{
			m_enchantingDescUICtrl.Close();
		}
	}

	private void UpdateSuitInfo()
	{
		int num = m_characterShowInfo.m_info._0024QeC();
		m_suitIetmPool.Deactive();
		foreach (int equipSuitId in ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num).EquipSuitIds)
		{
			m_suitIetmPool.Allocate(out var _).Initialize(m_characterShowInfo.m_info, equipSuitId);
		}
		m_suitDescItem.SetActiveSafely(_1: false);
	}

	private void UpdateMyChar()
	{
		m_recommandButton.SetActiveSafely(m_characterMode == CharacterMode.MyCharacter);
	}

	private void EquiptListItemCb(CharacterEquipmentListItemUIController _1)
	{
		m_curEquiptLstItemCtrl = _1;
		if (EventOnItemCb != null)
		{
			EventOnItemCb(_1.EquipInfo, CharacterEquipForgeUITask.ForgePanelMode.Upgrade);
		}
	}

	private void EquiptEchantingCb(CharacterEquipmentListItemUIController _1)
	{
		if (EventOnEquiptEchantingCb != null)
		{
			EventOnEquiptEchantingCb(_1.EquipInfo);
		}
	}
}
