using CSnap.Core;

namespace CustomGamePlay;

public class GMInstructionReliableMsg : BaseReliableMsg
{
	public string Instruction;

	public override void OnReset()
	{
		Instruction = string.Empty;
	}
}
