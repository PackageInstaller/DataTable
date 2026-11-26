using System.Collections.Generic;
using Lens.Framework.Avatar;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IModel : IAvatar, IPoolObject
{
	int entityId { get; set; }

	EEntityType entityType { get; set; }

	long index { get; set; }

	bool useCustomRootMotion { get; set; }

	bool NeedUpdate { get; set; }

	void OnCreate();

	void OnUpdate();

	void OnUse();

	void OnFree();

	bool GetCollisionSeparation();

	Transform Get(string name);

	Transform GetTransform(string name, bool isDefault = true);

	Transform GetTransformContainModifyPoint(string name);

	bool HasModifyPoint(string name);

	Transform GetBindBone(string name);

	List<ModelControl.DefaultBoneData> GetDefaultTrans();

	T Get<T>();

	T Get<T>(string name);

	void Gets<T>(ref List<T> list);

	void SetLayer(int layer);

	Transform GetIkTargets(int index);

	void ModifyBindPoint(ModifyBindBoneInfo modifyBindBoneInfo);

	void RemoveModifyBindPoint(int hashCode);

	bool IsValid();
}
