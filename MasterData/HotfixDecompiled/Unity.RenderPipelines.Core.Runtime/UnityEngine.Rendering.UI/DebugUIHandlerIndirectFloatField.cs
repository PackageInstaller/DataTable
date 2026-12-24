namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerIndirectFloatField : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Text valueLabel;

		public Func<float> getter;

		public Action<float> setter;

		public Func<float> incStepGetter;

		public Func<float> incStepMultGetter;

		public Func<float> decimalsGetter;

		public void Init()
		{
			if (WrappersManagerImpl.IsPatched(1890))
			{
				WrappersManagerImpl.GetPatch(1890).__Gen_Wrap_12(this);
			}
			else
			{
				UpdateValueLabel();
			}
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1937))
			{
				return WrappersManagerImpl.GetPatch(1937).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1938))
			{
				WrappersManagerImpl.GetPatch(1938).__Gen_Wrap_12(this);
				return;
			}
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1939))
			{
				WrappersManagerImpl.GetPatch(1939).__Gen_Wrap_101(this, fast);
			}
			else
			{
				ChangeValue(fast, 1f);
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1941))
			{
				WrappersManagerImpl.GetPatch(1941).__Gen_Wrap_101(this, fast);
			}
			else
			{
				ChangeValue(fast, -1f);
			}
		}

		private void ChangeValue(bool fast, float multiplier)
		{
			if (WrappersManagerImpl.IsPatched(1940))
			{
				WrappersManagerImpl.GetPatch(1940).__Gen_Wrap_702(this, fast, multiplier);
				return;
			}
			float num = getter();
			num += incStepGetter() * (fast ? incStepMultGetter() : 1f) * multiplier;
			setter(num);
			UpdateValueLabel();
		}

		private void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1891))
			{
				WrappersManagerImpl.GetPatch(1891).__Gen_Wrap_12(this);
			}
			else if (valueLabel != null)
			{
				valueLabel.text = getter().ToString("N" + decimalsGetter());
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

		public void <>iFixBaseProxy_OnIncrement(bool P0)
		{
			base.OnIncrement(P0);
		}

		public void <>iFixBaseProxy_OnDecrement(bool P0)
		{
			base.OnDecrement(P0);
		}
	}
}
