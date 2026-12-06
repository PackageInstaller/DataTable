using System;
using System.Collections.Generic;

namespace AVG3DSystem;

[Serializable]
public class AVG3DTrackCommand_Test
{
	public List<AVG3DTrackPoint_Test> Points = new List<AVG3DTrackPoint_Test>();

	public string TrackName = "";

	public float Duration;

	public AVG3DTrackPoint_Test FIDHMFBNEDN(uint JFDBEBMJNEE)
	{
		if (Points.Count <= JFDBEBMJNEE)
		{
			return null;
		}
		return Points.get_Item((int)JFDBEBMJNEE);
	}
}
