using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Option;

namespace Lens.Gameplay.Setting;

public abstract class SettingItemValue<T> : SettingItemBase, ISettingValueItem
{
	public string saveStr;

	public T value;

	public T tempValue;

	public abstract SettingValueType settingValueType { get; }

	public bool hasTemp { get; protected set; }

	public bool HasTemp => hasTemp;

	protected virtual void InternalSave()
	{
		saveStr = value.ToString();
	}

	public virtual void SaveToLocal()
	{
		InternalSave();
		string sdkUid = GameSettingManager.sdkUid;
		if (!string.IsNullOrEmpty(sdkUid))
		{
			PlayerPrefsUtility.SetString($"setting_{sdkUid}_{(int)settingType}", saveStr);
		}
	}

	public virtual void LoadSaveData(string uid)
	{
		string text = null;
		if (!string.IsNullOrEmpty(uid))
		{
			text = PlayerPrefsUtility.GetString($"setting_{uid}_{(int)settingType}");
		}
		if (string.IsNullOrEmpty(text))
		{
			T defaultValue = GetDefaultValue();
			value = defaultValue;
			InternalSave();
		}
		else
		{
			saveStr = text;
			ParseValue();
		}
	}

	public virtual void RevertToDefault(bool isUI)
	{
		T defaultValue = GetDefaultValue();
		if (isUI)
		{
			SetValueByPage(defaultValue);
			RefreshUI();
		}
		else
		{
			value = defaultValue;
			InternalSave();
		}
	}

	public virtual T GetDefaultValue()
	{
		string defaultPara = Config.defaultPara;
		return ParseString(defaultPara);
	}

	protected abstract void ParseValue();

	protected abstract T ParseString(string v);

	public virtual void SetValueWithString(string strValue)
	{
		T val = ParseString(strValue);
		SetValue(val);
	}

	public virtual void SetValueByPageWithString(string strValue)
	{
		T valueByPage = ParseString(strValue);
		SetValueByPage(valueByPage);
	}

	public virtual void SetValueByPage(string strValue)
	{
		T valueByPage = ParseString(strValue);
		SetValueByPage(valueByPage);
	}

	public virtual T GetDisplayValue()
	{
		if (hasTemp)
		{
			return tempValue;
		}
		return value;
	}

	public virtual T GetValueOrTemp()
	{
		if (hasTemp)
		{
			return tempValue;
		}
		return value;
	}

	public virtual void SetValueByUI(T v)
	{
		if (RuntimeConfigurationManager.IsRuntimePolicyActive() && GameSettingManager.IsSettingLocked(settingType))
		{
			RefreshUI();
			return;
		}
		SetValueByPage(v);
		if (!TDOptionDataTotalTable.Contains(settingType))
		{
			return;
		}
		int num = GameSettingUtil.CalCurImageLevel();
		if (num > 0 && num <= 5)
		{
			SettingItem_Image settingData = GameSettingManager.GetSettingData<SettingItem_Image>(SettingType.Image);
			if (settingData.GetValueOrTemp() != num)
			{
				settingData.SetValueByPage(num);
				settingData.RefreshUI();
			}
		}
	}

	public virtual void SetValueByPage(T v)
	{
		if (RuntimeConfigurationManager.IsRuntimePolicyActive() && GameSettingManager.IsSettingLocked(settingType))
		{
			RefreshUI();
			return;
		}
		bool flag = false;
		T val;
		int num;
		if (Config.changeImmediately == 1)
		{
			hasTemp = false;
			ref T reference = ref value;
			val = default;
			if (val == null)
			{
				val = reference;
				reference = ref val;
				if (val == null)
				{
					num = 1;
					goto IL_0073;
				}
			}
			object obj = v;
			num = ((!reference.Equals(obj)) ? 1 : 0);
			goto IL_0073;
		}
		ref T reference2 = ref tempValue;
		val = default;
		int num2;
		if (val == null)
		{
			val = reference2;
			reference2 = ref val;
			if (val == null)
			{
				num2 = 1;
				goto IL_00ca;
			}
		}
		object obj2 = v;
		num2 = ((!reference2.Equals(obj2)) ? 1 : 0);
		goto IL_00ca;
		IL_00ca:
		flag = (byte)num2 != 0;
		if (v != null && v.Equals(value))
		{
			hasTemp = false;
			tempValue = default;
		}
		else
		{
			hasTemp = true;
			tempValue = v;
		}
		goto IL_0110;
		IL_0073:
		flag = (byte)num != 0;
		value = v;
		Apply();
		SaveToLocal();
		goto IL_0110;
		IL_0110:
		if (flag)
		{
			CheckPostponeTip();
		}
		if (SettingConst.deviceLoadSetting.ContainsKey(settingType))
		{
			PageOption.deviceLoadDirty = true;
		}
	}

	protected virtual void CheckPostponeTip()
	{
		List<int> postpone = Config.postpone;
		int item = (AppConfigManager.IsPcPlatformForUI ? 1 : 2);
		if (postpone.Contains(item) && AzurWorld.Instance.inGame)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_option_changescenetip"));
		}
	}

	public string GetStringValue()
	{
		InternalSave();
		return saveStr;
	}

	public void ApplyTemp()
	{
		if (hasTemp)
		{
			value = tempValue;
			hasTemp = false;
			tempValue = default;
			Apply();
			SaveToLocal();
		}
	}

	public void ApplyOutSideWithString(string strValue)
	{
		T val = value;
		T val2 = ParseString(strValue);
		value = val2;
		Apply();
		value = val;
	}

	public void ApplyOutSide(T applyValue)
	{
		T val = value;
		value = applyValue;
		Apply();
		value = val;
	}

	public virtual void SetValue(T v)
	{
		value = v;
		InternalSave();
	}
}
