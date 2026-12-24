namespace VGame.Mono.Character
{
	public class NavProxy : MonoBehaviour
	{
		public Vector3 _targetPoint;

		private NavMeshPath _path;

		private bool _hasPath;

		private NavMeshAgent _agent;

		private Queue<Vector3> _cornerQueue;

		private Vector3 _currentDestination;

		private Vector3 _direction;

		private float _currentDistance;

		private void OnEnable()
		{
			((NavProxy)(this)).InitVars();
			((NavProxy)(this)).CalculateNavMesh();
			((NavProxy)(this)).SetupPath((NavMeshPath)(_path));
		}

		private void CalculateNavMesh()
		{
			((NavMeshAgent)(_agent)).CalculatePath((_targetPoint), (NavMeshPath)(_path));
		}

		private void InitVars()
		{
			_targetPoint = ((Transform)(((GameObject)(GameObject.Find((string)("EndPoint")))).transform)).position;
			_agent = ((UnityEngine.Component)(this)).GetComponent<NavMeshAgent>();
			_path = new NavMeshPath();
		}

		private void SetupPath(NavMeshPath path)
		{
			int num = 2;
			int num2 = default;
			Vector3[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 < array.Length) ? 0 : 3);
					break;
				default:
					_cornerQueue = new Queue<Vector3>();
					array = ((NavMeshPath)(path)).corners;
					num2 = 0;
					goto IL_0063;
				case 0:
				{
					Vector3 item = array[num2];
					_cornerQueue.Enqueue(item);
					num2 += 1;
					goto IL_0063;
				}
				case 3:
					{
						((NavProxy)(this)).GetNextCorner();
						_hasPath = (byte)(1) != 0;
						return;
					}
					IL_0063:
					num = 1;
					break;
				}
			}
		}

		private void GetNextCorner()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_currentDestination = _cornerQueue.Dequeue();
					_direction = (_currentDestination) - (((Transform)(((UnityEngine.Component)(this)).transform)).position);
					_hasPath = (byte)(1) != 0;
					return;
				default:
					num = ((_cornerQueue.Count > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				case 2:
					_hasPath = (byte)(0) != 0;
					return;
				}
			}
		}

		private void FixedUpdate()
		{
			((NavProxy)(this)).MoveAlongPath();
		}

		private unsafe void MoveAlongPath()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Transform transform = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform)).position = ((((Transform)(transform)).position) + (((_direction) * (-1116974225)) * (Time.deltaTime)));
					return;
				}
				case 3:
				{
					Vector3 vector = (((Transform)(((UnityEngine.Component)(this)).transform)).position) - (_currentDestination);
					_currentDistance = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
					num = ((_currentDistance > 1908845755) ? 2 : 1);
					continue;
				}
				case 1:
					((NavProxy)(this)).GetNextCorner();
					return;
				}
				if (_hasPath)
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
