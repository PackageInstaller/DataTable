namespace VGame.ModelView
{
	public class DisplayCriMovie : MonoBehaviour
	{
		[SerializeField]
		private string _movieplayer;

		private CriManaMovieAgent _agent;

		private Renderer _renderer;

		private Graphic _graphic;

		private bool _targetSearched;

		private bool _materialApplied;

		public string movieplayer
		{
			get
			{
				return _movieplayer;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_movieplayer == value)
						{
							return;
						}
						break;
					case 0:
						_movieplayer = value;
						((DisplayCriMovie)(this)).RefreshMat();
						return;
					}
					num = 0;
				}
			}
		}

		private void RefreshMat()
		{
			int num = 11;
			DisplayCriMovie displayCriMovie3 = default;
			object graphic = default;
			DisplayCriMovie displayCriMovie2 = default;
			while (true)
			{
				DisplayCriMovie displayCriMovie;
				object obj;
				switch (num)
				{
				case 2:
					displayCriMovie3._graphic = (Graphic)graphic;
					_targetSearched = (byte)(1) != 0;
					goto IL_0064;
				case 1:
					_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
					if (!(UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
					{
						displayCriMovie2 = this;
						num = 3;
					}
					else
					{
						displayCriMovie2 = this;
						num = 0;
					}
					continue;
				case 7:
					if ((UnityEngine.Object)(_graphic) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					if ((UnityEngine.Object)(((CriManaMovieMaterialBase)(_agent.criMovie)).material) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					displayCriMovie = displayCriMovie2;
					obj = ((UnityEngine.Component)(this)).GetComponent<Graphic>();
					break;
				case 4:
					num = ((!(UnityEngine.Object)(_renderer) != (UnityEngine.Object)(null)) ? 7 : 9);
					continue;
				default:
					_materialApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_agent = ((CriManaMovieAgentMgr)(CriManaMovieAgentMgr.Instance)).GetAgent((string)(_movieplayer), (((byte)(0))) != 0);
					if ((UnityEngine.Object)(_agent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					continue;
				case 10:
					if ((UnityEngine.Object)(_agent.criMovie) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					continue;
				case 6:
					if (!_targetSearched)
					{
						num = 1;
						continue;
					}
					goto IL_0064;
				case 3:
					displayCriMovie = displayCriMovie2;
					obj = null;
					break;
				case 5:
					((Graphic)(_graphic)).material = (Material)(((CriManaMovieMaterialBase)(_agent.criMovie)).material);
					_materialApplied = (byte)(1) != 0;
					return;
				case 9:
					{
						((Renderer)(_renderer)).material = (Material)(((CriManaMovieMaterialBase)(_agent.criMovie)).material);
						_materialApplied = (byte)(1) != 0;
						return;
					}
					IL_0064:
					num = 4;
					continue;
				}
				graphic = obj;
				displayCriMovie3 = displayCriMovie;
				num = 2;
			}
		}

		public void OnEnable()
		{
			((DisplayCriMovie)(this)).RefreshMat();
		}

		public void Update()
		{
						goto __obf_state_1066_default;
			__obf_state_1066_0:
				if ((UnityEngine.Object)(_agent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1066_4;
				}
				goto IL_0022;
			__obf_state_1066_3:
				if (_materialApplied)
				{
					goto __obf_state_1066_0;
				}
				goto IL_0022;
			__obf_state_1066_4:
				if (_agent.moviePlayerName == ((DisplayCriMovie)(this)).movieplayer)
				{
					return;
				}
				goto IL_0022;
			__obf_state_1066_default:
				if (string.IsNullOrEmpty(((DisplayCriMovie)(this)).movieplayer))
				{
					return;
				}
				goto __obf_state_1066_3;
			__obf_state_1066_2:
				{
					((DisplayCriMovie)(this)).RefreshMat();
					return;
				}
			IL_0022:
				goto __obf_state_1066_2;


		}

		public void OnDisable()
		{
						goto __obf_state_1067_default;
			__obf_state_1067_0:
				if (_agent.delegateReleaseOnDisable)
				{
					goto __obf_state_1067_2;
				}
				return;
			__obf_state_1067_2:
				((DisplayCriMovie)(this)).ReleaseAgent();
				return;
			__obf_state_1067_default:
				if ((UnityEngine.Object)(_agent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1067_0;
				}
				return;


		}

		public void OnDestroy()
		{
						goto __obf_state_1068_default;
			__obf_state_1068_1:
				((DisplayCriMovie)(this)).ReleaseAgent();
				return;
			__obf_state_1068_0:
				if (_agent.delegateReleaseOnDestroy)
				{
					goto __obf_state_1068_1;
				}
				return;
			__obf_state_1068_default:
				if ((UnityEngine.Object)(_agent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1068_0;
				}
				return;


		}

		public void ReleaseAgent()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_agent) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CriManaMovieAgentMgr)(CriManaMovieAgentMgr.Instance)).ReleaseAgent((CriManaMovieAgent)(_agent), (string)(((DisplayCriMovie)(this)).movieplayer));
					_agent = null;
					_materialApplied = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}
	}
}
