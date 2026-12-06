using System.Collections.Generic;
using System.Text;

public class NBNDPGPJCPA : global::FDBLBEFFIAP<BPDMJCEPANF, PNPBPCMLDIE>
{
	private HashSet<int> KPMNEHILGEH = new HashSet<int>();

	private BPDMJCEPANF LPGLDOLGKMM;

	public void MGJHMHJCICJ(StringBuilder NLPHAFMBOPM)
	{
		if (LPGLDOLGKMM != null)
		{
			NLPHAFMBOPM.AppendLine("curNode: " + LPGLDOLGKMM.MGJHMHJCICJ());
		}
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			NLPHAFMBOPM.AppendLine($"nodeIndex({i}): {FJCKKPPFOEF.get_Item(i).MGJHMHJCICJ()}");
		}
	}

	public BPDMJCEPANF KMDEGGEEDPL()
	{
		if (LPGLDOLGKMM == null)
		{
			return null;
		}
		BPDMJCEPANF lPGLDOLGKMM = LPGLDOLGKMM;
		if (lPGLDOLGKMM.JOFJPNMDLIL())
		{
			KPMNEHILGEH.Remove(lPGLDOLGKMM.FBDDEANFIPH());
		}
		lPGLDOLGKMM.ANHEPEABKHK();
		LPGLDOLGKMM = null;
		return lPGLDOLGKMM;
	}

	public NBNDPGPJCPA(int HGBFLAPDKOG = 4)
		: base(HGBFLAPDKOG)
	{
	}

	public override void BOOANDLFHCI()
	{
		KPMNEHILGEH.Clear();
	}

	public bool KGCAKNEOCGF(BPDMJCEPANF NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.JOFJPNMDLIL())
		{
			int item = NMHIDLMLBHE.FBDDEANFIPH();
			if (KPMNEHILGEH.Contains(item))
			{
				return false;
			}
			KPMNEHILGEH.Add(item);
		}
		LDLOOKIHCMO(NMHIDLMLBHE);
		NMHIDLMLBHE.NDFMLKLIGIA();
		return true;
	}

	public BPDMJCEPANF ABAGPCLKKKO()
	{
		if (FJCKKPPFOEF == null || FJCKKPPFOEF.Count == 0)
		{
			return null;
		}
		BPDMJCEPANF bPDMJCEPANF = FJCKKPPFOEF.get_Item(0);
		BPHECINOEEH(bPDMJCEPANF);
		LPGLDOLGKMM = bPDMJCEPANF;
		return bPDMJCEPANF;
	}
}
