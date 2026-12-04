using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("Find Enemy", 0)]
[Category("行为树/Bot")]
public class BTCT_IsEnemyFind : BT_ConditionTask
{
	private bool isFindEnemy;

	private IMatcher matcher;

	protected override bool OnCheck()
	{
		isFindEnemy = false;
		if (Context.OwnerEntity != null)
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(Context.AttachedEntityWorld, Context.OwnerEntity);
			matcher = Matcher.AllOf(ComponentIndex<Game, BlipPropertScouterComponent>.value).AnyOfTags(3).NoneOfTags(4);
			Entity[] entities = Context.AttachedEntityWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
				.GetEntities();
			for (int i = 0; i < entities.Length; i++)
			{
				BlipPropertScouterComponent component = entities[i].GetComponent<BlipPropertScouterComponent, Game>();
				if (component != null && component.SpottedFlag == 1 && component.IsDiscoveredBy((int)teamGroupId))
				{
					isFindEnemy = true;
				}
			}
		}
		return isFindEnemy;
	}
}
