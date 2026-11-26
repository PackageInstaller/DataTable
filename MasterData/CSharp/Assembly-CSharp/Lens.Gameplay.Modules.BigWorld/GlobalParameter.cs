using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class GlobalParameter
{
	public EAnimatorControllerParameterType type;

	public string name;

	public float defaultFloat;

	public int defaultInt;

	public bool defaultBool;

	public string defaultString;
}
