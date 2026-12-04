using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 开枪（安全区内）", 0)]
[Category("行为树/Bot")]
public class BTAT_FreeFire : BTAT_Attack
{
	protected override void OnUpdate()
	{
		DoAttack();
	}
}
