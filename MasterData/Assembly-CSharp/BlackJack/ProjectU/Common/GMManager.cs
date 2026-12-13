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

	private Stats _0024pVA;

	private GameObject _0024PVA;

	private CommonUIController _0024qVA;

	public bool mbFirstIn = true;

	private static GMManager _0024QVA;

	private bool _0024rVA;

	private GameObject _0024RVA;

	public static GMManager Instance => _0024QVA;

	public bool IsOpen => _0024rVA;

	private void Awake()
	{
		_0024QVA = this;
	}

	public bool _0024ZNb()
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

	public void _0024aob()
	{
		if (mbFirstIn)
		{
			if (_0024ZNb())
			{
				_0024bob();
				_0024Bob();
				_0024cob();
				_0024Cob();
			}
			mbFirstIn = false;
		}
	}

	public void _0024Aob()
	{
		if (_0024ZNb())
		{
			_0024rVA = !_0024rVA;
			_0024bob(_0024rVA);
			_0024Bob(_0024rVA);
			_0024cob(_0024rVA);
			_0024Cob(_0024rVA);
			_0024Dob(_0024rVA);
		}
	}

	public void _0024bob(bool _1 = true)
	{
		if (_1)
		{
			if (_0024pVA == null)
			{
				_0024pVA = gameObject.GetOrAddComponent<Stats>();
			}
			_0024pVA.enabled = true;
		}
		else if (_0024pVA != null)
		{
			_0024pVA.enabled = false;
		}
	}

	public void _0024Bob(bool _1 = true)
	{
		if (_0024dob() != null)
		{
			_0024qVA.OpenDebugGUI(_1);
		}
	}

	public void _0024cob(bool _1 = true)
	{
		if (_1)
		{
			if (_0024PVA == null && mCommandLinePrefab != null)
			{
				_0024PVA = Object.Instantiate(mCommandLinePrefab);
				Object.DontDestroyOnLoad(_0024PVA);
			}
		}
		else if (_0024PVA != null)
		{
			Object.Destroy(_0024PVA);
			_0024PVA = null;
		}
	}

	public void _0024Cob(bool _1 = true)
	{
	}

	private CommonUIController _0024dob()
	{
		if (_0024qVA == null && CommonUITask.Instance != null)
		{
			_0024qVA = CommonUITask.Instance.m_mainCtrl;
		}
		return _0024qVA;
	}

	public void _0024Dob(bool _1 = true)
	{
		if (_1)
		{
			if (mDebugConsolePrefab != null && _0024RVA == null)
			{
				_0024RVA = Object.Instantiate(mDebugConsolePrefab);
				Object.DontDestroyOnLoad(_0024RVA);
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
					if (!(_0024PVA != null) || !_0024Eob(array))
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
			Object.DestroyImmediate(_0024RVA);
			_0024RVA = null;
		}
	}

	private void _0024eob(params string[] _1)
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
		if (!(_0024PVA != null) || !_0024Eob(_1))
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq(string.Join(" ", _1.Select((string text) => text.ToString()).ToArray()), null);
		}
	}

	private bool _0024Eob(string[] _1)
	{
		if (_1.Length == 0)
		{
			return false;
		}
		CommandLineModuleNet commandLineModuleNet = null;
		CommandLineModule[] componentsInChildren = _0024PVA.GetComponent<CommandLineCore>().transform.Find("CLIU-Modules").GetComponentsInChildren<CommandLineModule>();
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
