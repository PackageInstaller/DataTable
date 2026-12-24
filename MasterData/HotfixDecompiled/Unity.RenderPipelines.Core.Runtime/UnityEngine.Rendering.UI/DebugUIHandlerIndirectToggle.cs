namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerIndirectToggle : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Toggle valueToggle;

		public Image checkmarkImage;

		public Func<int, bool> getter;

		public Action<int, bool> setter;

		internal int index;

		public void Init()
		{
			if (WrappersManagerImpl.IsPatched(1837))
			{
				WrappersManagerImpl.GetPatch(1837).__Gen_Wrap_12(this);
				return;
			}
			UpdateValueLabel();
			valueToggle.onValueChanged.AddListener(OnToggleValueChanged);
		}

		private void OnToggleValueChanged(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1838))
			{
				WrappersManagerImpl.GetPatch(1838).__Gen_Wrap_101(this, value);
			}
			else
			{
				setter(index, value);
			}
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1942))
			{
				return WrappersManagerImpl.GetPatch(1942).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			checkmarkImage.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1943))
			{
				WrappersManagerImpl.GetPatch(1943).__Gen_Wrap_12(this);
				return;
			}
			nameLabel.color = colorDefault;
			checkmarkImage.color = colorDefault;
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(1944))
			{
				WrappersManagerImpl.GetPatch(1944).__Gen_Wrap_12(this);
				return;
			}
			bool arg = !getter(index);
			setter(index, arg);
			UpdateValueLabel();
		}

		internal void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1833))
			{
				WrappersManagerImpl.GetPatch(1833).__Gen_Wrap_12(this);
			}
			else if (valueToggle != null)
			{
				valueToggle.isOn = getter(index);
			}
		}

		public bool <>iFixBaseProxy_OnSelection(bool P0, DebugUIHandlerWidget P1)
		{
			return base.OnSelection(P0, P1);
		}

		public void <>iFixBaseProxy_OnDeselection()
		{
			base.OnDeselection();
		}

		public void <>iFixBaseProxy_OnAction()
		{
			base.OnAction();
		}
	}
}
