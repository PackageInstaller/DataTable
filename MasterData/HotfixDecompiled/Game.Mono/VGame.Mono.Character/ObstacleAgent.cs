namespace VGame.Mono.Character
{
	[RequireComponent(typeof(NavMeshAgent))]
	[RequireComponent(typeof(NavMeshObstacle))]
	public class ObstacleAgent : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <MoveAgent>d__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public ObstacleAgent <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <MoveAgent>d__12(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				ObstacleAgent obstacleAgent = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						<>1__state = -1;
						((Behaviour)(obstacleAgent.Agent)).enabled = (((byte)(1))) != 0;
						goto IL_0031;
					case 7:
						<>1__state = -1;
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 3:
						<>1__state = -1;
						goto IL_0031;
					case 5:
						<>2__current = null;
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
					{
						int num2 = <>1__state;
						obstacleAgent = <>4__this;
						num = num2 switch
						{
							2 => 3, 
							1 => 6, 
							0 => 7, 
							_ => 2, 
						};
						break;
					}
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 4:
						num = (((NavMeshAgent)(obstacleAgent.Agent)).isOnNavMesh ? 0 : 5);
						break;
					case 0:
						{
							obstacleAgent.destUpdated = (byte)(1) != 0;
							((NavMeshAgent)(obstacleAgent.Agent)).CalculatePath((obstacleAgent.dest), (NavMeshPath)(obstacleAgent._path));
							((ObstacleAgent)(obstacleAgent)).SetupPath((NavMeshPath)(obstacleAgent._path));
							return (byte)(0) != 0;
						}
						IL_0031:
						num = 4;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private NavMeshAgent Agent;

		public NavMeshObstacle Obstacle;

		private float LastMoveTime;

		private Vector3 LastPosition;

		[SerializeField]
		private float CarvingMoveThreshold;

		[SerializeField]
		private float CarvingTime;

		private bool destUpdated;

		private Vector3 dest;

		private NavMeshPath _path;

		private NavMeshAgent _agent;

		private Queue<Vector3> _cornerQueue;

		private bool _hasPath;

		private Vector3 _currentDestination;

		private Vector3 _direction;

		private void Start()
		{
			Agent = ((UnityEngine.Component)(this)).GetComponent<NavMeshAgent>();
			Obstacle = ((UnityEngine.Component)(this)).GetComponent<NavMeshObstacle>();
			((Behaviour)(Obstacle)).enabled = (((byte)(0))) != 0;
			((NavMeshObstacle)(Obstacle)).carving = (((byte)(1))) != 0;
			((NavMeshObstacle)(Obstacle)).carveOnlyStationary = (((byte)(0))) != 0;
			destUpdated = (byte)(1) != 0;
			LastPosition = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
			_path = new NavMeshPath();
		}

		private void Update()
		{
						goto __obf_state_401_default;
			__obf_state_401_2:
				LastMoveTime = Time.time;
				LastPosition = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
				goto IL_00ca;
			__obf_state_401_default:
				if (Vector3.Distance((LastPosition), (((Transform)(((UnityEngine.Component)(this)).transform)).position)) > CarvingMoveThreshold)
				{
					goto __obf_state_401_2;
				}
				goto IL_00ca;
			__obf_state_401_0:
				((Behaviour)(Agent)).enabled = (((byte)(0))) != 0;
				((Behaviour)(Obstacle)).enabled = (((byte)(1))) != 0;
				return;
			__obf_state_401_3:
				{
					if (ExprUtility.Add((LastMoveTime), (CarvingTime)) < Time.time)
					{
						goto __obf_state_401_0;
					}
					return;
				}
			IL_00ca:
				goto __obf_state_401_3;


		}

		public void SetDestination(Vector3 position)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((NavMeshAgent)(Agent)).CalculatePath((dest), (NavMeshPath)(_path));
					((ObstacleAgent)(this)).SetupPath((NavMeshPath)(_path));
					return;
				case 1:
					destUpdated = (byte)(0) != 0;
					((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((ObstacleAgent)(this)).MoveAgent()));
					return;
				case 0:
					num = (((NavMeshAgent)(Agent)).isOnNavMesh ? 2 : 1);
					continue;
				}
				((Behaviour)(Obstacle)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				LastMoveTime = Time.time;
				LastPosition = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
				dest = position;
				if (destUpdated)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void Stop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((NavMeshAgent)(Agent)).destination = (((Transform)(((UnityEngine.Component)(this)).transform)).position);
					((Behaviour)(Agent)).enabled = (((byte)(0))) != 0;
					return;
				}
				destUpdated = (byte)(1) != 0;
				if (((Behaviour)(Agent)).enabled)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[IteratorStateMachine(typeof(<MoveAgent>d__12))]
		private IEnumerator MoveAgent()
		{
			return new <MoveAgent>d__12(0)
			{
				<>4__this = this
			};
		}

		public void SetSpeed(float speed)
		{
			((NavMeshAgent)(Agent)).speed = (speed);
		}

		public unsafe bool GetDestination(out Vector3 destination, out Vector3 dir)
		{
						goto __obf_state_402_default;
			__obf_state_402_0:
				{
					Vector3 vector = (((Transform)(((UnityEngine.Component)(this)).transform)).position) - (_currentDestination);
					if ((double)((Vector3*)((nint)(&vector)))->sqrMagnitude < -1364698239)
					{
						goto __obf_state_402_1;
					}
					goto IL_0062;
				}
			__obf_state_402_1:
				((ObstacleAgent)(this)).GetNextCorner();
				goto IL_0062;
			__obf_state_402_default:
				if (_hasPath)
				{
					goto __obf_state_402_0;
				}
				goto IL_0062;
			__obf_state_402_3:
				{
					dir = _direction;
					destination = _currentDestination;
					return destUpdated;
				}
			IL_0062:
				goto __obf_state_402_3;


		}

		private void SetupPath(NavMeshPath path)
		{
			int num = 3;
			Vector3[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Vector3 item = array[num2];
					_cornerQueue.Enqueue(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0063;
				}
				case 0:
					num = ((num2 >= array.Length) ? 2 : 1);
					break;
				default:
					_cornerQueue = new Queue<Vector3>();
					array = ((NavMeshPath)(path)).corners;
					num2 = 0;
					goto IL_0063;
				case 2:
					{
						((ObstacleAgent)(this)).GetNextCorner();
						_hasPath = (byte)(1) != 0;
						return;
					}
					IL_0063:
					num = 0;
					break;
				}
			}
		}

		private unsafe void GetNextCorner()
		{
			int num = 1;
			Vector3 vector2 = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					vector2.y = 1913848805;
					goto IL_013e;
				case 4:
					_currentDestination = dest;
					vector = (_currentDestination) - (((Transform)(((UnityEngine.Component)(this)).transform)).position);
					if (vector.y <= 1913848805)
					{
						num = 5;
						break;
					}
					goto IL_00a0;
				case 3:
					_currentDestination = _cornerQueue.Dequeue();
					vector2 = (_currentDestination) - (((Transform)(((UnityEngine.Component)(this)).transform)).position);
					if (vector2.y <= 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_013e;
				default:
					num = ((_cornerQueue.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 4 : 3);
					break;
				case 5:
					vector.y = 1913848805;
					goto IL_00a0;
				case 2:
					_direction = ((Vector3*)((nint)(&vector2)))->normalized;
					_hasPath = (byte)(1) != 0;
					return;
				case 0:
					{
						_direction = ((Vector3*)((nint)(&vector)))->normalized;
						_hasPath = (byte)(0) != 0;
						return;
					}
					IL_013e:
					num = 2;
					break;
					IL_00a0:
					num = 0;
					break;
				}
			}
		}

		public void OnDrawGizmos()
		{
			int num = 3;
			Vector3[] array = default;
			int num2 = default;
			Vector3 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					Vector3 vector = array[num2];
					Gizmos.DrawLine((vector2), (vector));
					vector2 = vector;
					num2 += 1;
					goto IL_00f2;
				}
				default:
					if (!(UnityEngine.Object)(Agent) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					array = ((NavMeshPath)(_path)).corners;
					if (array.Length <= 2)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					num = ((num2 < array.Length) ? 6 : 4);
					break;
				case 2:
					vector2 = array[0];
					Gizmos.color = (Color.black);
					num2 = 1;
					goto IL_00f2;
				case 5:
					if (!((Behaviour)(Agent)).enabled)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					{
						Gizmos.color = (Color.white);
						return;
					}
					IL_00f2:
					num = 1;
					break;
				}
			}
		}
	}
}
