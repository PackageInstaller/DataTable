using UnityEngine;

public class BodyPartSingleLink : MonoBehaviour, EKNIOKLBICG
{
	[SerializeField]
	private Transform[] ParentLinkTransform;

	public Transform[] FCDBLAMILHO => ParentLinkTransform;

	public BodyPartSingleLink()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void Awake()
	{
		if (ParentLinkTransform == null || ParentLinkTransform.Length == 0)
		{
			Debug.LogError("BodyPartSingleLink 设置错误 " + gameObject.name);
		}
	}
}
