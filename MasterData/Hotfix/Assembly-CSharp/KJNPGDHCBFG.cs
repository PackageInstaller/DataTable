using UnityEngine;
using UnityEngine.UI;

public class KJNPGDHCBFG : HPEFBLANMMJ
{
	private Animation DCOAFBPONNO;

	private Transform IGCMLFPNIFG;

	private Text HKALECDKCIC;

	protected override void BNFHAFJAGEO()
	{
		IGCMLFPNIFG = MFAEDABLJDB.transform.GetChild(0);
		DCOAFBPONNO = IGCMLFPNIFG.GetComponent<Animation>();
		HKALECDKCIC = MFAEDABLJDB.GetComponentInChildren<Text>();
	}

	public override void NLIODEOLIOF(JJOEEGPJMJH FCMKJABEDAA)
	{
		NKAOOOPBMKF nKAOOOPBMKF = FCMKJABEDAA as NKAOOOPBMKF;
		HKALECDKCIC.text = nKAOOOPBMKF.CBJNHMPKKCN;
	}

	public override float JFDGPGHLCKL()
	{
		DCOAFBPONNO.Stop();
		UITweenManager.FOOIDLOIMFC(MFAEDABLJDB.transform, 0.15f, 1f, 0f);
		return 0.15f;
	}

	public override float EKPALGJNNIE()
	{
		DCOAFBPONNO.Play();
		return DCOAFBPONNO.clip.length;
	}
}
