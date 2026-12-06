using UnityEngine;

public class HotTestGetPublicExcludedFields
{
	public static string exclude_publicStaticString = "exclude_publicStaticString";

	public string exclude_publicString = "exclude_publicString";

	[SerializeField]
	private string override_serializeFieldString = "override_serializeFieldString";

	public string override_publicString = "override_publicString";

	[SerializeField]
	private string exclude_serializeFieldString = "exclude_serializeFieldString";
}
