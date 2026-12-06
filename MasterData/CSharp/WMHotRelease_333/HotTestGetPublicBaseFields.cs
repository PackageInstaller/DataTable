using UnityEngine;

public class HotTestGetPublicBaseFields : HotTestGetPublicExcludedFields
{
	public static string base_publicStaticString = "base_publicStaticString";

	public string base_publicString = "base_publicString";

	private string base_privateString = "base_privateString";

	[SerializeField]
	private string override_serializeFieldString = "override_serializeFieldString";

	public new string override_publicString = "override_publicString";

	[SerializeField]
	private string base_serializeFieldString = "base_serializeFieldString";
}
