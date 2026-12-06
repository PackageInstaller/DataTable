using CommonFrameWork;
using UnityEngine;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

public class FacilityLoungeInteractHideColliderNode : FacilityLoungeInteractConditionNode
{
	[SerializeField]
	public string conditionName = "c_QiuhuaSSR0101_Bedroom_0601";

	private AJKNCHEJGEA DEPDHNIBCJB;

	public override void DGFCIHCNDKP(string FOFIMHJHAOL)
	{
		base.DGFCIHCNDKP(FOFIMHJHAOL);
		if (!(FOFIMHJHAOL != conditionName))
		{
			IsExecuteing = true;
			CFDBLAACFPB();
			PCKJPNMNFNA();
			DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, LKOLLIOIEBI, null, -1);
		}
	}

	private void CFDBLAACFPB()
	{
		if (!Singleton<CBKFICBBIIB>.Instance.MNNMOAFBDGA())
		{
			JDLBFOOIJEC(NMBFAHLNFFF: false);
		}
		else
		{
			JDLBFOOIJEC(NMBFAHLNFFF: true);
		}
	}

	public override void CIHOBLAFLGL()
	{
		base.CIHOBLAFLGL();
		if (IsExecuteing)
		{
			JDLBFOOIJEC(NMBFAHLNFFF: true);
			IsExecuteing = false;
		}
		PCKJPNMNFNA();
	}

	private void PCKJPNMNFNA()
	{
		if (DEPDHNIBCJB != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.LACFIFENPBK(DEPDHNIBCJB);
			DEPDHNIBCJB = null;
		}
	}

	public void LKOLLIOIEBI(object BPHHALPPCME)
	{
		if (IsExecuteing)
		{
			CFDBLAACFPB();
		}
	}

	private void JDLBFOOIJEC(bool NMBFAHLNFFF)
	{
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
		if (componentsInChildren != null)
		{
			Collider[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = NMBFAHLNFFF;
			}
		}
	}
}
