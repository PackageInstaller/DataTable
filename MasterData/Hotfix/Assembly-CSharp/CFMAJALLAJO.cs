using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;
using UnityEngine;

public class CFMAJALLAJO : MHBKGGJEDMD
{
	private AVG3DCommand_ReplaceSceneObject GLJBNGDOGIO;

	public string NLLNEHBHPBG;

	public string AJJILDDOBCD;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DCommandReplaceSceneObject engine.DataManager.MetaData == null.");
			return;
		}
		Dictionary<string, GameObject> oMJEDNJEBBN = KABEFJGNOMD.IBLHFEPPAHI.MetaData.OMJEDNJEBBN;
		if (oMJEDNJEBBN.ContainsKey(NLLNEHBHPBG) && oMJEDNJEBBN.ContainsKey(AJJILDDOBCD))
		{
			GameObject gameObject = oMJEDNJEBBN.get_Item(NLLNEHBHPBG);
			GameObject gameObject2 = oMJEDNJEBBN.get_Item(AJJILDDOBCD);
			if (gameObject != null && gameObject2 != null)
			{
				gameObject2.transform.parent = gameObject.transform.parent;
				gameObject2.transform.localPosition = gameObject.transform.localPosition;
				gameObject2.transform.localRotation = gameObject.transform.localRotation;
				gameObject2.transform.localScale = gameObject.transform.localScale;
				gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
				gameObject2.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	public CFMAJALLAJO(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			GLJBNGDOGIO = KILDIENPFIK as AVG3DCommand_ReplaceSceneObject;
			NLLNEHBHPBG = GLJBNGDOGIO.SourceItemName;
			AJJILDDOBCD = GLJBNGDOGIO.TargetItemName;
			if (GLJBNGDOGIO.IsMergeCommand)
			{
				GLJBNGDOGIO.delay = 0f;
			}
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}
}
