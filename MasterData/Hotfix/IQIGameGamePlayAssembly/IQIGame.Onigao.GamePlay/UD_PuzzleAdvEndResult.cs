using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UD_PuzzleAdvEndResult : UIBaseData
{
	public int clueCid;

	public RenderTexture blurRt;

	public UniTaskCompletionSource tcs;

	public readonly Dictionary<int, int> itemAward = new Dictionary<int, int>();

	[ClassPoolCheckIgnore]
	private int _leaseVersion;

	public bool isOwnedByWindow { get; private set; }

	public int leaseVersion => _leaseVersion;

	public void MarkWindowOwned()
	{
		isOwnedByWindow = true;
	}

	public void ReleaseIfUnowned(int version)
	{
		if (version == _leaseVersion && !isOwnedByWindow)
		{
			ClassPool.Put(this);
		}
	}

	public static UD_PuzzleAdvEndResult Create(int cid, CNetPuzzle.PuzzleEndResultData data, UniTaskCompletionSource source, RenderTexture blurRt)
	{
		UD_PuzzleAdvEndResult uD_PuzzleAdvEndResult = ClassPool<UD_PuzzleAdvEndResult>.Get();
		uD_PuzzleAdvEndResult._leaseVersion++;
		uD_PuzzleAdvEndResult.tcs = source;
		uD_PuzzleAdvEndResult.blurRt = blurRt;
		CfgPuzzleAdv cfgPuzzleAdv = TableCenter.puzzleAdv.Get(cid);
		uD_PuzzleAdvEndResult.clueCid = cfgPuzzleAdv.ShowClue;
		if (data.awards != null)
		{
			foreach (ItemShowPOD award in data.awards)
			{
				uD_PuzzleAdvEndResult.itemAward.Add(award.cid, award.num);
			}
		}
		return uD_PuzzleAdvEndResult;
	}

	public override void OnPoolReset()
	{
		_leaseVersion++;
		isOwnedByWindow = false;
		clueCid = 0;
		blurRt = null;
		itemAward.Clear();
		UniTaskCompletionSource uniTaskCompletionSource = tcs;
		tcs = null;
		uniTaskCompletionSource?.TrySetCanceled();
	}
}
