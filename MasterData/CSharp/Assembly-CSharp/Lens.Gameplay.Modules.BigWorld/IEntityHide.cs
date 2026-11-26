namespace Lens.Gameplay.Modules.BigWorld;

public interface IEntityHide : IEntityManagerComponent
{
	void SetEntityHide(EntityHandle entity, EEntityHideSource source, bool hide, float duration = 0f);

	bool GetEntityHide(EntityHandle entity);

	void ClearEntityHide(EntityHandle entity);

	void ClearEntityHideToMapIdAndWorldMapId(int mapId, int worldMapId);

	void SetMonsterEntityHide(EntityHandle entity, EEntityHideSource source, bool hide, float duration = 0f);

	bool GetMonsterEntityHide(EntityHandle entity);

	void ClearMonsterEntityHide(EntityHandle entity);
}
