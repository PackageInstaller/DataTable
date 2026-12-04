using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HUDLvItemView : HUDBaseItemView
{
	public UITextMeshPro ShopLv;

	public Animation LvAnimation;

	private uint _playerEntityId;

	private int _cachedLevel = -1;

	public override void OnCreate(uint ownerEntityId)
	{
		base.OnCreate(ownerEntityId);
		Entity entity = OwnerWorld?.GetEntity(ownerEntityId);
		_playerEntityId = ((entity != null) ? entity.GetComponent<RoleAvatarInfoComponent>() : null)?.PlayerEntityId ?? 0;
		_cachedLevel = -1;
		RefreshLevel();
	}

	public override bool IsHudType(EHUDType eType)
	{
		return eType == EHUDType.Lv;
	}

	public override void DoRefresh(float deltaTime)
	{
		if (bActive)
		{
			RefreshLevel();
		}
	}

	private void RefreshLevel()
	{
		if (_playerEntityId == 0 || OwnerWorld == null || OwnerWorld.WorldState != EWorldState.Running)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(_playerEntityId);
		if (entity == null)
		{
			return;
		}
		PlayerBDDataComponent component = entity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null)
		{
			return;
		}
		int bDLevel = component.BDLevel;
		if (bDLevel != _cachedLevel)
		{
			bool num = _cachedLevel > 0 && bDLevel > _cachedLevel;
			_cachedLevel = bDLevel;
			ShopLv?.SetText(bDLevel.ToString());
			if (num && LvAnimation != null)
			{
				LvAnimation.Play("Ani_Player_Up");
			}
		}
	}

	public override void SetActive(bool bValue)
	{
		base.SetActive(bValue);
		if (!IsCanvasGroupValid)
		{
			gameObject.SetActive(bValue);
		}
	}

	public override void Recycle()
	{
		_playerEntityId = 0u;
		_cachedLevel = -1;
		base.Recycle();
	}
}
