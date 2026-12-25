using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaSequenceChainParallelWrap : MonoBehaviour
{
	public List<DramaParamContext> mChainParallelCtxList = new List<DramaParamContext>();

	public int miID;

	private DramaTimeline mTimeline;

	public List<DramaBase> mDramaBaseList = new List<DramaBase>();

	public void AddChainParallelCtx(DramaParamContext p1)
	{
		mChainParallelCtxList.Add(p1);
	}

	public int Register(bool p1 = true)
	{
		mTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		if (p1)
		{
			CreateDramaList();
		}
		return miID;
	}

	public void CreateDramaList()
	{
		mDramaBaseList.Clear();
		if (mChainParallelCtxList.Count <= 0)
		{
			return;
		}
		DramaSequence dramaSequence = new DramaSequence();
		foreach (DramaParamContext mChainParallelCtx in mChainParallelCtxList)
		{
			if (mChainParallelCtx != null)
			{
				DramaBase item = dramaSequence.CreateDramaFromParamContext(mChainParallelCtx);
				mDramaBaseList.Add(item);
			}
		}
		mTimeline.AddDramaSequence(dramaSequence);
	}
}
