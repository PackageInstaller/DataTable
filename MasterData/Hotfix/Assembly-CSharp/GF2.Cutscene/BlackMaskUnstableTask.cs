using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(NormalActionTrack))]
[HideInMenu]
[CustomStyle("BlackMask")]
public class BlackMaskUnstableTask : NormalTaskBase
{
	public float MaskTime;

	private float TimeCounter;

	private AJKNCHEJGEA m_MaskTimer;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		IsCompleted = true;
		m_MaskTimer = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(MaskTime, (object NAPOICNDPCB) =>
		{
			m_MaskTimer = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(101159u, true);
		});
	}

	public override void FLKHFKCODLD(IPMMENMINMA BJNGHCLFJAL)
	{
		m_MaskTimer?.CMDIPCEEPHO();
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		IsCompleted = false;
		TimeCounter = 0f;
		Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(101158u, null);
	}

	[CompilerGenerated]
	private void DNPEOLCMIGH(object NAPOICNDPCB)
	{
		m_MaskTimer = null;
		Singleton<MessageSystemEx>.Instance.SendMessage(101159u, true);
	}
}
