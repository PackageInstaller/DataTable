namespace AzurEngine.Streamix;

public enum StreamixEventType : byte
{
	InstanceCreated,
	InstanceDestroyed,
	LodTransition,
	VisibilityAdded,
	VisibilityRemoved,
	KeywordChanged,
	PropertyChanged,
	ShaderOverrideChanged,
	ArchetypeRegistered,
	ArchetypeUnregistered,
	CapacityExpanded,
	ParameterTweaked
}
