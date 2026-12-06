using System;
using UnityEngine;

namespace GF.DarKov.VolumeTrigger;

[Serializable]
public struct DarKovVolumeTriggerExportData
{
	public const int DataLength = 10;

	public const int AabbLength = 6;

	public uint triggerId;

	public uint groupId;

	public int shape;

	public float[] d;

	public float[] aabb;

	public byte mode;

	public byte phase;

	public byte business;

	public uint cutsceneId;

	public byte initiallyActive;

	public Vector3 Center => new Vector3(d[0], d[1], d[2]);

	public Quaternion Rotation => IPCOMGMNIIL.BEJFCNHFLDE(new Quaternion(d[3], d[4], d[5], d[6]));

	public Vector3 Size => new Vector3(d[7], d[8], d[9]);

	public Vector3 AabbMin => new Vector3(aabb[0], aabb[1], aabb[2]);

	public Vector3 AabbMax => new Vector3(aabb[3], aabb[4], aabb[5]);

	public static DarKovVolumeTriggerExportData CPHAJOBJLKL(uint NBLKKEKGAGC, uint DONIJOKCEHD, BPIPJGMGHJP FJGNLLKNIHD, Vector3 OEKBDIEELED, Quaternion IEJOGHOKIIB, Vector3 MICLJJNHJEA, Vector3 FDAPMDNMMOO, Vector3 BOLDNNGEDEB, GHJBANOJLLM GDOKHMHOCKH, MBAAFEHFPMH GEGHENLENEF, GBAJFMGECMA DHBGCLPPJDD = GBAJFMGECMA.None, uint MOOFPJHEOFA = 0u, bool EEEFENMCGLF = true)
	{
		return new DarKovVolumeTriggerExportData
		{
			triggerId = NBLKKEKGAGC,
			groupId = DONIJOKCEHD,
			shape = (int)FJGNLLKNIHD,
			d = new float[10] { OEKBDIEELED.x, OEKBDIEELED.y, OEKBDIEELED.z, IEJOGHOKIIB.x, IEJOGHOKIIB.y, IEJOGHOKIIB.z, IEJOGHOKIIB.w, MICLJJNHJEA.x, MICLJJNHJEA.y, MICLJJNHJEA.z },
			aabb = new float[6] { FDAPMDNMMOO.x, FDAPMDNMMOO.y, FDAPMDNMMOO.z, BOLDNNGEDEB.x, BOLDNNGEDEB.y, BOLDNNGEDEB.z },
			mode = (byte)GDOKHMHOCKH,
			phase = (byte)GEGHENLENEF,
			business = (byte)DHBGCLPPJDD,
			cutsceneId = MOOFPJHEOFA,
			initiallyActive = (byte)(EEEFENMCGLF ? 1 : 0)
		};
	}
}
