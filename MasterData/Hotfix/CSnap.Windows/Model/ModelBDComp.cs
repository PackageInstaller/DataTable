#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using cfg.common;

namespace Model;

public class ModelBDComp : ModelBase
{
	public enum LanguageID
	{
		RoleBD = 110244,
		NormalBD = 110243
	}

	private Dictionary<int, HashSet<int>> _bdSetRecommend = new Dictionary<int, HashSet<int>>();

	private Dictionary<int, HashSet<int>> _RoleBDGroup = new Dictionary<int, HashSet<int>>();

	private Dictionary<int, List<BDBelongInfo>> _bdBelongInfo = new Dictionary<int, List<BDBelongInfo>>();

	private Dictionary<int, int> _bdLockDic;

	private Dictionary<int, int> _roleSeasonStatistic = new Dictionary<int, int>();

	private EBDCompSortRule _sortRule = EBDCompSortRule.RareUp;

	private EBDCompFilter _filerRule;

	private ModelRole _modelRole;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_SyncAllBdUnlock), On_SC_SyncAllBdUnlock);
		BindServerMessage(typeof(SC_UpdateBdUnlockLevel), On_SC_UpdateBdUnlockLevel);
		BindServerMessage(typeof(SC_QueryRoleSeasonStatistic), On_SC_QueryRoleSeasonStatistic);
		InitRoleBDInfo();
		InitBDSetRecommend();
	}

	protected override void Dtor()
	{
		CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(_bdLockDic);
		UnbindServerMessage(typeof(SC_SyncAllBdUnlock), On_SC_SyncAllBdUnlock);
		UnbindServerMessage(typeof(SC_UpdateBdUnlockLevel), On_SC_UpdateBdUnlockLevel);
		UnbindServerMessage(typeof(SC_QueryRoleSeasonStatistic), On_SC_QueryRoleSeasonStatistic);
	}

	protected override void OnReset()
	{
		if (_modelRole == null)
		{
			_modelRole = ModelFacade4All.GetModel<ModelRole>();
		}
		_roleSeasonStatistic.Clear();
		InitLockBDInfo();
	}

	private void InitRoleBDInfo()
	{
		_bdBelongInfo.Clear();
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			if (!_RoleBDGroup.ContainsKey(data.Id))
			{
				_RoleBDGroup.Add(data.Id, new HashSet<int>());
			}
			foreach (int key in PbConfigManager.GetTables().TbPassiveSkillGrouping.Get(data.BdGroup).BdMap.Keys)
			{
				_RoleBDGroup.get_Item(data.Id).Add(key);
				if (!_bdBelongInfo.ContainsKey(key))
				{
					_bdBelongInfo.Add(key, new List<BDBelongInfo>());
				}
				_bdBelongInfo.get_Item(key).Add(new BDBelongInfo(key, EBDBelongType.Role, data.Id));
			}
		}
	}

	private void InitBDSetRecommend()
	{
		_bdSetRecommend.Clear();
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			foreach (int item in data.BdSetRecommend)
			{
				if (!_bdSetRecommend.ContainsKey(item))
				{
					_bdSetRecommend.Add(item, new HashSet<int>());
				}
				_bdSetRecommend.get_Item(item).Add(data.Id);
			}
		}
	}

	private void InitLockBDInfo()
	{
		List<AccountConfig> dataList = PbConfigManager.GetTables().TbAccount.DataList;
		if (dataList == null)
		{
			return;
		}
		if (_bdLockDic == null)
		{
			_bdLockDic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		}
		_bdLockDic.Clear();
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).BDGroupID == 0)
			{
				continue;
			}
			int id = dataList.get_Item(i).Id;
			AccountSkillPassive accountSkillPassive = PbConfigManager.GetTables().TbAccountSkillPassive.Get(dataList.get_Item(i).BDGroupID);
			if (accountSkillPassive == null)
			{
				continue;
			}
			foreach (int bdGroup in accountSkillPassive.BdGroupList)
			{
				_bdLockDic.set_Item(bdGroup, id);
			}
		}
	}

	public List<int> GetRoleIdByBDSetRecommend(int SkillPassiveSetId)
	{
		if (_bdSetRecommend.ContainsKey(SkillPassiveSetId))
		{
			return _bdSetRecommend.get_Item(SkillPassiveSetId).ToList();
		}
		return new List<int>();
	}

	public HashSet<int> GetRoleBDInfo(int roleID)
	{
		if (_RoleBDGroup.ContainsKey(roleID))
		{
			return _RoleBDGroup.get_Item(roleID);
		}
		CSnapLogInstance.Error("查询不到这个角色id:" + roleID);
		return new HashSet<int>();
	}

	public Dictionary<int, HashSet<int>> GetAllRoleBDInfo()
	{
		return _RoleBDGroup;
	}

	public void SetSortRule(EBDCompSortRule sortRule)
	{
		_sortRule = sortRule;
	}

	public void SetSortRuleToDefault()
	{
		_sortRule = EBDCompSortRule.RareUp;
	}

	public void SetFilerRule(EBDCompFilter filerRule)
	{
		_filerRule = filerRule;
	}

	public void SetFilerRuleToDefault()
	{
		_filerRule = EBDCompFilter.All;
	}

	public List<BDBelongInfo> GetBDBelongInfo(int bdId)
	{
		if (_bdBelongInfo.ContainsKey(bdId))
		{
			return _bdBelongInfo.get_Item(bdId);
		}
		return new List<BDBelongInfo>();
	}

	public void LookRoleBDComp(int roleId)
	{
		if (roleId > 0 && ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var _) && GetBDCompRoleRedDot(roleId) > 0)
		{
			_modelRole.On_CS_RefreshRoleSkill(roleId);
		}
	}

	public int GetBDCompRoleRedDot(int roleId)
	{
		if (!_modelRole.TryGetRole(roleId, out var role))
		{
			return 0;
		}
		return role.listSkillRedPoint.Count;
	}

	public bool GetIsBDCompRedDot(int bdId)
	{
		List<BDBelongInfo> bDBelongInfo = GetBDBelongInfo(bdId);
		if (bDBelongInfo.Count < 1)
		{
			return false;
		}
		if (bDBelongInfo.get_Item(0).belongType != EBDBelongType.Role)
		{
			return false;
		}
		if (!_modelRole.TryGetRole(bDBelongInfo.get_Item(0).belongId, out var role))
		{
			return false;
		}
		return role.IsSkillRed(bdId);
	}

	public bool GetIsBDModeLock(int modeId)
	{
		SkillPassiveSet skillPassiveSet = PbConfigManager.GetTables().TbSkillPassiveSet.Get(modeId);
		if (skillPassiveSet == null)
		{
			return true;
		}
		for (int i = 0; i < skillPassiveSet.BdGroupList.Count; i++)
		{
			if (IsBdUnlock(skillPassiveSet.BdGroupList.get_Item(i), out var _))
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetRoleSeasonStatistic(int roleId, out int winCount)
	{
		winCount = 0;
		if (!_roleSeasonStatistic.ContainsKey(roleId))
		{
			_roleSeasonStatistic.Add(roleId, -1);
			Req_CS_QueryRoleSeasonStatistic(roleId);
		}
		winCount = _roleSeasonStatistic.get_Item(roleId);
		if (winCount >= 0)
		{
			return true;
		}
		return false;
	}

	public List<int> BDCompTroopShowSort(List<int> bdList)
	{
		List<int> list = new List<int>();
		TroopUserData curTroop = ModelFacade4All.GetModel<ModelTroop>().GetCurTroop();
		if (curTroop.aryTroopInfo.Length == 0)
		{
			return bdList;
		}
		List<int> list2 = new List<int>();
		int i = 0;
		for (int num = curTroop.aryTroopInfo.Length; i < num; i++)
		{
			TroopMemberInfo troopMemberInfo = curTroop.aryTroopInfo[i];
			if (troopMemberInfo.id != 0)
			{
				list2.Add(troopMemberInfo.id);
			}
		}
		if (list2.Count == 0)
		{
			return bdList;
		}
		List<List<int>> list3 = new List<List<int>>();
		for (int j = 0; j < list2.Count; j++)
		{
			list3.Add(new List<int>());
		}
		for (int k = 0; k < bdList.Count; k++)
		{
			List<BDBelongInfo> bDBelongInfo = GetBDBelongInfo(bdList.get_Item(k));
			if (bDBelongInfo.Count <= 0 || bDBelongInfo.get_Item(0).belongType != EBDBelongType.Role)
			{
				continue;
			}
			for (int l = 0; l < list2.Count; l++)
			{
				if (bDBelongInfo.get_Item(0).belongId == list2.get_Item(l))
				{
					list3.get_Item(l).Add(bdList.get_Item(k));
				}
			}
		}
		for (int m = 0; m < list3.Count; m++)
		{
			List<int> list4 = list3.get_Item(m);
			list4.Sort(BDCompShowSort);
			list.AddRange(list4);
		}
		return list;
	}

	public List<int> BDCompShowFilter(List<int> bdList)
	{
		if (_filerRule == EBDCompFilter.All)
		{
			return bdList;
		}
		List<int> list = new List<int>();
		if (_filerRule == EBDCompFilter.FuncOpen)
		{
			for (int i = 0; i < bdList.Count; i++)
			{
				if (BDCompIsOwnToBelong(bdList.get_Item(i)))
				{
					list.Add(bdList.get_Item(i));
				}
			}
		}
		else if (_filerRule == EBDCompFilter.FuncClose)
		{
			for (int j = 0; j < bdList.Count; j++)
			{
				if (!BDCompIsOwnToBelong(bdList.get_Item(j)))
				{
					list.Add(bdList.get_Item(j));
				}
			}
		}
		return list;
	}

	public int BDCompShowSort(int a, int b)
	{
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(a);
		PassiveSkillGroup passiveSkillGroup2 = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(b);
		if (passiveSkillGroup == null)
		{
			CSnapLogInstance.Error(" TbPassiveSkillGroup 配表中找不到 id：" + a);
			return a - b;
		}
		if (passiveSkillGroup2 == null)
		{
			CSnapLogInstance.Error(" TbPassiveSkillGroup 配表中找不到 id：" + b);
			return a - b;
		}
		int gradeLevel = passiveSkillGroup.GradeLevel;
		int gradeLevel2 = passiveSkillGroup2.GradeLevel;
		int num = (GetIsBDCompRedDot(a) ? 1 : 0);
		int num2 = (GetIsBDCompRedDot(b) ? 1 : 0);
		if (num != num2)
		{
			return num2 - num;
		}
		if (gradeLevel != gradeLevel2)
		{
			if (_sortRule == EBDCompSortRule.RareUp)
			{
				return gradeLevel2 - gradeLevel;
			}
			if (_sortRule == EBDCompSortRule.RareDown)
			{
				return gradeLevel - gradeLevel2;
			}
		}
		int num3 = (BDCompIsOwnToBelong(a) ? 1 : 0);
		int num4 = (BDCompIsOwnToBelong(b) ? 1 : 0);
		if (num3 != num4)
		{
			return num4 - num3;
		}
		return a - b;
	}

	public bool BDCompIsOwnToBelong(int id)
	{
		List<BDBelongInfo> bDBelongInfo = GetBDBelongInfo(id);
		if (bDBelongInfo.Count > 0)
		{
			if (bDBelongInfo.get_Item(0).belongType == EBDBelongType.Role)
			{
				if (_modelRole.TryGetRole(bDBelongInfo.get_Item(0).belongId, out var role))
				{
					return role.listPassiveSkill.Contains(id);
				}
			}
			else if (bDBelongInfo.get_Item(0).belongType == EBDBelongType.Public)
			{
				return true;
			}
		}
		return false;
	}

	public int BDTabSort(RoleSort a, RoleSort b)
	{
		int num = ((GetBDCompRoleRedDot(a.id) > 0) ? 1 : 0);
		int num2 = ((GetBDCompRoleRedDot(b.id) > 0) ? 1 : 0);
		if (num == num2)
		{
			return 0;
		}
		return num2 - num;
	}

	public void Req_CS_QueryRoleSeasonStatistic(int roleId)
	{
		CS_QueryRoleSeasonStatistic cS_QueryRoleSeasonStatistic = GenericPool<CS_QueryRoleSeasonStatistic>.Get();
		cS_QueryRoleSeasonStatistic.RoleId = roleId;
		NetManager.Instance.Send(cS_QueryRoleSeasonStatistic);
		GenericPool<CS_QueryRoleSeasonStatistic>.Release(cS_QueryRoleSeasonStatistic, collectionCheck: false);
	}

	private void On_SC_SyncAllBdUnlock(IMessage iMsg)
	{
		SC_SyncAllBdUnlock sC_SyncAllBdUnlock = (SC_SyncAllBdUnlock)iMsg;
		if (sC_SyncAllBdUnlock.LevelBdGroup == null)
		{
			return;
		}
		foreach (int value in sC_SyncAllBdUnlock.LevelBdGroup.Values)
		{
			RemoveFromLockBDDic(value);
		}
	}

	private void On_SC_UpdateBdUnlockLevel(IMessage iMsg)
	{
		SC_UpdateBdUnlockLevel sC_UpdateBdUnlockLevel = (SC_UpdateBdUnlockLevel)iMsg;
		if (sC_UpdateBdUnlockLevel.LevelBdGroup == null)
		{
			return;
		}
		foreach (int value in sC_UpdateBdUnlockLevel.LevelBdGroup.Values)
		{
			RemoveFromLockBDDic(value);
		}
	}

	private void On_SC_QueryRoleSeasonStatistic(IMessage iMsg)
	{
		SC_QueryRoleSeasonStatistic sC_QueryRoleSeasonStatistic = (SC_QueryRoleSeasonStatistic)iMsg;
		_roleSeasonStatistic.set_Item(sC_QueryRoleSeasonStatistic.RoleId, sC_QueryRoleSeasonStatistic.WinCount);
		Signals.Get<QueryRoleSeasonStatisticSignal>().Dispatch(sC_QueryRoleSeasonStatistic.RoleId);
	}

	private void RemoveFromLockBDDic(int bdLv)
	{
		AccountSkillPassive accountSkillPassive = PbConfigManager.GetTables().TbAccountSkillPassive.Get(bdLv);
		if (accountSkillPassive == null)
		{
			return;
		}
		for (int i = 0; i < accountSkillPassive.BdGroupList.Count; i++)
		{
			int key = accountSkillPassive.BdGroupList.get_Item(i);
			if (_bdLockDic.ContainsKey(key))
			{
				_bdLockDic.Remove(key);
			}
		}
	}

	public bool IsBdUnlock(int bdId, out int unlockLv)
	{
		unlockLv = 0;
		if (!_bdLockDic.ContainsKey(bdId))
		{
			return true;
		}
		unlockLv = _bdLockDic.get_Item(bdId);
		return false;
	}
}
