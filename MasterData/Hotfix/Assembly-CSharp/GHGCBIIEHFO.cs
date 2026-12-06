using System.Collections.Generic;
using UnityEngine;

public class GHGCBIIEHFO : global::MMAJNENNFBA<GHGCBIIEHFO>
{
	private List<GameScene> JBINFMFIMLO = new List<GameScene>();

	private int KFMCMKNHEGL;

	private bool MKGBCNBJFMH;

	public void AGFEKFLCIOG(Transform IEELGIJIDAL, float KKLLNAOJDIL)
	{
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			OHOBGIGFMNL.NOOEMBFDJFF(IEELGIJIDAL, KKLLNAOJDIL);
		}
	}

	private bool EAAJJGEMLMA(out GameScene OHOBGIGFMNL)
	{
		foreach (GameScene item in JBINFMFIMLO)
		{
			if (item != null && item.gameObject != null && item.gameObject.activeInHierarchy)
			{
				OHOBGIGFMNL = item;
				return true;
			}
		}
		OHOBGIGFMNL = null;
		return false;
	}

	public void HBADCEFODGB(GameScene OHOBGIGFMNL)
	{
		JBINFMFIMLO.Insert(0, OHOBGIGFMNL);
		if (OHOBGIGFMNL.gameObject.activeInHierarchy)
		{
			MKGBCNBJFMH = true;
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		if (!MKGBCNBJFMH)
		{
			return;
		}
		MKGBCNBJFMH = false;
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			int instanceID = OHOBGIGFMNL.GetInstanceID();
			if (KFMCMKNHEGL != instanceID)
			{
				KFMCMKNHEGL = instanceID;
				OHOBGIGFMNL.INNCBBHGFLF();
			}
		}
		for (int num = JBINFMFIMLO.Count - 1; num >= 0; num--)
		{
			GameScene gameScene = JBINFMFIMLO.get_Item(num);
			if (gameScene == null || gameScene.gameObject == null)
			{
				JBINFMFIMLO.RemoveAt(num);
			}
		}
	}

	public void FGDNGPEOOEC(bool NMBFAHLNFFF)
	{
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			OHOBGIGFMNL.FGDNGPEOOEC(NMBFAHLNFFF);
		}
	}

	public void EKPPLAFCKAO()
	{
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			OHOBGIGFMNL.EKPPLAFCKAO();
		}
	}

	public void NKJGKHAJDBN(float ENGIEDHBOBK, float MAABPPHODDC)
	{
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			OHOBGIGFMNL.GFDIGOBCPOL(ENGIEDHBOBK, MAABPPHODDC);
		}
	}

	public void GNCHLMIOCBK(GameScene OHOBGIGFMNL)
	{
		if (JBINFMFIMLO.Remove(OHOBGIGFMNL))
		{
			MKGBCNBJFMH = true;
		}
	}

	public void NKJGKHAJDBN(Vector3 ANNCFHIMIDE, Vector3 GDGNFKANLPD)
	{
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			OHOBGIGFMNL.GFDIGOBCPOL(ANNCFHIMIDE, GDGNFKANLPD);
		}
	}

	public void KMNDMMPJMPK()
	{
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			OHOBGIGFMNL.KMNDMMPJMPK();
		}
	}

	public void NIJCKENBIHJ()
	{
		JBINFMFIMLO.Clear();
		KFMCMKNHEGL = 0;
		FAACJNEEKPB.CHGLJGNLPCO(FAACJNEEKPB.NDFJGBOMCAM.eNormal);
		FAACJNEEKPB.HCFDIAKLBLC(KBMLLJLEJII: false, Color.black);
		ShaderLightSetting.DCICCEDIGMH();
		RenderSettings.fog = false;
	}

	public void BDMMMHKKKOJ()
	{
		if (EAAJJGEMLMA(out var OHOBGIGFMNL))
		{
			OHOBGIGFMNL.BDMMMHKKKOJ();
		}
	}
}
