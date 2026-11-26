using System.Collections.Generic;

namespace Lens.Framework.Core;

public class MergeValidationResult
{
	public List<string> Errors = new List<string>();

	public bool PageSizeDivisibleByBlockSize = true;

	public bool PhysicalSizeDivisibleByPageSize = true;

	public bool PageWorldSizePowerOfTwoAndWithinLimit = true;

	public int PageSize;

	public int BlockSize;

	public int PhysicalSize;

	public int PageWorldSize;

	public string Platform;

	public bool IsValid
	{
		get
		{
			if (PageSizeDivisibleByBlockSize && PhysicalSizeDivisibleByPageSize)
			{
				return PageWorldSizePowerOfTwoAndWithinLimit;
			}
			return false;
		}
	}
}
