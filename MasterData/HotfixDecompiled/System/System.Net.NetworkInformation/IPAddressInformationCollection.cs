namespace System.Net.NetworkInformation
{
	[DefaultMember("Item")]
	public class IPAddressInformationCollection : ICollection<IPAddressInformation>, IEnumerable<IPAddressInformation>, IEnumerable
	{
		private Collection<IPAddressInformation> addresses = new Collection<IPAddressInformation>();

		public virtual int Count => addresses.Count;

		public virtual bool IsReadOnly => true;

		internal IPAddressInformationCollection()
		{
		}

		public virtual void CopyTo(IPAddressInformation[] array, int offset)
		{
			addresses.CopyTo(array, offset);
		}

		public virtual void Add(IPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		internal void InternalAdd(IPAddressInformation address)
		{
			addresses.Add(address);
		}

		public virtual bool Contains(IPAddressInformation address)
		{
			return addresses.Contains(address);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public virtual IEnumerator<IPAddressInformation> GetEnumerator()
		{
			return addresses.GetEnumerator();
		}

		public virtual bool Remove(IPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}
	}
}
