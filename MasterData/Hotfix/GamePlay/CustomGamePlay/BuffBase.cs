using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public abstract class BuffBase : IResetable
{
	public int buffID;

	public float duration;

	public int stack;

	public uint casterEntityID;

	public uint carrierEntityID;

	public float timeElapsed;

	public int ticked;

	public bool bIsActive;

	public bool bIsInValid;

	public bool bIsNeedRemove;

	public uint startCommandFrame;

	public BDSource BDSource;

	public int ShowPassiveSkillID;

	public bool bIsPermanent;

	public bool bIsValidAfterRebuild;

	private BuffModel _buffModel;

	private Entity _carrierEntity;

	public World? AttchWorld { get; set; }

	public RankFactor RankFactor { get; private set; }

	public BuffModel buffModel
	{
		get
		{
			if (_buffModel.BuffId <= 0)
			{
				GameConfigManager.TryAddBuffModle(AttchWorld, buffID, out _buffModel);
			}
			return _buffModel;
		}
	}

	public Entity carrierEntity
	{
		get
		{
			if (_carrierEntity == null)
			{
				_carrierEntity = AttchWorld?.GetEntity(carrierEntityID);
			}
			return _carrierEntity;
		}
	}

	public void Init(World attachWorld, BuffModel _model, in BuffSpawnParam param)
	{
		bIsPermanent = _model.bIsPermanent;
		buffID = _model.BuffId;
		casterEntityID = param.CasterEntityID;
		carrierEntityID = param.TargetEntityID;
		duration = _model.StackDuration;
		stack = param.AddStack;
		bIsActive = true;
		bIsInValid = false;
		bIsNeedRemove = false;
		AttchWorld = attachWorld;
		startCommandFrame = attachWorld.CommandFrame;
		ShowPassiveSkillID = param.ShowPassiveSkillID;
		BDSource = param.BDSource;
		RankFactor = new RankFactor(param.RankFactorThousand);
	}

	public void OverrideRankFactor(int RankFactorThousand)
	{
		RankFactor = new RankFactor(RankFactorThousand);
	}

	public virtual void OnCreate()
	{
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void OnRemove()
	{
		SetActive(newState: false);
	}

	public virtual void OnTick()
	{
	}

	public void Execute()
	{
		OnExecute();
	}

	public virtual void OnOverLap(int oldStack, int newStack)
	{
	}

	protected virtual void OnExecute()
	{
	}

	public void ClientReconnected(in FBuffForceRepInfo buffForceRepInfo)
	{
		OnClientReconnected(in buffForceRepInfo);
	}

	protected virtual void OnClientReconnected(in FBuffForceRepInfo buffForceRepInfo)
	{
	}

	public virtual void SetActive(bool newState)
	{
		bIsActive = newState;
	}

	public virtual void SetInValid(bool newState)
	{
		bIsInValid = newState;
	}

	public FBuffForceRepInfo GetBuffForceRepInfo()
	{
		FBuffForceRepInfo fBuffForceRepInfo = new FBuffForceRepInfo
		{
			BuffID = buffID,
			Duration = duration,
			stack = stack,
			casterEntityId = casterEntityID,
			carrierEntityId = carrierEntityID,
			timeElapsed = timeElapsed,
			ticked = ticked,
			bIsActive = bIsActive,
			ShowPassiveSkillID = ShowPassiveSkillID,
			BDSource = BDSource,
			RankFactorThousand = RankFactor.RankFactorThousand
		};
		OnGetBuffForceRepInfo(ref fBuffForceRepInfo);
		return fBuffForceRepInfo;
	}

	protected virtual void OnGetBuffForceRepInfo(ref FBuffForceRepInfo fBuffForceRepInfo)
	{
	}

	public void OverrideInfoBySkillForceRepInfo(FBuffForceRepInfo buffForceRepInfo)
	{
		stack = buffForceRepInfo.stack;
		duration = buffForceRepInfo.Duration;
		timeElapsed = buffForceRepInfo.timeElapsed;
		ticked = buffForceRepInfo.ticked;
		bIsActive = buffForceRepInfo.bIsActive;
	}

	public virtual void Reset()
	{
		_carrierEntity = null;
		carrierEntityID = 0u;
		casterEntityID = 0u;
		_buffModel = default;
		buffID = 0;
		casterEntityID = 0u;
		carrierEntityID = 0u;
		duration = 0f;
		stack = 0;
		bIsActive = false;
		bIsInValid = false;
		bIsNeedRemove = false;
		AttchWorld = null;
		bIsPermanent = false;
		ShowPassiveSkillID = 0;
		RankFactor = RankFactor.Default;
		bIsValidAfterRebuild = false;
	}
}
