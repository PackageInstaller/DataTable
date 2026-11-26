namespace UnityEngine.Rendering.Azur;

public static class GameoObjectDefine
{
	private static Transform _camTransCache;

	public static Transform CamTrans
	{
		get
		{
			if (_camTransCache == null)
			{
				_camTransCache = Camera.main?.transform;
			}
			return _camTransCache;
		}
	}

	public static void InvalidateCamTransCache()
	{
		_camTransCache = null;
	}
}
