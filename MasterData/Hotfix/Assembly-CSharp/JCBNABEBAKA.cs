using UnityEngine.Networking;

public class JCBNABEBAKA : DownloadHandlerScript
{
	private ulong BCGLGEHGFOH;

	public ulong JEPMAOKFELH;

	protected override void ReceiveContentLengthHeader(ulong DPPMPPJMFKI)
	{
		BCGLGEHGFOH = DPPMPPJMFKI;
		base.ReceiveContentLengthHeader(DPPMPPJMFKI);
	}

	protected override bool ReceiveData(byte[] DMLAAAJAFLL, int FEDPHEGPKGJ)
	{
		JEPMAOKFELH = (ulong)DMLAAAJAFLL.Length;
		return base.ReceiveData(DMLAAAJAFLL, FEDPHEGPKGJ);
	}

	protected override float GetProgress()
	{
		if (JEPMAOKFELH == BCGLGEHGFOH)
		{
			return 1f;
		}
		return (float)JEPMAOKFELH * 1f / (float)BCGLGEHGFOH;
	}
}
