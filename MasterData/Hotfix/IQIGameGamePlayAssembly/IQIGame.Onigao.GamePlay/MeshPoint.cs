using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MeshPoint : IReusableClass
{
	public int key;

	public Vector3 position;

	public byte openOrClose;

	public uint MaxStore => 10u;

	public void SetAllReach(bool isOpen)
	{
		openOrClose = (byte)(isOpen ? 15 : 0);
	}

	public void SetReach(int index, bool isReach)
	{
		if (isReach)
		{
			openOrClose |= (byte)(1 << index);
		}
		else
		{
			openOrClose &= (byte)(~(1 << index));
		}
	}

	public bool CheckOpen(Vector3 dir)
	{
		if (dir.x > 0f)
		{
			return (openOrClose & 8) != 0;
		}
		if (dir.x < 0f)
		{
			return (openOrClose & 2) != 0;
		}
		if (dir.z > 0f)
		{
			return (openOrClose & 1) != 0;
		}
		if (dir.z < 0f)
		{
			return (openOrClose & 4) != 0;
		}
		return true;
	}

	public static MeshPoint Create(PushMeshPointConfig config, float height, Vector2 offset)
	{
		MeshPoint meshPoint = ClassPool<MeshPoint>.Get();
		meshPoint.position = new Vector3((float)config.xIndex / 2f + offset.x, height, (float)config.yIndex / 2f + offset.y);
		meshPoint.openOrClose = config.CloseOrOpen;
		meshPoint.key = config.xIndex * 10000 + config.yIndex;
		return meshPoint;
	}

	public void OnReset()
	{
		key = 0;
		position = Vector3.zero;
		openOrClose = 0;
	}
}
