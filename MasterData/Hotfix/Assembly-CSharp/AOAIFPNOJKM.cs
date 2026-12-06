using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class AOAIFPNOJKM : EFCONHDMOAA, CMENKALMHHI
{
	private Animation DCOAFBPONNO;

	private Transform IGCMLFPNIFG;

	private Text HKALECDKCIC;

	[CompilerGenerated]
	private int EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private MHJEANKGOCI FJHHADOLMPE__BackingField;

	public int BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public float FHGFCABIMMN => DCOAFBPONNO.clip.length;

	public MHJEANKGOCI IOAPDOPANGH
	{
		[CompilerGenerated]
		get
		{
			return FJHHADOLMPE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FJHHADOLMPE__BackingField = value;
		}
	}

	public void PADJHECFOCO()
	{
		EKPALGJNNIE();
	}

	public override float JFDGPGHLCKL()
	{
		DCOAFBPONNO.Stop();
		UITweenManager.FOOIDLOIMFC(MFAEDABLJDB.transform, 0.15f, 1f, 0f);
		return 0.15f;
	}

	public AOAIFPNOJKM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE2*/;
	}

	public override void NLIODEOLIOF(JGPBBPNAOMA FCMKJABEDAA)
	{
		if (FCMKJABEDAA is IAKHNFCKHLP iAKHNFCKHLP)
		{
			HKALECDKCIC.text = iAKHNFCKHLP.CBJNHMPKKCN;
			BJHIGAPDGBP = iAKHNFCKHLP.BJHIGAPDGBP;
		}
	}

	public void ENGADFKMDHK()
	{
		JFDGPGHLCKL();
	}

	public void CLMHKIKNFKA()
	{
		IGCMLFPNIFG.gameObject.SetActive(value: true);
	}

	public void BNMIMODLHDJ()
	{
		IGCMLFPNIFG.gameObject.SetActive(value: false);
	}

	protected override void BNFHAFJAGEO()
	{
		IGCMLFPNIFG = MFAEDABLJDB.transform.GetChild(0);
		DCOAFBPONNO = IGCMLFPNIFG.GetComponent<Animation>();
		HKALECDKCIC = MFAEDABLJDB.GetComponentInChildren<Text>();
	}

	public override float EKPALGJNNIE()
	{
		DCOAFBPONNO.Play();
		return DCOAFBPONNO.clip.length;
	}
}
