using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.UI;
using IngameDebugConsole;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class GMManager : MonoBehaviour
{
	public GameObject mCommandLinePrefab;

	public GameObject mDebugConsolePrefab;

	private Stats _0024ByA;

	private GameObject _0024cyA;

	private CommonUIController _0024CyA;

	public bool mbFirstIn = true;

	private static GMManager _0024dyA;

	private bool _0024DyA;

	private GameObject _0024eyA;

	public static GMManager Instance => _0024dyA;

	public bool IsOpen => _0024DyA;

	private void Awake()
	{
		_0024dyA = this;
	}

	public bool _0024jOb()
	{
		string serverSettingInfoValue = Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(Singleton<ServerSettingManager>.Instance.GMMenuKey);
		if (string.IsNullOrEmpty(serverSettingInfoValue))
		{
			return false;
		}
		if (serverSettingInfoValue.ToLower().Equals("true"))
		{
			return true;
		}
		return false;
	}

	public void _0024JOb()
	{
		if (mbFirstIn)
		{
			if (_0024jOb())
			{
				_0024KOb();
				_0024lOb();
				_0024LOb();
				_0024mOb();
			}
			mbFirstIn = false;
		}
	}

	public void _0024kOb()
	{
		if (_0024jOb())
		{
			_0024DyA = !_0024DyA;
			_0024KOb(_0024DyA);
			_0024lOb(_0024DyA);
			_0024LOb(_0024DyA);
			_0024mOb(_0024DyA);
			_0024nOb(_0024DyA);
		}
	}

	public void _0024KOb(bool p1 = true)
	{
		if (p1)
		{
			if (_0024ByA == null)
			{
				_0024ByA = gameObject.GetOrAddComponent<Stats>();
			}
			_0024ByA.enabled = true;
		}
		else if (_0024ByA != null)
		{
			_0024ByA.enabled = false;
		}
	}

	public void _0024lOb(bool p1 = true)
	{
		if (_0024MOb() != null)
		{
			_0024CyA.OpenDebugGUI(p1);
		}
	}

	public void _0024LOb(bool p1 = true)
	{
		if (p1)
		{
			if (_0024cyA == null && mCommandLinePrefab != null)
			{
				_0024cyA = Object.Instantiate(mCommandLinePrefab);
				Object.DontDestroyOnLoad(_0024cyA);
			}
		}
		else if (_0024cyA != null)
		{
			Object.Destroy(_0024cyA);
			_0024cyA = null;
		}
	}

	public void _0024mOb(bool p1 = true)
	{
	}

	private CommonUIController _0024MOb()
	{
		if (_0024CyA == null && CommonUITask.Instance != null)
		{
			_0024CyA = CommonUITask.Instance.m_mainCtrl;
		}
		return _0024CyA;
	}

	public void _0024nOb(bool p1 = true)
	{
		if (p1)
		{
			if (mDebugConsolePrefab != null && _0024eyA == null)
			{
				_0024eyA = Object.Instantiate(mDebugConsolePrefab);
				Object.DontDestroyOnLoad(_0024eyA);
			}
			DebugCommandCustomExtension.GMReqMethod = (params string[] array) =>
			{
				if (array.Length != 0)
				{
					if (array[0].Trim().Equals("+"))
					{
						array = array.Skip(1).ToArray();
					}
					else if (array[0].Trim().StartsWith("+"))
					{
						array[0] = array[0].Substring(1).Trim();
					}
					if (!(_0024cyA != null) || !_0024oOb(array))
					{
						CommandLineModuleNet.GMCmd.SendGMCmdReq(string.Join(" ", array.Select((string text) => text.ToString()).ToArray()), null);
					}
				}
			};
			if (DebugLogManager.Instance != null)
			{
				CommandLineCore.PrintAction = DebugLogManager.Instance.PrintCommandResultLog;
			}
		}
		else
		{
			Object.DestroyImmediate(_0024eyA);
			_0024eyA = null;
		}
	}

	private void _0024NOb(params string[] p1)
	{
		if (p1.Length == 0)
		{
			return;
		}
		if (p1[0].Trim().Equals("+"))
		{
			p1 = p1.Skip(1).ToArray();
		}
		else if (p1[0].Trim().StartsWith("+"))
		{
			p1[0] = p1[0].Substring(1).Trim();
		}
		if (!(_0024cyA != null) || !_0024oOb(p1))
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq(string.Join(" ", p1.Select((string text) => text.ToString()).ToArray()), null);
		}
	}

	private bool _0024oOb(string[] p1)
	{
		if (p1.Length == 0)
		{
			return false;
		}
		CommandLineModuleNet commandLineModuleNet = null;
		CommandLineModule[] componentsInChildren = _0024cyA.GetComponent<CommandLineCore>().transform.Find("CLIU-Modules").GetComponentsInChildren<CommandLineModule>();
		foreach (CommandLineModule commandLineModule in componentsInChildren)
		{
			if (commandLineModule.commands.ContainsKey(p1[0]))
			{
				commandLineModule.commands.get_Item(p1[0])(p1.Skip(1).ToArray());
				return true;
			}
			if (commandLineModule is CommandLineModuleNet)
			{
				commandLineModuleNet = commandLineModule as CommandLineModuleNet;
			}
		}
		if (commandLineModuleNet != null)
		{
			commandLineModuleNet.C_Handle(p1);
			return true;
		}
		return false;
	}
}
