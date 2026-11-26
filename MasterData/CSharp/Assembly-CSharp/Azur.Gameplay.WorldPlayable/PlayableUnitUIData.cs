using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableUnitUIData : IClass
{
	public int playableId;

	public EPlayableUIModule uiModule;

	public EPlayableUIModule mainCityModifiedModules;

	private readonly Dictionary<EPlayableUIModule, UIModuleOptions> m_ModuleOptions = new Dictionary<EPlayableUIModule, UIModuleOptions>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetModuleOptions(EPlayableUIModule flag, UIModuleOptions options)
	{
		if (m_ModuleOptions.TryGetValue(flag, out var value) && value != null && !value.takenByModule && value.objIndex != 0)
		{
			ClassManager.Free(value);
		}
		m_ModuleOptions.set_Item(flag, options);
	}

	public UIModuleOptions GetModuleOptions(EPlayableUIModule flag)
	{
		m_ModuleOptions.TryGetValue(flag, out var value);
		return value;
	}

	public void RemoveModuleData(EPlayableUIModule flag)
	{
		if (m_ModuleOptions.TryGetValue(flag, out var value) && value != null && !value.takenByModule && value.objIndex != 0)
		{
			ClassManager.Free(value);
		}
		m_ModuleOptions.Remove(flag);
	}

	public void ClearModuleData()
	{
		foreach (UIModuleOptions value in m_ModuleOptions.Values)
		{
			if (value != null && !value.takenByModule && value.objIndex != 0)
			{
				ClassManager.Free(value);
			}
		}
		m_ModuleOptions.Clear();
	}

	public void OnReset()
	{
		playableId = 0;
		uiModule = EPlayableUIModule.None;
		mainCityModifiedModules = EPlayableUIModule.None;
		ClearModuleData();
	}
}
