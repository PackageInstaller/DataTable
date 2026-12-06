using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_Text : AVG3DCommandBase
{
	public uint avgContentId;

	public uint speakerNameId;

	public string speakerName;

	public string speakerCharacter;

	public List<string> speakerCharacterList = new List<string>();

	public string text;

	public string femaleText;

	public string voiceId;

	public List<string> voiceIdList = new List<string>();

	public string femaleVoiceId;

	public List<string> femaleVoiceIdList = new List<string>();

	public AVG3DCommand_Text()
	{
		type = CBIEFGFGEBK.Text;
	}
}
