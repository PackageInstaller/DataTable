using UnityEngine;

[LEOAGHJNHIB(typeof(Transform))]
internal sealed class LOBMFDMHJBF : EDGEICKCMLA
{
	private Transform GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Transform;
	}

	public override void BEGKLNCAFOL()
	{
		AOAMDNMCKCN("Child Count", GDLEOKDBOJD.childCount, 120);
		GDLEOKDBOJD.position = BKANKAOPEDN("Position", GDLEOKDBOJD.position, 120);
		GDLEOKDBOJD.rotation = Quaternion.Euler(BKANKAOPEDN("Rotation", GDLEOKDBOJD.eulerAngles, 120));
		GDLEOKDBOJD.localPosition = BKANKAOPEDN("Local Position", GDLEOKDBOJD.localPosition, 120);
		GDLEOKDBOJD.localRotation = Quaternion.Euler(BKANKAOPEDN("Local Rotation", GDLEOKDBOJD.localEulerAngles, 120));
		GDLEOKDBOJD.localScale = BKANKAOPEDN("Scale", GDLEOKDBOJD.localScale, 120);
		GUILayout.BeginHorizontal();
		if (GUILayout.RepeatButton("x-"))
		{
			GDLEOKDBOJD.Translate(-0.1f, 0f, 0f, Space.Self);
		}
		if (GUILayout.RepeatButton("x+"))
		{
			GDLEOKDBOJD.Translate(0.1f, 0f, 0f, Space.Self);
		}
		if (GUILayout.RepeatButton("y-"))
		{
			GDLEOKDBOJD.Translate(0f, -0.1f, 0f, Space.Self);
		}
		if (GUILayout.RepeatButton("y+"))
		{
			GDLEOKDBOJD.Translate(0f, 0.1f, 0f, Space.Self);
		}
		if (GUILayout.RepeatButton("z-"))
		{
			GDLEOKDBOJD.Translate(0f, 0f, -0.1f, Space.Self);
		}
		if (GUILayout.RepeatButton("z+"))
		{
			GDLEOKDBOJD.Translate(0f, 0f, 0.1f, Space.Self);
		}
		GUILayout.EndHorizontal();
	}
}
