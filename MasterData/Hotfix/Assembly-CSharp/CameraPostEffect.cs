using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine.Rendering;

public class CameraPostEffect : MonoSingleton<CameraPostEffect>
{
	private class IBMGNCCFGDM
	{
		public object FAKFHCMFMDE;

		public VolumeProfile EMFHHFBJIBH;

		public IBMGNCCFGDM()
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

	private Volume ANEAIFJNFFJ;

	private VolumeProfile OMDNACAFJBG;

	private List<IBMGNCCFGDM> KDCPPNFICCA = new List<IBMGNCCFGDM>(4);

	private Dictionary<string, VolumeProfile> KBGMPBMIOCH = new Dictionary<string, VolumeProfile>(4);

	private void OnEnable()
	{
		OABFIHHIBOF();
	}

	private void GIHDFPOCACE(object AGFOOEIJDHF, VolumeProfile EMFHHFBJIBH)
	{
		for (int i = 0; i < KDCPPNFICCA.Count; i++)
		{
			IBMGNCCFGDM iBMGNCCFGDM = KDCPPNFICCA.get_Item(i);
			if (iBMGNCCFGDM.FAKFHCMFMDE == AGFOOEIJDHF && iBMGNCCFGDM.EMFHHFBJIBH == EMFHHFBJIBH)
			{
				KDCPPNFICCA.RemoveAt(i);
				break;
			}
		}
	}

	private void OnDisable()
	{
		if (ANEAIFJNFFJ != null)
		{
			ANEAIFJNFFJ.profile = OMDNACAFJBG;
		}
	}

	private void OABFIHHIBOF()
	{
		if (ANEAIFJNFFJ != null && enabled)
		{
			if (KDCPPNFICCA.Count > 0)
			{
				ANEAIFJNFFJ.profile = KDCPPNFICCA.get_Item(KDCPPNFICCA.Count - 1).EMFHHFBJIBH;
			}
			else
			{
				ANEAIFJNFFJ.profile = OMDNACAFJBG;
			}
		}
	}

	public override void Awake()
	{
		base.Awake();
		ANEAIFJNFFJ = GetComponent<Volume>();
		OMDNACAFJBG = ANEAIFJNFFJ.profile;
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		KDCPPNFICCA.Clear();
		foreach (VolumeProfile value in KBGMPBMIOCH.Values)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value);
		}
		KBGMPBMIOCH.Clear();
		ANEAIFJNFFJ = null;
		OMDNACAFJBG = null;
	}

	public void LKCIAJFGPGA(object AGFOOEIJDHF, string NFKFLBBJPEP)
	{
		if (!string.IsNullOrEmpty(NFKFLBBJPEP))
		{
			if (!KBGMPBMIOCH.TryGetValue(NFKFLBBJPEP, out var value))
			{
				value = Singleton<JIHMNDGPNMF>.Instance.DBFEMBGJNLM(NFKFLBBJPEP);
				KBGMPBMIOCH.Add(NFKFLBBJPEP, value);
			}
			else
			{
				GIHDFPOCACE(AGFOOEIJDHF, value);
			}
			KDCPPNFICCA.Add(new IBMGNCCFGDM
			{
				FAKFHCMFMDE = AGFOOEIJDHF,
				EMFHHFBJIBH = value
			});
			OABFIHHIBOF();
		}
	}

	public void ACBMGBAHNJD(object AGFOOEIJDHF, string NFKFLBBJPEP)
	{
		if (!string.IsNullOrEmpty(NFKFLBBJPEP))
		{
			if (KBGMPBMIOCH.TryGetValue(NFKFLBBJPEP, out var value))
			{
				GIHDFPOCACE(AGFOOEIJDHF, value);
			}
			OABFIHHIBOF();
		}
	}
}
