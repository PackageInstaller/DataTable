using System;

namespace Lens.Gameplay.BehaviorTree;

public class ProjectTypeAttribute : Attribute
{
	private EBehaviorProjectType m_projectType;

	public EBehaviorProjectType ProjectType => m_projectType;

	public ProjectTypeAttribute(EBehaviorProjectType _type)
	{
		m_projectType = _type;
	}
}
