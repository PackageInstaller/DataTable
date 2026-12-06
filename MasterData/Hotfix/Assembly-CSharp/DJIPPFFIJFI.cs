using System;
using System.Collections.Generic;
using UnityEngine;

public class DJIPPFFIJFI
{
	public class OGGPIGNKOBE
	{
		public GameObject BPNAMLNEDMJ;

		public string AIAFJJENNMK;

		public float LDFDKFBCNIF;

		public JCDMCOJAJFD JEKBCECGHJP;

		public OGGPIGNKOBE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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

	private List<OGGPIGNKOBE> CIFAFCLOBDH = new List<OGGPIGNKOBE>();

	private int FIDEKNPDFFO;

	public void NALMLFBHNBK(JCDMCOJAJFD JEKBCECGHJP, GameObject BPNAMLNEDMJ)
	{
		if (JEKBCECGHJP == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[Pool] 回收时池已不存在 obj=" + ((BPNAMLNEDMJ != null) ? BPNAMLNEDMJ.name : "null") + "\n" + Environment.StackTrace);
			UnityEngine.Object.Destroy(BPNAMLNEDMJ);
		}
		else if (string.IsNullOrEmpty(JEKBCECGHJP.BELCOBHJFPH))
		{
			UnityEngine.Object.Destroy(BPNAMLNEDMJ);
		}
		else
		{
			JEKBCECGHJP.NALMLFBHNBK(BPNAMLNEDMJ);
		}
	}

	public void BGEOHDGJPOC(string AIAFJJENNMK, GameObject BPNAMLNEDMJ, JCDMCOJAJFD JEKBCECGHJP, float NEBCDGGKCNO)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(AIAFJJENNMK) || NEBCDGGKCNO <= 0f)
		{
			UnityEngine.Object.Destroy(BPNAMLNEDMJ);
			return;
		}
		JEKBCECGHJP?.DPABEEANCKM(BPNAMLNEDMJ);
		if (FIDEKNPDFFO >= CIFAFCLOBDH.Count)
		{
			CIFAFCLOBDH.Add(new OGGPIGNKOBE
			{
				BPNAMLNEDMJ = BPNAMLNEDMJ,
				AIAFJJENNMK = AIAFJJENNMK,
				LDFDKFBCNIF = NEBCDGGKCNO,
				JEKBCECGHJP = JEKBCECGHJP
			});
			FIDEKNPDFFO = CIFAFCLOBDH.Count;
		}
		else
		{
			OGGPIGNKOBE oGGPIGNKOBE = CIFAFCLOBDH.get_Item(FIDEKNPDFFO);
			oGGPIGNKOBE.BPNAMLNEDMJ = BPNAMLNEDMJ;
			oGGPIGNKOBE.AIAFJJENNMK = AIAFJJENNMK;
			oGGPIGNKOBE.LDFDKFBCNIF = NEBCDGGKCNO;
			oGGPIGNKOBE.JEKBCECGHJP = JEKBCECGHJP;
			FIDEKNPDFFO++;
		}
	}

	public void IBHOAMOPHFO(float PHLIBECGKMO)
	{
		if (FIDEKNPDFFO == 0)
		{
			return;
		}
		int fIDEKNPDFFO = FIDEKNPDFFO;
		int num = 0;
		for (int i = 0; i < fIDEKNPDFFO - num; i++)
		{
			OGGPIGNKOBE oGGPIGNKOBE = CIFAFCLOBDH.get_Item(i);
			oGGPIGNKOBE.LDFDKFBCNIF -= PHLIBECGKMO;
			if (oGGPIGNKOBE.LDFDKFBCNIF < 0f)
			{
				num++;
				CIFAFCLOBDH.set_Item(i, CIFAFCLOBDH.get_Item(FIDEKNPDFFO - num));
				CIFAFCLOBDH.set_Item(FIDEKNPDFFO - num, oGGPIGNKOBE);
				i--;
			}
		}
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				OGGPIGNKOBE oGGPIGNKOBE2 = CIFAFCLOBDH.get_Item(FIDEKNPDFFO - num - 1);
				UnityEngine.Object.Destroy(oGGPIGNKOBE2.BPNAMLNEDMJ);
				oGGPIGNKOBE2.BPNAMLNEDMJ = null;
				oGGPIGNKOBE2.AIAFJJENNMK = null;
			}
			FIDEKNPDFFO -= num;
		}
	}
}
