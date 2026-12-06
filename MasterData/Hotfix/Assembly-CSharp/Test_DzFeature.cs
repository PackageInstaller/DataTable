using DarkSpace;
using UnityEngine;

public class Test_DzFeature : MonoBehaviour
{
	public GameObject target;

	public GameObject m_TimelinePrefab;

	public Test_DzFeature()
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

	private void DALJAHPCFAI()
	{
		DzEntityMono component = gameObject.GetComponent<DzEntityMono>();
		if (!(component == null))
		{
			component.DABMFHCKJLB<HGGFJMJPJKF>(OJBOOLFJPHN.DzRagDollComp)?.AEIPNKKBFGE(target.transform, Vector3.forward, 1.2f);
		}
	}

	private void FLGAIOBOCFK()
	{
		DzEntityMono component = gameObject.GetComponent<DzEntityMono>();
		if (!(component == null))
		{
			Vector3 mAFGBGEHLBJ = component.gameObject.transform.InverseTransformPoint(target.transform.position);
			component.DABMFHCKJLB<HGGFJMJPJKF>(OJBOOLFJPHN.DzRagDollComp)?.AEIPNKKBFGE(target.transform, mAFGBGEHLBJ, 1f);
		}
	}

	public void PDNJDHNIIGA()
	{
		CAACJJFPMAO cAACJJFPMAO = new CAACJJFPMAO();
		cAACJJFPMAO.JNJMGPMMKMM = 17;
		cAACJJFPMAO.DDFILLABJKL = "1001";
		DMAIBPDOCDD.NGPPPKMKLDC.CMGHKBPOABN(cAACJJFPMAO);
	}
}
