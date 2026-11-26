namespace AzurEngine.Streamix.Culling;

public enum EntryState : byte
{
	Default = 0,
	Delete = 9,
	None = 10,
	New = 11,
	MustAdd = 101,
	MustIgnore = 109
}
