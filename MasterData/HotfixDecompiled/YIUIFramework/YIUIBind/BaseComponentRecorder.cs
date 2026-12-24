namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class BaseComponentRecorder
	{
		public virtual void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1414))
			{
				WrappersManagerImpl.GetPatch(1414).__Gen_Wrap_11(this);
			}
		}

		public virtual void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1415))
			{
				WrappersManagerImpl.GetPatch(1415).__Gen_Wrap_11(this);
			}
		}
	}
}
