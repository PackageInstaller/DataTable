using System.Collections.Generic;
using Framework.Helper;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class DCombatSummonSkill : DCombatBulletSkill
{
	public string groupName;

	public int count;

	public int[] monsters;

	public float[] delay;

	private List<Vector3> _validPoints;

	private List<WorldMarker> _validMarkers;

	public override void Init()
	{
		base.Init();
		if (_instigator.combater == null || _instigator.combater.BindChar == null)
		{
			return;
		}
		_validMarkers = GetValidMarker(out _validPoints);
		List<GroupMember> list = new List<GroupMember>();
		for (int i = 0; i < count; i++)
		{
			Vector3 pos = Vector3.zero;
			Quaternion rot = Quaternion.identity;
			if (!RandomValidMarker(ref pos, ref rot))
			{
				break;
			}
			GroupMember item = new GroupMember
			{
				CharacterID = monsters[i],
				Token = _instigator.combater.BindChar.RemoteSerial,
				DelayTime = delay[i],
				MarkerPos = pos,
				MarkerRot = rot
			};
			list.Add(item);
		}
		if (list.Count <= 0)
		{
			return;
		}
		Camp camp = _instigator.combater.Camp;
		CharacterAttribute characterAttribute = _instigator.attributes.Clone();
		List<List<string>> list2 = _bulletData.summonAttribTransRatio.ParseCommonMultiStrFromStr_cache();
		int result = 0;
		List<int> list3 = new List<int>();
		foreach (List<string> item2 in list2)
		{
			if (item2.Count != 2)
			{
				continue;
			}
			if (item2.get_Item(0) == "all")
			{
				int.TryParse(item2.get_Item(1), out result);
				continue;
			}
			int result2 = -1;
			int result3 = 0;
			int.TryParse(item2.get_Item(0), out result2);
			int.TryParse(item2.get_Item(1), out result3);
			if (result2 >= 0 && result2 < 60)
			{
				CharacterAttribKey key = (CharacterAttribKey)result2;
				int num = characterAttribute.Get(key);
				characterAttribute.Set(key, num * result3 / 10000);
				list3.Add(result2);
			}
		}
		if (result > 0)
		{
			for (int j = 0; j < 60; j++)
			{
				CharacterAttribKey key2 = (CharacterAttribKey)j;
				if (!list3.Contains(j))
				{
					int num2 = characterAttribute.Get(key2);
					characterAttribute.Set(key2, num2 * result / 10000);
				}
			}
		}
		CharacterTag zero = CharacterTag.Zero;
		zero.Add(TagEnum.Summon);
		string groupCode = groupName;
		if (string.IsNullOrEmpty(groupCode) && _instigator != null && _instigator.combater != null && _instigator.combater.BindChar != null)
		{
			groupCode = _instigator.combater.BindChar.GroupCode;
		}
		CharacterGroup.Create(groupCode, camp, list.ToArray(), zero, characterAttribute);
	}

	protected List<WorldMarker> GetValidMarker(out List<Vector3> validPoints)
	{
		validPoints = new List<Vector3>();
		List<WorldMarker> list = new List<WorldMarker>();
		WorldMarker[] componentsInChildren = GetComponentsInChildren<WorldMarker>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (GLMisc.CheckNavValidPoint(componentsInChildren[i].CachedTrans.position, 1f, 1, out var neareast))
			{
				list.Add(componentsInChildren[i]);
				validPoints.Add(neareast);
			}
		}
		return list;
	}

	protected bool RandomValidMarker(ref Vector3 pos, ref Quaternion rot)
	{
		if (_validMarkers.Count == 0)
		{
			return false;
		}
		int index = Singleton<DCombatManager>.Get().Random(_validMarkers.Count);
		rot = _validMarkers.get_Item(index).CachedTrans.rotation;
		_validMarkers.RemoveAt(index);
		pos = _validPoints.get_Item(index);
		_validPoints.RemoveAt(index);
		return true;
	}
}
