using System.Collections.Generic;

namespace CSnap.Client;

public class BgmManager
{
	private static BgmManager _instance;

	private Stack<string> _bgmStack = new Stack<string>();

	private string _curBgm;

	private const string KEY_STOP_BGM = "stop_bgm_common";

	private string _curAmb;

	private const string KEY_STOP_AMB = "stop_levelamb";

	private bool _bgmPausing;

	public static BgmManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new BgmManager();
			}
			return _instance;
		}
	}

	public void PlayBGM(string bgm, bool clearStack = false)
	{
		if (bgm != null && !bgm.Equals(_curBgm))
		{
			if (clearStack)
			{
				_bgmStack.Clear();
			}
			else if (!string.IsNullOrEmpty(_curBgm))
			{
				_bgmStack.Push(_curBgm);
			}
			EndBGM();
			if (bgm != "")
			{
				AudioManager.Instance.PostBGMEvent(bgm);
			}
			_curBgm = bgm;
		}
	}

	public void StopBGM(string stopBgm)
	{
		if (stopBgm.Equals(_curBgm))
		{
			EndBGM();
			if (_bgmStack.Count > 0)
			{
				string text = _bgmStack.Pop();
				AudioManager.Instance.PostBGMEvent(text);
				_curBgm = text;
			}
		}
	}

	public void StopBGM()
	{
		EndBGM();
		if (_bgmStack.Count > 0)
		{
			string text = _bgmStack.Pop();
			AudioManager.Instance.PostBGMEvent(text);
			_curBgm = text;
		}
	}

	private void EndBGM()
	{
		AudioManager.Instance.PostBGMEvent("stop_bgm_common");
		_curBgm = string.Empty;
	}

	public void PauseBGM()
	{
		_bgmPausing = true;
		AudioManager.Instance.PostBGMEvent("stop_bgm_common");
	}

	public void ResumeBGM()
	{
		if (_bgmPausing)
		{
			_bgmPausing = false;
			if (!string.IsNullOrEmpty(_curBgm))
			{
				AudioManager.Instance.PostBGMEvent(_curBgm);
			}
		}
	}

	public void PlayAmb(string amb)
	{
		if (amb != null && !amb.Equals(_curAmb))
		{
			StopAmb();
			if (amb != "")
			{
				AudioManager.Instance.PostBGMEvent(amb);
			}
			_curAmb = amb;
		}
	}

	public void StopAmb()
	{
		AudioManager.Instance.PostBGMEvent("stop_levelamb");
		_curBgm = string.Empty;
	}

	public void ResumeAmb()
	{
		if (!string.IsNullOrEmpty(_curBgm))
		{
			AudioManager.Instance.PostBGMEvent(_curBgm);
		}
	}
}
