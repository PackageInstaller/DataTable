using System;
using Newtonsoft.Json;

namespace GF2.Battle.Replay;

[Serializable]
public struct ReplayEnvironment : IEquatable<ReplayEnvironment>
{
	public string BranchName;

	public long CU;

	public long NP;

	public long ST;

	public long CB;

	public bool Equals(ReplayEnvironment FAGMGGJEEDO)
	{
		if (BranchName == FAGMGGJEEDO.BranchName && CU == FAGMGGJEEDO.CU && NP == FAGMGGJEEDO.NP && ST == FAGMGGJEEDO.ST)
		{
			return CB == FAGMGGJEEDO.CB;
		}
		return false;
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}

	public static ReplayEnvironment MLKMGOPCDNO()
	{
		return new ReplayEnvironment
		{
			BranchName = GameRoot.Instance.DefaultBranch,
			CU = DVI.CU,
			NP = DVI.NP,
			ST = DVI.ST,
			CB = DVI.CB
		};
	}
}
