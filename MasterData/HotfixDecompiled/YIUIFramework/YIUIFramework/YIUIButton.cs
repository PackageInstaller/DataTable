namespace YIUIFramework
{
	public class YIUIButton : Button
	{
		[SerializeField]
		private bool playBtnAudio = true;

		[SerializeField]
		private string btnAudioName;

		[SerializeField]
		private bool playBtnAnim = true;

		[SerializeField]
		private bool crazyClickDetect = true;

		private float crazyClickTimer;

		[SerializeField]
		private float crazyClickInterval = 0.2f;

		[SerializeField]
		private bool pressDetect;

		[SerializeField]
		private float pressInterval = 0.5f;

		protected override void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1555))
			{
				WrappersManagerImpl.GetPatch(1555).__Gen_Wrap_11(this);
				return;
			}
			base.Awake();
			YIUIClickEffect yIUIClickEffect = GetComponent<YIUIClickEffect>();
			if (!yIUIClickEffect)
			{
				yIUIClickEffect = gameObject.AddComponent<YIUIClickEffect>();
			}
			yIUIClickEffect.enabled = playBtnAnim;
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1556))
			{
				WrappersManagerImpl.GetPatch(1556).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (eventData.button != PointerEventData.InputButton.Left || !interactable)
				{
					return;
				}
				if (crazyClickDetect)
				{
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					if (!(realtimeSinceStartup - crazyClickTimer >= crazyClickInterval))
					{
						return;
					}
					crazyClickTimer = realtimeSinceStartup;
				}
				if (playBtnAudio)
				{
					string.IsNullOrEmpty(btnAudioName);
				}
				base.OnPointerClick(eventData);
			}
		}

		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1557))
			{
				WrappersManagerImpl.GetPatch(1557).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				base.OnPointerEnter(eventData);
			}
		}

		public override void OnPointerExit(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1558))
			{
				WrappersManagerImpl.GetPatch(1558).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				base.OnPointerExit(eventData);
			}
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1559))
			{
				WrappersManagerImpl.GetPatch(1559).__Gen_Wrap_12(this, eventData);
			}
			else if (eventData.button == PointerEventData.InputButton.Left)
			{
				base.OnPointerDown(eventData);
			}
		}

		public override void OnPointerUp(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1560))
			{
				WrappersManagerImpl.GetPatch(1560).__Gen_Wrap_12(this, eventData);
			}
			else if (eventData.button == PointerEventData.InputButton.Left)
			{
				base.OnPointerUp(eventData);
			}
		}

		public void <>iFixBaseProxy_Awake()
		{
			base.Awake();
		}

		public void <>iFixBaseProxy_OnPointerClick(PointerEventData P0)
		{
			base.OnPointerClick(P0);
		}

		public void <>iFixBaseProxy_OnPointerEnter(PointerEventData P0)
		{
			base.OnPointerEnter(P0);
		}

		public void <>iFixBaseProxy_OnPointerExit(PointerEventData P0)
		{
			base.OnPointerExit(P0);
		}

		public void <>iFixBaseProxy_OnPointerDown(PointerEventData P0)
		{
			base.OnPointerDown(P0);
		}

		public void <>iFixBaseProxy_OnPointerUp(PointerEventData P0)
		{
			base.OnPointerUp(P0);
		}
	}
}
