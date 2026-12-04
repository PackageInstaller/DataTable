using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class LgRecastUtility
{
	public static Vector3Logic RecastPos2PosInCM(float[] src)
	{
		return new Vector3Logic((0f - src[0]) * 100f, src[1] * 100f, src[2] * 100f);
	}

	public static void PosInCM2RecastPos(Vector3Logic src, float[] dest)
	{
		dest[0] = (0f - src.x) / 100f;
		dest[1] = src.y / 100f;
		dest[2] = src.z / 100f;
	}

	public static void ObstacleInfo2RecastBox(Vector3Logic entityPos, ObstacleInfo info, float[] center, float[] halfBounds, float rotationY)
	{
		Vector3Logic vector3Logic;
		if (info.x == 0 && info.y == 0)
		{
			vector3Logic = entityPos;
		}
		else if (rotationY == 0f)
		{
			vector3Logic = entityPos + new Vector3Logic(info.x, 0f, info.y);
		}
		else
		{
			Vector3Logic vector3Logic2 = LgMathUtil.RotateOffset(new Vector3Logic(info.x, 0f, info.y), rotationY);
			vector3Logic = entityPos + vector3Logic2;
		}
		center[0] = (0f - vector3Logic.x) / 100f;
		center[1] = (entityPos.y + (float)info.height / 2f) / 100f;
		center[2] = vector3Logic.z / 100f;
		halfBounds[0] = (float)info.rectW / 2f / 100f;
		halfBounds[1] = (float)info.height / 2f / 100f;
		halfBounds[2] = (float)info.rectH / 2f / 100f;
	}
}
