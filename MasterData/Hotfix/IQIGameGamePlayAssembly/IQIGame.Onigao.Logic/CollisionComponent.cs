using IQIGame.Onigao.GamePlay;
using LFloatMath.Collision2D;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class CollisionComponent : TComponent
{
	public Unit unit;

	private ECollisionType _type;

	private LFloat _param1;

	private LFloat _param2;

	private LVector2 _pos;

	public int collisionId { get; private set; }

	private bool active { get; set; }

	public void Initialize(ECollisionType type, LFloat param1, LFloat param2)
	{
		_type = type;
		_param1 = param1;
		_param2 = param2;
		_pos = unit?.pos ?? LVector2.zero;
		Enable();
	}

	private ColliderPrefab CreateColliderPrefab()
	{
		return _type switch
		{
			ECollisionType.Circle => CollisionUtil.GetCirclePrefab(_param1), 
			ECollisionType.Cube => CollisionUtil.GetCubePrefab(_param1, _param2, LVector2.up), 
			_ => null, 
		};
	}

	public void Enable()
	{
		if (!active)
		{
			BattleCollisionController battleCollisionController = unit?.battle?.playCtrl?.collisionCtrl;
			ColliderPrefab colliderPrefab = CreateColliderPrefab();
			if (battleCollisionController != null && colliderPrefab != null)
			{
				collisionId = battleCollisionController.AddUnitCollider(unit.guid, colliderPrefab, _pos, LFloat.zero);
				active = collisionId != 0;
			}
		}
	}

	public void Disable()
	{
		active = false;
		if (collisionId != 0)
		{
			unit?.battle?.playCtrl?.collisionCtrl?.RemoveCollider(collisionId);
			collisionId = 0;
		}
	}

	public void SetPos(LVector2 pos)
	{
		_pos = pos;
		if (collisionId != 0)
		{
			unit?.battle?.playCtrl?.collisionCtrl?.SetColliderTransform(collisionId, _pos, LFloat.zero);
		}
	}

	public void OnDead()
	{
		if (active)
		{
			Disable();
		}
	}

	public void Relive()
	{
		if (!active)
		{
			Enable();
		}
	}

	protected override void OnDispose()
	{
		Disable();
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as Unit;
	}
}
