using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractData : IClass
{
	public int componentSID;

	public FormatLangString btnName;

	public string customBtnName;

	public bool isLeaveAction;

	public bool playAnimation;

	public bool allowBattleInteract;

	public Vector3 hostPosition;

	public Vector3 hostForward;

	public string overrideParam;

	public bool showReddot;

	public bool press;

	public int sId { get; private set; }

	public TDWorldInteract Config { get; private set; }

	public int ConfigId => Config.id;

	public InteractType InteractType => (InteractType)Config.interactAction;

	public InteractGrandType InteractGrandType => (InteractGrandType)Config.interactEffectType;

	public int ConfigPriority => Config.priority;

	public int? OverridePriority { get; set; }

	public int Priority => OverridePriority ?? ConfigPriority;

	public float ConfigRange => Config.interactRange;

	public float? OverrideRange { get; internal set; }

	public float Range => OverrideRange ?? ConfigRange;

	public string ConfigBtnIcon
	{
		get
		{
			string[] icon = Config.icon;
			if (icon == null || icon.Length == 0)
			{
				return string.Empty;
			}
			return icon[0];
		}
	}

	public string OverrideBtnIcon { get; set; }

	public string BtnIcon => OverrideBtnIcon ?? ConfigBtnIcon;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string buttonShowText
	{
		get
		{
			if (!string.IsNullOrEmpty(customBtnName))
			{
				return customBtnName;
			}
			if (btnName == null)
			{
				return string.Empty;
			}
			string value = btnName.Value;
			if (string.IsNullOrEmpty(value))
			{
				TDWords data = TDWordsTable.GetData(value);
				if (data != null)
				{
					return data.words.value;
				}
			}
			return value;
		}
	}

	internal void Initialize(int sid, int componentId, TDWorldInteract config, string param)
	{
		sId = sid;
		componentSID = componentId;
		Config = config;
		overrideParam = param;
		SetLangString(config.desc);
	}

	public void SetLangString(LangString str, object param1 = null, object param2 = null, object param3 = null, object param4 = null, object param5 = null, object param6 = null)
	{
		if (btnName == null)
		{
			btnName = PoolManager.Instance.FastGet<FormatLangString>();
		}
		btnName.SetLangString(str, param1, param2, param3, param4, param5, param6);
	}

	public void SetCustomBtnName(string name)
	{
		customBtnName = name;
	}

	public void OnReset()
	{
		sId = 0;
		componentSID = 0;
		Config = default;
		OverridePriority = null;
		OverrideRange = null;
		OverrideBtnIcon = null;
		customBtnName = null;
		if (btnName != null)
		{
			FormatLangString.Free(btnName);
			btnName = null;
		}
		isLeaveAction = false;
		playAnimation = false;
		allowBattleInteract = false;
		hostPosition = Vector3.zero;
		hostForward = Vector3.zero;
		overrideParam = string.Empty;
		showReddot = false;
		press = false;
	}
}
