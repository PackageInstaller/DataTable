using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public abstract class MovePostPipeline
{
	public enum EPrecisePosCorrectionState
	{
		NotStarted,
		InProgress,
		Finished
	}

	protected EntityHandle m_entity;

	private float angularVelocity;

	private float dirChangeSlerpTime;

	private float speedAcceleration;

	protected SimpleBlackBoard m_PipelineParams;

	public float AngularVelocity
	{
		get
		{
			return angularVelocity;
		}
		set
		{
			angularVelocity = value;
		}
	}

	public float DirChangeSlerpTime
	{
		get
		{
			return dirChangeSlerpTime;
		}
		set
		{
			dirChangeSlerpTime = value;
		}
	}

	public float SpeedAcceleration
	{
		get
		{
			return speedAcceleration;
		}
		set
		{
			speedAcceleration = value;
		}
	}

	public bool requirePreciseDestination { get; set; }

	public EPrecisePosCorrectionState precisePosCorrectionState { get; protected set; }

	public virtual void ResetPreciseCorrection()
	{
		requirePreciseDestination = false;
		precisePosCorrectionState = EPrecisePosCorrectionState.NotStarted;
	}

	public void Init(EntityHandle _entity)
	{
		m_entity = _entity;
		m_PipelineParams = new SimpleBlackBoard();
	}

	public void UnInit()
	{
		m_entity = null;
		m_PipelineParams = null;
		OnInit();
	}

	protected virtual void OnInit()
	{
	}

	public virtual void ResetParams()
	{
	}

	public void SetPipeLineParam<T>(string name, T value)
	{
		m_PipelineParams.SetValue(name, value);
	}

	public T GetPipeLineparam<T>(string name)
	{
		return m_PipelineParams.GetValue<T>(name);
	}

	public virtual void PostPipeLine(DoMoveState state, float deltaTime)
	{
	}
}
