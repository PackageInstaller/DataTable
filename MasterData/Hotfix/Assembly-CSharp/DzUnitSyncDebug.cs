using System.Threading;
using UnityEngine;

public class DzUnitSyncDebug : DzMonoDebugBase<DzUnitSyncDebug>
{
	public int sendInterval;

	public int times = 1;

	public Vector3 moveVec = Vector3.zero;

	private void EBEHOLPKEOI()
	{
		int num = times;
		while (0 < num--)
		{
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.AOENIADPBDK();
		}
	}

	private void HPMJBOMDMMH()
	{
		FDPJLJFJDNA.MILICPBEJJJ = sendInterval;
	}

	private void OEOEKCCNAND()
	{
		ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
		ThreadPool.GetMaxThreads(out var workerThreads2, out var completionPortThreads2);
		Debug.Log($"Available Worker Threads: {workerThreads}");
		Debug.Log($"Available Completion Port Threads: {completionPortThreads}");
		Debug.Log($"Max Worker Threads: {workerThreads2}");
		Debug.Log($"Max Completion Port Threads: {completionPortThreads2}");
		int num = workerThreads2 - workerThreads;
		int num2 = completionPortThreads2 - completionPortThreads;
		Debug.Log($"Busy Worker Threads: {num}");
		Debug.Log($"Busy Completion Port Threads: {num2}");
	}

	private void NLMFHOGOHPN()
	{
		int num = times;
		while (0 < num--)
		{
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.NIKIBBPPNGP(moveVec);
		}
	}

	private void HADKEPGMKCE()
	{
		int num = times;
		while (0 < num--)
		{
			if (num % 2 > 0)
			{
				BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.FLOCMEHBKCJ();
			}
			else
			{
				BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.AOENIADPBDK();
			}
		}
	}

	private void BMFKOLFPHNF()
	{
		HFOPDANFJDD.OJEJNPIHHAO();
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区同步工具";
	}

	private void ODLLIAPMECE()
	{
		int num = times;
		while (0 < num--)
		{
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.FLOCMEHBKCJ();
		}
	}
}
