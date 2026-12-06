using System.Collections.Generic;
using UnityEngine;

public class DisableLightSetting : MonoBehaviour
{
	private static HashSet<DisableLightSetting> EIIFOPMHDKF = new HashSet<DisableLightSetting>();

	private GameObject EAHPCHHMHOF;

	public string LightSettingNodeName = "_LightSetting";

	private void OnDestroy()
	{
		EIIFOPMHDKF.Remove(this);
	}

	private void OnEnable()
	{
		EAHPCHHMHOF = GameObject.Find("_LightSetting");
		if (EAHPCHHMHOF != null)
		{
			if (EAHPCHHMHOF.activeSelf)
			{
				EAHPCHHMHOF.SetActive(value: false);
			}
			else
			{
				EAHPCHHMHOF = null;
			}
		}
	}

	private void Awake()
	{
		EIIFOPMHDKF.Add(this);
	}

	private void OnDisable()
	{
		if (EAHPCHHMHOF != null)
		{
			EAHPCHHMHOF.SetActive(value: true);
			EAHPCHHMHOF = null;
		}
	}

	public static void FGABEMPBKIO(bool NMBFAHLNFFF)
	{
		foreach (DisableLightSetting item in EIIFOPMHDKF)
		{
			item.enabled = NMBFAHLNFFF;
		}
	}

	public static void PFLIODAFLGI(bool ECACABAAFDJ)
	{
		foreach (DisableLightSetting item in EIIFOPMHDKF)
		{
			item.gameObject.SetActive(ECACABAAFDJ);
		}
	}
}
