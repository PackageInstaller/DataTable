using System;
using System.Collections.Generic;
using PlanarReflections3;
using UnityEngine;

public class SceneEffectGameMaster : MonoBehaviour
{
	[Flags]
	public enum IBEPGMGJDKJ
	{
		反射场景 = 1,
		反射角色 = 2
	}

	private static SceneEffectGameMaster HIBKCGELMJI;

	private PlanarReflectionsRenderer[] JJMBJGOEDHD;

	private List<PlanarReflectionsCaster> ANPMOGBFHEE;

	private WaterSystem[] JIFADPDOEMI;

	public IBEPGMGJDKJ testMode;

	public int testOpenCount;

	public static void CIFKOEIFGFD(bool IJGFEIPLPLK)
	{
		HIBKCGELMJI.LPGHBBNLIFA();
		WaterSystem[] jIFADPDOEMI = HIBKCGELMJI.JIFADPDOEMI;
		if (jIFADPDOEMI != null)
		{
			WaterSystem[] array = jIFADPDOEMI;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = IJGFEIPLPLK;
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		ANPMOGBFHEE = new List<PlanarReflectionsCaster>();
		JJMBJGOEDHD = GetComponentsInChildren<PlanarReflectionsRenderer>();
		PlanarReflectionsRenderer[] jJMBJGOEDHD = JJMBJGOEDHD;
		foreach (PlanarReflectionsRenderer planarReflectionsRenderer in jJMBJGOEDHD)
		{
			ANPMOGBFHEE.Add(planarReflectionsRenderer.GetComponent<PlanarReflectionsCaster>());
		}
		JIFADPDOEMI = GetComponentsInChildren<WaterSystem>();
	}

	private void OnEnable()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this;
		}
	}

	public static void MHEPCMGKAAG(IBEPGMGJDKJ GDOKHMHOCKH, int DMIDKGNJHCN)
	{
		HIBKCGELMJI.LPGHBBNLIFA();
		if (HIBKCGELMJI.JJMBJGOEDHD == null)
		{
			return;
		}
		for (int i = 0; i < HIBKCGELMJI.JJMBJGOEDHD.Length; i++)
		{
			if (i < DMIDKGNJHCN)
			{
				HIBKCGELMJI.JJMBJGOEDHD[i].enabled = true;
				PlanarReflectionsRenderer obj = HIBKCGELMJI.JJMBJGOEDHD[i];
				LayerMask layerMask = 0;
				if (GDOKHMHOCKH.HasFlag(IBEPGMGJDKJ.反射场景))
				{
					layerMask = (int)layerMask | 1;
					layerMask = (int)layerMask | 0x200;
					layerMask = (int)layerMask | 0x8000;
					layerMask = (int)layerMask | 0x80000;
					layerMask = (int)layerMask | 0x800000;
					layerMask = (int)layerMask | 0x1000000;
				}
				if (GDOKHMHOCKH.HasFlag(IBEPGMGJDKJ.反射角色))
				{
					layerMask = (int)layerMask | 0x2000;
				}
				obj.OOHBLBIMLHK.reflectLayers = layerMask;
			}
			else
			{
				HIBKCGELMJI.JJMBJGOEDHD[i].enabled = false;
			}
		}
	}

	public SceneEffectGameMaster()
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

	public void KOPEFMIMJMK()
	{
		MHEPCMGKAAG(testMode, testOpenCount);
	}
}
