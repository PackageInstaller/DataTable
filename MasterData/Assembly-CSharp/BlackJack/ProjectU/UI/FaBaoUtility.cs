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

	public static void RecordNewLinBaoIds(List<BagItem> p1)
	{
		foreach (BagItem item in p1)
		{
			ConfigDataFaBaoLinbaoInfo confLinBao = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.m_itemId);
			int num = m_originFaBao.Find((int p2) => ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(p2).LinbaoHandbookId == confLinBao.LinbaoHandbookId);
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

	public static void RemoveNewLinBaoIds(int p1)
	{
		m_newLinBaoIds.Remove(p1);
	}

	public static bool IsFuncOpen(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FaBao, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_FaBao, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_FaBao);
			}
			return false;
		}
		return true;
	}

	public static SpineActor CreateSpine(string p1, GameObject p2, float p3 = -1f)
	{
		if (p2 == null || string.IsNullOrEmpty(p1))
		{
			Debug.LogWarning("In CreateSpine, get spine error !!!");
			return null;
		}
		if (p3 > 0f)
		{
			p2.transform.localScale = new Vector3(p3, p3, p3);
		}
		SpineActor orAddComponent = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(p1), p2.transform).GetOrAddComponent<SpineActor>();
		orAddComponent.Init();
		return orAddComponent;
	}

	public static void SetFaBaoSmallIcon(Image p1, int p2)
	{
		if (!(p1 == null))
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p2);
			if (configDataFaBaoInfo != null)
			{
				p1.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.SmallIcon);
			}
			else
			{
				p1.sprite = null;
			}
		}
	}

	public static void SetFaBaoBigIcon(Image p1, int p2)
	{
		if (!(p1 == null))
		{
			ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p2);
			if (configDataFaBaoInfo != null)
			{
				p1.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.Icon);
			}
			else
			{
				p1.sprite = null;
			}
		}
	}

	public static void SetCareerIcon(Image p1, CareerType p2)
	{
		if (!(p1 == null))
		{
			ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(p2);
			p1.sprite = ((careerShowInfo != null) ? AssetUtility.GetSprite(careerShowInfo.CareerImg) : null);
		}
	}

	public static ConfigDataFaBaoLevelInfo GetFaBaoLevelConfig(int p1, int p2)
	{
		if (p2 > 0)
		{
			foreach (KeyValuePair<int, ConfigDataFaBaoLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoLevelInfo())
			{
				if (item.Value.FaBaoId == p1 && item.Value.Level == p2)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public static int GetLinbaoLevel(int p1, int p2)
	{
		ConfigDataFaBaoLinbaoHBInfo configDataFaBaoLinbaoHBInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoHBInfo(p2);
		if (configDataFaBaoLinbaoHBInfo == null)
		{
			return 0;
		}
		return configDataFaBaoLinbaoHBInfo.LinbaoIds.FindIndex((int num) => num == p1) + 1;
	}

	public static bool IsMaterialsEnough(List<ItemInfo> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (BagUtilty.GetItemNum(p1.get_Item(i).ItemId, p1.get_Item(i).ItemType) < p1.get_Item(i).Count)
			{
				return false;
			}
		}
		return true;
	}

	public static FaBaoLinbaoHandBookInfo GetBookInfoBySlotInfo(FaBaoSoulSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		IEnumerable<FaBaoLinbaoHandBookInfo> enumerable = GameStaticVar.gamePlayer._0024DTD();
		if (enumerable.Count() > 0)
		{
			foreach (FaBaoLinbaoHandBookInfo item in enumerable)
			{
				if (item.LinbaoHandBookId == p1.LinbaoHandBookId)
				{
					return item;
				}
			}
		}
		return null;
	}

	public static bool IsFaBaoFuMoSlotsAllLocked(int p1)
	{
		return IsFaBaoFuMoSlotsAllLocked(GameStaticVar.gamePlayer._0024YtD(p1) as FaBaoActor);
	}

	public static bool IsFaBaoFuMoSlotsAllLocked(FaBaoActor p1)
	{
		if (p1 == null || p1._0024Fqd() == null)
		{
			return true;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (p1._0024Iqd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out var _))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsFaBaoFuMoForCareerOk(int p1, CareerType p2)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1);
		if (configDataFaBaoInfo == null || configDataFaBaoInfo.CareerTypes == null)
		{
			return false;
		}
		return configDataFaBaoInfo.CareerTypes.Contains(p2);
	}

	public static bool IsFaBaoFuMoForCareerOk(int p1, IStaticActor p2)
	{
		if (p2 == null)
		{
			return false;
		}
		return IsFaBaoFuMoForCareerOk(p1, p2._0024ZgC());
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

	public static void GetFaBaoFuMoSlotDatas(int p1, List<FaBaoFuMoSlotUIData> p2)
	{
		if (p2 == null)
		{
			return;
		}
		if (!(GameStaticVar.gamePlayer._0024YtD(p1) is FaBaoActor faBaoActor) || faBaoActor._0024Fqd() == null)
		{
			p2.Clear();
			return;
		}
		for (int num = p2.Count - 1; num >= 3; num--)
		{
			p2.RemoveAt(num);
		}
		for (int i = p2.Count; i < 3; i++)
		{
			p2.Add(new FaBaoFuMoSlotUIData());
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = faBaoActor._0024Fqd();
		for (int j = 0; j < p2.Count; j++)
		{
			FaBaoFuMoSlotUIData faBaoFuMoSlotUIData = p2.get_Item(j);
			if (j < configDataFaBaoInfo.EnchantSlots.Count)
			{
				faBaoFuMoSlotUIData.slotId = configDataFaBaoInfo.EnchantSlots.get_Item(j);
				faBaoFuMoSlotUIData.slotCfg = ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantSlotInfo(configDataFaBaoInfo.EnchantSlots.get_Item(j));
				if (!faBaoActor._0024Iqd(faBaoFuMoSlotUIData.slotId, out var _))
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

	public static int GetCharWeaponUsingFaBao(int p1, out int p2)
	{
		p2 = 0;
		int value = 0;
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			return value;
		}
		WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = staticActor._0024eNd();
		if (weaponOutSideEnhanceInfo == null || weaponOutSideEnhanceInfo.SourceExtInfo == null)
		{
			return value;
		}
		if (weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out value))
		{
			weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out p2);
		}
		return value;
	}

	public static int GetCharWeaponUsingFaBao(this StaticActor p1, out int p2)
	{
		p2 = 0;
		int value = 0;
		if (p1 == null)
		{
			return value;
		}
		WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = p1._0024eNd();
		if (weaponOutSideEnhanceInfo == null || weaponOutSideEnhanceInfo.SourceExtInfo == null)
		{
			return value;
		}
		if (weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out value))
		{
			weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out p2);
		}
		return value;
	}

	public static int GetFaBaoFuMoCharWeaponBuffDatas(int p1, List<string> p2)
	{
		if (p1 <= 0 || p2 == null)
		{
			return 0;
		}
		int num = 0;
		if (GameStaticVar.gamePlayer._0024YtD(p1) is FaBaoActor faBaoActor)
		{
			num = faBaoActor._0024QOC();
		}
		if (GetFaBaoFuMoCharWeaponBuffDatas(p1, num, p2))
		{
			return num;
		}
		return 0;
	}

	public static bool GetFaBaoFuMoCharWeaponBuffDatas(int p1, int p2, List<string> p3)
	{
		if (p1 <= 0 || p3 == null)
		{
			return false;
		}
		p3.Clear();
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = GetFaBaoLevelConfig(p1, p2);
		if (faBaoLevelConfig == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(ConfigDataUtils._0024Shb(faBaoLevelConfig.EnchantBufDescsStrKey)))
		{
			p3.AddRange(ConfigDataUtils._0024Shb(faBaoLevelConfig.EnchantBufDescsStrKey).Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries));
		}
		return true;
	}

	public static bool IsCharWeaponUsingFaBao(int p1, out int p2)
	{
		p2 = GetCharWeaponUsingFaBao(p1, out var _);
		return p2 > 0;
	}

	public static bool IsCharWeaponUsingFaBao(int p1)
	{
		int p2;
		return IsCharWeaponUsingFaBao(p1, out p2);
	}

	public static void GetCharWeaponOriginalBuffDescribes(StaticActor p1, List<string> p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		p2.Clear();
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p1._0024ojC();
		if (configDataWeaponGradeInfo != null)
		{
			if (configDataWeaponGradeInfo.ReplaceSkillId > 0)
			{
				SkillUIInfo skillUIInfo = new SkillUIInfo(configDataWeaponGradeInfo.ReplaceSkillId, configDataWeaponGradeInfo.ReplaceIsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				p2.Add($"[{skillUIInfo.m_name}]{skillUIInfo.m_desc}");
			}
			if (configDataWeaponGradeInfo.ActorBuffId1 > 0)
			{
				p2.Add(ConfigDataUtils._0024Shb(configDataWeaponGradeInfo.BuffId1DesStrKey));
			}
			if (configDataWeaponGradeInfo.ActorBuffId2 > 0)
			{
				p2.Add(ConfigDataUtils._0024Shb(configDataWeaponGradeInfo.BuffId2DesStrKey));
			}
			if (configDataWeaponGradeInfo.ActorBuffId3 > 0)
			{
				p2.Add(ConfigDataUtils._0024Shb(configDataWeaponGradeInfo.BuffId3DesStrKey));
			}
		}
	}

	public static int GetCharWeaponCurrBuffDescribes(int p1, List<string> p2)
	{
		int p3 = 0;
		if (IsCharWeaponUsingFaBao(p1, out p3))
		{
			GetFaBaoFuMoCharWeaponBuffDatas(p3, p2);
		}
		else
		{
			GetCharWeaponOriginalBuffDescribes(GameStaticVar.gamePlayer._0024snD(p1) as StaticActor, p2);
		}
		return p3;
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
				string p = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID), item.Key);
				if (IsFaBaoLingBaoExtractShowRedPoint())
				{
					int num2 = Singleton<RedPointSystem>.Instance._0024xPb(p);
					Singleton<RedPointSystem>.Instance._0024WPb(p, num2 + 1);
				}
			}
			num++;
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_FABAO, Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_FABAO));
	}

	public static void UpdateSingleFaBaoInfo(int p1)
	{
		IFaBaoActor faBaoActor = GameStaticVar.gamePlayer._0024YtD(p1);
		string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID), p1);
		Singleton<RedPointSystem>.Instance._0024Dqb(p2);
		if (faBaoActor != null)
		{
			int p3;
			if (faBaoActor._0024rOC())
			{
				bool flag = GameStaticVar.gamePlayer._0024aTD(faBaoActor._0024qOC(), out p3);
				p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_LEVELUP), p1);
				Singleton<RedPointSystem>.Instance._0024WPb(p2, flag ? 1 : 0);
				UpdateFaBaoSoulInfo(faBaoActor);
				Singleton<RedPointSystem>.Instance._0024WPb(string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_JUHUA), p1), IsFaBaoJuHuaShowRedPoint(faBaoActor) ? 1 : 0);
			}
			else
			{
				bool flag2 = GameStaticVar.gamePlayer._0024ztD(p1, out p3);
				p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_UNLOCK), p1);
				Singleton<RedPointSystem>.Instance._0024WPb(p2, flag2 ? 1 : 0);
			}
		}
	}

	public static void UpdateFaBaoSoulInfo(IFaBaoActor p1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		for (int i = 0; i < configDataFaBaoInfo.SoulSlots.Count; i++)
		{
			int p2 = configDataFaBaoInfo.SoulSlots.get_Item(i);
			ConfigDataFaBaoSoulSlotInfo configDataFaBaoSoulSlotInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(p2);
			bool num = p1._0024UOC(p2, out var _)?.Unlock ?? false;
			string p4 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_FABAO_ID_SOUL_ID), p1._0024qOC(), configDataFaBaoSoulSlotInfo.ID);
			int p5;
			if (num)
			{
				bool flag = GameStaticVar.gamePlayer._0024bTD(p1._0024qOC(), configDataFaBaoSoulSlotInfo.ID, out p5);
				Singleton<RedPointSystem>.Instance._0024WPb(p4, flag ? 1 : 0);
			}
			else
			{
				bool flag2 = GameStaticVar.gamePlayer._0024ATD(p1._0024qOC(), configDataFaBaoSoulSlotInfo.ID, out p5);
				Singleton<RedPointSystem>.Instance._0024WPb(p4, flag2 ? 1 : 0);
			}
		}
	}

	public static bool IsFaBaoLingBaoExtractShowRedPoint()
	{
		int p = 0;
		if (!IsFuncOpen(p1: false) && !GameStaticVar.gamePlayer._0024xtD(out p))
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024cTD() >= 10;
	}

	public static bool IsFaBaoJuHuaShowRedPoint(IFaBaoActor p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024aTD(p1._0024qOC(), out var _))
		{
			return true;
		}
		ConfigDataFaBaoLevelInfo faBaoLevelConfig = GetFaBaoLevelConfig(p1._0024qOC(), p1._0024QOC());
		if (faBaoLevelConfig == null)
		{
			return false;
		}
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024jTD(p1, faBaoLevelConfig.ForgeUnlockCondInfoList, out p3))
		{
			return false;
		}
		for (int i = 0; i < faBaoLevelConfig.SlotInfos.Count; i++)
		{
			if (!p1._0024ROC(faBaoLevelConfig.SlotInfos.get_Item(i)))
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

	public static bool ClientIsFaBaoFuMoShowRedPoint(IFaBaoActor p1)
	{
		if (p1 == null)
		{
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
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
			if (p1._0024Iqd(configDataFaBaoInfo.EnchantSlots.get_Item(num), out var _) && func(configDataFaBaoInfo.EnchantSlots.get_Item(num)))
			{
				return true;
			}
		}
		return false;
	}

	public static void ClientClearFaBaoFuMoRedPoint(IFaBaoActor p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		if (configDataFaBaoInfo == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < configDataFaBaoInfo.EnchantSlots.Count; i++)
		{
			if (p1._0024Iqd(configDataFaBaoInfo.EnchantSlots.get_Item(i), out var _))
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
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024qkD() + "FaBaoCarryId");
	}

	public static void RecordCarryId(int p1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024qkD() + "FaBaoCarryId", p1);
		PlayerPrefs.Save();
	}

	public static bool IsFirstEnter(GameFunctionType p1, int p2 = 0)
	{
		if (!GameStaticVar.gamePlayer._0024xaD(p1, p2))
		{
			GameStaticVar.gamePlayer._0024ZaD(p1, p2);
			return true;
		}
		return false;
	}

	public static bool IsFaBaoCondMatch(FaBaoActor p1, List<FaBaoCondInfo> p2, FaBaoConditionType p3, out int p4, out FaBaoCondInfo p5)
	{
		p5 = null;
		foreach (FaBaoCondInfo item in p2)
		{
			if (item.Type == p3)
			{
				p5 = item;
			}
		}
		p4 = 0;
		if (p5 != null)
		{
			return GameStaticVar.gamePlayer._0024ITD(p1, p5, out p4);
		}
		return true;
	}

	public static bool CanActorUseFaBao(StaticActor p1)
	{
		WeaponInfo weaponInfo = p1._0024JNd();
		if (weaponInfo == null)
		{
			return false;
		}
		int p2 = 0;
		int charWeaponUsingFaBao = p1.GetCharWeaponUsingFaBao(out p2);
		bool result = (IsFuncOpen(p1: false) && charWeaponUsingFaBao > 0) || (weaponInfo != null && weaponInfo.Grade >= 4 && IsFuncOpen(p1: false) && HasAnyFaBaoFuMoCanUse());
		if (!p1._0024Tmd())
		{
			return false;
		}
		if (p1._0024JNd().EnhanceLevel < ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantDivineWeaponLevel())
		{
			return false;
		}
		return result;
	}
}
