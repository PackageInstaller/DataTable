namespace IQIGame.Onigao.GamePlay;

public class InterruptibleBehaviorTreeEngine
{
	private BehaviorTreeNode _rootNode;

	private BehaviorTreeBlackboard _blackboard;

	private NodeState _currentState = NodeState.Running;

	private bool _isRunning;

	private bool _isPaused;

	public bool IsPaused => _isPaused;

	public bool IsRunning => _isRunning;

	public NodeState CurrentState => _currentState;

	public InterruptibleBehaviorTreeEngine(BehaviorTreeNode rootNode, BehaviorTreeBlackboard blackboard)
	{
		_rootNode = rootNode;
		_blackboard = blackboard;
		if (_rootNode != null && _blackboard != null)
		{
			_rootNode.Init(_blackboard);
		}
	}

	public void Start()
	{
		if (!_isRunning)
		{
			_isRunning = true;
			_isPaused = false;
			_currentState = NodeState.Running;
			_rootNode.OnEnter();
		}
	}

	public void Stop()
	{
		if (_isRunning)
		{
			_isRunning = false;
			_isPaused = false;
			_currentState = NodeState.Running;
			_rootNode.OnExit();
		}
	}

	public void Pause()
	{
		if (_isRunning && !_isPaused)
		{
			_isPaused = true;
			_rootNode.OnExit();
		}
	}

	public void Resume()
	{
		if (_isRunning && _isPaused)
		{
			_isPaused = false;
			_currentState = NodeState.Running;
			_rootNode.OnEnter();
		}
	}

	public NodeState Update(float deltaTime)
	{
		if (!_isRunning || _isPaused)
		{
			return NodeState.Running;
		}
		_rootNode.OnUpdate(deltaTime);
		_currentState = _rootNode.Execute();
		if (_currentState == NodeState.Success || _currentState == NodeState.Failure)
		{
			_rootNode.OnExit();
			_rootNode.OnEnter();
		}
		return _currentState;
	}

	public void Reset()
	{
		Stop();
		_blackboard?.Reset();
	}
}
