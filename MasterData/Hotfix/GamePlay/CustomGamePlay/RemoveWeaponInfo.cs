namespace CustomGamePlay;

public struct RemoveWeaponInfo(uint removeWeaponEntityId, bool needCreateProjectile = false, bool isDeadDrop = false)
{
	internal uint m_removeWeaponEntityId = removeWeaponEntityId;

	internal bool m_needCreateProjectile = needCreateProjectile;

	internal bool m_isDeadDrop = isDeadDrop;
}
