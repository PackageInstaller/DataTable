using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PCKeyComponent : MonoBehaviour
{
	public bool isCtrlByPC = true;

	protected GameObject KNACCEJCOMG;

	private string EFAOABPGIJN = string.Empty;

	public GameObject prefab;

	[CompilerGenerated]
	private bool DAAMBNGHJCO__BackingField;

	private string ODABMLGKIBL
	{
		get
		{
			return EFAOABPGIJN;
		}
		set
		{
			EFAOABPGIJN = value;
		}
	}

	public GameObject HFMJBAMEBMN => KNACCEJCOMG;

	public bool GHLGOHAFBLD
	{
		[CompilerGenerated]
		get
		{
			return DAAMBNGHJCO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DAAMBNGHJCO__BackingField = value;
		}
	}

	public GameObject GPJCOMGOKNB()
	{
		if (KNACCEJCOMG == null)
		{
			OnEnable();
		}
		KNACCEJCOMG.name = "PCKey_Content";
		return KNACCEJCOMG;
	}

	public Text LPGHBBNLIFA()
	{
		if (KNACCEJCOMG == null)
		{
			OnEnable();
		}
		KNACCEJCOMG.name = "PCKey_Content";
		return BJELBPNBMGF.HFDJAMHIMAA<Text>(KNACCEJCOMG.transform, "Text_Num");
	}

	public TextMeshProUGUI LAMHCABPIOO()
	{
		if (KNACCEJCOMG == null)
		{
			OnEnable();
		}
		KNACCEJCOMG.name = "PCKey_Content";
		return BJELBPNBMGF.HFDJAMHIMAA<TextMeshProUGUI>(KNACCEJCOMG.transform, "Text_Num");
	}

	protected void OnEnable()
	{
		if (KNACCEJCOMG == null)
		{
			KNACCEJCOMG = Object.Instantiate(prefab, transform);
		}
		KNACCEJCOMG.name = "PCKey_Content";
		if (isCtrlByPC && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			gameObject.SetActive(value: true);
		}
	}
}
