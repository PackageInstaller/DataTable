using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_GlobalVariable : AVG3DCommandBase
{
	public AVG3DCommandParameter Parameter;

	public AVG3DCommand_GlobalVariable()
	{
		type = CBIEFGFGEBK.GlobalVariable;
	}

	public void KDMLDFGDNLJ(string APNNKJBMJOH, Type KHNDIICGIJJ, object KHGIADGONOK)
	{
		Parameter = new AVG3DCommandParameter
		{
			ParameterName = APNNKJBMJOH,
			ParameterType = KHNDIICGIJJ,
			ParameterValue = KHGIADGONOK
		};
	}
}
