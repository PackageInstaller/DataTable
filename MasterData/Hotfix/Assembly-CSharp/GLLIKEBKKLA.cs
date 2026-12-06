using UnityEngine;

[LEOAGHJNHIB(typeof(ParticleSystem))]
internal sealed class GLLIKEBKKLA : EDGEICKCMLA
{
	private ParticleSystem GDLEOKDBOJD;

	private ParticleSystem.MainModule HMOOKLEGKIM;

	public override void BEGKLNCAFOL()
	{
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(GDLEOKDBOJD.isPlaying ? "Pause" : "Play"))
		{
			if (GDLEOKDBOJD.isPlaying)
			{
				GDLEOKDBOJD.Pause();
			}
			else
			{
				GDLEOKDBOJD.Play();
			}
		}
		if (GUILayout.Button("Restart"))
		{
			GDLEOKDBOJD.Stop();
			GDLEOKDBOJD.Play();
		}
		if (GUILayout.Button("Stop"))
		{
			GDLEOKDBOJD.Stop();
		}
		GUILayout.EndHorizontal();
		AOAMDNMCKCN("Particles", GDLEOKDBOJD.particleCount, 120);
		HMOOKLEGKIM.loop = OMAAGMEDBMF("Loop", HMOOKLEGKIM.loop, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as ParticleSystem;
		HMOOKLEGKIM = GDLEOKDBOJD.main;
	}
}
