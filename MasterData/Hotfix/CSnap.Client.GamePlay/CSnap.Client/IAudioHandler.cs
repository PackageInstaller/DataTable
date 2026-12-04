using UnityEngine;

namespace CSnap.Client;

public interface IAudioHandler
{
	GameObject GetAkGameObj();

	int GetAkGameObjCount()
	{
		return 1;
	}

	GameObject[] GetAllAkGameObj()
	{
		return null;
	}

	GameObject GetAkGameObj(FAkGameObjParam param, ref AudioManager.EndOfEventCallback endOfEventCallback)
	{
		return GetAkGameObj();
	}
}
