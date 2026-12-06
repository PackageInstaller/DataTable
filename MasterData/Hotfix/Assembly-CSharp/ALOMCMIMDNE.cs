using System;
using UnityEngine;

public static class ALOMCMIMDNE
{
	public static bool BCKAPJOFODM(Vector3 FOKCCMBPPMC, Vector3 OEKBDIEELED, uint PAPJDGEPNMB, Vector2 MICLJJNHJEA)
	{
		if (float.IsNaN(MICLJJNHJEA.x) || float.IsInfinity(MICLJJNHJEA.x) || MICLJJNHJEA.x <= 0f)
		{
			return false;
		}
		double num = Math.Abs((double)FOKCCMBPPMC.x - (double)OEKBDIEELED.x);
		double num2 = Math.Abs((double)FOKCCMBPPMC.z - (double)OEKBDIEELED.z);
		switch (PAPJDGEPNMB)
		{
		case 1u:
			return num * num + num2 * num2 <= (double)MICLJJNHJEA.x * (double)MICLJJNHJEA.x;
		case 2u:
			if (!float.IsNaN(MICLJJNHJEA.y) && !float.IsInfinity(MICLJJNHJEA.y) && MICLJJNHJEA.y > 0f && num <= (double)MICLJJNHJEA.x * 0.5)
			{
				return num2 <= (double)MICLJJNHJEA.y * 0.5;
			}
			break;
		}
		return false;
	}
}
