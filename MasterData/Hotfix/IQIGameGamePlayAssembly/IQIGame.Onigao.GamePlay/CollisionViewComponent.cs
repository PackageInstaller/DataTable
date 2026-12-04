using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Collision2D;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class CollisionViewComponent : TComponent
{
	public UnitView unit;

	private ECollisionType _type;

	private LFloat _param1;

	private LFloat _param2;

	private LVector2 _pos;

	public int collisionId { get; private set; }

	public bool active { get; private set; }

	protected override void OnDispose()
	{
		FreeProxy();
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}

	public void Initialize(ECollisionType type, LFloat param1, LFloat param2)
	{
		_type = type;
		_param1 = param1;
		_param2 = param2;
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

	private void FreeProxy()
	{
		if (collisionId != 0)
		{
			int collisionID = collisionId;
			collisionId = 0;
			Singleton<BattleManager>.Instance.ctrl?.collisionCtrl?.RemoveCollider(collisionID);
		}
	}

	public void SetPos(LVector2 pos)
	{
		_pos = pos;
		if (collisionId != 0)
		{
			Singleton<BattleManager>.Instance.ctrl?.collisionCtrl?.SetColliderTransform(collisionId, _pos, LFloat.zero);
		}
	}

	public void Enable()
	{
		if (!active)
		{
			ColliderPrefab prefab = CreateColliderPrefab();
			collisionId = (Singleton<BattleManager>.Instance.ctrl?.collisionCtrl)?.AddUnitCollider(unit, prefab, _pos, LFloat.zero) ?? 0;
			if (collisionId != 0)
			{
				unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).EnableViewCollision(enable: true);
				active = true;
			}
		}
	}

	public void Disable()
	{
		active = false;
		FreeProxy();
		unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).EnableViewCollision(enable: false);
	}
}
