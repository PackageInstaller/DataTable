using System;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ObstacleInfo : ISerializeByteBuf
{
	public bool isStatic;

	public int x;

	public int y;

	public int w;

	public int h;

	public int height;

	public bool isClient = true;

	public bool isCapsule => h == 0;

	public int radius => w;

	public int rectW => w;

	public int rectH => h;

	public bool invalid
	{
		get
		{
			if (w != 0)
			{
				return height == 0;
			}
			return true;
		}
	}

	public int maxDisToCenter
	{
		get
		{
			if (!isCapsule)
			{
				return Math.Max(w, h) / 2;
			}
			return w;
		}
	}

	public override string ToString()
	{
		return string.Format("isStatic={0}, x={1}, y={2}, {3}", isStatic, x, y, isCapsule ? ("radius=" + radius) : $"rectW:{rectW}, rectH:{rectH}");
	}

	public bool IntersectsCharacterCapsule(Vector3Logic entityPos, float rotationY, Vector3Logic footPos, float characterRadius, float characterHeight)
	{
		float num = footPos.y + characterRadius;
		float num2 = footPos.y + characterHeight - characterRadius;
		float num3 = entityPos.y;
		float num4 = entityPos.y + (float)height;
		float num5 = characterRadius;
		float num7;
		float num8;
		if (isCapsule)
		{
			float num6 = Math.Max((float)height * 0.5f - (float)radius, 0f);
			num3 = entityPos.y + (float)height * 0.5f - num6;
			num4 = entityPos.y + (float)height * 0.5f + num6;
			num7 = footPos.x - entityPos.x;
			num8 = footPos.z - entityPos.z;
			num5 += (float)radius;
		}
		else
		{
			GetLocalPoint(entityPos, rotationY, footPos, out var localX, out var localZ);
			num7 = Math.Max(Math.Abs(localX) - (float)w * 0.5f, 0f);
			num8 = Math.Max(Math.Abs(localZ) - (float)h * 0.5f, 0f);
		}
		float num9 = Math.Max(Math.Max(num3 - num2, num - num4), 0f);
		return num7 * num7 + num9 * num9 + num8 * num8 < num5 * num5;
	}

	public Vector3Logic GetCharacterExitPoint(Vector3Logic entityPos, float rotationY, Vector3Logic referencePos, float characterRadius, int direction)
	{
		float num3;
		float num4;
		float num;
		float num2;
		if (isCapsule)
		{
			rotationY = 0f;
			num = (num2 = 0f);
			num3 = (num4 = (float)radius + characterRadius + 1f);
		}
		else
		{
			GetLocalPoint(entityPos, rotationY, referencePos, out num, out num2);
			num = Math.Max((float)(-w) * 0.5f, Math.Min((float)w * 0.5f, num));
			num2 = Math.Max((float)(-h) * 0.5f, Math.Min((float)h * 0.5f, num2));
			num3 = (float)w * 0.5f + characterRadius + 1f;
			num4 = (float)h * 0.5f + characterRadius + 1f;
		}
		switch (direction)
		{
		case 0:
			num = num3;
			break;
		case 1:
			num = 0f - num3;
			break;
		case 2:
			num2 = num4;
			break;
		case 3:
			num2 = 0f - num4;
			break;
		default:
			throw new ArgumentOutOfRangeException("direction");
		}
		if (!isCapsule)
		{
			num += (float)x;
			num2 += (float)y;
		}
		double num5 = (double)rotationY * Math.PI / 180.0;
		float num6 = (float)Math.Cos(num5);
		float num7 = (float)Math.Sin(num5);
		return new Vector3Logic(entityPos.x + num6 * num + num7 * num2, referencePos.y, entityPos.z - num7 * num + num6 * num2);
	}

	private void GetLocalPoint(Vector3Logic entityPos, float rotationY, Vector3Logic point, out float localX, out float localZ)
	{
		double num = (double)rotationY * Math.PI / 180.0;
		float num2 = (float)Math.Cos(num);
		float num3 = (float)Math.Sin(num);
		float num4 = point.x - entityPos.x;
		float num5 = point.z - entityPos.z;
		localX = num2 * num4 - num3 * num5 - (float)x;
		localZ = num3 * num4 + num2 * num5 - (float)y;
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isStatic);
		_buf.WriteInt(x);
		_buf.WriteInt(y);
		_buf.WriteInt(w);
		_buf.WriteInt(h);
		_buf.WriteInt(height);
		_buf.WriteBool(isClient);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isStatic = _buf.ReadBool();
		x = _buf.ReadInt();
		y = _buf.ReadInt();
		w = _buf.ReadInt();
		h = _buf.ReadInt();
		height = _buf.ReadInt();
		isClient = _buf.ReadBool();
	}
}
