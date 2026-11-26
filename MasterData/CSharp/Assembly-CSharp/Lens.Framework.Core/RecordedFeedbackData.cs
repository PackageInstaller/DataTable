using System;

namespace Lens.Framework.Core;

[Serializable]
public struct RecordedFeedbackData(int pageX, int pageY, int mip)
{
	public int PageX = pageX;

	public int PageY = pageY;

	public int Mip = mip;
}
