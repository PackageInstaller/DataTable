using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling;

public abstract class PerfectCullingBakeData : ScriptableObject
{
	[SerializeField]
	public string strRendererName;

	[SerializeField]
	public int bakeDataVersion = 1;

	[SerializeField]
	public bool bakeCompleted;

	[SerializeField]
	public int bakeHash;

	[SerializeField]
	public string strBakeDate;

	[SerializeField]
	public long bakeDurationMilliseconds;

	public virtual void SetRawData(int index, ushort[] indices, bool validateData = true)
	{
		throw new NotImplementedException();
	}

	public virtual void SampleAtIndex(int index, List<ushort> indices)
	{
		throw new NotImplementedException();
	}

	public virtual int SearchIndexForClosestNonEmptyCell(int index)
	{
		throw new NotImplementedException();
	}

	public virtual void PrepareForBake(PerfectCullingBakingBehaviour bakingBehaviour)
	{
		throw new NotImplementedException();
	}

	public virtual void CompleteBake()
	{
		throw new NotImplementedException();
	}

	public virtual void DrawInspectorGUI()
	{
		throw new NotImplementedException();
	}
}
