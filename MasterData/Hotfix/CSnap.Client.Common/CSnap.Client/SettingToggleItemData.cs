using System;
using System.Collections.Generic;

namespace CSnap.Client;

public class SettingToggleItemData : SettingItemData
{
	public List<ulong> ToggleShowStrs;

	public int buttonGroupCount;

	public Func<bool> ExclusiveActionFirst;

	public Func<bool> ExclusiveActionSecond;

	public Func<bool> ExclusiveActionThird;

	public Func<bool> ExclusiveActionFourth;

	public Func<bool> CanOpenCheck;
}
