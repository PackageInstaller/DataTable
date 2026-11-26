using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class ItemData : WorldEntityData
{
	private float onGroundOffSet;

	private bool isOnGround;

	public TDBattlefieldItem itemConfig { get; set; }

	public TWorld_blueprint blueprint { get; set; }

	public SimpleBlackBoard behaviourData { get; private set; }

	public string graphPath { get; set; }

	public float OnGroundOffSet
	{
		get
		{
			return onGroundOffSet;
		}
		set
		{
			onGroundOffSet = value;
		}
	}

	public bool IsOnGround
	{
		get
		{
			return isOnGround;
		}
		set
		{
			isOnGround = value;
		}
	}

	public int registeredID { get; private set; }

	public override void Init(int entityId)
	{
		base.Init(entityId);
		registeredID = -1;
		behaviourData = new SimpleBlackBoard();
	}

	public override void OnReset()
	{
		base.OnReset();
		moveProperty.OnReset();
		aiProperty.OnReset();
		registeredID = -1;
		aiProperty.OnReset();
		graphPath = null;
		isOnGround = false;
		onGroundOffSet = 0f;
		behaviourData = null;
	}
}
