using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Bot ClearFocus", 0)]
[Category("行为树/Bot")]
public class BTAT_ClearFocus : BT_ActionTask
{
	protected override void OnExecute()
	{
		if (Context.OwnerEntity != null)
		{
			Context.AICommand.ClearFocus();
		}
		EndAction(success: true);
	}
}
