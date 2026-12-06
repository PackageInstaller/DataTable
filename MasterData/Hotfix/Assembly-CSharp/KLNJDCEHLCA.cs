using UnityEngine;

public class KLNJDCEHLCA : MCKDKOLAOEB.ANINKHPPHEN
{
	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		return DCLOFOAMGCK.Quality;
	}

	public KLNJDCEHLCA(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(IBBCCIFKNNG("Quality") + " " + IBBCCIFKNNG("Information"), GUILayout.Height(20f));
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical("Box", GUILayout.Height(275f));
		GUILayout.Label(IBBCCIFKNNG("Graphics Quality") + ": " + IBBCCIFKNNG(QualitySettings.names[QualitySettings.GetQualityLevel()]));
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Min FPS"), POBECHAPKKJ));
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Max FPS"), CJPOELDKIHG));
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(IBBCCIFKNNG("Lower"), GUILayout.Height(20f)))
		{
			QualitySettings.DecreaseLevel();
		}
		if (GUILayout.Button(IBBCCIFKNNG("Upgrade"), GUILayout.Height(20f)))
		{
			QualitySettings.IncreaseLevel();
		}
		GUILayout.EndHorizontal();
	}
}
