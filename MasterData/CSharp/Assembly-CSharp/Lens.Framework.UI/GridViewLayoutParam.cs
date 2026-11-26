using UnityEngine;

namespace Lens.Framework.UI;

public class GridViewLayoutParam
{
	public int mColumnOrRowCount;

	public float mItemWidthOrHeight;

	public float mPadding1;

	public float mPadding2;

	public float[] mCustomColumnOrRowOffsetArray;

	public bool CheckParam()
	{
		if (mColumnOrRowCount <= 0)
		{
			Debug.LogError("mColumnOrRowCount shoud be > 0");
			return false;
		}
		if (mCustomColumnOrRowOffsetArray != null && mCustomColumnOrRowOffsetArray.Length != mColumnOrRowCount)
		{
			Debug.LogError("mGroupOffsetArray.Length != mColumnOrRowCount");
			return false;
		}
		return true;
	}
}
