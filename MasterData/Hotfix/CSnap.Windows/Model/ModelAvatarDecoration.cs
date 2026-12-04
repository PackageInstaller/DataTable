#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg;
using cfg.common;

namespace Model;

public class ModelAvatarDecoration : ModelBase
{
	private Dictionary<int, List<RoleAvatarDecorationData>> _dicRoleAD = new Dictionary<int, List<RoleAvatarDecorationData>>();

	private List<TrailingEffectData> _listTrailingEffect = new List<TrailingEffectData>();

	private HashSet<int> _setADNew = new HashSet<int>();

	private Dictionary<int, List<int>> _dicPartNew = new Dictionary<int, List<int>>();

	private int _equipTERole;

	private int _equipTEId;

	public Dictionary<int, List<RoleAvatarDecorationData>> DicRoleAD => _dicRoleAD;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyAllAvatarDecoration), SC_NotifyAllAvatarDecoration);
		BindServerMessage(typeof(SC_NotifyAddAvatarDecoration), SC_NotifyAddAvatarDecoration);
		BindServerMessage(typeof(SC_WearAvatarDecoration), SC_WearAvatarDecoration);
		BindServerMessage(typeof(SC_UnWearAvatarDecoration), SC_UnWearAvatarDecoration);
		BindServerMessage(typeof(SC_ReplaceWearAvatarDecoration), SC_ReplaceWearAvatarDecoration);
		BindServerMessage(typeof(SC_NotifyExpireAvatarDecoration), SC_NotifyExpireAvatarDecoration);
		BindServerMessage(typeof(SC_CancelAvatarDecorationRed), SC_CancelAvatarDecorationRed);
		BindServerMessage(typeof(SC_GetUserSkin), On_SC_GetUserSkin);
		BindServerMessage(typeof(SC_NotifyTrailingEffect), On_SC_NotifyTrailingEffect);
		BindServerMessage(typeof(SC_EquipTrailingEffect), On_SC_EquipTrailingEffect);
		BindServerMessage(typeof(SC_UnequipTrailingEffect), On_SC_UnEquipTrailingEffect);
		BindServerMessage(typeof(SC_NotifyExpireSkin), On_SC_NotifyExpireSkin);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_NotifyAllAvatarDecoration), SC_NotifyAllAvatarDecoration);
		UnbindServerMessage(typeof(SC_NotifyAddAvatarDecoration), SC_NotifyAddAvatarDecoration);
		UnbindServerMessage(typeof(SC_WearAvatarDecoration), SC_WearAvatarDecoration);
		UnbindServerMessage(typeof(SC_UnWearAvatarDecoration), SC_UnWearAvatarDecoration);
		UnbindServerMessage(typeof(SC_ReplaceWearAvatarDecoration), SC_ReplaceWearAvatarDecoration);
		UnbindServerMessage(typeof(SC_CancelAvatarDecorationRed), SC_CancelAvatarDecorationRed);
		UnbindServerMessage(typeof(SC_GetUserSkin), On_SC_GetUserSkin);
		UnbindServerMessage(typeof(SC_NotifyTrailingEffect), On_SC_NotifyTrailingEffect);
		UnbindServerMessage(typeof(SC_EquipTrailingEffect), On_SC_EquipTrailingEffect);
		UnbindServerMessage(typeof(SC_UnequipTrailingEffect), On_SC_UnEquipTrailingEffect);
		UnbindServerMessage(typeof(SC_NotifyExpireSkin), On_SC_NotifyExpireSkin);
	}

	protected override void OnReset()
	{
		ResetAD();
	}

	private void ResetAD()
	{
		foreach (KeyValuePair<int, List<RoleAvatarDecorationData>> item in _dicRoleAD)
		{
			foreach (RoleAvatarDecorationData item2 in item.Value)
			{
				GenericPool<RoleAvatarDecorationData>.Release(item2);
			}
			CollectionPool<List<RoleAvatarDecorationData>, RoleAvatarDecorationData>.Release(item.Value);
		}
		_dicRoleAD.Clear();
		foreach (TrailingEffectData item3 in _listTrailingEffect)
		{
			GenericPool<TrailingEffectData>.Release(item3, collectionCheck: false);
		}
		_listTrailingEffect.Clear();
		_setADNew.Clear();
		_dicPartNew.Clear();
	}

	public RoleAvatarDecorationData GetFirstADDataById(int id)
	{
		if (_dicRoleAD.TryGetValue(id, out var value) && value.Count > 0)
		{
			return value.get_Item(0);
		}
		return null;
	}

	public void GetAllADListByRole(int roleId, ref List<RoleAvatarDecorationData> list)
	{
		Tables tables = PbConfigManager.GetTables();
		foreach (KeyValuePair<int, List<RoleAvatarDecorationData>> item in _dicRoleAD)
		{
			foreach (RoleAvatarDecorationData item2 in item.Value)
			{
				if (tables.TbAvatarDecoration.Get(item2.id).IsRoleADUniversal(roleId))
				{
					list.Add(item2);
				}
			}
		}
	}

	public void GetADListByRoleId(int roleId, ref List<RoleAvatarDecorationData> list)
	{
		PbConfigManager.GetTables();
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		foreach (KeyValuePair<int, List<RoleAvatarDecorationData>> item in _dicRoleAD)
		{
			int i = 0;
			for (int count = item.Value.Count; i < count; i++)
			{
				item.Value.get_Item(i);
			}
		}
		if (!model.TryGetRole(roleId, out var role))
		{
			return;
		}
		foreach (KeyValuePair<int, RoleWearADData> dicRoleWearADDatum in role.dicRoleWearADData)
		{
			if (_dicRoleAD.TryGetValue(dicRoleWearADDatum.Value.id, out var value) && dicRoleWearADDatum.Value.index < value.Count)
			{
				list.Add(value.get_Item(dicRoleWearADDatum.Value.index));
			}
		}
	}

	private void SetRedDot(int adId, bool isNew)
	{
		if (isNew)
		{
			if (_setADNew.Contains(adId))
			{
				return;
			}
			_setADNew.Add(adId);
			cfg.common.AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(adId);
			if (avatarDecoration == null || avatarDecoration.SocketList == null)
			{
				return;
			}
			{
				foreach (int socket in avatarDecoration.SocketList)
				{
					if (!_dicPartNew.ContainsKey(socket))
					{
						_dicPartNew.Add(socket, CollectionPool<List<int>, int>.Get());
					}
					_dicPartNew.get_Item(socket).Add(adId);
					if (_dicPartNew.get_Item(socket).Count == 1)
					{
						ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAvatarDecoration_Mul, socket);
					}
				}
				return;
			}
		}
		if (!_setADNew.Contains(adId))
		{
			return;
		}
		_setADNew.Remove(adId);
		cfg.common.AvatarDecoration avatarDecoration2 = PbConfigManager.GetTables().TbAvatarDecoration.Get(adId);
		if (avatarDecoration2 == null || avatarDecoration2.SocketList == null)
		{
			return;
		}
		foreach (int socket2 in avatarDecoration2.SocketList)
		{
			if (_dicPartNew.ContainsKey(socket2) && _dicPartNew.get_Item(socket2).Remove(adId) && _dicPartNew.get_Item(socket2).Count == 0)
			{
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAvatarDecoration_Mul, socket2);
			}
		}
	}

	public bool CheckTrailingIsNew()
	{
		foreach (TrailingEffectData item in _listTrailingEffect)
		{
			if (item.isNew)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsNew()
	{
		return _setADNew.Count > 0;
	}

	public bool CheckIsNew(int adId)
	{
		return _setADNew.Contains(adId);
	}

	public bool CheckPartIsNew(int partId)
	{
		if (_dicPartNew.ContainsKey(partId) && _dicPartNew.get_Item(partId).Count > 0)
		{
			return true;
		}
		return false;
	}

	public bool UnWearRoleAD(int roleId)
	{
		bool result = false;
		if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role))
		{
			foreach (KeyValuePair<int, RoleWearADData> dicRoleWearADDatum in role.dicRoleWearADData)
			{
				if (dicRoleWearADDatum.Value.id != 0)
				{
					result = true;
					CS_UnWearAvatarDecoration(roleId, dicRoleWearADDatum.Key);
				}
			}
		}
		return result;
	}

	public bool IsTrailingEffectOwned(int id, out TrailingEffectData teData)
	{
		foreach (TrailingEffectData item in _listTrailingEffect)
		{
			if (item.id == id)
			{
				teData = item;
				return true;
			}
		}
		teData = null;
		return false;
	}

	public void CS_WearAvatarDecoration(int adId, int roleId, int partId, int index)
	{
		CS_WearAvatarDecoration cS_WearAvatarDecoration = GenericPool<ProtoCsmsg.CS_WearAvatarDecoration>.Get();
		cS_WearAvatarDecoration.AvatarDecorationId = adId;
		cS_WearAvatarDecoration.RoleId = roleId;
		cS_WearAvatarDecoration.PartId = partId;
		cS_WearAvatarDecoration.Index = index;
		NetManager.Instance.Send(cS_WearAvatarDecoration);
		GenericPool<ProtoCsmsg.CS_WearAvatarDecoration>.Release(cS_WearAvatarDecoration, collectionCheck: false);
	}

	public void CS_UnWearAvatarDecoration(int roleId, int partId)
	{
		CS_UnWearAvatarDecoration cS_UnWearAvatarDecoration = GenericPool<ProtoCsmsg.CS_UnWearAvatarDecoration>.Get();
		cS_UnWearAvatarDecoration.RoleId = roleId;
		cS_UnWearAvatarDecoration.PartId = partId;
		NetManager.Instance.Send(cS_UnWearAvatarDecoration);
		GenericPool<ProtoCsmsg.CS_UnWearAvatarDecoration>.Release(cS_UnWearAvatarDecoration, collectionCheck: false);
	}

	public void CS_ReplaceWearAvatarDecoration(int oldRoleId, int oldPartId, int newRoleId, int newPartId)
	{
		CS_ReplaceWearAvatarDecoration cS_ReplaceWearAvatarDecoration = GenericPool<ProtoCsmsg.CS_ReplaceWearAvatarDecoration>.Get();
		cS_ReplaceWearAvatarDecoration.OldRoleId = oldRoleId;
		cS_ReplaceWearAvatarDecoration.OldPartId = oldPartId;
		cS_ReplaceWearAvatarDecoration.NewRoleId = newRoleId;
		cS_ReplaceWearAvatarDecoration.NewPartId = newPartId;
		NetManager.Instance.Send(cS_ReplaceWearAvatarDecoration);
		GenericPool<ProtoCsmsg.CS_ReplaceWearAvatarDecoration>.Release(cS_ReplaceWearAvatarDecoration, collectionCheck: false);
	}

	public void CS_CancelAvatarDecorationRed(int id, int[] aryIndex)
	{
		if (id != 0 && _setADNew.Contains(id))
		{
			CS_CancelAvatarDecorationRed cS_CancelAvatarDecorationRed = GenericPool<ProtoCsmsg.CS_CancelAvatarDecorationRed>.Get();
			cS_CancelAvatarDecorationRed.AvatarDecorationIdMap.Clear();
			ArrayInt32 arrayInt = new ArrayInt32();
			arrayInt.IdList.AddRange(aryIndex);
			cS_CancelAvatarDecorationRed.AvatarDecorationIdMap.set_Item(id, arrayInt);
			NetManager.Instance.Send(cS_CancelAvatarDecorationRed);
			GenericPool<ProtoCsmsg.CS_CancelAvatarDecorationRed>.Release(cS_CancelAvatarDecorationRed, collectionCheck: false);
		}
	}

	public void CS_EquipTrailingEffect(int roleId, int effectId)
	{
		CS_EquipTrailingEffect cS_EquipTrailingEffect = GenericPool<ProtoCsmsg.CS_EquipTrailingEffect>.Get();
		int equipTERole = (cS_EquipTrailingEffect.RoleId = roleId);
		_equipTERole = equipTERole;
		equipTERole = (cS_EquipTrailingEffect.EffectId = effectId);
		_equipTEId = equipTERole;
		NetManager.Instance.Send(cS_EquipTrailingEffect);
		GenericPool<ProtoCsmsg.CS_EquipTrailingEffect>.Release(cS_EquipTrailingEffect, collectionCheck: false);
	}

	public void CS_UnEquipTrailingEffect(int roleId, int effectId)
	{
		CS_UnequipTrailingEffect cS_UnequipTrailingEffect = GenericPool<CS_UnequipTrailingEffect>.Get();
		int equipTERole = (cS_UnequipTrailingEffect.RoleId = roleId);
		_equipTERole = equipTERole;
		equipTERole = (cS_UnequipTrailingEffect.EffectId = effectId);
		_equipTEId = equipTERole;
		NetManager.Instance.Send(cS_UnequipTrailingEffect);
		GenericPool<CS_UnequipTrailingEffect>.Release(cS_UnequipTrailingEffect, collectionCheck: false);
	}

	public void CS_LookTrailingEffect(int effectId)
	{
		foreach (TrailingEffectData item in _listTrailingEffect)
		{
			if (effectId == item.id && item.isNew)
			{
				item.isNew = false;
				CS_LookTrailingEffect cS_LookTrailingEffect = GenericPool<ProtoCsmsg.CS_LookTrailingEffect>.Get();
				cS_LookTrailingEffect.EffectId = effectId;
				NetManager.Instance.Send(cS_LookTrailingEffect);
				GenericPool<ProtoCsmsg.CS_LookTrailingEffect>.Release(cS_LookTrailingEffect, collectionCheck: false);
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAvatarTrailing);
			}
		}
	}

	private void SC_NotifyAllAvatarDecoration(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyAllAvatarDecoration sC_NotifyAllAvatarDecoration))
		{
			CSnapLogInstance.Error("SC_NotifyAllAvatarDecoration Error");
			return;
		}
		if (_dicRoleAD.Count > 0)
		{
			foreach (KeyValuePair<int, List<RoleAvatarDecorationData>> item in _dicRoleAD)
			{
				foreach (RoleAvatarDecorationData item2 in item.Value)
				{
					GenericPool<RoleAvatarDecorationData>.Release(item2);
				}
				CollectionPool<List<RoleAvatarDecorationData>, RoleAvatarDecorationData>.Release(item.Value);
			}
			_dicRoleAD.Clear();
		}
		foreach (KeyValuePair<int, AvatarDecorationList> item3 in sC_NotifyAllAvatarDecoration.AvatarDecorationMap)
		{
			RoleAvatarDecorationData[] collection = MsgAD2RoleAD(item3.Value);
			List<RoleAvatarDecorationData> list = CollectionPool<List<RoleAvatarDecorationData>, RoleAvatarDecorationData>.Get();
			list.AddRange(collection);
			_dicRoleAD.set_Item(item3.Key, list);
		}
	}

	private void SC_NotifyAddAvatarDecoration(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyAddAvatarDecoration sC_NotifyAddAvatarDecoration))
		{
			CSnapLogInstance.Error("SC_NotifyAddAvatarDecoration Error");
			return;
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		SetRedDot(sC_NotifyAddAvatarDecoration.AvatarDecorationId, sC_NotifyAddAvatarDecoration.IsNew);
		RoleAvatarDecorationData roleAvatarDecorationData = GenericPool<RoleAvatarDecorationData>.Get();
		roleAvatarDecorationData.id = sC_NotifyAddAvatarDecoration.AvatarDecorationId;
		roleAvatarDecorationData.isShow = false;
		roleAvatarDecorationData.SetTrialData(sC_NotifyAddAvatarDecoration.ExperienceCardId, sC_NotifyAddAvatarDecoration.ExpireTime, sC_NotifyAddAvatarDecoration.LastAddTime);
		bool flag = true;
		RoleAvatarDecorationData roleAvatarDecorationData2 = null;
		if (_dicRoleAD.TryGetValue(sC_NotifyAddAvatarDecoration.AvatarDecorationId, out var value) && value.Count > 0)
		{
			roleAvatarDecorationData2 = value.get_Item(0);
			roleAvatarDecorationData.isShow = roleAvatarDecorationData2.isShow;
		}
		if (value == null)
		{
			value = CollectionPool<List<RoleAvatarDecorationData>, RoleAvatarDecorationData>.Get();
			_dicRoleAD.set_Item(sC_NotifyAddAvatarDecoration.AvatarDecorationId, value);
			value.Add(roleAvatarDecorationData);
		}
		else if (roleAvatarDecorationData2 != null)
		{
			if (!roleAvatarDecorationData.IsInTrial())
			{
				value.Add(roleAvatarDecorationData);
			}
			else if (roleAvatarDecorationData2.IsInTrial())
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(roleAvatarDecorationData.GetAddedTimeTips());
				flag = false;
				GenericPool<RoleAvatarDecorationData>.Release(roleAvatarDecorationData2);
				value.set_Item(0, roleAvatarDecorationData);
			}
			else
			{
				value.Insert(0, roleAvatarDecorationData);
			}
		}
		else
		{
			value.Add(roleAvatarDecorationData);
		}
		if (flag)
		{
			model.AddRoleAvatarDecoration(sC_NotifyAddAvatarDecoration.AvatarDecorationId, isGet: true);
			model.CheckQueuePopShow();
		}
	}

	private RoleAvatarDecorationData[] MsgAD2RoleAD(AvatarDecorationList msgADList)
	{
		List<RoleAvatarDecorationData> list = CollectionPool<List<RoleAvatarDecorationData>, RoleAvatarDecorationData>.Get();
		int i = 0;
		for (int count = msgADList.AvatarDecorations.Count; i < count; i++)
		{
			ProtoObject.AvatarDecoration avatarDecoration = msgADList.AvatarDecorations.get_Item(i);
			SetRedDot(avatarDecoration.Id, avatarDecoration.IsNew);
			RoleAvatarDecorationData roleAvatarDecorationData = GenericPool<RoleAvatarDecorationData>.Get();
			roleAvatarDecorationData.id = avatarDecoration.Id;
			roleAvatarDecorationData.SetTrialData(avatarDecoration.ExperienceCardId, avatarDecoration.ExpireTime, avatarDecoration.LastAddTime);
			roleAvatarDecorationData.isShow = true;
			list.Add(roleAvatarDecorationData);
		}
		RoleAvatarDecorationData[] result = list.ToArray();
		CollectionPool<List<RoleAvatarDecorationData>, RoleAvatarDecorationData>.Release(list);
		return result;
	}

	private void SC_WearAvatarDecoration(IMessage iMsg)
	{
		SC_WearAvatarDecoration sC_WearAvatarDecoration = iMsg as SC_WearAvatarDecoration;
		if (sC_WearAvatarDecoration.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_WearAvatarDecoration.ErrorCode);
			return;
		}
		ModelFacade4All.GetModel<ModelRole>().WearAvatarDecoration(sC_WearAvatarDecoration.RoleId, sC_WearAvatarDecoration.PartId, sC_WearAvatarDecoration.AvatarDecorationId, sC_WearAvatarDecoration.Index);
		Signals.Get<RoleDetailADEquipChange>().Dispatch(sC_WearAvatarDecoration.AvatarDecorationId, sC_WearAvatarDecoration.PartId);
	}

	private void SC_UnWearAvatarDecoration(IMessage iMsg)
	{
		SC_UnWearAvatarDecoration sC_UnWearAvatarDecoration = iMsg as SC_UnWearAvatarDecoration;
		if (sC_UnWearAvatarDecoration.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_UnWearAvatarDecoration.ErrorCode);
			return;
		}
		ModelFacade4All.GetModel<ModelRole>().WearAvatarDecoration(sC_UnWearAvatarDecoration.RoleId, sC_UnWearAvatarDecoration.PartId, 0, 0);
		Signals.Get<RoleDetailADEquipChange>().Dispatch(0, sC_UnWearAvatarDecoration.PartId);
	}

	private void SC_ReplaceWearAvatarDecoration(IMessage iMsg)
	{
		SC_ReplaceWearAvatarDecoration sC_ReplaceWearAvatarDecoration = iMsg as SC_ReplaceWearAvatarDecoration;
		if (sC_ReplaceWearAvatarDecoration.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ReplaceWearAvatarDecoration.ErrorCode);
			return;
		}
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		int num = 0;
		int index = 0;
		int adId = 0;
		int index2 = 0;
		if (model.TryGetRole(sC_ReplaceWearAvatarDecoration.OldRoleId, out var role))
		{
			role.dicRoleWearADData.TryGetValue(sC_ReplaceWearAvatarDecoration.OldPartId, out var value);
			num = value?.id ?? 0;
			index = value?.index ?? 0;
		}
		if (model.TryGetRole(sC_ReplaceWearAvatarDecoration.NewRoleId, out var role2))
		{
			role2.dicRoleWearADData.TryGetValue(sC_ReplaceWearAvatarDecoration.NewPartId, out var value2);
			adId = value2?.id ?? 0;
			index2 = value2?.index ?? 0;
		}
		model.WearAvatarDecoration(sC_ReplaceWearAvatarDecoration.NewRoleId, sC_ReplaceWearAvatarDecoration.NewPartId, num, index);
		model.WearAvatarDecoration(sC_ReplaceWearAvatarDecoration.OldRoleId, sC_ReplaceWearAvatarDecoration.OldPartId, adId, index2);
		Signals.Get<RoleDetailADEquipChange>().Dispatch(num, sC_ReplaceWearAvatarDecoration.OldPartId);
	}

	private void SC_NotifyExpireAvatarDecoration(IMessage iMsg)
	{
		SC_NotifyExpireAvatarDecoration sC_NotifyExpireAvatarDecoration = iMsg as SC_NotifyExpireAvatarDecoration;
		for (int i = 0; i < sC_NotifyExpireAvatarDecoration.AvatarDecorationIds.Count; i++)
		{
			int num = sC_NotifyExpireAvatarDecoration.AvatarDecorationIds.get_Item(i);
			if (!_dicRoleAD.TryGetValue(num, out var value))
			{
				continue;
			}
			using (List<RoleAvatarDecorationData>.Enumerator enumerator = value.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					RoleAvatarDecorationData current = enumerator.Current;
					current.SetTrialExpired();
					GenericPool<RoleAvatarDecorationData>.Release(current);
					value.Clear();
				}
			}
			Signals.Get<RoleDetailADExpired>().Dispatch(num);
		}
	}

	private void SC_CancelAvatarDecorationRed(IMessage iMsg)
	{
		SC_CancelAvatarDecorationRed sC_CancelAvatarDecorationRed = iMsg as SC_CancelAvatarDecorationRed;
		if (sC_CancelAvatarDecorationRed.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_CancelAvatarDecorationRed.ErrorCode);
			return;
		}
		foreach (KeyValuePair<int, ArrayInt32> item in sC_CancelAvatarDecorationRed.AvatarDecorationIdMap)
		{
			if (!_dicRoleAD.TryGetValue(item.Key, out var value))
			{
				continue;
			}
			foreach (int id in item.Value.IdList)
			{
				if (id >= 0 && id < value.Count)
				{
					SetRedDot(item.Key, isNew: false);
				}
			}
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAvatarDecoration_Mul);
	}

	private void On_SC_GetUserSkin(IMessage iMsg)
	{
		if (!(iMsg is SC_GetUserSkin sC_GetUserSkin))
		{
			CSnapLogInstance.Error("SC_GetUserSkin Error");
			return;
		}
		if (_listTrailingEffect.Count != 0)
		{
			foreach (TrailingEffectData item2 in _listTrailingEffect)
			{
				GenericPool<TrailingEffectData>.Release(item2);
			}
			_listTrailingEffect.Clear();
		}
		foreach (TrailingEffect trailingEffect in sC_GetUserSkin.TrailingEffects)
		{
			TrailingEffectData item = TrailingEffect2TrailingEffectData(trailingEffect);
			_listTrailingEffect.Add(item);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAvatarTrailing);
	}

	private void On_SC_NotifyTrailingEffect(IMessage iMsg)
	{
		if (!(iMsg is SC_NotifyTrailingEffect sC_NotifyTrailingEffect))
		{
			return;
		}
		TrailingEffectData trailingEffectData = TrailingEffect2TrailingEffectData(sC_NotifyTrailingEffect.TrailingEffect);
		int num = -1;
		for (int i = 0; i < Enumerable.Count(_listTrailingEffect); i++)
		{
			if (_listTrailingEffect.get_Item(i).id == sC_NotifyTrailingEffect.TrailingEffect.Id)
			{
				num = i;
				break;
			}
		}
		bool flag = true;
		TrailingEffectData trailingEffectData2 = TrailingEffect2TrailingEffectData(sC_NotifyTrailingEffect.TrailingEffect);
		if (num >= 0)
		{
			if (_listTrailingEffect.get_Item(num).IsInTrial() && trailingEffectData2.IsInTrial())
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(trailingEffectData2.GetAddedTimeTips());
				flag = false;
			}
			_listTrailingEffect.set_Item(num, trailingEffectData2);
		}
		else
		{
			_listTrailingEffect.Add(trailingEffectData2);
		}
		if (flag)
		{
			ModelItem model = ModelFacade4All.GetModel<ModelItem>();
			model.AddItemPopShow(trailingEffectData2.id, 1);
			model.CheckQueuePopShow();
		}
		if (trailingEffectData.isNew)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewAvatarTrailing);
		}
	}

	private void On_SC_NotifyExpireSkin(IMessage iMsg = null)
	{
		if (!(iMsg is SC_NotifyExpireSkin sC_NotifyExpireSkin) || sC_NotifyExpireSkin.TrailingEffectIds.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < sC_NotifyExpireSkin.TrailingEffectIds.Count; i++)
		{
			for (int j = 0; j < _listTrailingEffect.Count; j++)
			{
				if (_listTrailingEffect.get_Item(j).id == sC_NotifyExpireSkin.TrailingEffectIds.get_Item(i))
				{
					_listTrailingEffect.get_Item(j).SetTrialExpired();
					_listTrailingEffect.RemoveAt(j);
					Signals.Get<RoleDetailTrailingEffectExpired>().Dispatch(sC_NotifyExpireSkin.TrailingEffectIds.get_Item(i));
				}
			}
		}
	}

	private void On_SC_EquipTrailingEffect(IMessage iMsg)
	{
		SC_EquipTrailingEffect sC_EquipTrailingEffect = iMsg as SC_EquipTrailingEffect;
		if (sC_EquipTrailingEffect.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_EquipTrailingEffect.ErrorCode);
			return;
		}
		ModelFacade4All.GetModel<ModelRole>().ApplyTrailingEffect(_equipTERole, _equipTEId);
		Signals.Get<RoleDetailTEEquipChangeSignal>().Dispatch(sC_EquipTrailingEffect.EffectId);
	}

	private void On_SC_UnEquipTrailingEffect(IMessage iMsg)
	{
		SC_UnequipTrailingEffect sC_UnequipTrailingEffect = iMsg as SC_UnequipTrailingEffect;
		if (sC_UnequipTrailingEffect.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_UnequipTrailingEffect.ErrorCode);
			return;
		}
		ModelFacade4All.GetModel<ModelRole>().ApplyTrailingEffect(_equipTERole, 0);
		Signals.Get<RoleDetailTEEquipChangeSignal>().Dispatch(0);
	}

	private TrailingEffectData TrailingEffect2TrailingEffectData(TrailingEffect trailingEffect)
	{
		TrailingEffectData trailingEffectData = GenericPool<TrailingEffectData>.Get();
		trailingEffectData.id = trailingEffect.Id;
		trailingEffectData.isNew = trailingEffect.IsNew;
		trailingEffectData.SetTrialData(trailingEffect.ExperienceCardId, trailingEffect.ExpireTime, trailingEffect.LastAddTime);
		return trailingEffectData;
	}
}
