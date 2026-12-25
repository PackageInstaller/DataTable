namespace BlackJack.ProjectU.UI;

public struct PeakArenaBanPickData(bool p1, bool p2, int p3)
{
	public bool isFirstHand = p1;

	public bool isPickOperation = p2;

	public int operateNum = p3;
}
