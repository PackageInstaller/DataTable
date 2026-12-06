using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using Live2D.Cubism.Rendering;
using UnityEngine;

namespace Live2D.Cubism.Framework.Raycasting;

public sealed class CubismRaycaster : MonoBehaviour
{
	[CompilerGenerated]
	private CubismRenderer[] EEJNONIOBJB__BackingField;

	[CompilerGenerated]
	private GIGKLJBNCBI[] CMDFOAKDBDE__BackingField;

	private CubismRenderer[] MMKIIPDICHH
	{
		[CompilerGenerated]
		get
		{
			return EEJNONIOBJB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EEJNONIOBJB__BackingField = value;
		}
	}

	private GIGKLJBNCBI[] EIDGKOBNCJE
	{
		[CompilerGenerated]
		get
		{
			return CMDFOAKDBDE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CMDFOAKDBDE__BackingField = value;
		}
	}

	public int IMHBIDPMKNF(Ray PFBDLDGDKLI, HFBENGBLJOH[] PLDNADKNAIA, float BHFBNFCPBLA = float.PositiveInfinity)
	{
		Vector3 vector = PFBDLDGDKLI.origin + PFBDLDGDKLI.direction * (PFBDLDGDKLI.direction.z / PFBDLDGDKLI.origin.z);
		Vector3 vector2 = transform.InverseTransformPoint(vector);
		vector2.z = 0f;
		float magnitude = vector.magnitude;
		if (magnitude > BHFBNFCPBLA)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < MMKIIPDICHH.Length; i++)
		{
			CubismRenderer cubismRenderer = MMKIIPDICHH[i];
			GIGKLJBNCBI gIGKLJBNCBI = EIDGKOBNCJE[i];
			if (cubismRenderer.BGPKOKAPLMK.enabled && cubismRenderer.CKLOPAMBPEE.bounds.Contains(vector2) && (gIGKLJBNCBI != GIGKLJBNCBI.Triangles || CMJCMDILBEK(cubismRenderer.CKLOPAMBPEE, vector2)))
			{
				PLDNADKNAIA[num].FPEJOMNMFJN = cubismRenderer.GetComponent<CubismDrawable>();
				PLDNADKNAIA[num].CBMMNJHIOLH = magnitude;
				PLDNADKNAIA[num].KHIIAHDOGJN = vector2;
				PLDNADKNAIA[num].PKGABAEELAA = vector;
				num++;
				if (num == PLDNADKNAIA.Length)
				{
					break;
				}
			}
		}
		return num;
	}

	public int IMHBIDPMKNF(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, HFBENGBLJOH[] PLDNADKNAIA, float BHFBNFCPBLA = float.PositiveInfinity)
	{
		return IMHBIDPMKNF(new Ray(FPCBBCBABEO, MAFGBGEHLBJ), PLDNADKNAIA, BHFBNFCPBLA);
	}

	public CubismRaycaster()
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

	private void OOBMAFNFHCM()
	{
		CubismDrawable[] array = this.EJMBEPBDDBH().IEDCKKJPOEK;
		List<CubismRenderer> list = new List<CubismRenderer>();
		List<GIGKLJBNCBI> list2 = new List<GIGKLJBNCBI>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].GetComponent<CubismRaycastable>() == null))
			{
				list.Add(array[i].GetComponent<CubismRenderer>());
				list2.Add(array[i].GetComponent<CubismRaycastable>().Precision);
			}
		}
		MMKIIPDICHH = list.ToArray();
		EIDGKOBNCJE = list2.ToArray();
	}

	private void Start()
	{
		OOBMAFNFHCM();
	}

	private bool CMJCMDILBEK(Mesh CEMFPDKCEDH, Vector3 MEEPHIGOIHK)
	{
		for (int i = 0; i < CEMFPDKCEDH.triangles.Length; i += 3)
		{
			Vector3 vector = CEMFPDKCEDH.vertices[CEMFPDKCEDH.triangles[i]];
			Vector3 vector2 = CEMFPDKCEDH.vertices[CEMFPDKCEDH.triangles[i + 1]];
			Vector3 vector3 = CEMFPDKCEDH.vertices[CEMFPDKCEDH.triangles[i + 2]];
			float num = (vector2.x - vector.x) * (MEEPHIGOIHK.y - vector2.y) - (vector2.y - vector.y) * (MEEPHIGOIHK.x - vector2.x);
			float num2 = (vector3.x - vector2.x) * (MEEPHIGOIHK.y - vector3.y) - (vector3.y - vector2.y) * (MEEPHIGOIHK.x - vector3.x);
			float num3 = (vector.x - vector3.x) * (MEEPHIGOIHK.y - vector.y) - (vector.y - vector3.y) * (MEEPHIGOIHK.x - vector.x);
			if ((num > 0f && num2 > 0f && num3 > 0f) || (num < 0f && num2 < 0f && num3 < 0f))
			{
				return true;
			}
		}
		return false;
	}
}
