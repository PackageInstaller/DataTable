using System;
using UnityEngine;

namespace AVG3DSystem;

[Serializable]
public class AVG3DLinearValue
{
	private float time;

	private float timeCurrent;

	private float valueBegin;

	private float valueEnd;

	private float valueCurrent;

	private bool unscaled;

	public AVG3DLinearValue(bool NCABABGKOEE = false)
	{
		unscaled = NCABABGKOEE;
	}

	public void LPGHBBNLIFA(float LMPKNNDBFFF, float BFOCBKFLLKN, float MBPJMDDLDJO)
	{
		time = LMPKNNDBFFF;
		timeCurrent = 0f;
		valueBegin = BFOCBKFLLKN;
		valueEnd = MBPJMDDLDJO;
		valueCurrent = BFOCBKFLLKN;
	}

	public float BDCJABPHONE()
	{
		return valueCurrent;
	}

	public void EKOAALFBNOF()
	{
		if (!AEGLHKANJBO())
		{
			timeCurrent = Mathf.Min(timeCurrent + PDEDHBDBNJL.IMMHABCMKEK(unscaled), time);
			valueCurrent = Mathf.Lerp(valueBegin, valueEnd, timeCurrent / time);
		}
	}

	public bool AEGLHKANJBO()
	{
		return timeCurrent >= time;
	}

	public void NIJCKENBIHJ()
	{
		time = 0f;
		timeCurrent = 0f;
		valueBegin = 0f;
		valueEnd = 0f;
		valueCurrent = 0f;
	}
}
