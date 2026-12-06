using System;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("AVG")]
[JDLGJJPAOKN(typeof(NormalActionTrack))]
public class AvgTask : NormalTaskBase
{
	public uint Avgid;

	public bool canSkip;

	private float countingTime;

	private void BJIKMLMKGFF(Action EKKHGACDHMG, bool GODGGLGHBJI)
	{
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		countingTime = 0.2f;
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		IsCompleted = false;
		countingTime = 0f;
		Singleton<MessageSystemEx>.Instance.SendMessage(101158u, null);
		KECMOMBLHJL.CJCFMJDCPML(Avgid, BJIKMLMKGFF, canSkip);
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (countingTime > 0f)
		{
			countingTime -= Time.deltaTime;
			if (countingTime <= 0f)
			{
				IsCompleted = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(101159u, true);
			}
		}
	}
}
