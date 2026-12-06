using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_ModelImage : DataBase
{
	public int ID;

	public int modelId;

	public float flScale;

	public float flOffsetX;

	public float flOffsetY;

	public float flOffsetZ;

	public float flRotateX;

	public float flRotateY;

	public float flRotateZ;

	public float flPortraitLightX;

	public float flPortraitLightY;

	public float flPortraitLightZ;

	public int fov;

	public int shadowType;

	public float strength;

	public float nearPlane;

	public float scaleMoveX;

	public float scaleMoveY;

	public float scaleMoveZ;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		_ = new byte[2];
		byte[] array = new byte[4];
		s.Read(array, 0, 4);
		ID = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		modelId = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		flScale = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flOffsetX = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flOffsetY = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flOffsetZ = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flRotateX = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flRotateY = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flRotateZ = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flPortraitLightX = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flPortraitLightY = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		flPortraitLightZ = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		fov = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		shadowType = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		strength = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		nearPlane = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		scaleMoveX = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		scaleMoveY = BitConverter.ToSingle(array, 0);
		s.Read(array, 0, 4);
		scaleMoveZ = BitConverter.ToSingle(array, 0);
	}
}
