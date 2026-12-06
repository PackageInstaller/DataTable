using UnityEngine;

[LEOAGHJNHIB(typeof(AudioSource))]
internal sealed class CDDHCOJGJMG : EDGEICKCMLA
{
	private AudioSource GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as AudioSource;
	}

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		FOBAMACEKJC("Clip", GDLEOKDBOJD.clip, 120);
		GDLEOKDBOJD.mute = OMAAGMEDBMF("Mute", GDLEOKDBOJD.mute, 120);
		GDLEOKDBOJD.playOnAwake = OMAAGMEDBMF("Play On Awake", GDLEOKDBOJD.playOnAwake, 120);
		GDLEOKDBOJD.loop = OMAAGMEDBMF("Loop", GDLEOKDBOJD.loop, 120);
		GUILayout.BeginHorizontal();
		GUILayout.Label("Volume", GUILayout.Width(120f));
		GDLEOKDBOJD.volume = GUILayout.HorizontalSlider(GDLEOKDBOJD.volume, 0f, 1f);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("3D Blend", GUILayout.Width(120f));
		GDLEOKDBOJD.spatialBlend = GUILayout.HorizontalSlider(GDLEOKDBOJD.spatialBlend, 0f, 1f);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(GDLEOKDBOJD.isPlaying ? "Pause" : "Play"))
		{
			if (GDLEOKDBOJD.isPlaying)
			{
				GDLEOKDBOJD.Pause();
			}
			else
			{
				GDLEOKDBOJD.UnPause();
			}
		}
		if (GUILayout.Button("Replay"))
		{
			GDLEOKDBOJD.Stop();
			GDLEOKDBOJD.Play();
		}
		if (GUILayout.Button("Stop"))
		{
			GDLEOKDBOJD.Stop();
		}
		GUILayout.EndHorizontal();
	}
}
