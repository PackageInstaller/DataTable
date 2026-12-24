namespace VGame.ModelView
{
	public class CriManaMovieAgentMgr
	{
		private static CriManaMovieAgentMgr _instance;

		public GameObject go;

		[PoolManualRelease("由 CriManaMovieAgentMgr 统一 Get/Release 维护")]
		private VGame.Core.Pool.ObjectPool<CriManaMovieAgent> _agentsPool;

		public int agentCount;

		public readonly Dictionary<string, CriManaMovieAgent> activeAgents = new Dictionary<string, CriManaMovieAgent>();

		public static CriManaMovieAgentMgr Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new CriManaMovieAgentMgr();
				}
				return _instance;
			}
		}

		public CriManaMovieAgentMgr()
		{
			go = new GameObject("CriManaMovieAgentMgr");
			_agentsPool = new VGame.Core.Pool.ObjectPool<CriManaMovieAgent>(ActionCreate, ActionOnGet, ActionOnRelease);
		}

		private void ActionOnRelease(CriManaMovieAgent obj)
		{
			((CriManaMovieAgent)(obj)).OnRelease();
		}

		private void ActionOnGet(CriManaMovieAgent obj)
		{
			((GameObject)(((UnityEngine.Component)(obj)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((CriManaMovieAgent)(obj)).Init();
		}

		private CriManaMovieAgent ActionCreate()
		{
			GameObject gameObject = new GameObject(ZString.Concat((string)("CriManaMovieAgent"), (agentCount = ExprUtility.Add((agentCount), (ExprUtility.Xor((-2097817526), (-2097817525)))))));
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(go)).transform));
			return ((GameObject)(gameObject)).AddComponent<CriManaMovieAgent>();
		}

		public CriManaMovieAgent GetAgent(string moviePlayerName, bool autoCreate = false)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (activeAgents.TryGetValue(moviePlayerName, out var value))
					{
						return value;
					}
					if (!autoCreate)
					{
						return null;
					}
					num = 1;
					continue;
				}
				case 1:
				{
					CriManaMovieAgent criManaMovieAgent = ((VGame.Core.Pool.ObjectPool<CriManaMovieAgent>)(_agentsPool)).Get();
					criManaMovieAgent.moviePlayerName = moviePlayerName;
					activeAgents[moviePlayerName] = criManaMovieAgent;
					return criManaMovieAgent;
				}
				}
				if (Application.isPlaying)
				{
					if (moviePlayerName == null)
					{
						return null;
					}
					num = 0;
					continue;
				}
				return null;
			}
		}

		public void ReleaseAgent(CriManaMovieAgent agent, string moviePlayerName)
		{
						goto __obf_state_1065_default;
			__obf_state_1065_3:
				if (agent.moviePlayerName != moviePlayerName)
				{
					return;
				}
				goto __obf_state_1065_1;
			__obf_state_1065_0:
				if (agent.moviePlayerName == null)
				{
					return;
				}
				goto __obf_state_1065_3;
			__obf_state_1065_default:
				if ((UnityEngine.Object)(agent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1065_0;
			__obf_state_1065_1:
				activeAgents.Remove(agent.moviePlayerName);
				((VGame.Core.Pool.ObjectPool<CriManaMovieAgent>)(_agentsPool)).Release((CriManaMovieAgent)(agent));
				return;


		}
	}
}
