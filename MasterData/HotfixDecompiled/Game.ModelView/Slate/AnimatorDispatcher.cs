namespace Slate
{
	[ExecuteInEditMode]
	public class AnimatorDispatcher : MonoBehaviour
	{
		[CompilerGenerated]
		private Action<int> m_onAnimatorIK;

		private Animator _animator;

		private Animator animator
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
					case 1:
						return _animator;
					}
					num = ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null) ? 1 : 2);
				}
			}
		}

		public event Action<int> onAnimatorIK
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<int> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<int> action2 = action;
						Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onAnimatorIK, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onAnimatorIK;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<int> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onAnimatorIK;
						break;
					case 0:
					{
						Action<int> action = action2;
						Action<int> value2 = (Action<int>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onAnimatorIK, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		private void OnAnimatorIK(int index)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (this.m_onAnimatorIK != null)
					{
						break;
					}
					return;
				case 0:
					this.m_onAnimatorIK(index);
					return;
				}
				num = 0;
			}
		}
	}
}
