using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class MyQuaternionExtension
{
	public static MyQuaternion ToMyQuaternion(this Quaternion vec)
	{
		return new MyQuaternion(vec.x.ToFloat(), vec.y.ToFloat(), vec.z.ToFloat(), vec.w.ToFloat());
	}

	public static Quaternion ToQuaternion(this MyQuaternion vec)
	{
		return new Quaternion(vec.x.ToFloat(), vec.y.ToFloat(), vec.z.ToFloat(), vec.w.ToFloat());
	}

	public static Quaternion ToQuaternion(this MyVector3 vec)
	{
		return Quaternion.Euler(vec.x.ToFloat(), vec.y.ToFloat(), vec.z.ToFloat());
	}

	public static MyFloat ToRadian(this MyQuaternion a)
	{
		MyQuaternion myQuaternion = MyQuaternion.Inverse(a);
		return MyFloat.Acos((MyQuaternion.identity * myQuaternion).w);
	}
}
