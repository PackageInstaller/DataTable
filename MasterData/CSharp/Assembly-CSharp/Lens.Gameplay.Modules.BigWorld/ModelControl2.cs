using System.Collections.Generic;
using Lens.Framework.Avatar;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ModelControl2 : AvatarBehaviour, IModel, IAvatar, IPoolObject
{
	public AvatarRendererHashList rendererMap = new AvatarRendererHashList();

	public BoneTransformHashList boneMap = new BoneTransformHashList();

	public Transform[] trams = new Transform[0];

	public string[] tramsPath = new string[0];

	public Component[] components = new Component[0];

	public Transform[] ikTargets = new Transform[0];

	private Dictionary<int, ModifyBindPointControl> m_modifyControl;

	public float destroyTime { get; set; }

	public bool NeedUpdate { get; set; }

	public bool useCustomRootMotion { get; set; }

	public int entityId { get; set; }

	public EEntityType entityType { get; set; }

	long IModel.index { get; set; }

	void IModel.OnCreate()
	{
	}

	void IModel.OnFree()
	{
		destroyTime = 0f;
	}

	public bool GetCollisionSeparation()
	{
		return false;
	}

	void IModel.OnUpdate()
	{
		bindPointBev.OnModelUpdate();
	}

	Transform IModel.Get(string name)
	{
		return transformBev.Get(name);
	}

	Transform IModel.GetTransform(string name, bool isDefault)
	{
		return transformBev.GetTransform(name, isDefault);
	}

	public bool HasModifyPoint(string name)
	{
		return bindPointBev.HasModifyPoint(name);
	}

	public Transform GetTransformContainModifyPoint(string name)
	{
		return bindPointBev.GetTransformContainModifyPoint(name);
	}

	public Transform GetBindBone(string name)
	{
		return null;
	}

	public List<ModelControl.DefaultBoneData> GetDefaultTrans()
	{
		return new List<ModelControl.DefaultBoneData>();
	}

	Transform IModel.GetIkTargets(int index)
	{
		return transformBev.GetIkTargets(index);
	}

	public void ModifyBindPoint(ModifyBindBoneInfo info)
	{
		NeedUpdate = true;
		bindPointBev.ModifyBindPoint(info);
	}

	public void RemoveModifyBindPoint(int hashCode)
	{
		bindPointBev.RemoveModifyBindPoint(hashCode);
	}

	public bool IsValid()
	{
		if ((bool)this)
		{
			return transform;
		}
		return false;
	}

	T IModel.Get<T>()
	{
		return componentBev.Get<T>();
	}

	T IModel.Get<T>(string name)
	{
		return componentBev.Get<T>(name);
	}

	void IModel.Gets<T>(ref List<T> list)
	{
		componentBev.Gets(ref list);
	}

	void IModel.OnUse()
	{
	}

	void IModel.SetLayer(int layer)
	{
		transformBev.SetLayer(layer);
	}
}
