namespace VGame.ModelView
{
	public class CriManaMovieAgent : MonoBehaviour
	{
		public WwiseCriManaMovieController wwiseMovieController;

		public CriManaMovieMaterial criMovie;

		public string moviePlayerName;

		[SerializeField]
		private Material _material;

		private bool _inited;

		public bool delegateReleaseOnDisable;

		public bool delegateReleaseOnDestroy;

		public Material material
		{
			get
			{
				return _material;
			}
			set
			{
								goto __obf_state_1061_default;
				__obf_state_1061_0:
					((CriManaMovieMaterialBase)(criMovie)).material = (Material)(_material);
					if ((UnityEngine.Object)(wwiseMovieController) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1061_1;
					}
					return;
				__obf_state_1061_default:
					_material = value;
					if ((UnityEngine.Object)(criMovie) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1061_3;
					}
					return;
				__obf_state_1061_3:
					if ((UnityEngine.Object)(_material) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1061_0;
					}
					return;
				__obf_state_1061_1:
					((WwiseCriManaMovieController)(wwiseMovieController)).ApplyMaterialProperties();
					return;


			}
		}

		public void SetSkipLinearToSRGB(bool skip)
		{
						goto __obf_state_1062_default;
			__obf_state_1062_0:
				((CriManaMovieAgent)(this)).Init();
				goto IL_0037;
			__obf_state_1062_default:
				if ((UnityEngine.Object)(wwiseMovieController) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1062_0;
				}
				goto IL_0037;
			__obf_state_1062_1:
				{
					((WwiseCriManaMovieController)(wwiseMovieController)).SetSkipLinearToSRGB(((skip ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0037:
				goto __obf_state_1062_1;


		}

		public void Init()
		{
						goto __obf_state_1063_default;
			__obf_state_1063_4:
				criMovie = ((UnityEngine.Component)(this)).GetComponent<CriManaMovieMaterial>();
				if ((UnityEngine.Object)(criMovie) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1063_0;
				}
				goto IL_00be;
			__obf_state_1063_5:
				if ((UnityEngine.Object)(((CriManaMovieAgent)(this)).material) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1063_3;
				}
				goto IL_009d;
			__obf_state_1063_9:
				wwiseMovieController = ((UnityEngine.Component)(this)).GetComponent<WwiseCriManaMovieController>();
				if ((UnityEngine.Object)(wwiseMovieController) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1063_8;
				}
				goto IL_006a;
			__obf_state_1063_0:
				criMovie = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CriManaMovieMaterial>();
				goto IL_00be;
			__obf_state_1063_default:
				if (_inited)
				{
					return;
				}
				goto __obf_state_1063_6;
			__obf_state_1063_8:
				wwiseMovieController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<WwiseCriManaMovieController>();
				goto IL_006a;
			__obf_state_1063_3:
				((CriManaMovieMaterialBase)(criMovie)).material = (Material)(((CriManaMovieAgent)(this)).material);
				goto IL_009d;
			__obf_state_1063_6:
				if ((UnityEngine.Object)(criMovie) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1063_4;
				}
				goto IL_00be;
			__obf_state_1063_1:
				if ((UnityEngine.Object)(wwiseMovieController) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1063_9;
				}
				goto IL_006a;
			__obf_state_1063_7:
				{
					((WwiseCriManaMovieController)(wwiseMovieController)).Init();
					wwiseMovieController.VisibleWhenReady = (byte)(0) != 0;
					delegateReleaseOnDisable = (byte)(0) != 0;
					delegateReleaseOnDestroy = (byte)(0) != 0;
					_inited = (byte)(1) != 0;
					return;
				}
			IL_00be:
				goto __obf_state_1063_5;
			IL_009d:
				goto __obf_state_1063_1;
			IL_006a:
				goto __obf_state_1063_7;


		}

		public void Awake()
		{
			((CriManaMovieAgent)(this)).Init();
		}

		public void OnEnable()
		{
			((CriManaMovieAgent)(this)).Init();
		}

		public void OnRelease()
		{
						goto __obf_state_1064_default;
			__obf_state_1064_default:
				_inited = (byte)(0) != 0;
				((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)(0))) != 0);
				moviePlayerName = null;
				wwiseMovieController.VisibleWhenReady = (byte)(1) != 0;
				((WwiseCriManaMovieController)(wwiseMovieController)).Stop();
				wwiseMovieController.videoRelativePath = null;
				((CriManaMovieAgent)(this)).material = (Material)(null);
				if ((UnityEngine.Object)(criMovie) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1064_2;
				}
				goto IL_00de;
			__obf_state_1064_2:
				((CriManaMovieMaterialBase)(criMovie)).material = (Material)(null);
				((CriManaMovieMaterialBase)(criMovie)).CreateMaterial();
				goto IL_00de;
			__obf_state_1064_1:
				{
					((WwiseCriManaMovieController)(wwiseMovieController)).SetSkipLinearToSRGB((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_00de:
				goto __obf_state_1064_1;


		}
	}
}
