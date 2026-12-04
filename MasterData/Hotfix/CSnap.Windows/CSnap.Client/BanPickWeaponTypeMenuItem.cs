using System;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BanPickWeaponTypeMenuItem : MonoBehaviour
{
	public Action<int> OnSelectCallback;

	[SerializeField]
	private UIToggleEx mainToggle;

	private int _index;

	public void Awake()
	{
		mainToggle.onValueChanged.AddListener(OnValueChanged);
	}

	private void OnValueChanged(bool isOn)
	{
		if (isOn)
		{
			OnSelectCallback?.Invoke(_index);
		}
	}

	public void UpdateCell(int typeId, int selectType, int index)
	{
		_index = index;
		if (typeId != -1)
		{
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(typeId);
			mainToggle.SetIcon(roleType.TypeIcon);
		}
		mainToggle.SetIsOnWithoutNotify(typeId == selectType);
	}
}
