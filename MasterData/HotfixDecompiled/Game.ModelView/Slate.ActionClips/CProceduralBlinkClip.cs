namespace Slate.ActionClips
{
	[Name("程序化眨眼配置")]
	[Attachable(new System.Type[] { typeof(CProceduralBlinkTrack) })]
	[Category("C类编辑器")]
	public class CProceduralBlinkClip : BaseDialogueActorActionClip<ProceduralBlinkConfig>
	{
		private EyeBlinkManager blinkManager;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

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

		public override string info => "程序化眨眼";

		private void ApplyConfig()
		{
			int num = 0;
			CProceduralBlinkClip cProceduralBlinkClip3 = default;
			GameObject gameObject = default;
			CProceduralBlinkClip cProceduralBlinkClip = default;
			object obj = default;
			while (true)
			{
				CProceduralBlinkClip cProceduralBlinkClip2;
				object obj2;
				switch (num)
				{
				case 1:
					cProceduralBlinkClip2 = cProceduralBlinkClip3;
					obj2 = ((GameObject)(gameObject)).GetComponent<EyeBlinkManager>();
					goto IL_00ba;
				case 2:
					cProceduralBlinkClip2 = cProceduralBlinkClip3;
					obj2 = null;
					goto IL_00ba;
				case 4:
					((EyeBlinkManager)(blinkManager)).SetProceduralBlinkConfig((ProceduralBlinkConfig)(((BaseDialogueActorActionClip<ProceduralBlinkConfig>)(this)).GetCfg()), (this));
					return;
				case 3:
					{
						cProceduralBlinkClip.blinkManager = (EyeBlinkManager)obj;
						if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00ba:
					obj = obj2;
					cProceduralBlinkClip = cProceduralBlinkClip2;
					num = 3;
					continue;
				}
				gameObject = ((Slate.ActionClip)(this)).GetActor();
				if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					cProceduralBlinkClip3 = this;
					num = 2;
				}
				else
				{
					cProceduralBlinkClip3 = this;
					num = 1;
				}
			}
		}

		private void ReleaseConfig()
		{
						goto __obf_state_617_default;
			__obf_state_617_default:
				if ((UnityEngine.Object)(blinkManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_617_2;
				}
				goto IL_001a;
			__obf_state_617_2:
				((EyeBlinkManager)(blinkManager)).ReleaseProceduralBlinkConfig((this));
				goto IL_001a;
			__obf_state_617_0:
				{
					blinkManager = null;
					return;
				}
			IL_001a:
				goto __obf_state_617_0;


		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((CProceduralBlinkClip)(this)).ApplyConfig();
		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			((CProceduralBlinkClip)(this)).ApplyConfig();
		}

		protected override void OnExit()
		{
			((Slate.ActionClip)(this)).OnExit();
			((CProceduralBlinkClip)(this)).ReleaseConfig();
		}

		protected override void OnReverse()
		{
			((CProceduralBlinkClip)(this)).ReleaseConfig();
		}

		protected override void OnRootDisabled()
		{
			((CProceduralBlinkClip)(this)).ReleaseConfig();
		}

		protected override void OnRootDestroyed()
		{
			((CProceduralBlinkClip)(this)).ReleaseConfig();
		}
	}
}
