using System.Collections.Generic;
using UnityEngine;

public class OJEIOECCPAD
{
	public class FFFMFJEILDM
	{
		public GameObject BPNAMLNEDMJ;

		public string AIAFJJENNMK;

		public float LDFDKFBCNIF;

		public MGNMFJGEPLJ JEKBCECGHJP;

		public FFFMFJEILDM()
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

	private List<FFFMFJEILDM> CIFAFCLOBDH = new List<FFFMFJEILDM>();

	private int FIDEKNPDFFO;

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
			FFFMFJEILDM fFFMFJEILDM = CIFAFCLOBDH.get_Item(i);
			fFFMFJEILDM.LDFDKFBCNIF -= PHLIBECGKMO;
			if (fFFMFJEILDM.LDFDKFBCNIF < 0f)
			{
				num++;
				CIFAFCLOBDH.set_Item(i, CIFAFCLOBDH.get_Item(FIDEKNPDFFO - num));
				CIFAFCLOBDH.set_Item(FIDEKNPDFFO - num, fFFMFJEILDM);
				i--;
			}
		}
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				FFFMFJEILDM fFFMFJEILDM2 = CIFAFCLOBDH.get_Item(FIDEKNPDFFO - num - 1);
				Object.Destroy(fFFMFJEILDM2.BPNAMLNEDMJ);
				fFFMFJEILDM2.BPNAMLNEDMJ = null;
				fFFMFJEILDM2.AIAFJJENNMK = null;
			}
			FIDEKNPDFFO -= num;
		}
	}

	public void NALMLFBHNBK(MGNMFJGEPLJ JEKBCECGHJP, GameObject BPNAMLNEDMJ)
	{
		if (JEKBCECGHJP == null)
		{
			Object.Destroy(BPNAMLNEDMJ);
		}
		else if (string.IsNullOrEmpty(JEKBCECGHJP.BELCOBHJFPH))
		{
			Object.Destroy(BPNAMLNEDMJ);
		}
		else
		{
			JEKBCECGHJP.NALMLFBHNBK(BPNAMLNEDMJ);
		}
	}

	public void BGEOHDGJPOC(string AIAFJJENNMK, GameObject BPNAMLNEDMJ, MGNMFJGEPLJ JEKBCECGHJP, float NEBCDGGKCNO)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(AIAFJJENNMK) || NEBCDGGKCNO <= 0f)
		{
			Object.Destroy(BPNAMLNEDMJ);
			return;
		}
		JEKBCECGHJP?.DPABEEANCKM(BPNAMLNEDMJ);
		if (FIDEKNPDFFO >= CIFAFCLOBDH.Count)
		{
			CIFAFCLOBDH.Add(new FFFMFJEILDM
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
			FFFMFJEILDM fFFMFJEILDM = CIFAFCLOBDH.get_Item(FIDEKNPDFFO);
			fFFMFJEILDM.BPNAMLNEDMJ = BPNAMLNEDMJ;
			fFFMFJEILDM.AIAFJJENNMK = AIAFJJENNMK;
			fFFMFJEILDM.LDFDKFBCNIF = NEBCDGGKCNO;
			fFFMFJEILDM.JEKBCECGHJP = JEKBCECGHJP;
			FIDEKNPDFFO++;
		}
	}
}
