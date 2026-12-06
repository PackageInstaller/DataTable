using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;
using UnityEngine;

public class LevelUpAnimator : MonoBehaviour
{
	private GameObject HAADIOCLEDP;

	private ParticleSystem[] LOAMEFJMMPJ;

	private AJKNCHEJGEA FIPHCMMAGEP;

	private EffectAudioComponent LFJOMPDEELN;

	public void IABFCGFMNAE(PlayerComponents FOKCCMBPPMC)
	{
		FKDCICCNLKE();
		if (FIPHCMMAGEP != null)
		{
			ICGGOGPHKPI();
		}
		PCIKKIOHMNI();
		Singleton<IAEHKHOJJGL>.Instance.HIKOFGJBMLK = true;
		FIPHCMMAGEP = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			EBGEJMPGJHM();
			ICGGOGPHKPI();
			FIPHCMMAGEP.OFCHJEBIIKP();
			FIPHCMMAGEP = null;
		});
	}

	private void OnEnable()
	{
		ACHBMGAKEIC.CODDLFEJLDA += IABFCGFMNAE;
	}

	public void ICGGOGPHKPI()
	{
		if (SingleTon<PlayerComponents>.IMEHFOJFKKB.state != CNKFDJKJPLF.Die)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIShootBuffSelDialog);
		}
	}

	public void FKDCICCNLKE()
	{
		HAADIOCLEDP.SetActive(value: true);
		for (int i = 0; i < LOAMEFJMMPJ.Length; i++)
		{
			if (!LOAMEFJMMPJ[i].isPlaying)
			{
				LOAMEFJMMPJ[i].Play();
			}
		}
		if (LFJOMPDEELN != null)
		{
			LFJOMPDEELN.PADJHECFOCO();
		}
	}

	public LevelUpAnimator()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PCIKKIOHMNI()
	{
		if (FIPHCMMAGEP != null)
		{
			FIPHCMMAGEP.OFCHJEBIIKP();
			FIPHCMMAGEP = null;
		}
		Singleton<IAEHKHOJJGL>.Instance.HIKOFGJBMLK = false;
	}

	private void Start()
	{
		HAADIOCLEDP = transform.Find("LevelUpEffect").gameObject;
		LOAMEFJMMPJ = HAADIOCLEDP.GetComponentsInChildren<ParticleSystem>();
		Singleton<IAEHKHOJJGL>.Instance.LCAEGEEMKII(HAADIOCLEDP);
		LFJOMPDEELN = gameObject.GetComponentInChildren<EffectAudioComponent>();
	}

	[CompilerGenerated]
	private void FKHIPDMMKNG(object BPHHALPPCME)
	{
		EBGEJMPGJHM();
		ICGGOGPHKPI();
		FIPHCMMAGEP.OFCHJEBIIKP();
		FIPHCMMAGEP = null;
	}

	public void EBGEJMPGJHM()
	{
		for (int i = 0; i < LOAMEFJMMPJ.Length; i++)
		{
			if (LOAMEFJMMPJ[i].isPlaying)
			{
				LOAMEFJMMPJ[i].Stop();
			}
		}
		HAADIOCLEDP.SetActive(value: false);
	}

	private void OnDisable()
	{
		ACHBMGAKEIC.CODDLFEJLDA -= IABFCGFMNAE;
		PCIKKIOHMNI();
	}

	private void OnDestroy()
	{
		PCIKKIOHMNI();
	}
}
