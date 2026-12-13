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

	private Stats _0024gXA;

	private GameObject _0024GXA;

	private CommonUIController _0024hXA;

	public bool mbFirstIn = true;

	private static GMManager _0024HXA;

	private bool _0024iXA;

	private GameObject _0024IXA;

	public static GMManager Instance => _0024HXA;

	public bool IsOpen => _0024iXA;

	private void Awake()
	{
		_0024HXA = this;
	}

	public bool _0024dob()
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

	public void _0024Dob()
	{
		if (mbFirstIn)
		{
			if (_0024dob())
			{
				_0024Eob();
				_0024fob();
				_0024Fob();
				_0024gob();
			}
			mbFirstIn = false;
		}
	}

	public void _0024eob()
	{
		if (_0024dob())
		{
			_0024iXA = !_0024iXA;
			_0024Eob(_0024iXA);
			_0024fob(_0024iXA);
			_0024Fob(_0024iXA);
			_0024gob(_0024iXA);
			_0024hob(_0024iXA);
		}
	}

	public void _0024Eob(bool _1 = true)
	{
		if (_1)
		{
			if (_0024gXA == null)
			{
				_0024gXA = gameObject.GetOrAddComponent<Stats>();
			}
			_0024gXA.enabled = true;
		}
		else if (_0024gXA != null)
		{
			_0024gXA.enabled = false;
		}
	}

	public void _0024fob(bool _1 = true)
	{
		if (_0024Gob() != null)
		{
			_0024hXA.OpenDebugGUI(_1);
		}
	}

	public void _0024Fob(bool _1 = true)
	{
		if (_1)
		{
			if (_0024GXA == null && mCommandLinePrefab != null)
			{
				_0024GXA = Object.Instantiate(mCommandLinePrefab);
				Object.DontDestroyOnLoad(_0024GXA);
			}
		}
		else if (_0024GXA != null)
		{
			Object.Destroy(_0024GXA);
			_0024GXA = null;
		}
	}

	public void _0024gob(bool _1 = true)
	{
	}

	private CommonUIController _0024Gob()
	{
		if (_0024hXA == null && CommonUITask.Instance != null)
		{
			_0024hXA = CommonUITask.Instance.m_mainCtrl;
		}
		return _0024hXA;
	}

	public void _0024hob(bool _1 = true)
	{
		if (_1)
		{
			if (mDebugConsolePrefab != null && _0024IXA == null)
			{
				_0024IXA = Object.Instantiate(mDebugConsolePrefab);
				Object.DontDestroyOnLoad(_0024IXA);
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
					if (!(_0024GXA != null) || !_0024iob(array))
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
			Object.DestroyImmediate(_0024IXA);
			_0024IXA = null;
		}
	}

	private void _0024Hob(params string[] _1)
	{
		if (_1.Length == 0)
		{
			return;
		}
		if (_1[0].Trim().Equals("+"))
		{
			_1 = _1.Skip(1).ToArray();
		}
		else if (_1[0].Trim().StartsWith("+"))
		{
			_1[0] = _1[0].Substring(1).Trim();
		}
		if (!(_0024GXA != null) || !_0024iob(_1))
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq(string.Join(" ", _1.Select((string text) => text.ToString()).ToArray()), null);
		}
	}

	private bool _0024iob(string[] _1)
	{
		if (_1.Length == 0)
		{
			return false;
		}
		CommandLineModuleNet commandLineModuleNet = null;
		CommandLineModule[] componentsInChildren = _0024GXA.GetComponent<CommandLineCore>().transform.Find("CLIU-Modules").GetComponentsInChildren<CommandLineModule>();
		foreach (CommandLineModule commandLineModule in componentsInChildren)
		{
			if (commandLineModule.commands.ContainsKey(_1[0]))
			{
				commandLineModule.commands.get_Item(_1[0])(_1.Skip(1).ToArray());
				return true;
			}
			if (commandLineModule is CommandLineModuleNet)
			{
				commandLineModuleNet = commandLineModule as CommandLineModuleNet;
			}
		}
		if (commandLineModuleNet != null)
		{
			commandLineModuleNet.C_Handle(_1);
			return true;
		}
		return false;
	}
}
