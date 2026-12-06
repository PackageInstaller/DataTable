using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;

public class KBIJMENCOGN : MHBKGGJEDMD
{
	private AVG3DCommand_CharacterPathMoveEnd OLBDJLECKBJ;

	public string EEOJANDGDGI;

	public uint GLMHFKJLMDP;

	public float LDFDKFBCNIF;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DPathMoveManualEnd, null, GLMHFKJLMDP);
	}

	public KBIJMENCOGN(AVG3DCommandBase MDBDANPOIGA)
		: base(MDBDANPOIGA)
	{
		if (KILDIENPFIK != null)
		{
			OLBDJLECKBJ = KILDIENPFIK as AVG3DCommand_CharacterPathMoveEnd;
			EEOJANDGDGI = OLBDJLECKBJ.characterName;
			GLMHFKJLMDP = OLBDJLECKBJ.gunId;
			LDFDKFBCNIF = OLBDJLECKBJ.delay;
		}
	}
}
