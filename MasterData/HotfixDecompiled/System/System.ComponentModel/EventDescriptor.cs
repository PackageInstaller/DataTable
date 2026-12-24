namespace System.ComponentModel
{
	public abstract class EventDescriptor : MemberDescriptor
	{
		public abstract Type EventType { get; }

		protected EventDescriptor(string name, Attribute[] attrs)
			: base(name, attrs)
		{
		}

		protected EventDescriptor(MemberDescriptor descr, Attribute[] attrs)
			: base(descr, attrs)
		{
		}
	}
}
