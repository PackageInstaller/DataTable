using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class HotTestGetPublicInstanceFields : HotTestGetPublicBaseFields
{
	public static string publicStaticString = "publicStaticString";

	public string publicString = "publicString";

	private string privateString = "privateString";

	[SerializeField]
	private string override_serializeFieldString = "override_serializeFieldString";

	public new string override_publicString = "override_publicString";

	[SerializeField]
	private string serializeFieldString = "serializeFieldString";

	public static void Test()
	{
		if (WMUtilPlatform.IsEditor)
		{
			List<FieldInfo> publicFields = HotHelper.GetPublicFields(typeof(HotTestGetPublicInstanceFields), typeof(HotTestGetPublicExcludedFields));
			List<string> list = new List<string>();
			for (int i = 0; i < publicFields.Count; i++)
			{
				list.Add(publicFields.get_Item(i).Name);
				Debug.LogError(publicFields.get_Item(i).Name);
			}
			WMUtils.Assert(list.Contains("publicString"));
			WMUtils.Assert(list.Contains("serializeFieldString"));
			WMUtils.Assert(list.Contains("override_publicString"));
			WMUtils.Assert(list.Contains("override_serializeFieldString"));
			WMUtils.Assert(list.Contains("base_publicString"));
			WMUtils.Assert(list.Contains("base_serializeFieldString"));
			WMUtils.Assert(!list.Contains("base_publicStaticString"));
			WMUtils.Assert(!list.Contains("base_privateString"));
			WMUtils.Assert(!list.Contains("publicStaticString"));
			WMUtils.Assert(!list.Contains("privateString"));
			WMUtils.Assert(list.IndexOf("override_serializeFieldString") == list.IndexOf("override_serializeFieldString"));
			WMUtils.Assert(list.IndexOf("override_publicString") == list.IndexOf("override_publicString"));
			WMUtils.Assert(!list.Contains("exclude_publicStaticString"));
			WMUtils.Assert(!list.Contains("exclude_publicString"));
			WMUtils.Assert(!list.Contains("exclude_serializeFieldString"));
		}
	}
}
