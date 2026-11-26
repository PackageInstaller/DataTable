using UnityEngine;

namespace Lens.Framework.Utility;

public class MpbUtility
{
	private static MaterialPropertyBlock s_block = new MaterialPropertyBlock();

	public static MaterialPropertyBlock GetTempBlock()
	{
		s_block.Clear();
		return s_block;
	}
}
