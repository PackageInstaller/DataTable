using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetBodyPart : FilterAction
{
	[Tooltip("负数代表取所有")]
	public int PartId = -1;

	[Tooltip("子部件")]
	public SharedListOfPropertyRole BodyParts;

	public override TaskStatus OnUpdate()
	{
		GetAndCache(ref BodyParts, out var t);
		if (m_BattleOwner.CIDMEPDFGNC(out KLKCECHCDCL AAKDAINNPBB))
		{
			foreach (Unique item in AAKDAINNPBB.BONNJGHCNBD)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item);
				if (battleObject.CIDMEPDFGNC(out EFCPCOHNMBL AAKDAINNPBB2) && !mBattleField.CMLPDFGKBBN.FJFFHAJDAIM(battleObject) && (PartId == -1 || AAKDAINNPBB2.LAKPIFHEBAD.IHCHOJFOAAJ % 100 == PartId))
				{
					BodyParts.Value.Add(item);
				}
			}
		}
		return ReturnAndGetResult(ref BodyParts, t);
	}
}
