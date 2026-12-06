using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[LEOAGHJNHIB(typeof(Button))]
internal sealed class EJMAHAADPKM : EDGEICKCMLA
{
	private Button GDLEOKDBOJD;

	private int CLFIOFKLGGL;

	private List<string> FKPBHIIPOKB = new List<string>();

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.interactable = OMAAGMEDBMF("Interactable", GDLEOKDBOJD.interactable, 120);
		GUILayout.BeginHorizontal();
		GUILayout.Label($"OnClick Event Count: {CLFIOFKLGGL}");
		GUI.enabled = CLFIOFKLGGL > 0;
		if (GUILayout.Button("LFOBCGNGCPB"))
		{
			GDLEOKDBOJD.onClick.Invoke();
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		for (int i = 0; i < FKPBHIIPOKB.Count; i++)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(FKPBHIIPOKB.get_Item(i));
			GUILayout.EndHorizontal();
		}
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Button;
		CLFIOFKLGGL = GDLEOKDBOJD.onClick.GetPersistentEventCount();
		FKPBHIIPOKB.Clear();
		for (int i = 0; i < CLFIOFKLGGL; i++)
		{
			FKPBHIIPOKB.Add($"{i + 1}: {GDLEOKDBOJD.onClick.GetPersistentTarget(i).name} / {GDLEOKDBOJD.onClick.GetPersistentMethodName(i)}()");
		}
	}
}
