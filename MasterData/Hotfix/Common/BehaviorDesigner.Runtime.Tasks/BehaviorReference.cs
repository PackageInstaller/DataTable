namespace BehaviorDesigner.Runtime.Tasks;

[TaskIcon("BehaviorTreeReferenceIcon.png")]
[TaskDescription("Behavior Reference allows you to run another behavior tree within the current behavior tree.")]
public abstract class BehaviorReference : Action
{
	[Tooltip("External behavior array that this task should reference")]
	[RequiredField]
	public SourceReference[] externalBehaviors;

	[Tooltip("Any variables that should be set for the specific tree")]
	public SharedNamedVariable[] variables;

	public bool collapsed;

	private BehaviorSource[] m_BehaviorSources;

	public virtual BehaviorSource[] GetExternalBehaviors(BehaviorSource parentSource)
	{
		if (m_BehaviorSources == null)
		{
			m_BehaviorSources = new BehaviorSource[externalBehaviors.Length];
			for (int i = 0; i < externalBehaviors.Length; i++)
			{
				m_BehaviorSources[i] = BehaviorTree.behaviorSourceLoader.LoadBehaviorSource(externalBehaviors[i].path, parentSource);
			}
		}
		return m_BehaviorSources;
	}

	public override void OnReset()
	{
		externalBehaviors = null;
	}
}
