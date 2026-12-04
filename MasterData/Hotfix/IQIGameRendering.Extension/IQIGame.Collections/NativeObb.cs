using Unity.Mathematics;

namespace IQIGame.Collections;

public struct NativeObb
{
	public float3 point;

	public float3 axisX;

	public float3 axisY;

	public float3 axisZ;

	public float3x4 value => new float3x4(point, axisX, axisY, axisZ);

	public float3x4 TopCorners
	{
		get
		{
			float3 c = point + axisX + axisY + axisZ;
			float3 c2 = point - axisX + axisY + axisZ;
			float3 c3 = point - axisX + axisY - axisZ;
			float3 c4 = point + axisX + axisY - axisZ;
			return new float3x4(c, c2, c3, c4);
		}
	}

	public float3x4 BottomCorners
	{
		get
		{
			float3 c = point + axisX - axisY + axisZ;
			float3 c2 = point - axisX - axisY + axisZ;
			float3 c3 = point - axisX - axisY - axisZ;
			float3 c4 = point + axisX - axisY - axisZ;
			return new float3x4(c, c2, c3, c4);
		}
	}

	public float3 GetCorner(int index)
	{
		return index switch
		{
			0 => point + axisX + axisY + axisZ, 
			1 => point - axisX + axisY + axisZ, 
			2 => point - axisX + axisY - axisZ, 
			3 => point + axisX + axisY - axisZ, 
			4 => point + axisX - axisY + axisZ, 
			5 => point - axisX - axisY + axisZ, 
			6 => point - axisX - axisY - axisZ, 
			7 => point + axisX - axisY - axisZ, 
			_ => default, 
		};
	}

	public float4x4 GetPlane(int side)
	{
		float3 zero = float3.zero;
		float3 zero2 = float3.zero;
		float3 float5 = float3.zero;
		switch (side)
		{
		case 0:
			zero = axisZ;
			zero2 = axisY;
			float5 = axisX;
			break;
		case 1:
			zero = axisZ;
			zero2 = axisY;
			float5 = -axisX;
			break;
		case 2:
			zero = axisX;
			zero2 = axisZ;
			float5 = axisY;
			break;
		case 3:
			zero = axisX;
			zero2 = axisZ;
			float5 = -axisY;
			break;
		case 4:
			zero = axisX;
			zero2 = axisY;
			float5 = axisZ;
			break;
		case 5:
			zero = axisX;
			zero2 = axisY;
			float5 = -axisZ;
			break;
		}
		float3 float6 = point + float5;
		float3 float7 = math.normalize(float5);
		float3 xyz = float6 + zero + zero2;
		float3 xyz2 = float6 - zero + zero2;
		float3 xyz3 = float6 - zero - zero2;
		float3 xyz4 = float6 + zero - zero2;
		return new float4x4(new float4(xyz, float7.x), new float4(xyz2, float7.y), new float4(xyz3, float7.z), new float4(xyz4, 0f));
	}
}
