namespace VGame.YIUI.BattleJumpText
{
	public abstract class JumpTextDurationStrategyBase : IJumpTextDurationStrategy
	{
		public Transform parent;

		public JumpTextCountDownHandler LastShownHandler { get; protected set; }

		public virtual void ShowJumpText(JumpTextData data)
		{
			((JumpTextDurationStrategyBase)(this)).LastShownHandler = (JumpTextCountDownHandler)(null);
			((JumpTextDurationStrategyBase)(this)).OnShowJumpText((JumpTextData)(data));
		}

		protected virtual void OnShowJumpText(JumpTextData data)
		{
		}

		public virtual void PlayEnd()
		{
			((JumpTextDurationStrategyBase)(this)).OnPlayEnd();
		}

		protected virtual void OnPlayEnd()
		{
		}

		public virtual void Release()
		{
			((JumpTextDurationStrategyBase)(this)).OnRelease();
		}

		protected virtual void OnRelease()
		{
		}

		public void Destroy()
		{
			((JumpTextDurationStrategyBase)(this)).OnDestroy();
		}

		protected abstract void OnDestroy();
	}
}
