namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class GenericComponentRecorder<C, D> : BaseComponentRecorder where C : UnityEngine.Object
	{
		public C component;

		public D value;
	}
}
