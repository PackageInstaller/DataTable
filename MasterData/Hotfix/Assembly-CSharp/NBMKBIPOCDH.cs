using System.Collections.Generic;

public class NBMKBIPOCDH
{
	private static NBMKBIPOCDH HIBKCGELMJI;

	private List<InteractivePainter> FPLCJDFHAIG = new List<InteractivePainter>();

	private List<InteractivePaintTarget> FCCLKAPJDNH = new List<InteractivePaintTarget>();

	public static NBMKBIPOCDH IMEHFOJFKKB
	{
		get
		{
			if (HIBKCGELMJI == null)
			{
				HIBKCGELMJI = new NBMKBIPOCDH();
			}
			return HIBKCGELMJI;
		}
	}

	public List<InteractivePainter> MEEEBHGOCOF()
	{
		return FPLCJDFHAIG;
	}

	public List<InteractivePaintTarget> GJDBBLGFLKO()
	{
		return FCCLKAPJDNH;
	}

	public void CPCIOLPIJDJ(InteractivePainter MAMNHDKMEKJ)
	{
		FPLCJDFHAIG.Remove(MAMNHDKMEKJ);
	}

	public void JKMDOKFOFLC(InteractivePainter MAMNHDKMEKJ)
	{
		FPLCJDFHAIG.Add(MAMNHDKMEKJ);
	}

	public void OEPAMKNHIDJ(InteractivePaintTarget IEELGIJIDAL)
	{
		FCCLKAPJDNH.Add(IEELGIJIDAL);
	}

	public void BILIFJEMDGA(InteractivePaintTarget IEELGIJIDAL)
	{
		FCCLKAPJDNH.Remove(IEELGIJIDAL);
	}
}
