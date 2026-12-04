using System.Collections.Generic;
using Flux;
using NaughtyAttributes;
using UnityEngine;

public class Test_DrawCube : MonoBehaviour
{
	public bool IsShow = true;

	public Color drawColor = Color.blue;

	public Dictionary<FTrack, Dictionary<CubeRange, Transform>> drawDic = new Dictionary<FTrack, Dictionary<CubeRange, Transform>>();

	public void Regist(FTrack track)
	{
		if (!drawDic.ContainsKey(track))
		{
			drawDic.Add(track, new Dictionary<CubeRange, Transform>());
		}
	}

	public void Add(FTrack track, CubeRange rang, Transform transform)
	{
		try
		{
			if (!drawDic.get_Item(track).ContainsKey(rang))
			{
				drawDic.get_Item(track).Add(rang, transform);
			}
		}
		catch
		{
		}
	}

	public void Remove(FTrack track, CubeRange rang)
	{
		drawDic.get_Item(track)?.Remove(rang);
	}

	public void RemoveAll(FTrack track)
	{
		if (drawDic.ContainsKey(track))
		{
			drawDic.get_Item(track).Clear();
		}
	}

	[Button(null, EButtonEnableMode.Always)]
	private void ClearAll()
	{
		drawDic.Clear();
	}

	private void OnDrawGizmos()
	{
		if (!IsShow)
		{
			return;
		}
		foreach (KeyValuePair<FTrack, Dictionary<CubeRange, Transform>> item in drawDic)
		{
			foreach (KeyValuePair<CubeRange, Transform> item2 in item.Value)
			{
				DrawCollider(item2.Key.pos, item2.Key.size, item2.Key.rotation, item2.Value);
			}
		}
	}

	private void DrawCollider(Vector3 center, Vector3 size, Vector3 rota, Transform targetTran)
	{
		Vector3 euler = targetTran.rotation.eulerAngles + rota;
		Gizmos.matrix = Matrix4x4.TRS(targetTran.position, Quaternion.Euler(euler), targetTran.lossyScale);
		Gizmos.color = drawColor;
		Gizmos.DrawCube(center, size);
		Gizmos.matrix = Matrix4x4.identity;
	}
}
