using UnityEngine;

namespace CSnap.Client;

public class UISystemInfoId : UIComponentBase
{
	[Header("Info表ID")]
	public int infoId;

	public bool HasInfoId()
	{
		return infoId != 0;
	}

	public int GetInfoId()
	{
		return infoId;
	}
}
