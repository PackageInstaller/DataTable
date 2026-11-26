using Protocal.Cs;
using UnityEngine;

public static class ProtoHelper
{
	public static Position ToServerPos(this Vector3 vector3)
	{
		Position position = ProtoFactory.Get<Position>();
		position.SetX((int)(vector3.x * 100f));
		position.SetY((int)(vector3.y * 100f));
		position.SetZ((int)(vector3.z * 100f));
		return position;
	}

	public static Position ToServerDir(this Vector3 vector3)
	{
		Position position = ProtoFactory.Get<Position>();
		position.SetX((int)(vector3.x * 1000f));
		position.SetY((int)(vector3.y * 1000f));
		position.SetZ((int)(vector3.z * 1000f));
		return position;
	}

	public static Position3f ToServerPos3f(this Vector3 vector3)
	{
		Position3f position3f = ProtoFactory.Get<Position3f>();
		position3f.SetX(vector3.x);
		position3f.SetY(vector3.y);
		position3f.SetZ(vector3.z);
		return position3f;
	}

	public static Vector3 ToClientPos(this Position3f newPos)
	{
		if (newPos == null)
		{
			return Vector3.zero;
		}
		return new Vector3(newPos.x, newPos.y, newPos.z);
	}

	public static Vector3 ToClientPos(this Position newPos)
	{
		if (newPos == null)
		{
			return Vector3.zero;
		}
		return new Vector3(newPos.x, newPos.y, newPos.z) / 100f;
	}

	public static Vector3 ToClientDir(this Position newDir)
	{
		if (newDir == null)
		{
			return Vector3.zero;
		}
		return new Vector3(newDir.x, newDir.y, newDir.z) / 1000f;
	}

	public static Vector3 ToClientRot(this uint newRot)
	{
		return new Vector3(0f, (float)newRot / 100f, 0f);
	}
}
