using UnityEngine;
using UnityEngine.UI;

public class DOLIPCNMFPE : EFCONHDMOAA
{
	private Animation DCOAFBPONNO;

	private Transform IGCMLFPNIFG;

	private Text HKALECDKCIC;

	public override float JFDGPGHLCKL()
	{
		DCOAFBPONNO.Stop();
		UITweenManager.FOOIDLOIMFC(MFAEDABLJDB.transform, 0.15f, 1f, 0f);
		return 0.15f;
	}

	public DOLIPCNMFPE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE2*/;
	}

	protected override void BNFHAFJAGEO()
	{
		IGCMLFPNIFG = MFAEDABLJDB.transform.GetChild(0);
		DCOAFBPONNO = IGCMLFPNIFG.GetComponent<Animation>();
		HKALECDKCIC = MFAEDABLJDB.GetComponentInChildren<Text>();
	}

	public override void NLIODEOLIOF(JGPBBPNAOMA FCMKJABEDAA)
	{
		OCHMPMENEAD oCHMPMENEAD = FCMKJABEDAA as OCHMPMENEAD;
		HKALECDKCIC.text = oCHMPMENEAD.CBJNHMPKKCN;
	}

	public override float EKPALGJNNIE()
	{
		DCOAFBPONNO.Play();
		return DCOAFBPONNO.clip.length;
	}
}
