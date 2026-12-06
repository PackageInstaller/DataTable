using UnityEngine;
using UnityEngine.Playables;

namespace Framework.Utils;

public class TimelineTransitionTest : MonoBehaviour
{
	public PlayableDirector directorA;

	public PlayableDirector directorB;

	public float duration = 1f;

	private IDHMPIIFMKF AGDGOHALFBI;

	private void PPCBHCDODMI()
	{
		AGDGOHALFBI = new IDHMPIIFMKF(directorA, directorB, duration, NGLAEIKDHJO: true);
	}

	private void IGGEIOPJECE()
	{
		AGDGOHALFBI = new IDHMPIIFMKF(directorB, directorA, duration, NGLAEIKDHJO: true);
	}

	private void Update()
	{
		if (AGDGOHALFBI != null && AGDGOHALFBI.Update())
		{
			AGDGOHALFBI = null;
		}
	}

	private void OnDestroy()
	{
		if (AGDGOHALFBI != null)
		{
			AGDGOHALFBI.NIJCKENBIHJ();
			AGDGOHALFBI = null;
		}
	}
}
