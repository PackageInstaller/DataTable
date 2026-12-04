using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ServerItemView : MonoBehaviour
{
	private Toggle _toggle;

	private uint _serverId;

	private SelectServerPanelController _window;

	private MonoServerItem monoData;

	public void Init(ServerInfo serverInfo, SelectServerPanelController window)
	{
		monoData = GetComponent<MonoServerItem>();
		_window = window;
		_serverId = serverInfo.server_info.server_id;
		if (TryGetComponent<Toggle>(out _toggle))
		{
			_toggle.isOn = false;
			_toggle.group = window.GetToggleGroup();
			_toggle.onValueChanged.AddListener(OnToggleChange);
		}
		monoData.imgnew.gameObject.SetActive(value: false);
		monoData.imgnew.gameObject.SetActive(value: false);
		monoData.txtserver.text = serverInfo.server_info.name;
	}

	public void Destroy()
	{
		_toggle.onValueChanged.RemoveListener(OnToggleChange);
	}

	public void SetToggle()
	{
		_toggle.isOn = true;
	}

	private void OnToggleChange(bool arg)
	{
		if (arg)
		{
			_window.ChangeServerId(_serverId);
		}
	}
}
