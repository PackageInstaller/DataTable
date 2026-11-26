using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BulletBaseMoveDecorator : BulletBaseMove
{
	protected BulletBaseMove m_decorated;

	private static RaycastHit[] s_raycastHits = new RaycastHit[64];

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override void OnReset()
	{
		if (m_decorated != null)
		{
			ClassManager.Free(m_decorated);
			m_decorated = null;
		}
		base.OnReset();
	}

	public virtual void Decorator(BulletBaseMove _decoratedMove)
	{
		m_decorated = _decoratedMove;
	}

	public bool CheckTerrian(Vector3 _curPos, Vector3 _direction, float _maxDistance, out Vector3 _hitPos)
	{
		_hitPos = Vector3.zero;
		float num = float.MaxValue;
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			_hitPos = _curPos;
			if (KiboDuelAPI.GetSimpleTerrainHeight(_curPos, out var height))
			{
				_hitPos.y = height;
				return true;
			}
			return false;
		}
		bool result = false;
		int a = Physics.RaycastNonAlloc(_curPos, _direction, s_raycastHits, _maxDistance);
		for (int i = 0; i < Mathf.Min(a, s_raycastHits.Length); i++)
		{
			RaycastHit raycastHit = s_raycastHits[i];
			Collider collider = raycastHit.collider;
			if (!(collider != null) || collider.isTrigger)
			{
				continue;
			}
			CollisionSoundTag soundTagComponent = WorldSceneManager.GetSoundTagComponent(collider);
			if (!(soundTagComponent == null) && ((soundTagComponent.colliderType & EColliderDefinitionType.Terrain) != 0 || (soundTagComponent.colliderType & EColliderDefinitionType.Default) != 0 || soundTagComponent.colliderType == EColliderDefinitionType.DefaultNull))
			{
				float num2 = Vector3.Distance(raycastHit.point, _curPos);
				if (num2 < num)
				{
					result = true;
					_hitPos = raycastHit.point;
					num = num2;
				}
			}
		}
		return result;
	}
}
