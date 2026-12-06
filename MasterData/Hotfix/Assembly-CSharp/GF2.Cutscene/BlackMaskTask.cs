using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(NormalActionTrack))]
[CustomStyle("BlackMask")]
[HideInMenu]
public class BlackMaskTask : NormalTaskBase
{
	public float MaskTime;

	private float TimeCounter;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		TimeCounter += Time.deltaTime;
		if (TimeCounter > MaskTime)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101159u, true);
			IsCompleted = true;
		}
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		IsCompleted = false;
		TimeCounter = 0f;
		Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(101158u, null);
	}
}
