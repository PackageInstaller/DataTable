using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_Timeline : AVG3DCommandBase
{
	public string name;

	public string modelName;

	public string trackName;

	public bool loop;

	public AVG3DCommand_Timeline()
	{
		type = CBIEFGFGEBK.Timeline;
	}
}
