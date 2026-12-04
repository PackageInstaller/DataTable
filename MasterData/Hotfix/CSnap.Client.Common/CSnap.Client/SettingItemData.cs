using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

[Serializable]
public class SettingItemData
{
	public int currentSelectedRoleId;

	public ESettingItemStatus SettingItemStatus;

	public SettingItemType Type;

	public ulong TitleName;

	public string SourcePlayerPrefsName;

	public Func<bool, int> InitialValue;

	public bool BooleanValue;

	public Func<List<string>> GetDropDownList;

	public Action<int> OnValueChange;

	public Action<SettingItemData, bool> OnToggleValueChange;

	public int eRedDotUnit;

	public Func<bool> redCheckFunc;

	public float MaxValue = 100f;

	public ulong TipsName;

	public ulong btnStr;

	public bool enable;

	public string PlayerPrefsName => MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(SourcePlayerPrefsName);

	public int GetInitialValue(bool getDefault, int? roleId = null)
	{
		if (SourcePlayerPrefsName == null)
		{
			return 0;
		}
		return MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(SourcePlayerPrefsName, getDefault, roleId);
	}
}
