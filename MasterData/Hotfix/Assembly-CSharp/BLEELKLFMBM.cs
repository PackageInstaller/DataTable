using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public abstract class BLEELKLFMBM : JLMEKGFLIMM
{
	private string KEEFGBNONOG;

	protected override bool NGEJGKENPEA
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		BCJBNJOPFAF = 0f - DOOKJHKEONF.FPHJHJENBMM();
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		KEEFGBNONOG = (string)dNJBEJGCEKM.PGLIFEADPLM;
		if (DOOKJHKEONF.ECACABAAFDJ && KEEFGBNONOG != null)
		{
			MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.LKCIAJFGPGA(this, KEEFGBNONOG);
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		if (DOOKJHKEONF.ECACABAAFDJ && KEEFGBNONOG != null)
		{
			MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.ACBMGBAHNJD(this, KEEFGBNONOG);
		}
	}

	private bool NHIHBOMKMOI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		NHIHBOMKMOI(IEELGIJIDAL);
		return true;
	}

	protected abstract void NHIHBOMKMOI(Vector3 HIBJHKBGELE);

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		base.GBFEFEANGBB(ECACABAAFDJ);
		if (KEEFGBNONOG != null)
		{
			if (ECACABAAFDJ)
			{
				MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.LKCIAJFGPGA(this, KEEFGBNONOG);
			}
			else
			{
				MonoSingleton<CameraPostEffect>.IMEHFOJFKKB.ACBMGBAHNJD(this, KEEFGBNONOG);
			}
		}
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221024u, NHIHBOMKMOI);
	}

	protected override void ICBOKIJCIAD(List<HCMEGELGGDA> LAOCNDJGLHF)
	{
	}
}
