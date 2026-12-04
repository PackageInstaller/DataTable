using System.Collections.Generic;

namespace CSnap.Client;

internal class AnnTextureComponentData
{
	public List<AnnTextureComponent> lstData = new List<AnnTextureComponent>();

	public void AddData(AnnTextureComponent data)
	{
		lstData.Add(data);
	}

	public void RemoveData(AnnTextureComponent data)
	{
		lstData.Remove(data);
	}

	public void Clear()
	{
		lstData.Clear();
	}
}
