using System;
using UnityEngine;
using UnityEngine.Playables;

public class EAALDBGJLFF : PlayableBehaviour
{
	private Material FOGFEAMGEHD;

	private GameObject DFFGBLEAFMM;

	private SkinnedMeshRenderer[] LHJLECIHMAL;

	private MeshRenderer[] BGMGFIJLNBN;

	private void MKFMLDNKIPB(Renderer PIKMELFJMGI, Material GBHHJDCNCLH)
	{
		Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
		Material[] array = new Material[sharedMaterials.Length + 1];
		Array.Copy(sharedMaterials, array, sharedMaterials.Length);
		array[sharedMaterials.Length] = GBHHJDCNCLH;
		PIKMELFJMGI.sharedMaterials = array;
	}

	private void INPENIGJHNI()
	{
		if (LHJLECIHMAL != null)
		{
			SkinnedMeshRenderer[] lHJLECIHMAL = LHJLECIHMAL;
			foreach (SkinnedMeshRenderer pIKMELFJMGI in lHJLECIHMAL)
			{
				INPENIGJHNI(pIKMELFJMGI);
			}
		}
		if (BGMGFIJLNBN != null)
		{
			MeshRenderer[] bGMGFIJLNBN = BGMGFIJLNBN;
			foreach (MeshRenderer pIKMELFJMGI2 in bGMGFIJLNBN)
			{
				INPENIGJHNI(pIKMELFJMGI2);
			}
		}
	}

	private void INPENIGJHNI(Renderer PIKMELFJMGI)
	{
		Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
		if (sharedMaterials.Length > 1)
		{
			Material[] array = new Material[sharedMaterials.Length - 1];
			Array.Copy(sharedMaterials, array, array.Length);
			PIKMELFJMGI.sharedMaterials = array;
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		if (!(DFFGBLEAFMM == null))
		{
			MNEKCHKEIJP(null);
			DFFGBLEAFMM = null;
		}
	}

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		if (DFFGBLEAFMM == null)
		{
			DFFGBLEAFMM = IOMJJOIODFH as GameObject;
			if (DFFGBLEAFMM != null)
			{
				LHJLECIHMAL = DFFGBLEAFMM.GetComponentsInChildren<SkinnedMeshRenderer>();
				BGMGFIJLNBN = DFFGBLEAFMM.GetComponentsInChildren<MeshRenderer>();
			}
		}
		if (DFFGBLEAFMM == null)
		{
			return;
		}
		int inputCount = GJIMKFDJNAL.GetInputCount();
		Material gBHHJDCNCLH = null;
		for (int i = 0; i < inputCount; i++)
		{
			if (GJIMKFDJNAL.GetInputWeight(i) > 0f)
			{
				gBHHJDCNCLH = ((ScriptPlayable<NKDJKFNDHLO>)GJIMKFDJNAL.GetInput(i)).GetBehaviour().LDODPLIDHMB.material;
				break;
			}
		}
		MNEKCHKEIJP(gBHHJDCNCLH);
	}

	private void MKFMLDNKIPB(Material GBHHJDCNCLH)
	{
		if (LHJLECIHMAL != null)
		{
			SkinnedMeshRenderer[] lHJLECIHMAL = LHJLECIHMAL;
			foreach (SkinnedMeshRenderer pIKMELFJMGI in lHJLECIHMAL)
			{
				MKFMLDNKIPB(pIKMELFJMGI, GBHHJDCNCLH);
			}
		}
		if (BGMGFIJLNBN != null)
		{
			MeshRenderer[] bGMGFIJLNBN = BGMGFIJLNBN;
			foreach (MeshRenderer pIKMELFJMGI2 in bGMGFIJLNBN)
			{
				MKFMLDNKIPB(pIKMELFJMGI2, GBHHJDCNCLH);
			}
		}
	}

	private void MNEKCHKEIJP(Material GBHHJDCNCLH)
	{
		if (FOGFEAMGEHD != GBHHJDCNCLH)
		{
			if (FOGFEAMGEHD != null)
			{
				INPENIGJHNI();
			}
			if (GBHHJDCNCLH != null)
			{
				MKFMLDNKIPB(GBHHJDCNCLH);
			}
			FOGFEAMGEHD = GBHHJDCNCLH;
		}
	}
}
