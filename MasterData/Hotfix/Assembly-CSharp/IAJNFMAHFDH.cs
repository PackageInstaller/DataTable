using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public class IAJNFMAHFDH : PAKFDMOIIFN
{
	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(GHOANJEJADK);
		if (hBNAENDIDKG == null)
		{
			return;
		}
		if (BFANDOFGJBP)
		{
			Singleton<JIHMNDGPNMF>.Instance.BALGOGOBLNM(hBNAENDIDKG.OIHEGFCFBPG, (string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
			{
				ACGENNOBIBO = true;
				if (BPNAMLNEDMJ != null)
				{
					base.LJOKKHADJFE = LJOKKHADJFE;
					LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
					FMNOBCJOIOC = LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
					EJCKGNGCMLF = LLJMDMEOLKJ.GetComponent<ModelBonesGroup>();
					if (JBBIPFANPKH != null)
					{
						JBBIPFANPKH(this);
					}
				}
			}, null, MJKGBIBNEHC);
		}
		else
		{
			LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(hBNAENDIDKG.OIHEGFCFBPG);
			ACGENNOBIBO = true;
		}
	}

	[CompilerGenerated]
	private void NDBNKGHAIBI(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		ACGENNOBIBO = true;
		if (BPNAMLNEDMJ != null)
		{
			base.LJOKKHADJFE = LJOKKHADJFE;
			LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
			FMNOBCJOIOC = LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
			EJCKGNGCMLF = LLJMDMEOLKJ.GetComponent<ModelBonesGroup>();
			if (JBBIPFANPKH != null)
			{
				JBBIPFANPKH(this);
			}
		}
	}
}
