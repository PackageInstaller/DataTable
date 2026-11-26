namespace Lens.Gameplay.Modules.BigWorld;

public class WorldItemData : WorldEntityData
{
	private float onGroundOffSet;

	private bool isOnGround;

	public string modelPath { get; set; }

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

	public int TriggerEntityId { get; set; }

	public bool EnableModLod { get; set; } = true;

	public int registeredID { get; private set; }

	public override void Init(int entityId)
	{
		base.Init(entityId);
		registeredID = -1;
	}

	public void SetRegisteredID(int id)
	{
		registeredID = id;
	}

	public override void OnReset()
	{
		base.OnReset();
		moveProperty.OnReset();
		aiProperty.OnReset();
		registeredID = -1;
		aiProperty.OnReset();
		modelPath = null;
		isOnGround = false;
		onGroundOffSet = 0f;
		EnableModLod = true;
	}
}
