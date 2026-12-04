using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class EntityAirWall : MonoBehaviour
{
	[Header("气泡组ID")]
	public int BubbleGroupId;

	[Header("实体mcid(用作气泡条件判断 需要的时候填写)")]
	public int Mcid;

	[SerializeField]
	[HideInInspector]
	private BoxCollider _wallCollider;

	[SerializeField]
	[HideInInspector]
	private BoxCollider _bubbleCollider;

	private float _triggerCooldown = 1f;

	private float _lastTriggerTime = -999f;

	private int _targetLayer = 7;

	private bool IsInCooldown()
	{
		if (Time.time - _lastTriggerTime < _triggerCooldown)
		{
			return true;
		}
		_lastTriggerTime = Time.time;
		return false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer != _targetLayer || IsInCooldown())
		{
			return;
		}
		CfgEntityBubbleGroup cfgEntityBubbleGroup = TableCenter.entityBubbleGroup.Get(BubbleGroupId);
		if (cfgEntityBubbleGroup == null || cfgEntityBubbleGroup.BubbleList == null)
		{
			LogicLog.LogError($"找不到气泡组配置 BubbleGroupId:{BubbleGroupId}");
			return;
		}
		List<int> list = ListPool<int>.Get();
		TViewEntity interactingEntity = ((Mcid > 0) ? Singleton<MainCityModule>.Instance.GetEntityByMcid(Mcid) : null);
		for (int i = 0; i < cfgEntityBubbleGroup.BubbleList.Count; i++)
		{
			int num = cfgEntityBubbleGroup.BubbleList.get_Item(i);
			CfgEntityBubble cfgEntityBubble = TableCenter.entityBubble.Get(num);
			if (Singleton<MainCityModule>.Instance.CheckCondition(cfgEntityBubble.DisplayCondition, interactingEntity).Item1)
			{
				list.Add(num);
			}
		}
		if (list.Count == 0)
		{
			LogicLog.LogError($"根据BubbleGroupId[{BubbleGroupId}]找不到任何满足条件的气泡。");
		}
		else
		{
			TViewEntity playerAvatarEntity = Singleton<MainCityModule>.Instance.GetPlayerAvatarEntity();
			Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityViewCtrl.StartEntityBubble(playerAvatarEntity, BubbleGroupId, list).Forget();
		}
		ListPool<int>.Put(list);
	}

	private void Reset()
	{
		if (_wallCollider == null)
		{
			_wallCollider = gameObject.AddComponent<BoxCollider>();
		}
		if (_bubbleCollider == null)
		{
			_bubbleCollider = gameObject.AddComponent<BoxCollider>();
		}
		_wallCollider.isTrigger = false;
		_bubbleCollider.isTrigger = true;
	}

	private void OnDestroy()
	{
	}

	private static void DestroyOwnedColliderImmediate(BoxCollider collider)
	{
		if (collider != null)
		{
			Object.DestroyImmediate(collider);
		}
	}
}
