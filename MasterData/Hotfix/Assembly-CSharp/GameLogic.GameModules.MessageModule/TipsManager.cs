using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class TipsManager : IDisposable
{
	private Skill _tipSkill;

	private UniSkill _tipUniSkill;

	private WeaponType _currentWeaponType = WeaponType.Sword;

	private WeaponType _selectWeaponType = WeaponType.Sword;

	private ProtoData_Item _latestUpgradeSuit;

	private ProtoData_Item _oriUpgradeSuit;

	private CompSuitData _currentSuit = CompSuitData.Default;

	private CompSuitData _selectSuit = CompSuitData.Default;

	private string _uiFilter = string.Empty;

	private bool[] _seatFilter;

	private bool[] _starFilter;

	private bool _hideWear;

	private GameData_Item _itemData;

	private Vector3 _itemPos;

	private bool[] _traits = new bool[3];

	private SortType _sortType;

	private SortOrder _sortOrder;

	private bool _exclude;

	private bool[] _traitsTmp = new bool[3];

	private SortType _sortTypeTmp;

	private SortOrder _sortOrderTmp;

	private bool _excludeTmp;

	private List<SortType> _listSortType;

	public List<SortType> ListCharacterSortType => _listSortType;

	public bool[] CharacterTraits => _traitsTmp;

	public SortType CharacterSortType => _sortTypeTmp;

	public SortOrder CharacterSortOrder => _sortOrderTmp;

	public bool CharacterExclude => _excludeTmp;

	public List<VecInt2> SuitMergeOld { get; private set; }

	public List<VecInt2> SuitMergeNew { get; private set; }

	public WeaponType SelectWeaponType
	{
		get
		{
			return _selectWeaponType;
		}
		set
		{
			_selectWeaponType = value;
		}
	}

	private TipsManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TipSkill_ClickSkill>(CallBack_ClickSkill);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TipSkill_ClickUniSkill>(CallBack_ClickUniSkill);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TipSkill_ClickWeaponType>(CallBack_ClickWeaponType);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TipUpgradeResult>(CallBack_UpgradeSuitSuccessful);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__PopSuitInfo>(CallBack_CheckSuitInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__PopSuitSelect>(CallBack_CheckSuitSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__PopSuitView>(CallBack_CheckSuitView);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__PopSuitFilter>(CallBack_SetSuitFilter);
		_tipUniSkill = new UniSkill();
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TipSkill_ClickSkill>(CallBack_ClickSkill);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TipSkill_ClickUniSkill>(CallBack_ClickUniSkill);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TipSkill_ClickWeaponType>(CallBack_ClickWeaponType);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TipUpgradeResult>(CallBack_UpgradeSuitSuccessful);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__PopSuitInfo>(CallBack_CheckSuitInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__PopSuitSelect>(CallBack_CheckSuitSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__PopSuitView>(CallBack_CheckSuitView);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__PopSuitFilter>(CallBack_SetSuitFilter);
		Reset();
		_tipUniSkill = null;
		_currentSuit = CompSuitData.Default;
		_selectSuit = CompSuitData.Default;
		_itemData = null;
		SuitMergeOld = null;
		SuitMergeNew = null;
	}

	public void Reset()
	{
		_tipSkill = null;
		_tipUniSkill?.Dispose();
		_oriUpgradeSuit = null;
		_latestUpgradeSuit = null;
		_currentSuit = CompSuitData.Default;
		_selectSuit = CompSuitData.Default;
		_seatFilter = null;
		_starFilter = null;
		_hideWear = false;
		_uiFilter = string.Empty;
		_itemData = null;
	}

	public Skill GetTipSkillData()
	{
		return _tipSkill;
	}

	public UniSkill GetTipUniSkillData()
	{
		return _tipUniSkill;
	}

	public ProtoData_Item GetLatestUpgradeSuit()
	{
		return _latestUpgradeSuit;
	}

	public ProtoData_Item GetBeforeUpgradeSuit()
	{
		return _oriUpgradeSuit;
	}

	public WeaponType GetCurrentWeaponType()
	{
		return _currentWeaponType;
	}

	public CompSuitData GetCurrentSuitData()
	{
		return _currentSuit;
	}

	public CompSuitData GetSelectSuitData()
	{
		return _selectSuit;
	}

	public bool[] GetSuitSeatFilter()
	{
		return _seatFilter;
	}

	public bool[] GetSuitStarFilter()
	{
		return _starFilter;
	}

	public string GetSuitFiltUI()
	{
		return _uiFilter;
	}

	public bool GetSuitHideWear()
	{
		return _hideWear;
	}

	public GameData_Item GetCurrentItem()
	{
		return _itemData;
	}

	public Vector3 GetClickPos()
	{
		return _itemPos;
	}

	public void SetSuitSeatFilter(int seat)
	{
		if (_seatFilter != null && seat < _seatFilter.Length)
		{
			for (int i = 0; i < _seatFilter.Length; i++)
			{
				_seatFilter[i] = i == seat;
			}
		}
	}

	public void SetSuitStarFilter(int star)
	{
		if (_starFilter == null || star >= _starFilter.Length)
		{
			return;
		}
		if (star == 0)
		{
			_starFilter[star] = true;
			for (int i = 1; i < _starFilter.Length; i++)
			{
				_starFilter[i] = false;
			}
			return;
		}
		_starFilter[star] = !_starFilter[star];
		bool flag = true;
		for (int j = 1; j < _starFilter.Length; j++)
		{
			if (!_starFilter[j])
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_starFilter[0] = true;
			for (int k = 1; k < _starFilter.Length; k++)
			{
				_starFilter[k] = false;
			}
		}
		else
		{
			_starFilter[0] = false;
		}
	}

	public void SetSuitHideWear()
	{
		_hideWear = !_hideWear;
	}

	public void ConfirmSuitFilter()
	{
		Singleton<SignalManager>.Get().Find<Signal_UI__PopSuitFilter_Confirm>()?.Invoke(_uiFilter, _seatFilter, _starFilter, _hideWear);
	}

	public void ResetSuitFilter()
	{
		for (int i = 0; i < _seatFilter.Length; i++)
		{
			_seatFilter[i] = i == 0;
		}
		for (int j = 0; j < _starFilter.Length; j++)
		{
			_starFilter[j] = j == 0;
		}
		_hideWear = false;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopSuitFilter });
	}

	public void InitCharacterFilter()
	{
		_listSortType = new List<SortType>
		{
			SortType.Level,
			SortType.Star,
			SortType.Power,
			SortType.Awake
		};
		ResetCharacterSetting();
		UseCharacterSetting();
	}

	public void SetCharacterFilterTrait(int trait)
	{
		if (trait > _traitsTmp.Length || trait < 0)
		{
			return;
		}
		if (trait == 0)
		{
			for (int i = 0; i < _traitsTmp.Length; i++)
			{
				_traitsTmp[i] = true;
			}
			return;
		}
		if (_traitsTmp[0] && _traitsTmp[1] && _traitsTmp[2])
		{
			for (int j = 0; j < _traitsTmp.Length; j++)
			{
				_traitsTmp[j] = trait - 1 == j;
			}
			return;
		}
		int num = 0;
		for (int k = 0; k < _traitsTmp.Length; k++)
		{
			if (_traitsTmp[k])
			{
				num++;
			}
		}
		if (num < 1)
		{
			_traitsTmp[trait - 1] = true;
		}
		else if (num != 1 || !_traitsTmp[trait - 1])
		{
			_traitsTmp[trait - 1] = !_traitsTmp[trait - 1];
		}
	}

	public void SetCharacterSortOrder()
	{
		_sortOrderTmp = ((_sortOrderTmp != SortOrder.Ascend) ? SortOrder.Ascend : SortOrder.Descend);
	}

	public void SetCharacterOrderType(int i)
	{
		if (i < _listSortType.Count)
		{
			_sortTypeTmp = _listSortType.get_Item(i);
		}
	}

	public void SetCharacterExclude()
	{
		_excludeTmp = !_excludeTmp;
	}

	public void UseCharacterSetting()
	{
		for (int i = 0; i < _traitsTmp.Length; i++)
		{
			_traits[i] = _traitsTmp[i];
		}
		_sortType = _sortTypeTmp;
		_sortOrder = _sortOrderTmp;
		_exclude = _excludeTmp;
	}

	public void AbandonCharacterSetting()
	{
		for (int i = 0; i < _traitsTmp.Length; i++)
		{
			_traitsTmp[i] = _traits[i];
		}
		_sortTypeTmp = _sortType;
		_sortOrderTmp = _sortOrder;
		_excludeTmp = _exclude;
	}

	public void ResetCharacterSetting()
	{
		for (int i = 0; i < _traits.Length; i++)
		{
			_traitsTmp[i] = true;
		}
		_sortTypeTmp = SortType.Level;
		_sortOrderTmp = SortOrder.Descend;
		_excludeTmp = false;
	}

	public void MergeSuccessful(List<VecInt2> oldAttrs, List<VecInt2> newAttrs)
	{
		SuitMergeOld = oldAttrs;
		SuitMergeNew = newAttrs;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_TipSuitMerge });
	}

	private void CallBack_ClickSkill(int skillId, int skillLevel)
	{
		GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
		if (data != null)
		{
			_tipSkill = new Skill(data);
			_tipSkill.SetRawLevel(skillLevel);
		}
	}

	private void CallBack_ClickUniSkill(int skillId, int skillLevel, int charId, bool active)
	{
		if (_tipUniSkill == null)
		{
			_tipUniSkill = new UniSkill();
		}
		_tipUniSkill.SetData(skillId, skillLevel, charId, active);
	}

	private void CallBack_ClickWeaponType(WeaponType type)
	{
		_currentWeaponType = type;
		_selectWeaponType = _currentWeaponType;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_TipWeaponType });
	}

	private void CallBack_UpgradeSuitSuccessful(ProtoData_Item ori, ProtoData_Item aft)
	{
		_oriUpgradeSuit = ori;
		_latestUpgradeSuit = aft;
		int level = ori.level;
		int level2 = aft.level;
		List<VecInt2> suitAllAttribute = Singleton<EquipManager>.Get().GetSuitAllAttribute(ori);
		List<VecInt2> suitAllAttribute2 = Singleton<EquipManager>.Get().GetSuitAllAttribute(aft);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
		Singleton<SignalManager>.Get().Find<Signal_UI_UpgradeResult_RefreshSuitPanel>()?.Invoke(level, level2, suitAllAttribute, suitAllAttribute2);
	}

	private void CallBack_CheckSuitInfo(CompSuitData compData)
	{
		_currentSuit = compData;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopSuitInfo });
	}

	private void CallBack_CheckSuitSelect(CompSuitData current, CompSuitData select)
	{
		_currentSuit = current;
		_selectSuit = select;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopSuitSelect });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { Name_UI.UI_PopSuitSelect });
	}

	private void CallBack_CheckSuitView(CompSuitData compData)
	{
		_currentSuit = compData;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopSuitView });
	}

	private void CallBack_SetSuitFilter(string ui, bool[] seatFilter, bool[] starFilter, bool hideWear)
	{
		_uiFilter = ui;
		if (seatFilter != null)
		{
			_seatFilter = new bool[seatFilter.Length];
			for (int i = 0; i < seatFilter.Length; i++)
			{
				_seatFilter[i] = seatFilter[i];
			}
		}
		if (starFilter != null)
		{
			_starFilter = new bool[starFilter.Length];
			for (int j = 0; j < starFilter.Length; j++)
			{
				_starFilter[j] = starFilter[j];
			}
		}
		_hideWear = hideWear;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopSuitFilter });
	}
}
