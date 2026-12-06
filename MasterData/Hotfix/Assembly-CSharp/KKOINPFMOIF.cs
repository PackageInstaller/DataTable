using System.Collections.Generic;

public class KKOINPFMOIF<T> : global::NDDPGCFEFNN<T>
{
	private List<global::EDELCGCIDME<T>> LDKFAALMELB = new List<global::EDELCGCIDME<T>>();

	private int BMKMDADLLKC;

	private bool JOOGCPECIOF;

	public int DMLFBNPNBOD => BMKMDADLLKC;

	public bool LBJCPAOEDLO => JOOGCPECIOF;

	public void JLJGBFMEMMH(int BMKMDADLLKC, bool JOOGCPECIOF)
	{
		this.BMKMDADLLKC = BMKMDADLLKC;
		this.JOOGCPECIOF = JOOGCPECIOF;
	}

	public void JDFJOKBIIHK(List<T> JPFCMHEDDEJ)
	{
		if (BMKMDADLLKC >= 0 && BMKMDADLLKC < LDKFAALMELB.Count)
		{
			LDKFAALMELB.get_Item(BMKMDADLLKC).JDFJOKBIIHK(JPFCMHEDDEJ, JOOGCPECIOF);
		}
	}

	public void OMFFJCOCGIF(global::EDELCGCIDME<T> PBDLEPADONJ)
	{
		LDKFAALMELB.Add(PBDLEPADONJ);
	}

	public void DHNLANGKCEE()
	{
		LDKFAALMELB.Clear();
	}

	public List<global::EDELCGCIDME<T>> FCMKOPGAECE()
	{
		return LDKFAALMELB;
	}
}
