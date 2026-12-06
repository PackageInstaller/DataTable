using UnityEngine;

public class MapMusicCtrl : HotBehaviour
{
	private bool _inited;

	private FadeMusic _curBGM;

	private FadeMusic _oldBGM;

	private MapBGMPoint[] _soundPoints;

	public void InitBGM()
	{
		_inited = true;
		AudioListener[] componentsInChildren = gameObject.GetComponentsInChildren<AudioListener>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		_soundPoints = gameObject.GetHotComponentsInChildren<MapBGMPoint>();
		if (_curBGM == null)
		{
			_curBGM = FadeMusic.Create(transform);
		}
		if (_oldBGM == null)
		{
			_oldBGM = FadeMusic.Create(transform);
		}
		if (_soundPoints.Length > 0)
		{
			_curBGM.StartFadeIn(_soundPoints[0].soundsPath);
		}
	}

	public static void PlayClip3D(string clipPath, Vector3 position)
	{
	}
}
