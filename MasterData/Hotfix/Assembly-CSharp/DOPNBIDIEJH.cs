using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOPNBIDIEJH : IOBHBNNDEEP
{
	private Animator IIELBLPBLKC;

	public override string MOLMKCBPIAH => "RunBtn";

	public DOPNBIDIEJH(GFButton ILBHDFODPJI)
	{
		ILBHDFODPJI.GetComponent<LuaBindingNew>().DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
	}

	public override string[] IIPICIKGKGI()
	{
		return new string[2] { "IsRun", "RunStopping" };
	}

	public override Type OCJLBJGBANC()
	{
		IKGIAKKDHIC iKGIAKKDHIC = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL.HPMHAMDGPII.JMPFMEIHELG;
		bool flag = iKGIAKKDHIC.HMJGALHBBFB("IsRun");
		if (iKGIAKKDHIC.HMJGALHBBFB("RunStopping"))
		{
			return typeof(JIALKPAJPBL);
		}
		if (flag)
		{
			return typeof(BIICPINKBPD);
		}
		return typeof(BGEEOEHANBL);
	}

	public void LPPAJJGAGKC(int DCNCKLOKFJM)
	{
		IIELBLPBLKC.SetInteger("State", DCNCKLOKFJM);
	}
}
