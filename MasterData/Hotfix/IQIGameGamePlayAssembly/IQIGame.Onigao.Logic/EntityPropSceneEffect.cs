using System.Collections.Generic;

namespace IQIGame.Onigao.Logic;

public class EntityPropSceneEffect : IEntityDynamicProperty
{
	public List<int> effectIds;

	public EntityDynamicPropertyType type => EntityDynamicPropertyType.SceneEffect;
}
