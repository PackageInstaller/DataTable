namespace UnityEngine.Rendering.UI
{
	[ExecuteAlways]
	public class UIFoldout : Toggle
	{
		public GameObject content;

		public GameObject arrowOpened;

		public GameObject arrowClosed;

		protected override void Start()
		{
			if (WrappersManagerImpl.IsPatched(2077))
			{
				WrappersManagerImpl.GetPatch(2077).__Gen_Wrap_12(this);
				return;
			}
			base.Start();
			onValueChanged.AddListener(SetState);
			SetState(isOn);
		}

		private void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(2080))
			{
				WrappersManagerImpl.GetPatch(2080).__Gen_Wrap_12(this);
			}
			else
			{
				SetState(isOn, rebuildLayout: false);
			}
		}

		[IDTag(1)]
		public void SetState(bool state)
		{
			if (WrappersManagerImpl.IsPatched(2078))
			{
				WrappersManagerImpl.GetPatch(2078).__Gen_Wrap_101(this, state);
			}
			else
			{
				SetState(state, rebuildLayout: true);
			}
		}

		[IDTag(0)]
		public void SetState(bool state, bool rebuildLayout)
		{
			if (WrappersManagerImpl.IsPatched(2079))
			{
				WrappersManagerImpl.GetPatch(2079).__Gen_Wrap_708(this, state, rebuildLayout);
			}
			else if (!(arrowOpened == null) && !(arrowClosed == null) && !(content == null))
			{
				if (arrowOpened.activeSelf != state)
				{
					arrowOpened.SetActive(state);
				}
				if (arrowClosed.activeSelf == state)
				{
					arrowClosed.SetActive(!state);
				}
				if (content.activeSelf != state)
				{
					content.SetActive(state);
				}
				if (rebuildLayout)
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate(transform.parent as RectTransform);
				}
			}
		}

		public void <>iFixBaseProxy_Start()
		{
			base.Start();
		}
	}
}
