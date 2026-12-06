using CommonFrameWork;
using UnityEngine;

public class MPHOFODGKPA : OOIFNLHINCO
{
	protected Object JOKHGFMKLHL;

	protected override void OONPKLNIDAK()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JOKHGFMKLHL);
	}

	public override void ENFCNBDNALJ(bool DKGGFGBKJKE)
	{
		KHAJGAGBHGL();
		float num = IPDOOONLBFL.MHPACOAEGAP.AEGDKGKFIEC();
		for (int i = 0; i < CBDEDCBFMNI.Count; i++)
		{
			NILHJCGNPPL nILHJCGNPPL = CBDEDCBFMNI.get_Item(i);
			NILHJCGNPPL nILHJCGNPPL2 = CBDEDCBFMNI.get_Item((i + 1) % CBDEDCBFMNI.Count);
			Vector3 vector = new Vector3((float)nILHJCGNPPL.BDFDDDMNJBL * num, 0f, (float)nILHJCGNPPL.BOMFNOBHNJA * num);
			Vector3 vector2 = new Vector3((float)nILHJCGNPPL2.BDFDDDMNJBL * num, 0f, (float)nILHJCGNPPL2.BOMFNOBHNJA * num);
			GameObject gameObject = LFELNGAODKL(ECACABAAFDJ: true);
			gameObject.name = $"BattleBoundary:({nILHJCGNPPL.BDFDDDMNJBL},{nILHJCGNPPL.BOMFNOBHNJA}),({nILHJCGNPPL2.BDFDDDMNJBL},{nILHJCGNPPL2.BOMFNOBHNJA}),Index:{i},{i + 1}";
			gameObject.transform.position = (vector + vector2) * 0.5f;
			LineRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<LineRenderer>();
			Vector3 vector3 = new Vector3(0f, 0.5f, 0f);
			Vector3 position = vector + vector3;
			Vector3 position2 = vector2 + vector3;
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (nILHJCGNPPL2.BDFDDDMNJBL == nILHJCGNPPL.BDFDDDMNJBL)
				{
					if (nILHJCGNPPL2.BOMFNOBHNJA <= nILHJCGNPPL.BOMFNOBHNJA)
					{
						Vector3 localScale = componentsInChildren[j].transform.localScale;
						componentsInChildren[j].transform.localScale = new Vector3(localScale.x, 0f - localScale.y, localScale.z);
					}
				}
				else if (nILHJCGNPPL2.BOMFNOBHNJA == nILHJCGNPPL.BOMFNOBHNJA && nILHJCGNPPL2.BDFDDDMNJBL > nILHJCGNPPL.BDFDDDMNJBL)
				{
					Vector3 localScale2 = componentsInChildren[j].transform.localScale;
					componentsInChildren[j].transform.localScale = new Vector3(localScale2.x, 0f - localScale2.y, localScale2.z);
				}
				componentsInChildren[j].SetPosition(0, position);
				componentsInChildren[j].SetPosition(1, position2);
			}
			gameObject.SetActive(DKGGFGBKJKE);
			MBCFKHJFHEI.Add(gameObject);
		}
	}

	protected override GameObject HJBDOLGKFDI()
	{
		return Object.Instantiate(JOKHGFMKLHL as GameObject);
	}

	public MPHOFODGKPA()
	{
		JOKHGFMKLHL = Singleton<JIHMNDGPNMF>.Instance.LCIHEEAFBCD("Scene/Darkzone_Battle_Border");
	}
}
