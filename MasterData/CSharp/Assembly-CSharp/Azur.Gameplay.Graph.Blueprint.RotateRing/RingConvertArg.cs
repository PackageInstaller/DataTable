using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint.RotateRing;

public class RingConvertArg
{
	[Name("石环Id", 0)]
	public int ringId;

	[Name("旋转角度", 0)]
	public int rotateAngle;

	[Name("旋转轴(0-X,1-Y,2-Z)", 0)]
	public int rotateAxis;

	[Name("旋转速度", 0)]
	public float rotateSpeed;

	[Name("正确角度", 0)]
	public List<int> correctAngles;

	public string ConvertToStrArg()
	{
		return string.Format("{0}{1},{2},{3},{4},{5}", "ringConfig_", ringId, rotateAngle, rotateAxis, rotateSpeed, string.Join(",", correctAngles));
	}

	public static RingConvertArg Parse(string ringCfg)
	{
		RingConvertArg ringConvertArg = new RingConvertArg();
		string[] array = ringCfg.Substring("ringConfig_".Length).Split(',');
		int i = 0;
		ringConvertArg.ringId = int.Parse(array[i++]);
		ringConvertArg.rotateAngle = int.Parse(array[i++]);
		ringConvertArg.rotateAxis = int.Parse(array[i++]);
		ringConvertArg.rotateSpeed = float.Parse(array[i++]);
		ringConvertArg.correctAngles = new List<int>(array.Length - i);
		for (; i < array.Length; i++)
		{
			ringConvertArg.correctAngles.Add(int.Parse(array[i]));
		}
		return ringConvertArg;
	}
}
