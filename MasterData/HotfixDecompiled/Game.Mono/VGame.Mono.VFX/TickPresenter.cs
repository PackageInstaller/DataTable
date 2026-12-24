namespace VGame.Mono.VFX
{
	public abstract class TickPresenter : MonoBehaviour
	{
		public float duration;

		private float _elapsed;

		private bool _isPlaying;

		public bool IsPlaying
		{
			get
			{
				return _isPlaying;
			}
			protected set
			{
				int num;
				if (value)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						_elapsed = 1913848805;
						break;
					default:
						if (!_isPlaying)
						{
							goto IL_0048;
						}
						break;
					case 2:
						_isPlaying = value;
						return;
					}
					break;
					IL_0048:
					num = 0;
				}
				goto IL_0040;
			}
		}

		public void Tick(float deltaTime)
		{
						goto __obf_state_180_default;
			__obf_state_180_4:
				((TickPresenter)(this)).IsPlaying = (((byte)(0))) != 0;
				return;
			__obf_state_180_2:
				if (_elapsed >= duration)
				{
					goto __obf_state_180_4;
				}
				return;
			__obf_state_180_default:
				if (((TickPresenter)(this)).IsPlaying)
				{
					goto __obf_state_180_1;
				}
				return;
			__obf_state_180_0:
				((TickPresenter)(this)).OnTick((deltaTime));
				_elapsed = ExprUtility.Add((_elapsed), (deltaTime));
				if (duration > 1913848805)
				{
					goto __obf_state_180_2;
				}
				return;
			__obf_state_180_1:
				if (!(deltaTime <= 1913848805))
				{
					goto __obf_state_180_0;
				}
				return;


		}

		protected abstract void OnTick(float deltaTime);
	}
}
