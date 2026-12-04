#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg;
using cfg.common;

namespace Model;

public class ModelSkin : ModelBase
{
	private List<RoleSkinData> m_listRoleSkin = new List<RoleSkinData>();

	private List<WeaponSkinData> m_listWeaponSkin = new List<WeaponSkinData>();

	private Dictionary<int, int> m_DicRoleSkinMap = new Dictionary<int, int>();

	private Dictionary<int, int> m_DicWeaponSkinMap = new Dictionary<int, int>();

	private List<WeaponSkinVariantData> m_listWeaponVariantTemp = new List<WeaponSkinVariantData>();

	private int m_replaceSkinId;

	private int m_replaceIndex;

	private int[] m_replaceVariantPlan;

	private int m_replaceVariantWeaponId;

	private Dictionary<(int, int), int> _tbItemOfSkinVariant = new Dictionary<(int, int), int>();

	private bool changeSkinBySend;

	private bool changeWeaponBySend;

	public int RoleSkinCount => m_listRoleSkin.Count;

	public int WeaponSkinCount => m_listWeaponSkin.Count;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_GetUserSkin), On_SC_GetUserSkin);
		BindServerMessage(typeof(SC_NotifyRoleSkin), On_SC_NotifyRoleSkin);
		BindServerMessage(typeof(SC_NotifyWeaponSkin), On_SC_NotifyWeaponSkin);
		BindServerMessage(typeof(SC_SwitchRoleSkin), On_SC_SwitchRoleSkin);
		BindServerMessage(typeof(SC_SwitchWeaponSkin), On_SC_SwitchWeaponSkin);
		BindServerMessage(typeof(SC_NotifyVariantWeaponSkin), On_SC_NotifyVariantWeaponSkin);
		BindServerMessage(typeof(SC_ChoiceVariantWeaponSkin), On_SC_ChoiceVariantWeaponSkin);
		BindServerMessage(typeof(SC_UseVariantWeaponSkin), On_SC_UseVariantWeaponSkin);
		BindServerMessage(typeof(SC_WeaponSkinSynthesis), On_SC_WeaponSkinSynthesis);
		BindServerMessage(typeof(SC_NotifyExpireSkin), On_SC_NotifyExpireSkin);
		BindServerMessage(typeof(SC_RoleSkinSetBreaking), On_SC_RoleSkinSetBreaking);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_GetUserSkin), On_SC_GetUserSkin);
		UnbindServerMessage(typeof(SC_NotifyRoleSkin), On_SC_NotifyRoleSkin);
		UnbindServerMessage(typeof(SC_NotifyWeaponSkin), On_SC_NotifyWeaponSkin);
		UnbindServerMessage(typeof(SC_SwitchRoleSkin), On_SC_SwitchRoleSkin);
		UnbindServerMessage(typeof(SC_SwitchWeaponSkin), On_SC_SwitchWeaponSkin);
		UnbindServerMessage(typeof(SC_NotifyVariantWeaponSkin), On_SC_NotifyVariantWeaponSkin);
		UnbindServerMessage(typeof(SC_ChoiceVariantWeaponSkin), On_SC_ChoiceVariantWeaponSkin);
		UnbindServerMessage(typeof(SC_UseVariantWeaponSkin), On_SC_UseVariantWeaponSkin);
		UnbindServerMessage(typeof(SC_WeaponSkinSynthesis), On_SC_WeaponSkinSynthesis);
		UnbindServerMessage(typeof(SC_NotifyExpireSkin), On_SC_NotifyExpireSkin);
		UnbindServerMessage(typeof(SC_RoleSkinSetBreaking), On_SC_RoleSkinSetBreaking);
	}

	protected override void OnReset()
	{
		ResetSkinList();
		_tbItemOfSkinVariant.Clear();
		foreach (ItemsBase data in PbConfigManager.GetTables().TbItemsBase.DataList)
		{
			if (data.Type == 110)
			{
				_tbItemOfSkinVariant.Add((data.Param1, data.Param2), data.Id);
			}
		}
	}

	private void ResetSkinList()
	{
		foreach (RoleSkinData item in m_listRoleSkin)
		{
			GenericPool<RoleSkinData>.Release(item, collectionCheck: false);
		}
		m_listRoleSkin.Clear();
		foreach (WeaponSkinData item2 in m_listWeaponSkin)
		{
			foreach (WeaponSkinVariantData fixVariant in item2.fixVariantList)
			{
				GenericPool<WeaponSkinVariantData>.Release(fixVariant);
			}
			foreach (WeaponSkinVariantData randomVariant in item2.randomVariantList)
			{
				GenericPool<WeaponSkinVariantData>.Release(randomVariant);
			}
			item2.randomVariantList.Clear();
			item2.fixVariantList.Clear();
		}
		m_DicWeaponSkinMap.Clear();
		m_DicRoleSkinMap.Clear();
		m_listWeaponSkin.Clear();
		ResetWeaponTempList();
		m_replaceVariantPlan = null;
	}

	private void ResetWeaponTempList()
	{
		m_listWeaponVariantTemp.Clear();
		foreach (WeaponSkinVariantData item in m_listWeaponVariantTemp)
		{
			GenericPool<WeaponSkinVariantData>.Release(item, collectionCheck: false);
		}
		m_listWeaponVariantTemp.Clear();
	}

	public int GetSkinItemId(int skinId, int skinType, int weaponVariantId = 0)
	{
		int result = 0;
		switch (skinType)
		{
		case 0:
		{
			cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
			if (roleSkin != null)
			{
				result = roleSkin.ObtainId;
			}
			break;
		}
		case 1:
		{
			cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(skinId);
			if (weaponSkin == null)
			{
				break;
			}
			if (weaponSkin.VariantList != null && weaponSkin.VariantList.Count > 0)
			{
				if (weaponSkin.VariantList.Contains(weaponVariantId))
				{
					cfg.common.WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(weaponVariantId);
					if (weaponSkinVariant != null)
					{
						result = weaponSkinVariant.ObtainId;
					}
				}
			}
			else
			{
				result = weaponSkin.ObtainId;
			}
			break;
		}
		case 3:
		{
			cfg.common.AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(skinId);
			if (avatarDecoration != null)
			{
				result = avatarDecoration.ObtainId;
			}
			break;
		}
		case 4:
		{
			AvatarTrailingEffect avatarTrailingEffect = PbConfigManager.GetTables().TbAvatarTrailingEffect.Get(skinId);
			if (avatarTrailingEffect != null)
			{
				result = avatarTrailingEffect.ObtainId;
			}
			break;
		}
		}
		return result;
	}

	public bool HasSkinNavigateId(int skinId, int skinType, int weaponVariantId = 0)
	{
		int skinItemId = GetSkinItemId(skinId, skinType, weaponVariantId);
		if (skinItemId == 0)
		{
			return false;
		}
		return ModelFacade4All.GetModel<ModelItem>().HasNavigateId(skinItemId);
	}

	public void ShowSkinShowWindow(int skinId, int skinType)
	{
		UISkinData uISkinData = new UISkinData();
		switch (skinType)
		{
		case 0:
		{
			cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
			if (roleSkin != null)
			{
				uISkinData.roleId = roleSkin.RoleId;
			}
			uISkinData.uiType = 0;
			break;
		}
		case 1:
			uISkinData.roleId = ModelFacade4All.GetModel<ModelSkin>().GetRoleIDByWeaponSkin(skinId);
			uISkinData.uiType = 1;
			break;
		default:
			return;
		}
		uISkinData.skinId = skinId;
		uISkinData.entry = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", uISkinData, null, isImmediate: true);
	}

	public void ShowSkinPerformanceWindow(int skinId, int skinType)
	{
		UISkinPerformanceData uISkinPerformanceData = new UISkinPerformanceData();
		switch (skinType)
		{
		case 0:
		{
			cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
			if (roleSkin != null)
			{
				uISkinPerformanceData.roleId = roleSkin.RoleId;
			}
			uISkinPerformanceData.uiType = 0;
			uISkinPerformanceData.skinId = skinId;
			break;
		}
		case 1:
			uISkinPerformanceData.roleId = ModelFacade4All.GetModel<ModelSkin>().GetRoleIDByWeaponSkin(skinId);
			uISkinPerformanceData.uiType = 1;
			uISkinPerformanceData.skinId = skinId;
			break;
		default:
			return;
		}
		uISkinPerformanceData.performanceId = 0;
		uISkinPerformanceData.entry = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleDetailsPerformanceWindowController", uISkinPerformanceData);
	}

	public List<SortSkinData> GetRoleSkinList(int roleId, int usingRoleId = 0)
	{
		List<SortSkinData> list = new List<SortSkinData>();
		List<cfg.common.RoleSkin> dataList = PbConfigManager.GetTables().TbRoleSkin.DataList;
		ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role);
		if (usingRoleId == 0)
		{
			usingRoleId = role.usingSkin;
		}
		foreach (cfg.common.RoleSkin item in dataList)
		{
			if (roleId == item.RoleId && item.ListNum != 0 && HasRoleSkin(item.Id, item.RoleId) && GetRoleSkinData(item.Id).IsOwned())
			{
				list.Add(new SortSkinData(item.Id, item.ListNum, bOwned: true, usingRoleId == item.Id));
			}
		}
		list.Sort(SortSkin_IsUsing);
		return list;
	}

	private int SortSkin_IsUsing(SortSkinData a, SortSkinData b)
	{
		if (a.bIsUsing != b.bIsUsing)
		{
			if (!a.bIsUsing)
			{
				return 1;
			}
			return -1;
		}
		if (a.listNum != b.listNum)
		{
			return a.listNum - b.listNum;
		}
		return a.skinId - b.skinId;
	}

	public bool HasRoleSkin(int roleSkinId, int roleId)
	{
		foreach (RoleSkinData item in m_listRoleSkin)
		{
			if (item.id == roleSkinId)
			{
				ModelRole model = ModelFacade4All.GetModel<ModelRole>();
				RoleInfo role;
				return !IsDefaultRoleSkin(roleSkinId) || model.TryGetRole(roleId, out role);
			}
		}
		return false;
	}

	public bool HasRoleSkinByItemId(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		int param = itemsBase.Param1;
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(param);
		if (roleSkin == null)
		{
			return false;
		}
		foreach (RoleSkinData item in m_listRoleSkin)
		{
			if (item.id == param && item.IsOwned())
			{
				ModelRole model = ModelFacade4All.GetModel<ModelRole>();
				RoleInfo role;
				return !IsDefaultRoleSkin(param) || model.TryGetRole(roleSkin.RoleId, out role);
			}
		}
		return false;
	}

	public void SetRoleSkinBreaking(int roleSkinId, bool isBreaking)
	{
		foreach (RoleSkinData item in m_listRoleSkin)
		{
			if (item.id == roleSkinId)
			{
				if (item.isBreaking != isBreaking)
				{
					item.isBreaking = isBreaking;
					Signals.Get<RoleSkinBreakingChanged>().Dispatch(roleSkinId, isBreaking);
				}
				break;
			}
		}
	}

	public bool GetRoleSkinBreaking(int roleSkinId)
	{
		foreach (RoleSkinData item in m_listRoleSkin)
		{
			if (item.id == roleSkinId)
			{
				return item.isBreaking;
			}
		}
		return false;
	}

	public bool HasRoleSkinBroken(int roleSkinId)
	{
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinId);
		if (roleSkin != null)
		{
			return roleSkin.SpecialForm.Count > 0;
		}
		return false;
	}

	public bool IsDefaultRoleSkin(int roleSkinId)
	{
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinId);
		if (roleSkin == null)
		{
			return false;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
		if (roleBaseConfig == null)
		{
			return false;
		}
		return roleBaseConfig.InitialSkin == roleSkinId;
	}

	public RoleSkinData GetRoleSkinData(int roleSkinId)
	{
		foreach (RoleSkinData item in m_listRoleSkin)
		{
			if (item.id == roleSkinId)
			{
				return item;
			}
		}
		return null;
	}

	public bool CheckRoleSkinIsNew(int skinId)
	{
		for (int i = 0; i < m_listRoleSkin.Count; i++)
		{
			if (skinId == m_listRoleSkin.get_Item(i).id)
			{
				return m_listRoleSkin.get_Item(i).isNew;
			}
		}
		return false;
	}

	public bool CheckRoleSkinHasNew(int roleId)
	{
		Tables tables = PbConfigManager.GetTables();
		for (int i = 0; i < m_listRoleSkin.Count; i++)
		{
			cfg.common.RoleSkin roleSkin = tables.TbRoleSkin.Get(m_listRoleSkin.get_Item(i).id);
			if (roleSkin == null)
			{
				CSnapLogInstance.Error($"这个id不存在 ：{m_listRoleSkin.get_Item(i).id}");
				return false;
			}
			if (m_listRoleSkin.get_Item(i).isNew && roleSkin.RoleId == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public string GetRoleNameBySkinId(int roleSkinId)
	{
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinId);
		if (roleSkin == null)
		{
			return "";
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleSkin.RoleId);
		if (roleBaseConfig == null)
		{
			return "";
		}
		if (LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.Name.Value, out var value))
		{
			return value;
		}
		return "";
	}

	public void ChangeRoleSkinScreenVideo(int skinId, string windowName)
	{
		if (skinId == 0)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type.Lobby, windowName);
			return;
		}
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
		if (roleSkin == null || roleSkin.VideoId == 0)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type.Lobby, windowName);
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByVideoId(E_LobbyScene_Type.Lobby, roleSkin.VideoId);
		}
	}

	public Dictionary<int, List<int>> GetRoleSkinCollectInfo(int roleId)
	{
		Dictionary<int, List<int>> dictionary = CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		List<cfg.common.RoleSkin> dataList = PbConfigManager.GetTables().TbRoleSkin.DataList;
		if (PbConfigManager.GetTables().TbRoleBase.Get(roleId) == null)
		{
			return dictionary;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			cfg.common.RoleSkin roleSkin = dataList.get_Item(i);
			if (roleSkin.RoleId == roleId && roleSkin.ListNum != 0)
			{
				int quality = roleSkin.Quality;
				if (!dictionary.ContainsKey(quality))
				{
					dictionary.set_Item(quality, CollectionPool<List<int>, int>.Get());
					dictionary.get_Item(quality).Add(0);
					dictionary.get_Item(quality).Add(0);
				}
				if (m_DicRoleSkinMap.ContainsKey(roleSkin.Id))
				{
					dictionary.get_Item(quality).get_Item(0)++;
				}
				dictionary.get_Item(quality).get_Item(1)++;
			}
		}
		return dictionary;
	}

	public List<SortSkinData> GetWeaponSkinList(int roleId, int usingWeaponSkinId = 0)
	{
		List<SortSkinData> list = new List<SortSkinData>();
		List<cfg.common.WeaponSkin> dataList = PbConfigManager.GetTables().TbWeaponSkin.DataList;
		ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (usingWeaponSkinId == 0)
		{
			usingWeaponSkinId = role.usingWeaponSkin;
		}
		foreach (cfg.common.WeaponSkin item in dataList)
		{
			if (item.WeaponId == roleBaseConfig.InitEquip.get_Item(0) && HasWeaponSkin(item.Id) && GetWeaponSkin(item.Id).IsOwned())
			{
				list.Add(new SortSkinData(item.Id, item.ListNum, bOwned: true, usingWeaponSkinId == item.Id));
			}
		}
		list.Sort(SortSkin_IsUsing);
		return list;
	}

	public bool IsDefaultWeaponSkin(int weaponSkinId)
	{
		cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
		if (weaponSkin == null)
		{
			return false;
		}
		return weaponSkinId == weaponSkin.WeaponId;
	}

	public bool HasWeaponSkin(int weaponSkinId)
	{
		int roleIDByWeaponSkin = GetRoleIDByWeaponSkin(weaponSkinId);
		if (roleIDByWeaponSkin == 0)
		{
			return false;
		}
		return HasWeaponSkin(weaponSkinId, roleIDByWeaponSkin);
	}

	public bool HasWeaponSkinByItemId(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		int param = itemsBase.Param1;
		if (PbConfigManager.GetTables().TbWeaponSkin.Get(param) == null)
		{
			return false;
		}
		int roleIDByWeaponSkin = GetRoleIDByWeaponSkin(param);
		if (roleIDByWeaponSkin == 0)
		{
			return false;
		}
		return HasWeaponSkin(param, roleIDByWeaponSkin);
	}

	public bool HasWeaponSkin(int weaponSkinId, int roleId)
	{
		foreach (WeaponSkinData item in m_listWeaponSkin)
		{
			if (item.id == weaponSkinId)
			{
				ModelRole model = ModelFacade4All.GetModel<ModelRole>();
				RoleInfo role;
				return !IsDefaultWeaponSkin(weaponSkinId) || model.TryGetRole(roleId, out role);
			}
		}
		return false;
	}

	public bool HasWeaponSkinNoDefaultByItemId(int itemId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			return false;
		}
		int param = itemsBase.Param1;
		return HasWeaponSkinNoDefault(param);
	}

	public bool HasWeaponSkinNoDefault(int weaponSkinId)
	{
		foreach (WeaponSkinData item in m_listWeaponSkin)
		{
			if (item.id == weaponSkinId && item.IsOwned())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsWeaponSkinVariantUnlock(int weaponSkinId, int variantId)
	{
		foreach (WeaponSkinData item in m_listWeaponSkin)
		{
			if (item.id != weaponSkinId)
			{
				continue;
			}
			foreach (WeaponSkinVariantData fixVariant in item.fixVariantList)
			{
				_ = fixVariant;
				if (item.id == variantId)
				{
					return true;
				}
			}
			foreach (WeaponSkinVariantData randomVariant in item.randomVariantList)
			{
				if (randomVariant.variantId == variantId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void GetSkinVariantList(int skinId, ref List<WeaponVariantData> list, bool onlyOwned = false)
	{
		WeaponSkinData weaponSkin = ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(skinId);
		if (weaponSkin != null)
		{
			weaponSkin.GetSkinVariantList(ref list, onlyOwned);
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		cfg.common.WeaponSkin weaponSkin2 = tables.TbWeaponSkin.Get(skinId);
		foreach (int variant in weaponSkin2.VariantList)
		{
			cfg.common.WeaponSkinVariant weaponSkinVariant = tables.TbWeaponSkinVariant.Get(variant);
			WeaponVariantData weaponVariantData = new WeaponVariantData();
			weaponVariantData.tbVariant = weaponSkinVariant;
			weaponVariantData.variantType = weaponSkinVariant.Type;
			if (weaponSkinVariant.Type == 0)
			{
				bool flag = false;
				if (weaponSkin == null)
				{
					weaponVariantData.variantIdx = 0;
				}
				else
				{
					for (int i = 0; i < weaponSkin.fixVariantList.Count; i++)
					{
						if (weaponSkin.fixVariantList.get_Item(i).variantId == variant)
						{
							flag = true;
							weaponVariantData.variantIdx = i;
						}
					}
				}
				weaponVariantData.weaponId = skinId;
				weaponVariantData.bUnlock = (weaponSkin != null) & flag;
				list.Add(weaponVariantData);
			}
			else
			{
				if (weaponSkinVariant.Type != 1)
				{
					continue;
				}
				if (weaponSkin == null)
				{
					for (int j = 0; j < weaponSkin2.RandomVariantNum; j++)
					{
						weaponVariantData.bUnlock = false;
						weaponVariantData.variantPlan.Clear();
					}
				}
				else
				{
					for (int k = 0; k < weaponSkin2.RandomVariantNum; k++)
					{
						if (k < weaponSkin.randomVariantList.Count)
						{
							weaponVariantData.bUnlock = true;
							weaponVariantData.variantPlan.Clear();
							weaponVariantData.variantPlan.AddRange(weaponSkin.randomVariantList.get_Item(k).variantPlan);
							weaponVariantData.variantIdx = k;
						}
					}
				}
				weaponVariantData.weaponId = skinId;
				list.Add(weaponVariantData);
			}
		}
	}

	public WeaponVariantData GetSkinVariantData(int skinId, int variantId)
	{
		WeaponSkinData weaponSkin = ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(skinId);
		Tables tables = PbConfigManager.GetTables();
		cfg.common.WeaponSkin weaponSkin2 = tables.TbWeaponSkin.Get(skinId);
		cfg.common.WeaponSkinVariant weaponSkinVariant = tables.TbWeaponSkinVariant.Get(variantId);
		WeaponVariantData weaponVariantData = new WeaponVariantData();
		weaponVariantData.tbVariant = weaponSkinVariant;
		weaponVariantData.variantType = weaponSkinVariant.Type;
		if (weaponSkinVariant.Type == 0)
		{
			bool flag = false;
			if (weaponSkin == null)
			{
				weaponVariantData.variantIdx = 0;
			}
			else
			{
				for (int i = 0; i < weaponSkin.fixVariantList.Count; i++)
				{
					if (weaponSkin.fixVariantList.get_Item(i).variantId == variantId)
					{
						flag = true;
						weaponVariantData.variantIdx = i;
					}
				}
			}
			weaponVariantData.weaponId = skinId;
			weaponVariantData.bUnlock = (weaponSkin != null) & flag;
		}
		else if (weaponSkinVariant.Type == 1)
		{
			if (weaponSkin == null)
			{
				for (int j = 0; j < weaponSkin2.RandomVariantNum; j++)
				{
					weaponVariantData.bUnlock = false;
					weaponVariantData.variantPlan.Clear();
				}
			}
			else
			{
				for (int k = 0; k < weaponSkin2.RandomVariantNum; k++)
				{
					if (k < weaponSkin.randomVariantList.Count)
					{
						weaponVariantData.bUnlock = true;
						weaponVariantData.variantPlan.Clear();
						weaponVariantData.variantPlan.AddRange(weaponSkin.randomVariantList.get_Item(k).variantPlan);
						weaponVariantData.variantIdx = k;
					}
				}
			}
			weaponVariantData.weaponId = skinId;
		}
		return weaponVariantData;
	}

	public WeaponSkinData GetWeaponSkin(int skinId)
	{
		foreach (WeaponSkinData item in m_listWeaponSkin)
		{
			if (item.id == skinId)
			{
				return item;
			}
		}
		return null;
	}

	public bool IsWeaponSkinInTrial(int skinId, int variantId = 0)
	{
		return GetWeaponSkin(skinId)?.IsWeaponSkinInTrial(variantId) ?? false;
	}

	public string GetWeaponSkinTrialTime(int skinId, int variantid = 0)
	{
		return GetWeaponSkin(skinId)?.GetWeaponSkinExpiredString(variantid);
	}

	public string GetWeaponSkinTrialAddedTime(int skinId, int variantId = 0)
	{
		return GetWeaponSkin(skinId)?.GetWeaponSkinTrialAddedTimeString(variantId);
	}

	public int GetRoleIDByWeaponSkin(int weaponSkinId)
	{
		cfg.common.WeaponSkin tbWeaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.DataList.Find((RoleBaseConfig r) => r.InitEquip.get_Item(0) == tbWeaponSkin.WeaponId);
		if (roleBaseConfig == null)
		{
			roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.DataList.Find((RoleBaseConfig r) => r.InitEquip2 == tbWeaponSkin.WeaponId);
		}
		return roleBaseConfig?.Id ?? 0;
	}

	public string GetRoleNameByWeaponId(int weaponSkinId)
	{
		int roleIDByWeaponSkin = GetRoleIDByWeaponSkin(weaponSkinId);
		if (roleIDByWeaponSkin == 0)
		{
			return "";
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleIDByWeaponSkin);
		if (roleBaseConfig == null)
		{
			return "";
		}
		if (LocalizationManager.Instance.TryGetLanguage((ulong)roleBaseConfig.Name.Value, out var value))
		{
			return value;
		}
		return "";
	}

	public string GetWeaponSkinFullName(int weaponSkinId)
	{
		string roleNameByWeaponId = GetRoleNameByWeaponId(weaponSkinId);
		string roleCombine = GetRoleCombine();
		cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
		if (weaponSkin == null)
		{
			return "";
		}
		if (!weaponSkin.Name.HasValue || !LocalizationManager.Instance.TryGetLanguage((ulong)weaponSkin.Name.Value, out var value))
		{
			return roleNameByWeaponId;
		}
		if (!roleNameByWeaponId.Equals(""))
		{
			return roleNameByWeaponId + roleCombine + value;
		}
		return value;
	}

	public string GetRoleSkinFullName(int roleSkinId)
	{
		string roleNameBySkinId = GetRoleNameBySkinId(roleSkinId);
		string roleCombine = GetRoleCombine();
		cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(roleSkinId);
		if (roleSkin == null)
		{
			return "";
		}
		if (!roleSkin.Name.HasValue || !LocalizationManager.Instance.TryGetLanguage((ulong)roleSkin.Name.Value, out var value))
		{
			return roleNameBySkinId;
		}
		if (!roleNameBySkinId.Equals(""))
		{
			return roleNameBySkinId + roleCombine + value;
		}
		return value;
	}

	private string GetRoleCombine()
	{
		if (LocalizationManager.Instance.TryGetLanguage(110002uL, out var value))
		{
			return value;
		}
		return "";
	}

	public bool CheckRoleWeaponIsNew(int skinId)
	{
		for (int i = 0; i < m_listWeaponSkin.Count; i++)
		{
			if (skinId == m_listWeaponSkin.get_Item(i).id)
			{
				return m_listWeaponSkin.get_Item(i).isNew;
			}
		}
		return false;
	}

	public bool CheckWeaponSkinHasNew(int roleId)
	{
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			CSnapLogInstance.Error($"Error: TbRoleBase can't find {roleId}. ");
			return false;
		}
		for (int i = 0; i < m_listWeaponSkin.Count; i++)
		{
			cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(m_listWeaponSkin.get_Item(i).id);
			if (weaponSkin == null)
			{
				CSnapLogInstance.Error($"Error: TbWeaponSkin can't find {m_listWeaponSkin.get_Item(i).id}. ");
			}
			else if (weaponSkin.WeaponId == roleBaseConfig.InitEquip.get_Item(0) && m_listWeaponSkin.get_Item(i).isNew)
			{
				return true;
			}
		}
		return false;
	}

	public int GetWeaponSkinVariantToItemId(int skinId, int variantid)
	{
		WeaponSkinData weaponSkin = GetWeaponSkin(skinId);
		if (weaponSkin != null && weaponSkin.GetWeaponVariantData(variantid) != null)
		{
			return weaponSkin.GetWeaponVariantData(variantid).GetItemId();
		}
		if (!_tbItemOfSkinVariant.ContainsKey((skinId, variantid)))
		{
			CSnapLogInstance.Error($"没有找到相关的itemid，skinId：{skinId}  variantid：{variantid}");
			return 0;
		}
		return _tbItemOfSkinVariant.get_Item((skinId, variantid));
	}

	public bool CheckItemType(int type)
	{
		if ((uint)(type - 105) <= 1u || type == 110)
		{
			return true;
		}
		return false;
	}

	public int GetSkinAttrNameId(int propertyId)
	{
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(propertyId);
		return gameConst?.IntArray.get_Item(gameConst.IntArray.Count - 1) ?? 0;
	}

	public void ChangeScreenVideo(int skinType, int skinId, string windowName)
	{
		Debug.Log("role change video " + skinId);
		switch (skinType)
		{
		case 0:
			ChangeRoleSkinScreenVideo(skinId, windowName);
			break;
		case 1:
			ChangeWeaponSkinScreenVideo(skinId, windowName);
			break;
		}
	}

	public void ChangeWeaponSkinScreenVideo(int skinId, string windowName)
	{
		if (skinId == 0)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type.Lobby, windowName);
			return;
		}
		cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(skinId);
		if (weaponSkin == null || weaponSkin.VideoId == 0)
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByScreenId(E_LobbyScene_Type.Lobby, windowName);
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelLobby>().SwitchScenePrefabVideoByVideoId(E_LobbyScene_Type.Lobby, weaponSkin.VideoId);
		}
	}

	public (int, int) GetWeaponSkinNum(int roleId)
	{
		int num = 0;
		int num2 = 0;
		List<cfg.common.WeaponSkin> dataList = PbConfigManager.GetTables().TbWeaponSkin.DataList;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			return (num, num2);
		}
		int num3 = roleBaseConfig.InitEquip.get_Item(0);
		for (int i = 0; i < dataList.Count; i++)
		{
			cfg.common.WeaponSkin weaponSkin = dataList.get_Item(i);
			if (weaponSkin.WeaponId == num3 && weaponSkin.Id != weaponSkin.WeaponId)
			{
				num2++;
			}
		}
		foreach (WeaponSkinData item in m_listWeaponSkin)
		{
			cfg.common.WeaponSkin weaponSkin2 = PbConfigManager.GetTables().TbWeaponSkin.Get(item.id);
			if (weaponSkin2.WeaponId == num3 && item.IsOwned() && weaponSkin2.Id != weaponSkin2.WeaponId)
			{
				num++;
			}
		}
		return (num, num2);
	}

	public Dictionary<int, List<int>> GetWeaponSkinCollectInfo(int roleId)
	{
		Dictionary<int, List<int>> dictionary = CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		List<cfg.common.WeaponSkin> dataList = PbConfigManager.GetTables().TbWeaponSkin.DataList;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			return dictionary;
		}
		int num = roleBaseConfig.InitEquip.get_Item(0);
		for (int i = 0; i < dataList.Count; i++)
		{
			cfg.common.WeaponSkin weaponSkin = dataList.get_Item(i);
			if (weaponSkin.WeaponId == num && weaponSkin.ListNum != 0)
			{
				int quality = weaponSkin.Quality;
				if (!dictionary.ContainsKey(quality))
				{
					dictionary.set_Item(quality, CollectionPool<List<int>, int>.Get());
					dictionary.get_Item(quality).Add(0);
					dictionary.get_Item(quality).Add(0);
				}
				if (m_DicWeaponSkinMap.ContainsKey(weaponSkin.Id))
				{
					dictionary.get_Item(quality).get_Item(0)++;
				}
				dictionary.get_Item(quality).get_Item(1)++;
			}
		}
		return dictionary;
	}

	public List<cfg.common.RoleSkin> GetRoleSkinCfgList(int roleId = 0)
	{
		if (roleId == 0)
		{
			return PbConfigManager.GetTables().TbRoleSkin.DataList.Where((cfg.common.RoleSkin cfg) => cfg.ListNum != 0).ToList();
		}
		return PbConfigManager.GetTables().TbRoleSkin.DataList.Where((cfg.common.RoleSkin cfg) => cfg.RoleId == roleId && cfg.ListNum != 0).ToList();
	}

	public List<cfg.common.WeaponSkin> GetWeaponSkinCfgList(int roleId = 0)
	{
		if (roleId == 0)
		{
			return PbConfigManager.GetTables().TbWeaponSkin.DataList.Where((cfg.common.WeaponSkin cfg) => cfg.ListNum != 0).ToList();
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		int initWeaponId = roleBaseConfig.InitEquip.get_Item(0);
		return PbConfigManager.GetTables().TbWeaponSkin.DataList.Where((cfg.common.WeaponSkin cfg) => cfg.WeaponId == initWeaponId && cfg.ListNum != 0).ToList();
	}

	public void TempRefreshAllRoleRedDot()
	{
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewRoleNum_Mul, data.Id);
		}
	}

	public void On_CS_GetUserSkin()
	{
		CS_GetUserSkin cS_GetUserSkin = GenericPool<CS_GetUserSkin>.Get();
		NetManager.Instance.Send(cS_GetUserSkin);
		GenericPool<CS_GetUserSkin>.Release(cS_GetUserSkin, collectionCheck: false);
	}

	public void On_CS_SwitchRoleSkin(int roleId, int skinId)
	{
		CS_SwitchRoleSkin cS_SwitchRoleSkin = GenericPool<CS_SwitchRoleSkin>.Get();
		cS_SwitchRoleSkin.RoleId = roleId;
		cS_SwitchRoleSkin.SkinId = skinId;
		NetManager.Instance.Send(cS_SwitchRoleSkin);
		GenericPool<CS_SwitchRoleSkin>.Release(cS_SwitchRoleSkin, collectionCheck: false);
		changeSkinBySend = true;
	}

	public void On_CS_RoleSkinSetBreaking(int skinId, bool isBreaking)
	{
		CS_RoleSkinSetBreaking cS_RoleSkinSetBreaking = GenericPool<CS_RoleSkinSetBreaking>.Get();
		cS_RoleSkinSetBreaking.SkinId = skinId;
		cS_RoleSkinSetBreaking.IsBreaking = isBreaking;
		NetManager.Instance.Send(cS_RoleSkinSetBreaking);
		GenericPool<CS_RoleSkinSetBreaking>.Release(cS_RoleSkinSetBreaking, collectionCheck: false);
	}

	public void On_CS_SwitchWeaponSkin(int roleId, int skinId)
	{
		CS_SwitchWeaponSkin cS_SwitchWeaponSkin = GenericPool<CS_SwitchWeaponSkin>.Get();
		cS_SwitchWeaponSkin.RoleId = roleId;
		cS_SwitchWeaponSkin.SkinId = skinId;
		NetManager.Instance.Send(cS_SwitchWeaponSkin);
		GenericPool<CS_SwitchWeaponSkin>.Release(cS_SwitchWeaponSkin, collectionCheck: false);
		changeWeaponBySend = true;
	}

	public void On_CS_LookRoleSkin(int skinId)
	{
		for (int i = 0; i < m_listRoleSkin.Count; i++)
		{
			if (skinId == m_listRoleSkin.get_Item(i).id && m_listRoleSkin.get_Item(i).isNew)
			{
				m_listRoleSkin.get_Item(i).isNew = false;
				CS_LookRoleSkin cS_LookRoleSkin = GenericPool<CS_LookRoleSkin>.Get();
				cS_LookRoleSkin.SkinId = skinId;
				NetManager.Instance.Send(cS_LookRoleSkin);
				GenericPool<CS_LookRoleSkin>.Release(cS_LookRoleSkin, collectionCheck: false);
				Signals.Get<UpdateSkinRedDotSignal>().Dispatch(skinId);
			}
		}
		TempRefreshAllRoleRedDot();
	}

	public void On_CS_LookWeaponSkin(int skinId)
	{
		for (int i = 0; i < m_listWeaponSkin.Count; i++)
		{
			if (skinId == m_listWeaponSkin.get_Item(i).id && m_listWeaponSkin.get_Item(i).isNew)
			{
				m_listWeaponSkin.get_Item(i).isNew = false;
				CS_LookWeaponSkin cS_LookWeaponSkin = GenericPool<CS_LookWeaponSkin>.Get();
				cS_LookWeaponSkin.SkinId = skinId;
				NetManager.Instance.Send(cS_LookWeaponSkin);
				GenericPool<CS_LookWeaponSkin>.Release(cS_LookWeaponSkin, collectionCheck: false);
				Signals.Get<UpdateSkinRedDotSignal>().Dispatch(skinId);
			}
		}
		TempRefreshAllRoleRedDot();
	}

	public void On_CS_ChoiceVariantWeaponSkin(int index, bool bReplace, int replaceIndex, int skinId, int[] variantPlan)
	{
		CS_ChoiceVariantWeaponSkin cS_ChoiceVariantWeaponSkin = GenericPool<CS_ChoiceVariantWeaponSkin>.Get();
		cS_ChoiceVariantWeaponSkin.Index = index;
		cS_ChoiceVariantWeaponSkin.IsReplace = bReplace;
		cS_ChoiceVariantWeaponSkin.ReplacesIdx = replaceIndex;
		NetManager.Instance.Send(cS_ChoiceVariantWeaponSkin);
		if (cS_ChoiceVariantWeaponSkin.IsReplace)
		{
			m_replaceSkinId = skinId;
			m_replaceIndex = replaceIndex;
			m_replaceVariantPlan = variantPlan;
		}
		else
		{
			m_replaceSkinId = 0;
			m_replaceIndex = 0;
			m_replaceVariantPlan = null;
		}
		GenericPool<CS_ChoiceVariantWeaponSkin>.Release(cS_ChoiceVariantWeaponSkin);
	}

	public void On_CS_UseVariantWeaponSkin(int weaponId, int index, int type)
	{
		CS_UseVariantWeaponSkin cS_UseVariantWeaponSkin = GenericPool<CS_UseVariantWeaponSkin>.Get();
		cS_UseVariantWeaponSkin.WeaponId = (m_replaceVariantWeaponId = weaponId);
		cS_UseVariantWeaponSkin.VariantIdx = index;
		cS_UseVariantWeaponSkin.VariantType = type;
		NetManager.Instance.Send(cS_UseVariantWeaponSkin);
		GenericPool<CS_UseVariantWeaponSkin>.Release(cS_UseVariantWeaponSkin);
	}

	public void On_CS_WeaponSkinSynthesis(int skinId)
	{
		CS_WeaponSkinSynthesis cS_WeaponSkinSynthesis = GenericPool<CS_WeaponSkinSynthesis>.Get();
		cS_WeaponSkinSynthesis.SkinId = skinId;
		NetManager.Instance.Send(cS_WeaponSkinSynthesis);
	}

	private void On_SC_GetUserSkin(IMessage iMsg)
	{
		if (!(iMsg is SC_GetUserSkin sC_GetUserSkin))
		{
			CSnapLogInstance.Error("SC_GetUserSkin Error");
			return;
		}
		ResetSkinList();
		foreach (ProtoObject.RoleSkin roleSkin in sC_GetUserSkin.RoleSkins)
		{
			RoleSkinData roleSkinData = RoleSkin2SkinData(roleSkin);
			roleSkinData.isShow = true;
			m_listRoleSkin.Add(roleSkinData);
			m_DicRoleSkinMap.set_Item(roleSkinData.id, m_listRoleSkin.Count - 1);
		}
		foreach (ProtoObject.WeaponSkin weaponSkin in sC_GetUserSkin.WeaponSkins)
		{
			WeaponSkinData weaponSkinData = WeaponSkin2SkinData(weaponSkin);
			weaponSkinData.isShow = true;
			m_listWeaponSkin.Add(weaponSkinData);
			m_DicWeaponSkinMap.set_Item(weaponSkinData.id, m_listWeaponSkin.Count - 1);
		}
		for (int i = 0; i < sC_GetUserSkin.WeaponVariantTempList.Count; i++)
		{
			WeaponSkinVariantData weaponSkinVariantData = WeaponSkinVariant2SkinData(sC_GetUserSkin.WeaponVariantTempList.get_Item(i));
			weaponSkinVariantData.isShow = true;
			m_listWeaponVariantTemp.Add(weaponSkinVariantData);
		}
		TempRefreshAllRoleRedDot();
	}

	private void On_SC_NotifyRoleSkin(IMessage iMsg = null)
	{
		if (!(iMsg is SC_NotifyRoleSkin sC_NotifyRoleSkin))
		{
			CSnapLogInstance.Error("SC_NotifyRoleSkin Error");
			return;
		}
		RoleSkinData roleSkinData = RoleSkin2SkinData(sC_NotifyRoleSkin.RoleSkin);
		bool flag = false;
		for (int i = 0; i < m_listRoleSkin.Count; i++)
		{
			if (m_listRoleSkin.get_Item(i).id == roleSkinData.id)
			{
				RoleSkinData roleSkinData2 = m_listRoleSkin.get_Item(i);
				roleSkinData.isShow = roleSkinData2.isShow;
				if (roleSkinData2.IsInTrial() && roleSkinData.IsInTrial())
				{
					flag = true;
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(roleSkinData.GetAddedTimeTips());
					m_listRoleSkin.set_Item(i, roleSkinData);
				}
				else
				{
					m_listRoleSkin.RemoveAt(i);
					m_DicRoleSkinMap.Remove(roleSkinData.id);
				}
				break;
			}
		}
		if (!flag)
		{
			m_listRoleSkin.Add(roleSkinData);
			m_DicRoleSkinMap.set_Item(roleSkinData.id, m_listRoleSkin.Count - 1);
		}
		TempRefreshAllRoleRedDot();
	}

	private void On_SC_NotifyWeaponSkin(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyWeaponSkin sC_NotifyWeaponSkin))
		{
			CSnapLogInstance.Error("SC_NotifyWeaponSkin Error");
			return;
		}
		WeaponSkinData weaponSkinData = WeaponSkin2SkinData(sC_NotifyWeaponSkin.WeaponSkin);
		for (int num = m_listWeaponSkin.Count - 1; num > 0; num--)
		{
			if (m_listWeaponSkin.get_Item(num).id == weaponSkinData.id)
			{
				WeaponSkinData weaponSkinData2 = m_listWeaponSkin.get_Item(num);
				weaponSkinData.isShow = weaponSkinData2.isShow;
				cfg.common.WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinData.id);
				if (IsWeaponSkinInTrial(weaponSkinData2.id) && weaponSkinData.IsWeaponSkinInTrial() && weaponSkin.VariantList.Count == 0)
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(weaponSkinData.GetAddedTimeTips());
				}
				m_listWeaponSkin.RemoveAt(num);
				m_DicWeaponSkinMap.Remove(weaponSkinData.id);
				break;
			}
		}
		m_listWeaponSkin.Add(weaponSkinData);
		m_DicWeaponSkinMap.set_Item(weaponSkinData.id, m_listWeaponSkin.Count - 1);
		TempRefreshAllRoleRedDot();
	}

	private void On_SC_NotifyVariantWeaponSkin(IMessage iMsg)
	{
		SC_NotifyVariantWeaponSkin sC_NotifyVariantWeaponSkin = iMsg as SC_NotifyVariantWeaponSkin;
		WeaponSkinVariantData weaponSkinVariantData = WeaponSkinVariant2SkinData(sC_NotifyVariantWeaponSkin.Variant);
		if (sC_NotifyVariantWeaponSkin.IsReplace)
		{
			m_listWeaponVariantTemp.Add(weaponSkinVariantData);
			CheckWeaponVariantTempList();
			return;
		}
		cfg.common.WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(sC_NotifyVariantWeaponSkin.Variant.Id);
		WeaponSkinData weaponSkin = GetWeaponSkin(sC_NotifyVariantWeaponSkin.SkinId);
		if (weaponSkinVariant.Type == 0)
		{
			bool flag = false;
			WeaponSkinVariantData weaponSkinVariantData2 = new WeaponSkinVariantData();
			int index = -1;
			for (int i = 0; i < weaponSkin.fixVariantList.Count; i++)
			{
				WeaponSkinVariantData weaponSkinVariantData3 = weaponSkin.fixVariantList.get_Item(i);
				if (weaponSkinVariantData3.variantId == sC_NotifyVariantWeaponSkin.Variant.Id)
				{
					flag = true;
					weaponSkinVariantData2 = weaponSkinVariantData3;
					weaponSkinVariantData.isShow = weaponSkinVariantData2.isShow;
					index = i;
				}
			}
			if (flag)
			{
				if (weaponSkinVariantData2.IsInTrial() && weaponSkinVariantData.IsInTrial())
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(weaponSkinVariantData.GetAddedTimeTips());
					weaponSkin.fixVariantList.set_Item(index, weaponSkinVariantData);
				}
				else
				{
					m_listWeaponVariantTemp.Add(weaponSkinVariantData);
					CheckWeaponVariantTempList();
				}
				return;
			}
			weaponSkin.fixVariantList.Add(weaponSkinVariantData);
		}
		else if (weaponSkinVariant.Type == 1)
		{
			weaponSkin.randomVariantList.Add(weaponSkinVariantData);
			_ = weaponSkin.randomVariantList.Count;
		}
		weaponSkin.queueShowVariant.Enqueue(weaponSkinVariantData.variantId);
	}

	private void On_SC_SwitchRoleSkin(IMessage iMsg)
	{
		SC_SwitchRoleSkin sC_SwitchRoleSkin = iMsg as SC_SwitchRoleSkin;
		if (sC_SwitchRoleSkin.ErrorCode != 0)
		{
			if (changeSkinBySend)
			{
				MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_SwitchRoleSkin.ErrorCode);
			}
			changeSkinBySend = false;
			return;
		}
		if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(sC_SwitchRoleSkin.RoleId, out var role))
		{
			role.usingSkin = sC_SwitchRoleSkin.SkinId;
			Signals.Get<SwitchRoleSkinSignal>().Dispatch(sC_SwitchRoleSkin.RoleId, sC_SwitchRoleSkin.SkinId);
			if (PbConfigManager.GetTables().TbRoleSkin.Get(sC_SwitchRoleSkin.SkinId) != null && changeSkinBySend)
			{
				ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
				if (model == null || !model.IsInBattleBanPick)
				{
					string roleSkinFullName = GetRoleSkinFullName(sC_SwitchRoleSkin.SkinId);
					string value = "";
					if (LocalizationManager.Instance.TryGetLanguage(836uL, out value))
					{
						MonoSingleton<UIViewManager>.Instance.ShowMessageTips(string.Format(value, roleSkinFullName));
					}
				}
			}
		}
		changeSkinBySend = false;
	}

	private void On_SC_SwitchWeaponSkin(IMessage iMsg)
	{
		SC_SwitchWeaponSkin sC_SwitchWeaponSkin = iMsg as SC_SwitchWeaponSkin;
		if (sC_SwitchWeaponSkin.ErrorCode != 0)
		{
			if (changeWeaponBySend)
			{
				MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_SwitchWeaponSkin.ErrorCode);
			}
			changeWeaponBySend = false;
			return;
		}
		if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(sC_SwitchWeaponSkin.RoleId, out var role))
		{
			role.usingWeaponSkin = sC_SwitchWeaponSkin.SkinId;
			Signals.Get<SwitchWeaponSkinSignal>().Dispatch(sC_SwitchWeaponSkin.RoleId, sC_SwitchWeaponSkin.SkinId);
			if (PbConfigManager.GetTables().TbWeaponSkin.Get(sC_SwitchWeaponSkin.SkinId) != null && changeWeaponBySend)
			{
				ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
				if (model == null || !model.IsInBattleBanPick)
				{
					string weaponSkinFullName = GetWeaponSkinFullName(sC_SwitchWeaponSkin.SkinId);
					string value = "";
					if (LocalizationManager.Instance.TryGetLanguage(836uL, out value))
					{
						MonoSingleton<UIViewManager>.Instance.ShowMessageTips(string.Format(value, weaponSkinFullName));
					}
				}
			}
		}
		changeWeaponBySend = false;
	}

	private void On_SC_UseVariantWeaponSkin(IMessage iMsg)
	{
		SC_UseVariantWeaponSkin sC_UseVariantWeaponSkin = iMsg as SC_UseVariantWeaponSkin;
		if (sC_UseVariantWeaponSkin.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_UseVariantWeaponSkin.ErrorCode);
			return;
		}
		WeaponSkinData weaponSkin = GetWeaponSkin(m_replaceVariantWeaponId);
		weaponSkin.useVariantIdx = sC_UseVariantWeaponSkin.VariantIdx;
		weaponSkin.useVariantType = sC_UseVariantWeaponSkin.VariantType;
		Signals.Get<SwitchWeaponSkinVariantSignal>().Dispatch();
	}

	private void On_SC_ChoiceVariantWeaponSkin(IMessage imsg)
	{
		SC_ChoiceVariantWeaponSkin sC_ChoiceVariantWeaponSkin = imsg as SC_ChoiceVariantWeaponSkin;
		if (sC_ChoiceVariantWeaponSkin.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ChoiceVariantWeaponSkin.ErrorCode);
			return;
		}
		ResetWeaponTempList();
		foreach (ProtoObject.WeaponSkinVariant weaponVariantTemp in sC_ChoiceVariantWeaponSkin.WeaponVariantTempList)
		{
			if (m_replaceSkinId != weaponVariantTemp.WeaponId || !m_replaceVariantPlan.SequenceEqual(weaponVariantTemp.CodeList))
			{
				WeaponSkinVariantData item = WeaponSkinVariant2SkinData(weaponVariantTemp);
				m_listWeaponVariantTemp.Add(item);
			}
		}
		if (m_replaceSkinId != 0)
		{
			WeaponSkinVariantData weaponSkinVariantData = GetWeaponSkin(m_replaceSkinId).randomVariantList.get_Item(m_replaceIndex);
			weaponSkinVariantData.variantPlan.Clear();
			weaponSkinVariantData.variantPlan.AddRange(m_replaceVariantPlan);
		}
	}

	private void On_SC_WeaponSkinSynthesis(IMessage imsg)
	{
		SC_WeaponSkinSynthesis sC_WeaponSkinSynthesis = imsg as SC_WeaponSkinSynthesis;
		if (sC_WeaponSkinSynthesis.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_WeaponSkinSynthesis.ErrorCode);
			return;
		}
		WeaponSkinData weaponSkinData = WeaponSkin2SkinData(sC_WeaponSkinSynthesis.WeaponSkin);
		m_listWeaponSkin.Add(weaponSkinData);
		m_DicWeaponSkinMap.set_Item(weaponSkinData.id, m_listWeaponSkin.Count - 1);
		Signals.Get<UpdateWeaponSkinAddSignal>().Dispatch(weaponSkinData.id);
	}

	private void On_SC_NotifyExpireSkin(IMessage iMsg = null)
	{
		if (!(iMsg is SC_NotifyExpireSkin sC_NotifyExpireSkin))
		{
			return;
		}
		if (sC_NotifyExpireSkin.RoleSkinIds.Count > 0)
		{
			for (int i = 0; i < sC_NotifyExpireSkin.RoleSkinIds.Count; i++)
			{
				for (int j = 0; j < m_listRoleSkin.Count; j++)
				{
					if (m_listRoleSkin.get_Item(j).id == sC_NotifyExpireSkin.RoleSkinIds.get_Item(i))
					{
						m_DicRoleSkinMap.Remove(m_listRoleSkin.get_Item(j).id);
						m_listRoleSkin.get_Item(j).SetTrialExpired();
						m_listRoleSkin.RemoveAt(j);
						int num = sC_NotifyExpireSkin.RoleSkinIds.get_Item(i);
						cfg.common.RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(num);
						if (roleSkin != null)
						{
							Signals.Get<RoleTrialExpiredSignal>().Dispatch(new RoleExpiredData(roleSkin.RoleId, num, 0, 0, 0uL));
						}
					}
				}
			}
		}
		if (sC_NotifyExpireSkin.WeaponSkinIds.Count > 0)
		{
			for (int k = 0; k < sC_NotifyExpireSkin.WeaponSkinIds.Count; k++)
			{
				for (int num2 = m_listWeaponSkin.Count - 1; num2 > 0; num2--)
				{
					if (m_listWeaponSkin.get_Item(num2).id == sC_NotifyExpireSkin.WeaponSkinIds.get_Item(k).WeaponId)
					{
						WeaponSkinWithVariant weaponSkinWithVariant = sC_NotifyExpireSkin.WeaponSkinIds.get_Item(k);
						int roleIDByWeaponSkin = GetRoleIDByWeaponSkin(weaponSkinWithVariant.WeaponId);
						if (weaponSkinWithVariant.VariantId > 0)
						{
							m_listWeaponSkin.get_Item(num2).SetWeaponExpired(weaponSkinWithVariant.VariantId, weaponSkinWithVariant.Guid);
							if (!m_listWeaponSkin.get_Item(num2).IsWeaponSkinInTrial())
							{
								m_DicWeaponSkinMap.Remove(m_listWeaponSkin.get_Item(num2).id);
								m_listWeaponSkin.get_Item(num2).SetWeaponExpired(0, 0uL);
								m_listWeaponSkin.RemoveAt(num2);
							}
						}
						else
						{
							m_DicWeaponSkinMap.Remove(m_listWeaponSkin.get_Item(num2).id);
							m_listWeaponSkin.get_Item(num2).SetWeaponExpired(0, 0uL);
							m_listWeaponSkin.RemoveAt(num2);
						}
						Signals.Get<RoleTrialExpiredSignal>().Dispatch(new RoleExpiredData(roleIDByWeaponSkin, 0, weaponSkinWithVariant.WeaponId, weaponSkinWithVariant.VariantId, weaponSkinWithVariant.Guid));
						break;
					}
				}
			}
		}
		TempRefreshAllRoleRedDot();
	}

	private void On_SC_RoleSkinSetBreaking(IMessage imsg)
	{
		SC_RoleSkinSetBreaking sC_RoleSkinSetBreaking = imsg as SC_RoleSkinSetBreaking;
		if (sC_RoleSkinSetBreaking.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_RoleSkinSetBreaking.ErrorCode);
		}
		else
		{
			SetRoleSkinBreaking(sC_RoleSkinSetBreaking.SkinId, sC_RoleSkinSetBreaking.IsBreaking);
		}
	}

	private RoleSkinData RoleSkin2SkinData(ProtoObject.RoleSkin roleSkin)
	{
		RoleSkinData roleSkinData = GenericPool<RoleSkinData>.Get();
		roleSkinData.id = roleSkin.Id;
		roleSkinData.isNew = roleSkin.IsNew;
		roleSkinData.isBreaking = roleSkin.IsBreaking;
		roleSkinData.isShow = false;
		roleSkinData.SetTrialData(roleSkin.ExperienceCardId, roleSkin.ExpireTime, roleSkin.LastAddTime);
		return roleSkinData;
	}

	public WeaponSkinData WeaponSkin2SkinData(ProtoObject.WeaponSkin weaponSkin)
	{
		WeaponSkinData weaponSkinData = GenericPool<WeaponSkinData>.Get();
		weaponSkinData.id = weaponSkin.Id;
		weaponSkinData.isNew = weaponSkin.IsNew;
		weaponSkinData.isShow = false;
		cfg.common.WeaponSkin weaponSkin2 = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkin.Id);
		if (weaponSkin2 != null)
		{
			weaponSkinData.isVariantWeapon = weaponSkin2.VariantList != null && weaponSkin2.VariantList.Count > 0;
		}
		weaponSkinData.useVariantIdx = weaponSkin.VariantIdx;
		weaponSkinData.useVariantType = weaponSkin.VariantType;
		for (int i = 0; i < weaponSkin.FixVariantList.Count; i++)
		{
			weaponSkinData.fixVariantList.Add(WeaponSkinVariant2SkinData(weaponSkin.FixVariantList.get_Item(i)));
		}
		for (int j = 0; j < weaponSkin.RandomVariantList.Count; j++)
		{
			weaponSkinData.randomVariantList.Add(WeaponSkinVariant2SkinData(weaponSkin.RandomVariantList.get_Item(j)));
		}
		weaponSkinData.SetTrialData(weaponSkin.ExperienceCardId, weaponSkin.ExpireTime, weaponSkin.LastAddTime);
		return weaponSkinData;
	}

	private WeaponSkinVariantData WeaponSkinVariant2SkinData(ProtoObject.WeaponSkinVariant weaponSkin)
	{
		WeaponSkinVariantData weaponSkinVariantData = GenericPool<WeaponSkinVariantData>.Get();
		weaponSkinVariantData.variantId = weaponSkin.Id;
		weaponSkinVariantData.itemId = weaponSkin.ItemId;
		weaponSkinVariantData.variantPlan.Clear();
		weaponSkinVariantData.weaponId = weaponSkin.WeaponId;
		weaponSkinVariantData.variantPlan.Clear();
		weaponSkinVariantData.variantPlan.AddRange(weaponSkin.CodeList);
		weaponSkinVariantData.guid = weaponSkin.Guid;
		weaponSkinVariantData.isShow = false;
		weaponSkinVariantData.SetTrialData(weaponSkin.ExperienceCardId, weaponSkin.ExpireTime, weaponSkin.LastAddTime);
		return weaponSkinVariantData;
	}

	public WeaponSkinData WeaponSkinShow2WeaponSkinData(WeaponSkinShow weaponSkin)
	{
		if (weaponSkin == null)
		{
			return null;
		}
		WeaponSkinData weaponSkinData = GenericPool<WeaponSkinData>.Get();
		weaponSkinData.id = weaponSkin.Id;
		cfg.common.WeaponSkin weaponSkin2 = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkin.Id);
		if (weaponSkin2 != null)
		{
			weaponSkinData.isVariantWeapon = weaponSkin2.VariantList != null && weaponSkin2.VariantList.Count > 0;
		}
		weaponSkinData.useVariantIdx = weaponSkin.VariantIdx;
		weaponSkinData.useVariantType = weaponSkin.VariantType;
		for (int i = 0; i < weaponSkin.FixVariantList.Count; i++)
		{
			weaponSkinData.fixVariantList.Add(WeaponSkinVariant2SkinData(weaponSkin.FixVariantList.get_Item(i)));
		}
		for (int j = 0; j < weaponSkin.RandomVariantList.Count; j++)
		{
			weaponSkinData.randomVariantList.Add(WeaponSkinVariant2SkinData(weaponSkin.RandomVariantList.get_Item(j)));
		}
		return weaponSkinData;
	}

	private WeaponSkinVariantData WeaponSkinVariant2SkinData(WeaponSkinVariantShow weaponSkin)
	{
		WeaponSkinVariantData weaponSkinVariantData = GenericPool<WeaponSkinVariantData>.Get();
		weaponSkinVariantData.variantId = weaponSkin.Id;
		weaponSkinVariantData.itemId = weaponSkin.ItemId;
		weaponSkinVariantData.variantPlan.Clear();
		weaponSkinVariantData.weaponId = weaponSkin.WeaponId;
		weaponSkinVariantData.variantPlan.Clear();
		weaponSkinVariantData.variantPlan.AddRange(weaponSkin.CodeList);
		weaponSkinVariantData.guid = weaponSkin.Guid;
		return weaponSkinVariantData;
	}

	public void PopCheckWeaponVariantTempList()
	{
		if (m_listWeaponVariantTemp.Count != 0)
		{
			m_listWeaponVariantTemp.RemoveAt(0);
			CheckWeaponVariantTempList();
		}
	}

	private void CheckWeaponVariantTempList()
	{
		if (m_listWeaponVariantTemp.Count != 0)
		{
			WeaponSkinVariantData weaponSkinVariantData = m_listWeaponVariantTemp.get_Item(0);
			if (PbConfigManager.GetTables().TbWeaponSkinVariant.Get(weaponSkinVariantData.variantId).Type == 1)
			{
				UIWeaponVariantTransformData uIWeaponVariantTransformData = new UIWeaponVariantTransformData();
				uIWeaponVariantTransformData.weaponSkinId = weaponSkinVariantData.weaponId;
				uIWeaponVariantTransformData.id = weaponSkinVariantData.variantId;
				uIWeaponVariantTransformData.variantPlan.AddRange(weaponSkinVariantData.variantPlan);
				uIWeaponVariantTransformData.variantTempIndex = 0;
				uIWeaponVariantTransformData.isInTrial = weaponSkinVariantData.IsInTrial();
				uIWeaponVariantTransformData.addedTimeString = weaponSkinVariantData.GetAddTimeString();
				MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinColorDetailWindowController", uIWeaponVariantTransformData);
			}
			else
			{
				PopCheckWeaponVariantTempList();
			}
		}
	}
}
