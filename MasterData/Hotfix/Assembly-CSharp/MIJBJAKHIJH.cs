using UnityEngine;

public class MIJBJAKHIJH : OOIFNLHINCO
{
	public GameObject BPNAMLNEDMJ;

	public override void ENFCNBDNALJ(bool DKGGFGBKJKE)
	{
		BPNAMLNEDMJ = new GameObject();
		BPNAMLNEDMJ.name = "CameraRange";
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		float num3 = IPDOOONLBFL.MHPACOAEGAP.AEGDKGKFIEC();
		float num4 = 40f;
		for (int i = 0; i < CBDEDCBFMNI.Count; i++)
		{
			NILHJCGNPPL nILHJCGNPPL = CBDEDCBFMNI.get_Item(i);
			if (nILHJCGNPPL.BDFDDDMNJBL < num)
			{
				num = nILHJCGNPPL.BDFDDDMNJBL;
			}
			if (nILHJCGNPPL.BOMFNOBHNJA < num2)
			{
				num2 = nILHJCGNPPL.BOMFNOBHNJA;
			}
		}
		for (int j = 0; j < CBDEDCBFMNI.Count; j++)
		{
			NILHJCGNPPL nILHJCGNPPL2 = CBDEDCBFMNI.get_Item(j);
			NILHJCGNPPL nILHJCGNPPL3 = CBDEDCBFMNI.get_Item((j + 1) % CBDEDCBFMNI.Count);
			Vector3 vector = new Vector3((float)nILHJCGNPPL2.BDFDDDMNJBL * num3, num4 / 2f, (float)nILHJCGNPPL2.BOMFNOBHNJA * num3);
			Vector3 vector2 = new Vector3((float)nILHJCGNPPL3.BDFDDDMNJBL * num3, num4 / 2f, (float)nILHJCGNPPL3.BOMFNOBHNJA * num3);
			if (nILHJCGNPPL2.BDFDDDMNJBL == num)
			{
				vector -= Vector3.right * num3 * 2f;
			}
			if (nILHJCGNPPL3.BDFDDDMNJBL == num)
			{
				vector2 -= Vector3.right * num3 * 2f;
			}
			if (nILHJCGNPPL2.BOMFNOBHNJA == num2)
			{
				vector -= Vector3.forward * num3 * 2f;
			}
			if (nILHJCGNPPL3.BOMFNOBHNJA == num2)
			{
				vector2 -= Vector3.forward * num3 * 2f;
			}
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.transform.SetParent(BPNAMLNEDMJ.transform);
			gameObject.transform.position = (vector + vector2) / 2f;
			gameObject.transform.localScale = new Vector3(Mathf.Max(1f, Mathf.Abs(vector2.x - vector.x)), num4, Mathf.Max(1f, Mathf.Abs(vector2.z - vector.z)));
			gameObject.name = "CameraRange:" + j;
			gameObject.layer = 11;
			gameObject.GetComponent<MeshRenderer>().enabled = false;
		}
	}
}
