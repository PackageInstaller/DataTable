using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class GlobalParameter2
{
	public EAnimatorControllerParameterType2 type;

	public string name;

	public float defaultFloat;

	public int defaultInt;

	public bool defaultBool;

	public string defaultString;
}
