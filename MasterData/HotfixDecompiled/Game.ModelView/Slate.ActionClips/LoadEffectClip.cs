namespace Slate.ActionClips
{
	[Attachable(new System.Type[] { typeof(EffectTrack) })]
	[Name("加载特效")]
	public class LoadEffectClip : ActionClip, ICutscenePreload
	{
		public string EffectPath;

		public string HangPointPath;

		public bool PlayOneTime;

		private bool hasPlayed;

		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		private GameObject effectPrefab;

		private EffectController _effectController;

		public override bool isValid => (string.IsNullOrEmpty(EffectPath) ? 1 : 0) == 0;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		protected override void OnEnter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!string.IsNullOrEmpty(EffectPath))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((LoadEffectClip)(this)).LoadAppearEffect((GameObject)(((Slate.ActionClip)(this)).actor), (string)(EffectPath));
					return;
				}
				((Slate.ActionClip)(this)).OnEnter();
				if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnUpdate(float time)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_effectController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((EffectController)(_effectController)).MoveTime((time));
					return;
				}
				num = 0;
			}
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			((LoadEffectClip)(this)).DestroyEff();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
			((LoadEffectClip)(this)).DestroyEff();
		}

		private void DestroyEff()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (Application.isPlaying ? 1 : 2);
					continue;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(_effectController)).gameObject));
					return;
				case 2:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(_effectController)).gameObject));
					return;
				}
				if ((UnityEngine.Object)(_effectController) != (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void InitEffectObj()
		{
						goto __obf_state_571_default;
			__obf_state_571_2:
				effectPrefab = DialogueUtil.GetPreloadedAsset<GameObject>((string)(EffectPath));
				return;
			__obf_state_571_0:
				if (!string.IsNullOrEmpty(EffectPath))
				{
					goto __obf_state_571_2;
				}
				return;
			__obf_state_571_default:
				if ((UnityEngine.Object)(effectPrefab) == (UnityEngine.Object)(null))
				{
					goto __obf_state_571_0;
				}
				return;


		}

		private void LoadAppearEffect(GameObject actorFromPool, string appearEffectPath)
		{
			int num = 4;
			GameObject gameObject = default;
			Transform transform = default;
			Transform transform2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					gameObject = null;
					num = ((!(UnityEngine.Object)(_effectController) == (UnityEngine.Object)(null)) ? 3 : 14);
					break;
				case 13:
					effectPrefab = DialogueUtil.GetPreloadedAsset<GameObject>((string)(appearEffectPath));
					goto IL_0095;
				case 2:
					((GameObject)(((GameObject)(gameObject)).gameObject)).SetActive((((byte)(1))) != 0);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(gameObject)).transform)).localRotation = (Quaternion.identity);
					goto IL_020b;
				case 15:
					if ((UnityEngine.Object)(effectPrefab) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0216;
				default:
					if (PlayOneTime)
					{
						num = 16;
						break;
					}
					goto IL_0055;
				case 1:
					transform = ((GameObject)(actorFromPool)).transform;
					goto IL_01ad;
				case 9:
					transform2 = ((Transform)(((GameObject)(actorFromPool)).transform)).Find((string)(HangPointPath));
					num = ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null) ? 5 : 1);
					break;
				case 0:
					transform = null;
					num = (string.IsNullOrEmpty(HangPointPath) ? 8 : 9);
					break;
				case 5:
					transform = transform2;
					goto IL_01ad;
				case 8:
					transform = ((GameObject)(actorFromPool)).transform;
					goto IL_01ad;
				case 6:
					hasPlayed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 7:
					if (PlayOneTime)
					{
						num = 6;
						break;
					}
					return;
				case 12:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(effectPrefab), (Transform)(transform));
					_effectController = ((GameObject)(gameObject)).GetComponent<EffectController>();
					goto IL_0216;
				case 10:
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_020b;
				case 3:
					((Transform)(((UnityEngine.Component)(_effectController)).transform)).SetParent((Transform)(transform));
					goto IL_0216;
				case 14:
					if ((UnityEngine.Object)(effectPrefab) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0095;
				case 16:
					{
						if (hasPlayed)
						{
							return;
						}
						goto IL_0055;
					}
					IL_0055:
					num = 0;
					break;
					IL_0216:
					num = 10;
					break;
					IL_020b:
					num = 7;
					break;
					IL_01ad:
					num = 11;
					break;
					IL_0095:
					num = 15;
					break;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_572_default;
			__obf_state_572_default:
				if (!string.IsNullOrEmpty(EffectPath))
				{
					goto __obf_state_572_1;
				}
				return;
			__obf_state_572_0:
				lstRes.Add(EffectPath);
				return;
			__obf_state_572_1:
				if (!lstRes.Contains(EffectPath))
				{
					goto __obf_state_572_0;
				}
				return;


		}
	}
}
