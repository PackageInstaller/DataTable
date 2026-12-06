using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using UnityEngine;

[LEOAGHJNHIB(typeof(CubismParametersInspector))]
internal sealed class KEEGBPGABCB : EDGEICKCMLA
{
	private CubismParametersInspector GDLEOKDBOJD;

	[CompilerGenerated]
	private CubismParameter[] IGMMCFMKNFP__BackingField;

	[CompilerGenerated]
	private string[] LKLPOBKEIDE__BackingField;

	private CubismParameter[] BJMDHBMDEPI
	{
		[CompilerGenerated]
		get
		{
			return IGMMCFMKNFP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IGMMCFMKNFP__BackingField = value;
		}
	}

	private string[] NOBMINJJCFK
	{
		[CompilerGenerated]
		get
		{
			return LKLPOBKEIDE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LKLPOBKEIDE__BackingField = value;
		}
	}

	private bool IIIIEDEGGIB => BJMDHBMDEPI != null;

	private void NPDMGKJOMDO()
	{
		BJMDHBMDEPI = GDLEOKDBOJD.EJMBEPBDDBH(HIMFFDNFCAL: true).BJMDHBMDEPI;
		NOBMINJJCFK = new string[BJMDHBMDEPI.Length];
		for (int i = 0; i < BJMDHBMDEPI.Length; i++)
		{
			CubismDisplayInfoParameterName component = BJMDHBMDEPI[i].GetComponent<CubismDisplayInfoParameterName>();
			ref string reference = ref NOBMINJJCFK[i];
			string text;
			if (component != null)
			{
				text = (string.IsNullOrEmpty(component.DisplayName) ? component.Name : component.DisplayName);
			}
			else
			{
				text = string.Empty;
			}
			reference = text;
		}
	}

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		if (!IIIIEDEGGIB)
		{
			NPDMGKJOMDO();
		}
		bool flag = false;
		for (int i = 0; i < BJMDHBMDEPI.Length; i++)
		{
			string lOFOELMBDBM = (string.IsNullOrEmpty(NOBMINJJCFK[i]) ? BJMDHBMDEPI[i].BJHIGAPDGBP : NOBMINJJCFK[i]);
			BJMDHBMDEPI[i].Value = BHOMPMLGPDC(lOFOELMBDBM, BJMDHBMDEPI[i].Value, 120);
		}
		if (GUILayout.Button("Reset"))
		{
			CubismParameter[] array = BJMDHBMDEPI;
			foreach (CubismParameter obj in array)
			{
				obj.Value = obj.EAJIPAJNGOG;
			}
			flag = true;
		}
		if (flag)
		{
			GDLEOKDBOJD.EJMBEPBDDBH().CFLKNLHFMAK();
		}
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as CubismParametersInspector;
		NPDMGKJOMDO();
	}
}
