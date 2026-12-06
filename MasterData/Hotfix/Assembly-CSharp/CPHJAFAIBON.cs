using UnityEngine;

public class CPHJAFAIBON : MJMJMNBGDBI
{
	private bool PBGNLEHEPMN;

	public Color HEGMEFPBCHN = Color.red;

	public string IBFKGAPNGGN;

	public override Color ILNDAJOHOEM
	{
		get
		{
			if (!PBGNLEHEPMN)
			{
				return PBDOOFDDHFM;
			}
			return HEGMEFPBCHN;
		}
	}

	public override void PPILHJNHNNK()
	{
		PBGNLEHEPMN = true;
		AGFOOEIJDHF.AOMLDOEEHOM();
	}

	public override void APMPKCCHNPN()
	{
		PBGNLEHEPMN = false;
		AGFOOEIJDHF.AOMLDOEEHOM();
	}

	protected override void MOFPHGPGKND()
	{
		base.MOFPHGPGKND();
		PBGNLEHEPMN = false;
	}

	public override bool AIJPFPMHPFO()
	{
		return true;
	}
}
