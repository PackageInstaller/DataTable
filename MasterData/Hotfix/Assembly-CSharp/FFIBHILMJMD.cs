using System.Collections.Generic;
using XLua.LuaUiBind;

public class FFIBHILMJMD : AKKFPAFPIJA
{
	private ScrollListChild CHIECIFLLCN;

	private Queue<DMFPGEOHPJG> EGFKNPCBIEC = new Queue<DMFPGEOHPJG>(2);

	public DMFPGEOHPJG HECIANNKDEB()
	{
		DMFPGEOHPJG dMFPGEOHPJG = ((EGFKNPCBIEC.Count <= 0) ? new DMFPGEOHPJG(CHIECIFLLCN.JBJILGPFMHJ()) : EGFKNPCBIEC.Dequeue());
		dMFPGEOHPJG.MLLNNPOCEDM.SetActive(value: true);
		return dMFPGEOHPJG;
	}

	public void IEJNHIHECKI(DMFPGEOHPJG OIAPNLFMIFI)
	{
		OIAPNLFMIFI.MLLNNPOCEDM.SetActive(value: false);
		EGFKNPCBIEC.Enqueue(OIAPNLFMIFI);
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_Event", out CHIECIFLLCN);
	}

	public void GCOIBHGFMOC()
	{
		CHIECIFLLCN.GCOIBHGFMOC();
		EGFKNPCBIEC.Clear();
	}
}
