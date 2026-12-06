using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPOJPONJBEK : IOBHBNNDEEP
{
	public Action PJBNNLDCAKJ;

	public Action HGEJGKCEIFF;

	public Action<Vector2> IFCMNBEKGGF;

	public Action<bool> FGIJEBMGILK;

	private Vector2 DIKAGIHNDDI;

	private bool MOHLOEBEPNK;

	public Animator PJIGLJLDBIJ;

	public uint GGHHNJHGPCA;

	public override string MOLMKCBPIAH => "UseItem";

	public void LDPDJCPDIKK(Vector2 IGMLPMEPABC)
	{
		if (!MOHLOEBEPNK)
		{
			MOHLOEBEPNK = true;
			DIKAGIHNDDI = IGMLPMEPABC;
		}
		else
		{
			Vector2 vector = IGMLPMEPABC - DIKAGIHNDDI;
			DIKAGIHNDDI = IGMLPMEPABC;
			IFCMNBEKGGF?.Invoke(new Vector2(vector.x, 0f - vector.y));
		}
	}

	public NPOJPONJBEK(GFButton ILBHDFODPJI)
	{
		ILBHDFODPJI.GetComponent<LuaBindingNew>().DEEGNNPPAOH<Animator>("mAni_Item", out PJIGLJLDBIJ);
		PJIGLJLDBIJ.keepAnimatorControllerStateOnDisable = true;
		PJIGLJLDBIJ.SetBool("On", value: false);
	}

	public void MGMEGBDKEPF()
	{
		MOHLOEBEPNK = false;
		HGEJGKCEIFF?.Invoke();
	}

	public override Type OCJLBJGBANC()
	{
		IKGIAKKDHIC iKGIAKKDHIC = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL.HPMHAMDGPII.JMPFMEIHELG;
		PJIGLJLDBIJ.SetBool("On", iKGIAKKDHIC.HMJGALHBBFB("Throwing") && GGHHNJHGPCA != 0 && iKGIAKKDHIC.OOCOIBFDPPE("UseESItemId") == GGHHNJHGPCA);
		return null;
	}

	public override string[] IIPICIKGKGI()
	{
		return new string[2] { "Throwing", "UseESItemId" };
	}

	public void OMACGNHBLON(bool BBIDFCCAKMM)
	{
		FGIJEBMGILK?.Invoke(BBIDFCCAKMM);
	}

	public void HAJHFHAIOLJ()
	{
		PJBNNLDCAKJ?.Invoke();
	}
}
