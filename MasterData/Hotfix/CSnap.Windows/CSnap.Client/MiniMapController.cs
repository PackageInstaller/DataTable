using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class MiniMapController : AUIItemView
{
	private AbstractMapHandler _abstractMapHandler;

	public Dictionary<string, StrongHoldItem> StrongHoldMap = new Dictionary<string, StrongHoldItem>();

	private Dictionary<uint, StrongHoldItem> StrongHoldDic = new Dictionary<uint, StrongHoldItem>();

	private bool isInitData;

	public bool IsInitData
	{
		get
		{
			return isInitData;
		}
		set
		{
			isInitData = value;
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		StrongHoldMap.Clear();
		StrongHoldDic.Clear();
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			StrongHoldItem component = child.GetComponent<StrongHoldItem>();
			component.Init();
			StrongHoldMap.Add(child.name, component);
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
	}

	public void SetAbstractMapHandler(AbstractMapHandler abstractMapHandler, string rawImgPath = null)
	{
		_abstractMapHandler = abstractMapHandler;
		if (!string.IsNullOrEmpty(rawImgPath))
		{
			RawImage component = gameObject.GetComponent<RawImage>();
			if (component != null)
			{
				Texture texture = AssetFacade4Battle.LoadAsset<Texture>(rawImgPath);
				component.texture = texture;
			}
		}
	}

	public void SetStrongHoldData(Dictionary<uint, short> strongHoldData)
	{
		isInitData = true;
		foreach (KeyValuePair<uint, short> strongHoldDatum in strongHoldData)
		{
			SetStrongHoldData(strongHoldDatum.Key, strongHoldDatum.Value);
		}
	}

	public void SetStrongHoldData(uint entityId, short flag)
	{
		if (!StrongHoldDic.ContainsKey(entityId))
		{
			Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(entityId);
			CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
			if (combatActor == null)
			{
				return;
			}
			StrongHoldInstance strongHoldInstance = combatActor.GetStrongHoldInstance();
			if (StrongHoldMap.ContainsKey(strongHoldInstance.RootPath))
			{
				StrongHoldItem strongHoldItem = StrongHoldMap.get_Item(strongHoldInstance.RootPath);
				BoundaryListenerComponent component = entity.GetComponent<BoundaryListenerComponent, Game>();
				CombatActor baseCombatActor = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
				Vector3 position = baseCombatActor.GetLogicPos().ToVector3() + baseCombatActor.GetLogicRotation().ToQuaternion() * component.Center.ToVector3();
				Vector3 eulerAngles = baseCombatActor.GetLogicRotation().ToQuaternion().eulerAngles;
				Vector2 mapCenter = _abstractMapHandler.TransformPosition(position, isMap: true);
				Vector2 size = new Vector2(component.HalfExtents.x * 2f, component.HalfExtents.z * 2f);
				strongHoldItem.InitMapWithStrongHold(strongHoldInstance);
				strongHoldItem.ChangeStrongHoldStat(flag);
				if (component.ListenerShape != EBoundaryListenerShape.Sphere)
				{
					Vector3 mapRotation = _abstractMapHandler.TransformRotation(eulerAngles);
					strongHoldItem.SetStrongHoldArea_Rect(mapCenter, mapRotation, size, _abstractMapHandler.WorldToRadarScale);
				}
				else
				{
					strongHoldItem.SetStrongHoldArea_Circle(mapCenter, size, _abstractMapHandler.WorldToRadarScale);
				}
				StrongHoldDic.Add(entityId, strongHoldItem);
			}
		}
		else
		{
			StrongHoldDic.get_Item(entityId).ChangeStrongHoldStat(flag);
		}
	}

	public Vector2[] GetRectangleVertices(bool isAABB, Vector3 pos, Quaternion rotation, float3 halfExtents)
	{
		Debug.Log($"##### GetRectangleVertices : {pos}---{halfExtents}---{rotation.eulerAngles}");
		Vector3[] array = new Vector3[4];
		new Vector3(pos.x - halfExtents.x, 0f, pos.z + halfExtents.z);
		array[1] = new Vector3(pos.x + halfExtents.x, 0f, pos.z + halfExtents.z);
		array[2] = new Vector3(pos.x - halfExtents.x, 0f, pos.z - halfExtents.z);
		array[3] = new Vector3(pos.x + halfExtents.x, 0f, pos.z - halfExtents.z);
		if (!isAABB)
		{
			for (int i = 0; i < 4; i++)
			{
				array[i] = rotation * array[i];
			}
		}
		for (int j = 0; j < 4; j++)
		{
			array[j] += pos;
		}
		Vector2[] array2 = new Vector2[4];
		for (int k = 0; k < 4; k++)
		{
			array2[k] = _abstractMapHandler.TransformPosition(array[k]);
		}
		Debug.Log($"##### GetRectangleVertices res : {array2[0]}---{array2[1]}---{array2[2]}");
		return array2;
	}
}
