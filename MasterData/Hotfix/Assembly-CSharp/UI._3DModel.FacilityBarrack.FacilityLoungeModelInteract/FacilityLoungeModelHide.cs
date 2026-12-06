using System.Collections.Generic;
using UnityEngine;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

public class FacilityLoungeModelHide : MonoBehaviour
{
	public string[] hideNameList;

	public Vector3 cameraPostation;

	public Vector3 cameraRotation;

	private List<Transform> CMOODHNNGDD;

	private Vector3 PPPNMJEGOMP;

	private Vector3 CMNAPDMBCPF;

	public void GNIMJIMAIPG(bool JMIBAFKJDJF = true)
	{
		if (CMOODHNNGDD != null && CMOODHNNGDD.Count != 0)
		{
			for (int i = 0; i < CMOODHNNGDD.Count; i++)
			{
				CMOODHNNGDD.get_Item(i).gameObject.SetActive(JMIBAFKJDJF);
			}
		}
	}

	public Vector3 CDHOBBLIFHF()
	{
		return cameraRotation;
	}

	public void KOBFMKENBEE(Transform IIHMKDNGOAA)
	{
		if (hideNameList.Length == 0)
		{
			return;
		}
		if (CMOODHNNGDD == null)
		{
			CMOODHNNGDD = new List<Transform>();
		}
		for (int i = 0; i < hideNameList.Length; i++)
		{
			Transform[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.name.Equals(hideNameList[i]))
				{
					CMOODHNNGDD.Add(transform);
				}
			}
		}
	}

	public Vector3 BJGMANCPMDE()
	{
		return cameraPostation;
	}

	public FacilityLoungeModelHide()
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
}
