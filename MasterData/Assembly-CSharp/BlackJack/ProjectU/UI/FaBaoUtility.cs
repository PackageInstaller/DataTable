using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class FaBaoUtility
{
	public static HashSet<int> m_newLinBaoIds = new HashSet<int>();

	public static List<int> m_originFaBao = new List<int>();

	public static void RecordNewLinBaoIds(List<BagItem> _1)
	{
		foreach (BagItem item in _1)
		{
			ConfigDataFaBaoLinbaoInfo confLinBao = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.m_itemId);
			int num = m_originFaBao.Find((int num2) => ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(num2).LinbaoHandbookId == confLinBao.LinbaoHandbookId);
			if (num == 0)
			{
				m_newLinBaoIds.Add(item.m_itemId);
			}
			else if (confLinBao.Level > ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(num).Level)
			{
				m_newLinBaoIds.Add(item.m_itemId);
			}
		}
	}

	public static void RemoveNewLinBaoIds(int _1)
	{
		m_newLinBaoIds.Remove(_1);
	}

	public static bool IsFuncOpen(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FaBao, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_FaBao, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FaBao);
			}
			return false;
		}
		return true;
	}

	public static SpineActor CreateSpine(string _1, GameObject _1, float _1 = -1f)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			Debug.LogWarning("In CreateSpine, get spine error !!!");
			return null;
		}
		if (_1 > 0f)
		{
			_1.transform.localScale = new Vector3(_1, _1, _1);
		}
		SpineActor orAddComponent = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(_1), _1.transform).GetOrAddComponent<SpineActor>();
		orAddComponent.Init();
		return orAddComponent;
	}

	public static void SetFaBaoSmallIcon(Image _1, int _1)
	{
		if (!(_1 == null))
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
			if (configDataFaBaoInfo != null)
			{
				_1.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.SmallIcon);
			}
			else
			{
				_1.sprite = null;
			}
		}
	}

	public static void SetFaBaoBigIcon(Image _1, int _1)
	{
		if (!(_1 == null))
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
			if (configDataFaBaoInfo != null)
			{
				_1.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.Icon);
			}
			else
			{
				_1.sprite = null;
			}
		}
	}

	public static void SetCareerIcon(Image _1, CareerType _1)
	{
		if (!(_1 == null))
		{
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(_1);
			_1.sprite = ((careerShowInfo != null) ? AssetUtility.GetSprite(careerShowInfo.CareerImg) : null);
		}
	}

	public static ConfigDataFaBaoLevelInfo GetFaBaoLevelConfig(int _1, int _1)
	{
		if (_1 > 0)
		{
			foreach (KeyValuePair<int, ConfigDataFaBaoLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoLevelInfo())
			{
				if (item.Value.FaBaoId == _1 && item.Value.Level == _1)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public static int GetLinbaoLevel(int _1, int _1)
	{
		ConfigDataFaBaoLinbaoHBInfo configDataFaBaoLinbaoHBInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoHBInfo(_1);
		if (configDataFaBaoLinbaoHBInfo == null)
		{
			return 0;
		}
		return configDataFaBaoLinbaoHBInfo.LinbaoIds.FindIndex((int num) => num == _1) + 1;
	}

	public static bool IsMaterialsEnough(List<ItemInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (BagUtilty.GetItemNum(_1.get_Item(i).ItemId, _1.get_Item(i).ItemType) < _1.get_Item(i).Count)
			{
				return false;
			}
		}
		return true;
	}

	public static FaBaoLinbaoHandBookInfo GetBookInfoBySlotInfo(FaBaoSoulSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		IEnumerable<FaBaoLinbaoHandBookInfo> enumerable = GameStaticVar.gamePlayer._0024BSD();
		if (enumerable.Count() > 0)
		{
			foreach (FaBaoLinbaoHandBookInfo item in enumerable)
			{
				if (item.LinbaoHandBookId == _1.LinbaoHandBookId)
				{
					return item;
				}
			}
		}
		return null;
	}

	public static bool IsFaBaoFuMoSlotsAllLocked(int _1)
	{
		return IsFaBaoFuMoSlotsAllLocked(GameStaticVar.gamePlayer._0024WsD(_1) as FaBaoActor);
	}

	public static bool IsFaBaoFuMoSlotsAllLocked(FaBaoActor _1)
	{
		if (_1 == null || _1._0024Dpd() == null)
		{
			return true;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024Dpd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (_1._0024Gpd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out var _))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsFaBaoFuMoForCareerOk(int _1, CareerType _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
		if (configDataFaBaoInfo == null || configDataFaBaoInfo.CareerTypes == null)
		{
			return false;
		}
		return configDataFaBaoInfo.CareerTypes.Contains(_1);
	}

	public static bool IsFaBaoFuMoForCareerOk(int _1, IStaticActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return IsFaBaoFuMoForCareerOk(_1, _1._0024eFC());
	}

	public static bool HasAnyFaBaoFuMoCanUse()
	{
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo())
		{
			if (!IsFaBaoFuMoSlotsAllLocked(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public static void GetFaBaoFuMoSlotDatas(int _1, List<FaBaoFuMoSlotUIData> _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (!(GameStaticVar.gamePlayer._0024WsD(_1) is FaBaoActor faBaoActor) || faBaoActor._0024Dpd() == null)
		{
			_1.Clear();
			return;
		}
		for (int num = _1.Count - 1; num >= 3; num--)
		{
			_1.RemoveAt(num);
		}
		for (int i = _1.Count; i < 3; i++)
		{
			_1.Add(new FaBaoFuMoSlotUIData());
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = faBaoActor._0024Dpd();
		for (int j = 0; j < _1.Count; j++)
		{
			FaBaoFuMoSlotUIData faBaoFuMoSlotUIData = _1.get_Item(j);
			if (j < configDataFaBaoInfo.EnchantSlots.Count)
			{
				faBaoFuMoSlotUIData.slotId = configDataFaBaoInfo.EnchantSlots.get_Item(j);
				faBaoFuMoSlotUIData.slotCfg = ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantSlotInfo(configDataFaBaoInfo.EnchantSlots.get_Item(j));
				if (!faBaoActor._0024Gpd(faBaoFuMoSlotUIData.slotId, out var _))
				{
					faBaoFuMoSlotUIData.state = FaBaoFuMoSlotState.Locked;
					faBaoFuMoSlotUIData.charId = 0;
				}
				else
				{
					faBaoFuMoSlotUIData.charId = faBaoActor.FaBaoEnchantSlotGetEnchantEx(faBaoFuMoSlotUIData.slotId);
					faBaoFuMoSlotUIData.state = ((faBaoFuMoSlotUIData.charId <= 0) ? FaBaoFuMoSlotState.UnlockAndEmpty : FaBaoFuMoSlotState.Used);
				}
			}
			else
			{
				faBaoFuMoSlotUIData.slotId = 0;
				faBaoFuMoSlotUIData.slotCfg = null;
				faBaoFuMoSlotUIData.state = FaBaoFuMoSlotState.Locked;
			}
		}
	}

	public static int GetCharWeaponUsingFaBao(int _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (!(GameStaticVar.gamePlayer._0024qmD(_1) is StaticActor staticActor))
		{
			return value;
		}
		WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = staticActor._0024cMd();
		if (weaponOutSideEnhanceInfo == null || weaponOutSideEnhanceInfo.SourceExtInfo == null)
		{
			return value;
		}
		if (weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out value))
		{
			weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out _1);
		}
		return value;
	}

	public static int GetCharWeaponUsingFaBao(this StaticActor _1, out int _1)
	{
		_1 = 0;
		int value = 0;
		if (_1 == null)
		{
			return value;
		}
		WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = _1._0024cMd();
		if (weaponOutSideEnhanceInfo == null || weaponOutSideEnhanceInfo.SourceExtInfo == null)
		{
			return value;
		}
		if (weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out value))
		{
			weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out _1);
		}
		return value;
	}

	public static int GetFaBaoFuMoCharWeaponBuffDatas(int _1, List<string> _1)
	{
		if (_1 <= 0 || _1 == null)
		{
			return 0;
		}
		int num = 0;
		if (GameStaticVar.gamePlayer._0024WsD(_1) is FaBaoActor faBaoActor)
		{
			num = faBaoActor._0024sNC();
		}
		if (GetFaBaoFuMoCharWeaponBuffDatas(_1, num, _1))
		{
			return num;
		}
		return 0;
	}

	public static bool GetFaBaoFuMoCharWeaponBuffDatas(int _1, int _1, List<string> _1)
	{
		if (_1 <= 0 || _1 == null)
		{
			return false;
		}
		_1.Clear();
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = GetFaBaoLevelConfig(_1, _1);
		if (faBaoLevelConfig == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(ConfigDataUtils._0024MGb(faBaoLevelConfig.EnchantBufDescsStrKey)))
		{
			_1.AddRange(ConfigDataUtils._0024MGb(faBaoLevelConfig.EnchantBufDescsStrKey).Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries));
		}
		return true;
	}

	public static bool IsCharWeaponUsingFaBao(int _1, out int _1)
	{
		_1 = GetCharWeaponUsingFaBao(_1, out var _);
		return _1 > 0;
	}

	public static bool IsCharWeaponUsingFaBao(int _1)
	{
		int _2;
		return IsCharWeaponUsingFaBao(_1, out _2);
	}

	public static void GetCharWeaponOriginalBuffDescribes(StaticActor _1, List<string> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		_1.Clear();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024siC();
		if (configDataWeaponGradeInfo != null)
		{
			if (configDataWeaponGradeInfo.ReplaceSkillId > 0)
			{
				SkillUIInfo skillUIInfo = new SkillUIInfo(configDataWeaponGradeInfo.ReplaceSkillId, configDataWeaponGradeInfo.ReplaceIsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				_1.Add($"[{skillUIInfo.m_name}]{skillUIInfo.m_desc}");
			}
			if (configDataWeaponGradeInfo.ActorBuffId1 > 0)
			{
				_1.Add(ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.BuffId1DesStrKey));
			}
			if (configDataWeaponGradeInfo.ActorBuffId2 > 0)
			{
				_1.Add(ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.BuffId2DesStrKey));
			}
			if (configDataWeaponGradeInfo.ActorBuffId3 > 0)
			{
				_1.Add(ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.BuffId3DesStrKey));
			}
		}
	}

	public static int GetCharWeaponCurrBuffDescribes(int _1, List<string> _1)
	{
		int _2 = 0;
		if (IsCharWeaponUsingFaBao(_1, out _2))
		{
			GetFaBaoFuMoCharWeaponBuffDatas(_2, _1);
		}
		else
		{
			GetCharWeaponOriginalBuffDescribes(GameStaticVar.gamePlayer._0024qmD(_1) as StaticActor, _1);
		}
		return _2;
	}

	public static void UpdateRedPoint()
	{
		Dictionary<int, ConfigDataFaBaoInfo> allConfigDataFaBaoInfo = ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in allConfigDataFaBaoInfo)
		{
			UpdateSingleFaBaoInfo(item.Key);
			if (num == 0)
			{
				string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID), item.Key);
				if (IsFaBaoLingBaoExtractShowRedPoint())
				{
					int num2 = Singleton<RedPointSystem>.Instance._0024Ppb(text);
					Singleton<RedPointSystem>.Instance._0024ppb(text, num2 + 1);
				}
			}
			num++;
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_FABAO, Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_FABAO));
	}

	public static void UpdateSingleFaBaoInfo(int _1)
	{
		IFaBaoActor faBaoActor = GameStaticVar.gamePlayer._0024WsD(_1);
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID), _1);
		Singleton<RedPointSystem>.Instance._0024wpb(text);
		if (faBaoActor != null)
		{
			int _2;
			if (faBaoActor._0024SNC())
			{
				bool flag = GameStaticVar.gamePlayer._0024ysD(faBaoActor._0024RNC(), out _2);
				text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_LEVELUP), _1);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
				UpdateFaBaoSoulInfo(faBaoActor);
				Singleton<RedPointSystem>.Instance._0024ppb(string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_JUHUA), _1), IsFaBaoJuHuaShowRedPoint(faBaoActor) ? 1 : 0);
			}
			else
			{
				bool flag2 = GameStaticVar.gamePlayer._0024xsD(_1, out _2);
				text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_UNLOCK), _1);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
			}
		}
	}

	public static void UpdateFaBaoSoulInfo(IFaBaoActor _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024Dpd();
		for (int i = 0; i < configDataFaBaoInfo.SoulSlots.Count; i++)
		{
			int num = configDataFaBaoInfo.SoulSlots.get_Item(i);
			ConfigDataFaBaoSoulSlotInfo configDataFaBaoSoulSlotInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(num);
			bool num2 = _1._0024wNC(num, out var _)?.Unlock ?? false;
			string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_SOUL_ID), _1._0024RNC(), configDataFaBaoSoulSlotInfo.ID);
			int _3;
			if (num2)
			{
				bool flag = GameStaticVar.gamePlayer._0024zsD(_1._0024RNC(), configDataFaBaoSoulSlotInfo.ID, out _3);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
			}
			else
			{
				bool flag2 = GameStaticVar.gamePlayer._0024YsD(_1._0024RNC(), configDataFaBaoSoulSlotInfo.ID, out _3);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
			}
		}
	}

	public static bool IsFaBaoLingBaoExtractShowRedPoint()
	{
		int  = 0;
		if (!IsFuncOpen(_1: false) && !GameStaticVar.gamePlayer._0024vsD(out ))
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024aSD() >= 10;
	}

	public static bool IsFaBaoJuHuaShowRedPoint(IFaBaoActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024ysD(_1._0024RNC(), out var _))
		{
			return true;
		}
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = GetFaBaoLevelConfig(_1._0024RNC(), _1._0024sNC());
		if (faBaoLevelConfig == null)
		{
			return false;
		}
		int _3 = 0;
		if (!GameStaticVar.gamePlayer._0024hSD(_1, faBaoLevelConfig.ForgeUnlockCondInfoList, out _3))
		{
			return false;
		}
		for (int i = 0; i < faBaoLevelConfig.SlotInfos.Count; i++)
		{
			if (!_1._0024tNC(faBaoLevelConfig.SlotInfos.get_Item(i)))
			{
				ConfigDataFaBaoForgeSlotInfo configDataFaBaoForgeSlotInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoForgeSlotInfo(faBaoLevelConfig.SlotInfos.get_Item(i));
				if (configDataFaBaoForgeSlotInfo != null && IsMaterialsEnough(configDataFaBaoForgeSlotInfo.ActiveNeedItems))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool ClientIsFaBaoFuMoShowRedPoint(IFaBaoActor _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024Dpd();
		if (configDataFaBaoInfo == null)
		{
			return false;
		}
		Func<int, bool> func = (int num2) =>
		{
			int[] faBaoFuMoNewOpenSlots = LocalUserConfig.Instance.Data.FaBaoFuMoNewOpenSlots;
			if (faBaoFuMoNewOpenSlots == null)
			{
				return true;
			}
			for (int i = 0; i < faBaoFuMoNewOpenSlots.Length; i++)
			{
				if (num2 == faBaoFuMoNewOpenSlots[i])
				{
					return false;
				}
			}
			return true;
		};
		for (int num = 0; num < configDataFaBaoInfo.EnchantSlots.Count; num++)
		{
			if (_1._0024Gpd(configDataFaBaoInfo.EnchantSlots.get_Item(num), out var _) && func(configDataFaBaoInfo.EnchantSlots.get_Item(num)))
			{
				return true;
			}
		}
		return false;
	}

	public static void ClientClearFaBaoFuMoRedPoint(IFaBaoActor _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024Dpd();
		if (configDataFaBaoInfo == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (_1._0024Gpd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out var _))
			{
				hashSet.Add(configDataFaBaoInfo.EnchantSlots.get_Item(i));
			}
		}
		if (hashSet.Count != 0)
		{
			if (LocalUserConfig.Instance.Data.FaBaoFuMoNewOpenSlots != null)
			{
				hashSet.UnionWith(LocalUserConfig.Instance.Data.FaBaoFuMoNewOpenSlots);
			}
			if (LocalUserConfig.Instance.Data.FaBaoFuMoNewOpenSlots == null || LocalUserConfig.Instance.Data.FaBaoFuMoNewOpenSlots.Length != hashSet.Count)
			{
				LocalUserConfig.Instance.Data.FaBaoFuMoNewOpenSlots = new int[hashSet.Count];
				hashSet.CopyTo(LocalUserConfig.Instance.Data.FaBaoFuMoNewOpenSlots);
				LocalUserConfig.Instance.Save();
			}
		}
	}

	public static int GetFabaoNewCarryId()
	{
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024ojD() + "FaBaoCarryId");
	}

	public static void RecordCarryId(int _1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024ojD() + "FaBaoCarryId", _1);
		PlayerPrefs.Save();
	}

	public static bool IsFirstEnter(GameFunctionType _1, int _1 = 0)
	{
		if (!GameStaticVar.gamePlayer._0024vzd(_1, _1))
		{
			GameStaticVar.gamePlayer._0024Xzd(_1, _1);
			return true;
		}
		return false;
	}

	public static bool IsFaBaoCondMatch(FaBaoActor _1, List<FaBaoCondInfo> _1, FaBaoConditionType _1, out int _1, out FaBaoCondInfo _1)
	{
		_1 = null;
		foreach (FaBaoCondInfo item in _1)
		{
			if (item.Type == _1)
			{
				_1 = item;
			}
		}
		_1 = 0;
		if (_1 != null)
		{
			return GameStaticVar.gamePlayer._0024GSD(_1, _1, out _1);
		}
		return true;
	}

	public static bool CanActorUseFaBao(StaticActor _1)
	{
		WeaponInfo weaponInfo = _1._0024HMd();
		if (weaponInfo == null)
		{
			return false;
		}
		int _2 = 0;
		int charWeaponUsingFaBao = _1.GetCharWeaponUsingFaBao(out _2);
		bool result = (IsFuncOpen(_1: false) && charWeaponUsingFaBao > 0) || (weaponInfo != null && weaponInfo.Grade >= 4 && IsFuncOpen(_1: false) && HasAnyFaBaoFuMoCanUse());
		if (!_1._0024Rld())
		{
			return false;
		}
		if (_1._0024HMd().EnhanceLevel < ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantDivineWeaponLevel())
		{
			return false;
		}
		return result;
	}
}
