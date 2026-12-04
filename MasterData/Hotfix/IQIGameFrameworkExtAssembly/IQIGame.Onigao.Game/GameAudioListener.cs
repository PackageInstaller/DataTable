using System.Collections.Generic;
using CriWare;

namespace IQIGame.Onigao.Game;

public class GameAudioListener : CriAtomListener
{
	private static List<GameAudioListener> _listeners = new List<GameAudioListener>();

	private int _priority;

	public static GameAudioListener Instance { get; private set; }

	public int priority => _priority;

	public static void RefreshInstance()
	{
		if (_listeners.Count == 0)
		{
			Instance = null;
			return;
		}
		_listeners.Sort((GameAudioListener x1, GameAudioListener x2) => x1.priority.CompareTo(x2.priority));
		Instance = _listeners.get_Item(_listeners.Count - 1);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		_listeners.Add(this);
		RefreshInstance();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		_listeners.Remove(this);
		if (Instance == this)
		{
			RefreshInstance();
		}
	}
}
