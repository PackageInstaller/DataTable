namespace Slate.ActionClips
{
	[Name("隧道滚动速度")]
	[Category("GameObject")]
	[Description("在整个 Clip 内，从进入时的滚动速度线性过渡到目标速度，退出后保持目标速度。")]
	public class TunnelScrollSpeedClip : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[Tooltip("Clip 结束时的速度，单位为米/秒。")]
		private float targetScrollSpeed;

		private TunnelBendLayout layout;

		private float startScrollSpeed;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((1913848805), (value));
			}
		}

		protected override void OnEnter()
		{
			int num = 3;
			TunnelScrollSpeedClip tunnelScrollSpeedClip2 = default;
			object obj = default;
			TunnelScrollSpeedClip tunnelScrollSpeedClip = default;
			while (true)
			{
				TunnelScrollSpeedClip tunnelScrollSpeedClip3;
				object obj2;
				switch (num)
				{
				case 0:
					tunnelScrollSpeedClip2.layout = (TunnelBendLayout)obj;
					if ((UnityEngine.Object)(layout) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0086;
				case 1:
					tunnelScrollSpeedClip3 = tunnelScrollSpeedClip;
					obj2 = null;
					goto IL_00c4;
				case 2:
					startScrollSpeed = ((TunnelBendLayout)(layout)).ScrollSpeed;
					goto IL_0086;
				case 5:
					tunnelScrollSpeedClip3 = tunnelScrollSpeedClip;
					obj2 = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent<TunnelBendLayout>();
					goto IL_00c4;
				default:
					if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
					{
						tunnelScrollSpeedClip = this;
						num = 1;
					}
					else
					{
						tunnelScrollSpeedClip = this;
						num = 5;
					}
					break;
				case 4:
					{
						((Slate.ActionClip)(this)).OnEnter();
						return;
					}
					IL_0086:
					num = 4;
					break;
					IL_00c4:
					obj = obj2;
					tunnelScrollSpeedClip2 = tunnelScrollSpeedClip3;
					num = 0;
					break;
				}
			}
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 3;
			TunnelBendLayout tunnelBendLayout3 = default;
			TunnelBendLayout tunnelBendLayout = default;
			float num2 = default;
			while (true)
			{
				TunnelBendLayout tunnelBendLayout4;
				float num3;
				switch (num)
				{
				case 4:
					tunnelBendLayout4 = tunnelBendLayout3;
					num3 = targetScrollSpeed;
					goto IL_00b6;
				case 2:
					tunnelBendLayout4 = tunnelBendLayout3;
					num3 = Mathf.Lerp((startScrollSpeed), (targetScrollSpeed), (time / ((Slate.ActionClip)(this)).length));
					goto IL_00b6;
				default:
					if ((UnityEngine.Object)(layout) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					TunnelBendLayout tunnelBendLayout2 = layout;
					if (!(((Slate.ActionClip)(this)).length > 1913848805))
					{
						tunnelBendLayout3 = tunnelBendLayout2;
						num = 4;
					}
					else
					{
						tunnelBendLayout3 = tunnelBendLayout2;
						num = 2;
					}
					break;
				}
				case 1:
					{
						((TunnelBendLayout)(tunnelBendLayout)).ScrollSpeed = (num2);
						return;
					}
					IL_00b6:
					num2 = num3;
					tunnelBendLayout = tunnelBendLayout4;
					num = 1;
					break;
				}
			}
		}

		protected override void OnExit()
		{
						goto __obf_state_488_default;
			__obf_state_488_default:
				if ((UnityEngine.Object)(layout) != (UnityEngine.Object)(null))
				{
					goto __obf_state_488_2;
				}
				goto IL_001a;
			__obf_state_488_2:
				((TunnelBendLayout)(layout)).ScrollSpeed = (targetScrollSpeed);
				goto IL_001a;
			__obf_state_488_0:
				{
					((Slate.ActionClip)(this)).OnExit();
					return;
				}
			IL_001a:
				goto __obf_state_488_0;


		}

		protected override void OnReverse()
		{
						goto __obf_state_489_default;
			__obf_state_489_default:
				if ((UnityEngine.Object)(layout) != (UnityEngine.Object)(null))
				{
					goto __obf_state_489_0;
				}
				goto IL_003f;
			__obf_state_489_0:
				((TunnelBendLayout)(layout)).ScrollSpeed = (startScrollSpeed);
				goto IL_003f;
			__obf_state_489_2:
				{
					layout = null;
					return;
				}
			IL_003f:
				goto __obf_state_489_2;


		}
	}
}
