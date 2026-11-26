using System;
using UnityEngine;

namespace Lens.RenderPipeline.PrefabBrush;

public interface IObjects
{
	int ChildCount { get; }

	object Ref { get; }

	Vector3 GetPosition(int index);

	Vector3 GetScale(int index);

	Quaternion GetRotation(int index);

	Vector3 GetNormal(int index);

	void Del(int index);

	void Add(Vector3 position, Vector3 scale, Quaternion rotation, Vector3 normal);

	void SetPosition(int index, Vector3 position);

	void SetTerrainNormal(int index, Vector3 normal);

	void SetScale(int index, Vector3 scale);

	void SetRotation(int index, Quaternion rotation);

	bool ForEach(Func<int, bool> Handled);

	bool ForEachUntil(Func<int, bool> Handled);

	void SetDirty();

	void Clear();

	void Append(IObjects objects);
}
